using UnityEngine;
using UnityEngine.UI;

public class StaminaUI : MonoBehaviour
{
    public PlayerMovement player;
    public Slider staminaBar;

    void Update()
    {
        staminaBar.value = player.GetStaminaNormalized();
    }
}
