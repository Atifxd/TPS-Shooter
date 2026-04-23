using UnityEngine;

public class Enemy : LivingEntity
{
    protected override void Start()
    {
        base.Start();
    }

    protected override void Die()
    {
        base.Die();
        GameManager.Instance?.EnemyDied();
        Destroy(gameObject);
    }
}