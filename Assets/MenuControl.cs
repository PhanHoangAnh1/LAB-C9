using UnityEngine;
using UnityEngine.SceneManagement; // Thư viện để chuyển cảnh

public class MenuControl : MonoBehaviour
{
    public void StartGame()
    {
        GlobalData.PlayerName = "Gemini"; // Gán dữ liệu vào kho
        SceneManager.LoadScene(1); // Chuyển sang Scene có Index là 1 (Scene Game)
    }
}