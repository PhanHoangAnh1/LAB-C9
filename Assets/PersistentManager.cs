using UnityEngine;

public class PersistentManager : MonoBehaviour
{
    void Awake()
    {
        // Lệnh này nói với Unity: "Đừng xóa Object này khi đổi Scene"
        DontDestroyOnLoad(gameObject);
        
        Debug.Log("GameManager đã trở nên bất tử!");
    }
}