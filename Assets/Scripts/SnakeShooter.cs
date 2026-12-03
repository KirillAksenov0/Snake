using System;
using UnityEngine;

public class SnakeShooter : MonoBehaviour
{
    [SerializeField] private Projectile _projectilePrefab;
    [SerializeField] private float _cooldown = 1.5f;
    [SerializeField] private KeyCode _fireKey = KeyCode.Space;

    private Snake _snake;
    private float _lastShotTime = float.NegativeInfinity;

    public Func<bool> CanShoot { get; set; } = () => false;

    private void Awake()
    {
        _snake = GetComponent<Snake>();
    }

    private void Update()
    {
        if (!CanShoot()) return; 
        if (!Input.GetKeyDown(_fireKey)) return;
        if (Time.time - _lastShotTime < _cooldown) return;

        _lastShotTime = Time.time;

        Projectile projectile = Instantiate(_projectilePrefab);
        projectile.Launch(_snake.GetGridPosition(), _snake.Direction);
    }
}
