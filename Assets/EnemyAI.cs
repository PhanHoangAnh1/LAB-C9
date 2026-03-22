using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    // Kéo file MyGameSettings từ cửa sổ Project vào ô này trong Inspector
    public GameConfig settings;

    void Start()
    {
        if (settings != null)
        {
            Debug.Log("Tốc độ cơ bản của game là: " + settings.playerBaseSpeed);
            Debug.Log("Phiên bản: " + settings.gameVersion);
        }
    }
}