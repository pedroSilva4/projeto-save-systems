[System.Serializable]
public class SaveData
{
    public int version = 1;
    public int health = 100;
    public int coins;
    public float positionX;
    public float positionY;
    public float positionZ;
    public string sceneName = "Aula11_A";

    public UnityEngine.Vector3 Position
    {
        get { return new UnityEngine.Vector3(positionX, positionY, positionZ); }
        set
        {
            positionX = value.x;
            positionY = value.y;
            positionZ = value.z;
        }
    }
}
