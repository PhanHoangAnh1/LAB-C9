using UnityEngine;
using UnityEngine.UI; // Cần dòng này để điều khiển chữ (Text)

public class ScoreManager : MonoBehaviour
{
    public Text scoreText; // Kéo cái ScoreText vào đây ở bảng Inspector
    private int currentScore = 0;
    private int highScore = 0;

    void Start()
    {
        // LOAD: Lấy điểm cao đã lưu từ máy. Nếu chưa có thì mặc định là 0.
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        UpdateUI();
        Debug.Log("Điểm cao cũ là: " + highScore);
    }

    public void AddScore()
    {
        currentScore += 10;
        UpdateUI();
    }

    public void SaveHighScore()
    {
        // Kiểm tra nếu điểm hiện tại cao hơn điểm cũ thì mới lưu
        if (currentScore > highScore)
        {
            highScore = currentScore;
            // SAVE: Lưu số nguyên (Int) với từ khóa "HighScore"
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save(); // Lệnh này bắt Unity ghi ngay xuống ổ cứng
            Debug.Log("Đã lưu điểm cao mới: " + highScore);
        }
    }

    void UpdateUI()
    {
        scoreText.text = "Score: " + currentScore + " | High: " + highScore;
    }
}