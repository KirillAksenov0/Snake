using System.Collections.Generic;
using UnityEngine;
using System;

public class Snake : MonoBehaviour
{
    [SerializeField] private float _moveInterval = 0.3f;

    public Transform SegmentPrefab;

    private Vector2 _direction;
    private Vector2 _lastDirection;
    private float _gridMoveTimer;
    private List<Transform> _segments;

    // Позиция хвоста перед его сдвигом
    private Vector2 _lastTailPosition;

    public Vector2 Direction => _direction;

    // События наружу — змейка ничего не знает о подписчиках
    public event Action Died;
    public event Action<Vector2> HeadMoved;
    public event Action Grew;

    // Правило среды, задаётся извне; по умолчанию хвост смертелен
    public Func<bool> CanPassThroughTail { get; set; } = () => false;

    private void Awake()
    {
        _direction = Vector2.right;
        _lastDirection = Vector2.right;
        _gridMoveTimer = _moveInterval;

        _segments = new List<Transform> { this.transform };
        _lastTailPosition = this.transform.position;

        GetStartSegments();
    }

    private void Update()
    {
        HandleInput();
        HandleGridMovement();
    }

    private void HandleInput()
    {
        Vector2 input = Vector2.zero;

        if (Input.GetKeyDown(KeyCode.W)) input = Vector2.up;
        if (Input.GetKeyDown(KeyCode.S)) input = Vector2.down;
        if (Input.GetKeyDown(KeyCode.A)) input = Vector2.left;
        if (Input.GetKeyDown(KeyCode.D)) input = Vector2.right;

        if (input == Vector2.zero) return;

        // Разворот на 180° запрещён (первое нажатие A при старте игнорируется)
        if (_segments.Count > 1 && input == -_lastDirection) return;

        _direction = input;
    }

    private void HandleGridMovement()
    {
        _gridMoveTimer += Time.deltaTime;
        if (_gridMoveTimer >= _moveInterval)
        {
            _gridMoveTimer = 0f;

            _lastTailPosition = _segments[_segments.Count - 1].position;

            // Будущая позиция головы
            Vector2 newHeadPos = new Vector2(
                Mathf.Round(this.transform.position.x) + _direction.x,
                Mathf.Round(this.transform.position.y) + _direction.y
            );

            // Логическая проверка столкновения с самим собой:
            // будущая позиция сегмента [i] = текущая позиция сегмента [i-1]
            bool isDead = false;

            if (!CanPassThroughTail())
            {
                for (int i = 1; i < _segments.Count; i++)
                {
                    Vector2 futureSegmentPos = _segments[i - 1].position;

                    if (newHeadPos == (Vector2)futureSegmentPos)
                    {
                        isDead = true;
                        break;
                    }
                }
            }

            if (isDead)
            {
                Died?.Invoke();
                return;
            }

            for (int i = _segments.Count - 1; i > 0; i--)
            {
                _segments[i].position = _segments[i - 1].position;
            }

            this.transform.position = new Vector3(newHeadPos.x, newHeadPos.y, 0.0f);
            _lastDirection = _direction;

            HeadMoved?.Invoke(newHeadPos);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Obstacle"))
            Died?.Invoke();
    }

    private void OnDestroy()
    {
        if (_segments == null) return; // защита, если Awake не успел отработать

        // Индекс 0 — голова (this.transform), её уже удаляет GameManager
        for (int i = 1; i < _segments.Count; i++)
        {
            if (_segments[i] != null)
                Destroy(_segments[i].gameObject);
        }

        _segments.Clear();
    }

    public void Grow()
    {
        Transform segment = Instantiate(this.SegmentPrefab);
        segment.position = _lastTailPosition;
        _segments.Add(segment);

        Grew?.Invoke();
    }

    public bool IsPositionOccupied(Vector2 gridPosition)
    {
        for (int i = 0; i < _segments.Count; i++)
        {
            if ((Vector2)_segments[i].position == gridPosition)
                return true;
        }
        return false;
    }

    public Vector2 GetGridPosition()
    {
        return new Vector2(Mathf.Round(transform.position.x), Mathf.Round(transform.position.y));
    }

    
    /// <summary>
    /// Спавнит начальные сегменты хвоста.
    /// </summary>
    /// <param name="count">количество сегментов.</param>
    private void GetStartSegments(int count = 5)
    {
        Vector2 headPosition = this.transform.position;

        for (int i = 1; i <= count; i++)
        {
            Transform segment = Instantiate(this.SegmentPrefab);
            segment.position = new Vector3(headPosition.x - i, headPosition.y, 0f);
            _segments.Add(segment);
        }

        _lastTailPosition = _segments[_segments.Count - 1].position;
    }
}