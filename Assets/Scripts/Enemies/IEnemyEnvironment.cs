using UnityEngine;

public interface IEnemyEnvironment
{
    Vector2 SnakeHeadPosition { get; }

    bool IsInsideField(Vector2 cell);

    bool IsCellOccupied(Vector2 cell, Enemy ignore = null);

    bool IsSnakeAt(Vector2Int cell);

    bool IsBorderCell(Vector2Int cell);

    bool TryGetRandomFreeCell(out Vector2 cell, int margin = 1);
}
