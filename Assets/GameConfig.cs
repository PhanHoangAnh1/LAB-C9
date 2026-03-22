using UnityEngine;

// Dòng này giúp bạn tạo file dữ liệu chuột phải trong Unity
[CreateAssetMenu(fileName = "NewGameConfig", menuName = "Configs/GameConfig")]
public class GameConfig : ScriptableObject
{
    public string gameVersion = "1.0.0";
    public float playerBaseSpeed = 5.0f;
    public int maxLevel = 50;
    public Color themeColor = Color.blue;
}