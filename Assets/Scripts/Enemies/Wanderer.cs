using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Описывает поведение противника Бродяага.
/// </summary>
public class Wanderer : Enemy
{
    /// <summary>
    /// Интервал времени между перемещениями за одну клетку.
    /// </summary>
    [SerializeField] private float _moveInterval = 0.45f;

    /// <summary>
    /// Минимальная длина перемещения.
    /// </summary>
    [SerializeField] private int _minRunLength = 3;

    /// <summary>
    /// Максимальная длина перемещения.
    /// </summary>
    [SerializeField] private int _maxRunLength = 4;

    /// <summary>
    /// Возможные направления после перемещения.
    /// </summary>
    private static readonly Vector2[] Directions =
    {
        Vector2.up, Vector2.down, Vector2.left, Vector2.right
    };

    /// <summary>
    /// Таймер для отслеживания времени движения.
    /// </summary>
    private float _timer;

    /// <summary>
    /// Возвращает и задает длину текущего маршрута.
    /// </summary>
    public int RunLength { get; private set; }

    /// <summary>
    /// Возвращает и задает оставшееся количество шагов текущего маршрута.
    /// </summary>
    public int StepsLeft { get; set; }

    /// <summary>
    /// Возвращает и задает направление движения.
    /// </summary>
    public Vector2 Direction { get; set; } = Vector2.zero;

    private void Start()
    {
        RunLength = Random.Range(_minRunLength, _maxRunLength + 1);
        ChooseNewDirection();
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        if (_timer >= _moveInterval)
        {
            _timer = 0f;
            Step();
        }
    }

    /// <summary>
    /// Обрабатывает логику хода противника.
    /// </summary>
    private void Step()
    {
        // Координаты клетки, на которую собирается переместиться противник
        Vector2 nextCell = GridPosition + Direction;

        // Проверка, находится ли клетка за пределами поля
        if (!EnemyEnvironment.IsInsideField(nextCell))
        {
            
            Vector2 opposite = -Direction;

            // Проверка, свободна ли клетка позади противника
            if (IsCellFree(GridPosition + opposite))
            {
                Direction = opposite;

                // Занаво устанавливаем количество оставшихся шагов
                StepsLeft = RunLength;
            }
            else
            {
                ChooseNewDirection();
            }
        }

        // Если клетка находится внутри поля
        else if (!IsCellFree(nextCell) || StepsLeft <= 0)
        {
            ChooseNewDirection();
        }

        // Если все шаги пройдены
        if (StepsLeft <= 0) return;

        SetGridPosition(GridPosition + Direction);
        StepsLeft--;
    }

    /// <summary>
    /// Выбирает новое направление движения.
    /// </summary>
    public void ChooseNewDirection()
    {
        // Возможные направления
        List<Vector2> candidates = new List<Vector2>();

        // Перебор подходящих направлений
        foreach (Vector2 dir in Directions)
        {
            if (dir != Direction && IsCellFree(GridPosition + dir))
                candidates.Add(dir);
        }

        // Если нет подходящих направлений, двигаемся в текущем направлении, если возможно
        if (candidates.Count == 0 && IsCellFree(GridPosition + Direction))
            candidates.Add(Direction);

        // Если нет никаких возможных направлений
        if (candidates.Count == 0)
        {
            StepsLeft = 0;
            return;
        }

        // Выбираем случайное направдение из подходящих
        Direction = candidates[Random.Range(0, candidates.Count)];
        StepsLeft = RunLength;
    }

    /// <summary>
    /// Проверяет можно ли переместиться на выбранную клетку.
    /// </summary>
    /// <param name="cell">Координаты клетки.</param>
    /// <returns>true, если можно переместиться, иначе false.</returns>
    public bool IsCellFree(Vector2 cell)
    {
        return EnemyEnvironment.IsInsideField(cell)
            && !EnemyEnvironment.IsCellOccupied(cell, this);
    }
}
