using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [SerializeField] private int health = 100;
    [SerializeField] private int coins;

    public int Health
    {
        get { return health; }
        set { health = Mathf.Clamp(value, 0, 100); }
    }

    public int Coins
    {
        get { return coins; }
        set { coins = Mathf.Max(0, value); }
    }

    private void OnGUI()
    {
        GUI.Box(new Rect(12, 12, 250, 76), "");
        GUI.Label(new Rect(24, 20, 220, 22), $"Vida: {health} / 100");
        GUI.Label(new Rect(24, 42, 220, 22), $"Moedas: {coins}");
        GUI.Label(new Rect(24, 64, 220, 22), "Mover: WASD / setas");
    }
}
