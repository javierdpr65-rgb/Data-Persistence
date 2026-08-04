using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.IO;

public class MainMenu : MonoBehaviour
{
    public static MainMenu Instance;

    [Header("UI References (Escena de Menú)")]
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private TextMeshProUGUI highScoreText; // Arrastra aquí el texto de Best Score en el Menú Principal

    [Header("Data persistent")]
    public string playerName = "Jugador";
    public string highScorePlayerName = "Ninguno"; // Guarda el nombre de quien ostenta el récord
    public int highScore = 0;

    private string saveFilePath;

    private void Awake()
    {
        // Singleton persistente
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        saveFilePath = Path.Combine(Application.persistentDataPath, "savefile.json");
        LoadData();
    }

    private void Start()
    {
        UpdateUI();
    }

    // Actualiza los elementos de UI en el Menú Principal
    public void UpdateUI()
    {
        if (nameInputField != null)
        {
            nameInputField.text = playerName;
        }

        if (highScoreText != null)
        {
            highScoreText.text = $"Best Score : {highScorePlayerName} : {highScore}";
        }
    }

    private void OnApplicationQuit()
    {
        SaveCurrentInputName();
        SaveData();
    }

    public void OnClickStartGame(int sceneIndex)
    {
        SaveCurrentInputName();
        SaveData();
        SceneManager.LoadScene(sceneIndex);
    }

    // Actualiza el récord Y el nombre del jugador que lo consiguió
    public void TryUpdateHighScore(int currentScore, string currentPlayerName)
    {
        if (currentScore > highScore)
        {
            highScore = currentScore;
            highScorePlayerName = currentPlayerName; // Cambia el nombre solo si supera la puntuación más alta
            SaveData();
            UpdateUI();
        }
    }

    private void SaveCurrentInputName()
    {
        if (nameInputField != null && !string.IsNullOrWhiteSpace(nameInputField.text))
        {
            playerName = nameInputField.text;
        }
    }

    // ==========================================
    // SERIALIZACIÓN Y ESTRUCTURA JSON
    // ==========================================

    [System.Serializable]
    private class SaveDataModel
    {
        public string playerName;
        public string highScorePlayerName;
        public int highScore;
    }

    public void SaveData()
    {
        SaveDataModel data = new SaveDataModel
        {
            playerName = this.playerName,
            highScorePlayerName = this.highScorePlayerName,
            highScore = this.highScore
        };

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(saveFilePath, json);
    }

    public void LoadData()
    {
        if (File.Exists(saveFilePath))
        {
            try
            {
                string json = File.ReadAllText(saveFilePath);
                SaveDataModel data = JsonUtility.FromJson<SaveDataModel>(json);

                if (data != null)
                {
                    playerName = data.playerName;
                    highScorePlayerName = string.IsNullOrEmpty(data.highScorePlayerName) ? data.playerName : data.highScorePlayerName;
                    highScore = data.highScore;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError("Error al cargar datos: " + e.Message);
            }
        }
    }
}