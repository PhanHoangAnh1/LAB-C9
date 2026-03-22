using UnityEngine;
using System.IO;

public class FileSaveManager : MonoBehaviour
{
    // Hàm phụ trợ để lấy đường dẫn mọi lúc mọi nơi
    private string GetFilePath()
    {
        return Application.persistentDataPath + "/savegame.json";
    }

    [ContextMenu("Save To File")]
    public void SaveToFile()
    {
        string path = GetFilePath(); // Lấy đường dẫn

        PlayerData data = new PlayerData();
        data.playerName = "Hiệp sĩ Unity";
        data.level = 99;
        data.health = 100f;

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json); // Lưu vào path

        Debug.Log("Đã lưu file thành công tại: " + path);
    }

    [ContextMenu("Load From File")]
    public void LoadFromFile()
    {
        string path = GetFilePath(); // Lấy đường dẫn

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            PlayerData loadedData = JsonUtility.FromJson<PlayerData>(json);
            Debug.Log("Đã Load từ file! Tên: " + loadedData.playerName + " | Cấp: " + loadedData.level);
        }
        else
        {
            Debug.LogError("Không tìm thấy file save!");
        }
    }
}