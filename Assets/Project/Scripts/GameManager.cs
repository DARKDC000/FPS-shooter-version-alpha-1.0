using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    Vector3 respawnPoint;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void SetCheckpoint(Vector3 point)
    {
        respawnPoint = point;
    }

    public void Respawn(GameObject player)
    {
        CharacterController cc = player.GetComponent<CharacterController>();
        PlayerHealth health = player.GetComponent<PlayerHealth>();
        DeathHandler death = player.GetComponent<DeathHandler>();

        // Disable controller to teleport safely
        cc.enabled = false;
        player.transform.position = respawnPoint;
        cc.enabled = true;

        // RESET PLAYER STATE
        health.ResetHealth();
        death.ResetDeath();

        // OPTIONAL: reset movement velocity
        PlayerMovement movement = player.GetComponent<PlayerMovement>();
        if (movement != null)
            movement.ResetVelocity();
    }
}
