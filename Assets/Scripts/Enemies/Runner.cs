using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Описывает поведение противника Беглец.
/// </summary>
public class Runner : Enemy
{
    [Header("Настройки перемещения")]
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
    /// Массив всех возможных направлений движения.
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

    [Header("Настройки рывка")]
    /// <summary>
    /// Длина рывка.
    /// </summary>
    [SerializeField] private int _dashLength = 8;

    /// <summary>
    /// Множитель скорости во время рывка.
    /// </summary>
    [SerializeField] private float _dashMultiple = 4f;

    /// <summary>
    /// Флаг для определения рывка.
    /// </summary>
    private bool _isDashing;

    /// <summary>
    /// Таймер для отсележивания времени рывка.
    /// </summary>
    private float _dashTimer;

    /// <summary>
    /// Оставшееся количество шагов во время рывка.
    /// </summary>
    private int _dashStepsLeft;

    /// <summary>
    /// Направление во время рывка.
    /// </summary>
    private Vector2 _dashDirection;
        
    /// <summary>
    /// Способность, которую дает Мираж змейке.
    /// </summary>
    public override SnakeAbility GrantedAbilities => SnakeAbility.Shoot;

    private int count = 1;
    private void Start()
    {
        RunLength = Random.Range(_minRunLength, _maxRunLength + 1);
        ChooseNewDirection();
    }

    private void Update()
    {
        _timer += Time.deltaTime;

        float currentInterval = _isDashing
            ? _moveInterval / _dashMultiple
            : _moveInterval;

        if (_timer >= currentInterval)
        {
            _timer = 0f;

            if (_isDashing)
            {
                DashStep();
            }
            else
            {
                Step();
            }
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
    /// Проверяет соседство противника с головой змейки.
    /// </summary>
    /// <returns>true, если соседство подтверждено, иначе false.</returns>
    private bool IsHeadAdjacent()
    {
        Vector2 distance = EnemyEnvironment.SnakeHeadPosition - GridPosition;

        // Сумма абсолютных значений разница координат
        return Mathf.Abs(distance.x) + Mathf.Abs(distance.y) == 1f;
    }

    /// <summary>
    /// Обработывает логику подготовки рывка.
    /// </summary>
    private void TryDash()
    {
        if (_isDashing) return;

        // Направление от беглеца к голове змейки
        Vector2 toHead = EnemyEnvironment.SnakeHeadPosition - GridPosition;

        // Направления, где первая клетка свободна и которые не ведут к голове
        List<Vector2> candidates = new List<Vector2>();

        // Выбор подходящих направлений
        foreach (Vector2 direction in Directions)
        {
            // Проверка, свободна ли клетка в данном направлении и направление
            // не ведет прямо к голове змейки
            if (IsCellFree(GridPosition + direction) && Vector2.Dot(direction, toHead) <= 0f)
                candidates.Add(direction);
        }

        // Запасной вариант, любое свободное направление
        if (candidates.Count == 0)
        {
            foreach (Vector2 dir in Directions)
                if (IsCellFree(GridPosition + dir)) candidates.Add(dir);
        }

        // Иначе противник остатся на месте
        if (candidates.Count == 0) return;

        int maxSteps = 0;
        List<Vector2> bestDirections = new List<Vector2>();

        foreach (Vector2 dir in candidates)
        {
            int steps = 0;
            Vector2 checkCell = GridPosition;

            for (int i = 0; i < _dashLength; i++)
            {
                Vector2 next = checkCell + dir;

                if (!IsCellFree(next)) break;

                checkCell = next;
                steps++;
            }

            if (steps > maxSteps)
            {
                maxSteps = steps;
                bestDirections.Clear();
                bestDirections.Add(dir);
            }
            else if (steps == maxSteps)
            {
                bestDirections.Add(dir);
            }
        }

        if (maxSteps == 0) return;

        Vector2 dashDir = bestDirections[Random.Range(0, bestDirections.Count)];

        _dashDirection = dashDir;
        _dashStepsLeft = maxSteps;
        _isDashing = true;
        _timer = 0f;
    }

    /// <summary>
    /// Обрабатывает шаг во время рывка.
    /// </summary>
    private void DashStep()
    {
        Vector2 nextCell = GridPosition + _dashDirection;

        // Проверяем, свободна ли следующая клетка
        if (!IsCellFree(nextCell))
        {
            EndDash();
            return;
        }

        // Перемещаемся на одну клетку
        SetGridPosition(nextCell);

        _dashStepsLeft--;

        // Если рывок завершён
        if (_dashStepsLeft <= 0)
        {
            EndDash();
        }
    }

    /// <summary>
    /// Обрабатывает завершение рывка.
    /// </summary>
    private void EndDash()
    {
        _isDashing = false;

        // После рывка продолжаем обычное движение
        Direction = _dashDirection;
        StepsLeft = RunLength;

        _timer = 0f;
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

    /// <summary>
    /// Обрабатывает столкновение с головой змейки.
    /// </summary>
    /// <returns>false всегда.</returns>
    public override bool OnHeadEnter()
    {
        TryDash();
        return false;
    }

    /// <summary>
    /// Проверяет окружение при каждом движении змейки,
    /// если голова не находится в клетке противника.
    /// </summary>
    public override void OnSnakeMoved()
    {
        if (IsHeadAdjacent())
            TryDash();
    }

    public override bool OnProjectileHit() => true;
}
