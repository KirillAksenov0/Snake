using UnityEngine;
using static Unity.Collections.Unicode;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float _stepInterval = 1.0f; // время на одну клетку

    private Vector2 _direction;
    private float _timer;

    private Vector2 GridPosition =>
        new Vector2(Mathf.Round(transform.position.x), Mathf.Round(transform.position.y));

    public void Launch(Vector2 startCell, Vector2 direction)
    {
        transform.position = new Vector3(startCell.x, startCell.y, 0f);
        _direction = direction;
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        if (_timer < _stepInterval) return;
        _timer = 0f;
        Step();
    }

    private void Step()
    {
        GameManager gm = GameManager.Instance;
        Vector2 next = GridPosition + _direction;

        if (!gm.IsInsideField(next))
        {
            Destroy(gameObject);
            return;
        }

        transform.position = new Vector3(next.x, next.y, 0f);

        if (gm.TryGetEnemyAt(next, out Enemy enemy) && enemy.OnProjectileHit())
        {
            gm.DefeatEnemy(enemy);
            Destroy(gameObject);
        }
    }
}
