using UnityEngine;

public class GameDisplay : MonoBehaviour
{
    void Start()
    {
        // Lấy dữ liệu từ kho ra và in vào Console để kiểm tra
        Debug.Log("Chào mừng: " + GlobalData.PlayerName);
    }
}