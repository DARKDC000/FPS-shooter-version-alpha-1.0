using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public Image fillImage;

    void Update()
    {
        if (playerHealth != null)
        {
            fillImage.fillAmount =
                playerHealth.currentHealth / playerHealth.maxHealth;
        }
    }
}
