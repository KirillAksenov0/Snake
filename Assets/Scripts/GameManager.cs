using System;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour, IEnemyEnvironment
{
    [Header("Префабы")]
    [SerializeField] private GameObject[] _enemyPrefabs;
    [SerializeField] private GameObject[] _openingSequence;
    [SerializeField] private Snake _snakePrefab;

    [Header("Поле")]
    [SerializeField] private int _width = 20;
    [SerializeField] private int _height = 19;
    [SerializeField] private Vector2Int _snakeStartCell = new Vector2Int(11, 10);

    private const string HighScoreKey = "HighScore";

    private readonly List<Enemy> _enemies = new List<Enemy>();

    private Snake _snake;

    private int _spawnIndex;

    public static GameManager Instance { get; private set; }

    public bool IsGameRunning { get; private set; }

    public int Score { get; private set; }

    public int HighScore { get; private set; }

    public event Action<int> OnScoreChanged;
    public event Action<int> OnHighScoreChanged;

    /// <summary>true — попытка началась, false — закончилась (показать меню).</summary>
    public event Action<bool> OnGameRunningChanged;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Грузим в Awake: UI в своём Start уже увидит актуальный рекорд
        HighScore = PlayerPrefs.GetInt(HighScoreKey);
    }

    // ---------- Игровой цикл ----------

    /// <summary>
    /// Обрабатывает логику кнопки "Играть".
    /// </summary>
    public void StartGame()
    {
        if (IsGameRunning) return;
        IsGameRunning = true;

        ResetScore();
        _spawnIndex = 0;
        SpawnSnake();
        SpawnNextEnemy();

        OnGameRunningChanged?.Invoke(true);
    }

    /// <summary>
    /// Смерть змейки: фиксируем результат, удаляем объекты попытки,
    /// сообщаем UI, что пора показать меню.
    /// </summary>
    public void OnSnakeDied()
    {
        if (!IsGameRunning) return; // защита от повторного вызова в одном кадре
        IsGameRunning = false;

        PlayerPrefs.SetInt(HighScoreKey, HighScore);
        PlayerPrefs.Save();

        ClearProjectiles();
        ClearEnemies();
        DespawnSnake();

        OnGameRunningChanged?.Invoke(false);
    }

    // ---------- Жизненный цикл объектов ----------

    private void SpawnSnake()
    {
        Vector3 position = new Vector3(_snakeStartCell.x, _snakeStartCell.y, 0f);
        _snake = Instantiate(_snakePrefab, position, Quaternion.identity);

        SnakeShooter shooter = _snake.GetComponent<SnakeShooter>();
        if (shooter != null)  
            shooter.CanShoot = () => IsGameRunning && HasAbility(SnakeAbility.Shoot);

        // внедряем правило и подписываемся на события змейки
        _snake.CanPassThroughTail = () => CanPassThroughTail;
        _snake.Died += OnSnakeDied;
        _snake.HeadMoved += CheckEnemyHit;
        _snake.Grew += () => AddScore(1);
    }

    private void DespawnSnake()
    {
        if (_snake != null) Destroy(_snake.gameObject);
        _snake = null;
    }

    private void ClearProjectiles()
    {
        foreach (Projectile p in FindObjectsByType<Projectile>(FindObjectsSortMode.None))
            Destroy(p.gameObject);
    }

    private void ClearEnemies()
    {
        foreach (Enemy e in _enemies)
        {
            if (e != null) Destroy(e.gameObject);
        }
        _enemies.Clear();
    }

    // ---------- Способности ----------

    public bool HasAbility(SnakeAbility ability)
    {
        foreach (Enemy enemy in _enemies)
        {
            if (enemy != null && (enemy.GrantedAbilities & ability) != 0)
                return true;
        }
        return false;
    }

    public bool CanPassThroughTail => HasAbility(SnakeAbility.PassThroughTail);

    // ---------- Поле ----------

    public Vector2 SnakeHeadPosition =>
        _snake != null ? _snake.GetGridPosition() : Vector2.zero;

    public bool IsInsideField(Vector2 cell)
    {
        return cell.x > 0 && cell.x <= _width && cell.y > 0 && cell.y <= _height;
    }

    public bool IsCellOccupied(Vector2 cell, Enemy ignore = null)
    {
        if (_snake != null && _snake.IsPositionOccupied(cell)) return true;

        foreach (Enemy enemy in _enemies)
        {
            if (enemy != null && enemy != ignore && enemy.GridPosition == cell) return true;
        }
        return false;
    }

    public bool IsSnakeAt(Vector2Int cell)
    {
        return _snake != null && _snake.IsPositionOccupied(cell);
    }

    public bool IsBorderCell(Vector2Int cell)
    {
        return cell.x == 1 || cell.y == 1 || cell.x == _width || cell.y == _height;
    }

    public bool TryGetRandomFreeCell(out Vector2 cell, int margin = 1)
    {
        for (int attempt = 0; attempt < 200; attempt++)
        {
            cell = new Vector2(UnityEngine.Random.Range(margin, _width - margin + 1),
                               UnityEngine.Random.Range(margin, _height - margin + 1));
            if (!IsCellOccupied(cell)) return true;
        }
        cell = Vector2.zero;
        return false;
    }

    // ---------- Противники ----------

    /// <summary>
    /// Спавнит противника по префабу.
    /// </summary>
    /// <param name="prefab">Префаб противника.</param>
    public void SpawnEnemy(GameObject prefab)
    {
        Enemy prefabEnemy = prefab.GetComponent<Enemy>();
        int margin = prefabEnemy != null ? prefabEnemy.SpawnMargin : 0;

        if (!TryGetRandomFreeCell(out Vector2 cell, margin))
        {
            Debug.Log("Нет свободной клетки для противника");
            return;
        }

        GameObject go = Instantiate(prefab, new Vector3(cell.x, cell.y, 0f), Quaternion.identity);
        Enemy enemy = go.GetComponent<Enemy>();
        enemy.Initialize(this); 
        _enemies.Add(enemy);
    }

    /// <summary>
    /// Спавнит следующего противника для игрового цикла: пока не исчерпана стартовая
    /// последовательность - берёт из неё, иначе случайный из пула.
    /// </summary>
    private void SpawnNextEnemy()
    {
        GameObject prefab = _spawnIndex < _openingSequence.Length
            ? _openingSequence[_spawnIndex]
            : _enemyPrefabs[UnityEngine.Random.Range(0, _enemyPrefabs.Length)];

        _spawnIndex++;
        SpawnEnemy(prefab);
    }

    public bool TryGetEnemyAt(Vector2 cell, out Enemy result)
    {
        foreach (Enemy enemy in _enemies)
        {
            if (enemy != null && enemy.GridPosition == cell)
            {
                result = enemy;
                return true;
            }
        }
        result = null;
        return false;
    }

    public void DefeatEnemy(Enemy enemy)
    {
        if (!_enemies.Remove(enemy)) return;

        enemy.Defeat();
        _snake.Grow();
        SpawnNextEnemy();
    }

    public void CheckEnemyHit(Vector2 headCell)
    {
        for (int i = _enemies.Count - 1; i >= 0; i--)
        {
            Enemy enemy = _enemies[i];
            if (enemy == null)
            {
                _enemies.RemoveAt(i);
                continue;
            }

            if (enemy.GridPosition == headCell)
            {
                if (enemy.OnHeadEnter())
                    DefeatEnemy(enemy);
            }
            else
            {
                enemy.OnSnakeMoved();
            }
        }
    }

    // ---------- Очки ----------

    private void ResetScore()
    {
        Score = 0;
        OnScoreChanged?.Invoke(Score);
    }

    private void UpdateHighScore()
    {
        HighScore = Score;
        OnHighScoreChanged?.Invoke(HighScore);
    }

    public void AddScore(int amount)
    {
        Score += amount;
        OnScoreChanged?.Invoke(Score);

        if (Score > HighScore)
        {
            UpdateHighScore();
        }
    }
}