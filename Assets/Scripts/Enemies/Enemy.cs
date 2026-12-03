using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    public Vector2 GridPosition =>
        new Vector2(Mathf.Round(transform.position.x), Mathf.Round(transform.position.y));

    protected IEnemyEnvironment EnemyEnvironment { get; private set; }
    public void Initialize(IEnemyEnvironment enemyEnvironment) => EnemyEnvironment = enemyEnvironment;

    // Отступ от края поля при спавне/телепорте (0 — можно на любой клетке)
    public virtual int SpawnMargin => 0;

    // Способности, которые получает змейка, пока этот противник на поле
    public virtual SnakeAbility GrantedAbilities => SnakeAbility.None;

    protected void SetGridPosition(Vector2 cell)
    {
        transform.position = new Vector3(cell.x, cell.y, 0f);
    }

    // Голова змейки вошла в клетку противника. true — противник побеждён.
    public virtual bool OnHeadEnter()
    {
        return true;
    }

    // Змейка сделала ход (голова НЕ в клетке противника)
    public virtual void OnSnakeMoved() { }

    // НОВОЕ В клетку противника попал снаряд. true — противник побеждён.
    public virtual bool OnProjectileHit() => false;


    // Вызывается GameManager'ом, когда голова змейки достигла противника
    public virtual void Defeat()
    {
        Destroy(gameObject);
    }
}
