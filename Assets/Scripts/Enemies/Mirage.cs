using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Описывает поведение противника Мираж.
/// </summary>
public class Mirage : Enemy
{
    /// <summary>
    /// Цвет миража, после того как он стал уязвим.
    /// </summary>
    [SerializeField] private Color _vulnerableColor = new Color(1f, 0.4f, 0.4f);

    /// <summary>
    /// SpriteRenderer Миража.
    /// </summary>
    private SpriteRenderer _renderer;

    /// <summary>
    /// Массив всех возможных направлений движения.
    /// </summary>
    private static readonly Vector2Int[] _directions =
    {
        Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
    };

    /// <summary>
    /// Возвращает и задет флаг, определяющий уязвим ли Мираж.
    /// </summary>
    public bool IsVulnerable { get; private set; }

    /// <summary>
    /// Отступ от границы поля. Не даём появиться на краю поля.
    /// </summary>
    public override int SpawnMargin => 2;

    /// <summary>
    /// Способность, которую дает Мираж змейке.
    /// </summary>
    public override SnakeAbility GrantedAbilities => SnakeAbility.PassThroughTail;

    private void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
    }

    /// <summary>
    /// Обрабатывает столкновение с головой змейки.
    /// </summary>
    /// <returns>true, если змейка уязвима и ее можно устранить головой змейки,
    /// иначе false.</returns>
    public override bool OnHeadEnter()
    {
        if (IsVulnerable) return true;

        Teleport();
        return false;
    }

    /// <summary>
    /// Проверяет окружение при каждом движении змейки,
    /// если голова не находится в клетке противника.
    /// </summary>
    public override void OnSnakeMoved()
    {
        if (IsVulnerable) return;

        // Проверка, окружен ли противник змейкой.
        if (IsEnclosed())
        {
            IsVulnerable = true;
            if (_renderer != null) _renderer.color = _vulnerableColor;
            Debug.Log("Мираж: стал уязвим");
        }
    }

    /// <summary>
    /// Обрабатывает логику телепорта Миража.
    /// </summary>
    private void Teleport()
    {
        // Попытка найти свободную клетку
        if (EnemyEnvironment.TryGetRandomFreeCell(out Vector2 cell, SpawnMargin))
        {
            SetGridPosition(cell);
        }
        else
        {
            Debug.LogWarning("Мираж: нет свободной клетки для телепортации");
        }
    }

    /// <summary>
    /// Определяет, окружен ли Мираж змейкой.
    /// </summary>
    /// <returns>true, если окружен, иначе false.</returns>
    private bool IsEnclosed()
    {
        // Текущие координаты Миража (отсюда начинается поиск свободных клеток)
        Vector2Int start = new Vector2Int(
            Mathf.RoundToInt(transform.position.x),
            Mathf.RoundToInt(transform.position.y));

        // Клетки, которые были уже проверены
        // Позволяет не посещать одну и ту же клетку
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();

        // Клетки, соседей которых нужно исследовать
        Queue<Vector2Int> cellsToCheck = new Queue<Vector2Int>();

        // Добавление стартовой клетки для исследования
        cellsToCheck.Enqueue(start);

        // Добавление в посещенные, чтобы не посещать повторно
        visited.Add(start);

        // Пока есть клетки для исследования, проеряем клетки
        while (cellsToCheck.Count > 0)
        {
            // Получаем следующую клетку для исследования
            Vector2Int currentCell = cellsToCheck.Dequeue();

            // Прооверка, является ли текущая клетка границей
            if (EnemyEnvironment.IsBorderCell(currentCell))
                return false;

            // Проверка соседних клеток для текущей клетки
            foreach (Vector2Int direction in _directions)
            {
                // Вычисление соседней клетки
                Vector2Int neighbourCell = currentCell + direction;

                // Проверка, находится ли соседняя клетка внутри игрового поля
                if (!EnemyEnvironment.IsInsideField(neighbourCell)) continue;

                // Проверка, была ли посещена соседняя клетка ранее
                if (visited.Contains(neighbourCell)) continue;

                // Проверка, находится ли в соседней клетке сегмент змейки
                if (EnemyEnvironment.IsSnakeAt(neighbourCell)) continue;

                // Если пройдены проверки, клетка доступна 
                visited.Add(neighbourCell);
                cellsToCheck.Enqueue(neighbourCell);
            }
        }

        return true;
    }
}
