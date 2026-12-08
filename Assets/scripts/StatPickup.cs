using UnityEngine;

public class StatPickup : MonoBehaviour
{
    [SerializeField] private int coinChange;
    [SerializeField] private int healthChange;

    private bool collected;

    private void OnTriggerEnter(Collider other)
    {
        if (collected)
        {
            return;
        }

        PlayerStats player = other.GetComponentInParent<PlayerStats>();

        if (player == null)
        {
            return;
        }

        collected = true;
        player.Coins += coinChange;
        player.Health += healthChange;
        Destroy(gameObject);
    }
}
