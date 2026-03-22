using UnityEngine;

public class JsonLabManager : MonoBehaviour
{
    public PlayerData myData; // Đối tượng chứa dữ liệu

    void Start()
    {
        // 1. Khởi tạo dữ liệu giả
        myData = new PlayerData();
        myData.playerName = "Chiến binh Unity";
        myData.level = 10;
        myData.health = 85.5f;
    }

    [ContextMenu("Save to JSON")] // Chuột phải vào Script trong Inspector để chạy hàm này
    public void SaveData()
    {
        // Chuyển đối tượng myData thành một chuỗi chữ (String)
        string json = JsonUtility.ToJson(myData, true); // "true" để định dạng cho dễ đọc
        
        // Lưu chuỗi này vào PlayerPrefs (hoặc File ở Lab 6)
        PlayerPrefs.SetString("PlayerSave", json);
        PlayerPrefs.Save();

        Debug.Log("Đã lưu JSON: " + json);
    }

    [ContextMenu("Load from JSON")]
    public void LoadData()
    {
        // Lấy chuỗi chữ từ máy lên
        string json = PlayerPrefs.GetString("PlayerSave", "{}");

        // Biến chuỗi chữ đó quay ngược lại thành đối tượng PlayerData
        myData = JsonUtility.FromJson<PlayerData>(json);

        Debug.Log("Đã Load! Tên nhân vật là: " + myData.playerName);
    }
}