using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainManager : MonoBehaviour
{
    public Brick BrickPrefab;
    public int LineCount = 6;
    public Rigidbody Ball;

    public Text ScoreText;
    public Text HighScoreText;
    public GameObject GameOverText;
    
    private bool m_Started = false;
    public int m_Points;
    
    private bool m_GameOver = false;

    void Start()
    {
        ScoreText.text = $"Score : {m_Points}";
        
        // Muestra el récord y el nombre de quien lo ostenta al iniciar
        UpdateHighScoreText();

        const float step = 0.6f;
        int perLine = Mathf.FloorToInt(4.0f / step);
        
        int[] pointCountArray = new [] {1,1,2,2,5,5};
        for (int i = 0; i < LineCount; ++i)
        {
            for (int x = 0; x < perLine; ++x)
            {
                Vector3 position = new Vector3(-1.5f + step * x, 2.5f + i * 0.3f, 0);
                var brick = Instantiate(BrickPrefab, position, Quaternion.identity);
                brick.PointValue = pointCountArray[i];
                brick.onDestroyed.AddListener(AddPoint);
            }
        }
    }

    private void Update()
    {
        if (!m_Started)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                m_Started = true;
                float randomDirection = Random.Range(-1.0f, 1.0f);
                Vector3 forceDir = new Vector3(randomDirection, 1, 0);
                forceDir.Normalize();

                Ball.transform.SetParent(null);
                Ball.AddForce(forceDir * 2.0f, ForceMode.VelocityChange);
            }
        }
        else if (m_GameOver)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }

    void AddPoint(int point)
    {
        m_Points += point;
        ScoreText.text = $"Score : {m_Points}";

        if (MainMenu.Instance != null)
        {
            // Intentamos actualizar mandando los puntos Y el nombre actual
            MainMenu.Instance.TryUpdateHighScore(m_Points, MainMenu.Instance.playerName);
        }

        UpdateHighScoreText();
    }

    public void GameOver()
    {
        m_GameOver = true;
        GameOverText.SetActive(true);

        if (MainMenu.Instance != null)
        {
            MainMenu.Instance.TryUpdateHighScore(m_Points, MainMenu.Instance.playerName);
            MainMenu.Instance.SaveData();
        }
    }

    private void UpdateHighScoreText()
    {
        string recordHolderName = "Jugador";
        int bestScore = 0;

        if (MainMenu.Instance != null)
        {
            recordHolderName = MainMenu.Instance.highScorePlayerName;
            bestScore = MainMenu.Instance.highScore;
        }

        HighScoreText.text = $"Best Score : {recordHolderName} : {bestScore}";
    }
}