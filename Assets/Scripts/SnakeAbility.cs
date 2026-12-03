using System;

[Flags]
public enum SnakeAbility
{
    None = 0,
    PassThroughTail = 1 << 0,
    Shoot = 1 << 1
}
