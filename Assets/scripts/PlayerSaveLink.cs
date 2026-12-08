using UnityEngine;

[RequireComponent(typeof(PlayerStats))]
public class PlayerSaveLink : MonoBehaviour
{
    public int Health
    {
        get { return GetComponent<PlayerStats>().Health; }
        set { GetComponent<PlayerStats>().Health = value; }
    }

    public int Coins
    {
        get { return GetComponent<PlayerStats>().Coins; }
        set { GetComponent<PlayerStats>().Coins = value; }
    }

    public void CaptureInto(SaveData data)
    {
        // TODO: copiar Health, Coins e transform.position para data.
    }

    public void Apply(SaveData data)
    {
        // TODO: copiar os dados para Health, Coins e transform.position.
    }
}
