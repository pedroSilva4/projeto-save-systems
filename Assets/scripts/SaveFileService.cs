using System;
using System.IO;
using UnityEngine;

public static class SaveFileService
{
    public const int SupportedVersion = 1;

    public static string SavePath
    {
        get
        {
            return Path.Combine(Application.persistentDataPath, "aula11_save.json");
        }
    }

    public static SaveData CreateDefault()
    {
        return new SaveData();
    }

    public static bool Save(SaveData data)
    {
        if (data == null)
        {
            Debug.LogError("Não é possível guardar dados nulos.");
            return false;
        }

        try
        {
            data.version = SupportedVersion;

            if (!IsValid(data))
            {
                Debug.LogError("Os dados não são válidos e não foram guardados.");
                return false;
            }

            string json = JsonUtility.ToJson(data, true);
            string temporaryPath = SavePath + ".tmp";
            File.WriteAllText(temporaryPath, json);

            if (File.Exists(SavePath))
            {
                File.Delete(SavePath);
            }

            File.Move(temporaryPath, SavePath);
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError($"Falha ao guardar: {exception.Message}");
            return false;
        }
    }

    public static bool TryLoad(out SaveData data)
    {
        data = CreateDefault();

        if (!File.Exists(SavePath))
        {
            return false;
        }

        try
        {
            string json = File.ReadAllText(SavePath);
            SaveData loadedData = JsonUtility.FromJson<SaveData>(json);

            if (!IsValid(loadedData))
            {
                Debug.LogWarning("O save é inválido ou pertence a uma versão não suportada.");
                return false;
            }

            data = loadedData;
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Não foi possível carregar o save: {exception.Message}");
            return false;
        }
    }

    public static bool IsValid(SaveData data)
    {
        if (data == null || data.version != SupportedVersion)
        {
            return false;
        }

        if (data.health < 0 || data.health > 100 || data.coins < 0)
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(data.sceneName)
            || !Application.CanStreamedLevelBeLoaded(data.sceneName))
        {
            return false;
        }

        return !float.IsNaN(data.positionX)
            && !float.IsInfinity(data.positionX)
            && !float.IsNaN(data.positionY)
            && !float.IsInfinity(data.positionY)
            && !float.IsNaN(data.positionZ)
            && !float.IsInfinity(data.positionZ);
    }

    public static void Delete()
    {
        if (File.Exists(SavePath))
        {
            File.Delete(SavePath);
        }
    }
}
