using UnityEngine;

public class DeathHandler : MonoBehaviour
{
    public float deathY = -20f;
    bool isDead = false;

    void Update()
    {
        // VOID DEATH
        if (!isDead && transform.position.y < deathY)
        {
            Die();
        }
    }

    public void Die()
    {
        if (isDead) return;

        isDead = true;
        GameManager.Instance.Respawn(gameObject);
    }

    public void ResetDeath()
    {
        isDead = false;
    }
}
