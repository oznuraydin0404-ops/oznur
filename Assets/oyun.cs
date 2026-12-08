using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RockPaperScissors : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI resultText;
    public TextMeshProUGUI scoreText;
    public Button rockButton;
    public Button paperButton;
    public Button scissorsButton;
    
    private int playerScore = 0;
    private int computerScore = 0;
    private bool gameOver = false;
    
    private void Start()
    {
        // Referans kontrolü
        if (resultText == null) Debug.LogError("Result Text referansý eksik!");
        if (scoreText == null) Debug.LogError("Score Text referansý eksik!");
        if (rockButton == null) Debug.LogError("Taþ Butonu referansý eksik!");
        if (paperButton == null) Debug.LogError("Kaðýt Butonu referansý eksik!");
        if (scissorsButton == null) Debug.LogError("Makas Butonu referansý eksik!");
        
        // Baþlangýç metinlerini ayarla
        if (resultText != null) resultText.text = "Bir seçim yapýn!";
        if (scoreText != null) UpdateScoreText();
    }
    
    // Buton týklama fonksiyonlarý
    public void OnRockButtonClick()
    {
        if (gameOver)
        {
            ResetGame();
        }
        else
        {
            PlayGame("Taþ");
        }
    }
    
    public void OnPaperButtonClick()
    {
        if (gameOver)
        {
            ResetGame();
        }
        else
        {
            PlayGame("Kaðýt");
        }
    }
    
    public void OnScissorsButtonClick()
    {
        if (gameOver)
        {
            ResetGame();
        }
        else
        {
            PlayGame("Makas");
        }
    }
    
    private void PlayGame(string playerChoice)
    {
        Debug.Log($"Oyuncu seçimi: {playerChoice}");
        
        // Bilgisayarýn seçimini yap
        string[] choices = { "Taþ", "Kaðýt", "Makas" };
        string computerChoice = choices[Random.Range(0, 3)];
        Debug.Log($"Bilgisayar seçimi: {computerChoice}");
        
        // Kazananý belirle
        string result = DetermineWinner(playerChoice, computerChoice);
        Debug.Log($"Sonuç: {result}");
        
        // Sonucu göster
        if (resultText != null)
        {
            resultText.text = $"Sen: {playerChoice}\nBilgisayar: {computerChoice}\n{result}";
        }
        
        // Skoru güncelle
        if (result.Contains("Kazandýn"))
        {
            playerScore++;
            Debug.Log("Oyuncu puan kazandý!");
        }
        else if (result.Contains("Kaybettin"))
        {
            computerScore++;
            Debug.Log("Bilgisayar puan kazandý!");
        }
        
        UpdateScoreText();
        CheckGameOver();
    }
    
    private void CheckGameOver()
    {
        if (playerScore >= 3 || computerScore >= 3)
        {
            gameOver = true;
            string winner = playerScore >= 3 ? "Sen" : "Bilgisayar";
            resultText.text = $"Oyun Bitti!\n{winner} kazandý!\n\nYeni oyun için bir butona týklayýn.";
            scoreText.text = ""; // Skoru gizle
        }
    }
    
    private void ResetGame()
    {
        playerScore = 0;
        computerScore = 0;
        gameOver = false;
        resultText.text = "Yeni Oyun!\nBir seçim yapýn!";
        UpdateScoreText();
    }
    
    private string DetermineWinner(string playerChoice, string computerChoice)
    {
        if (playerChoice == computerChoice)
        {
            return "Berabere!";
        }
        
        if ((playerChoice == "Taþ" && computerChoice == "Makas") ||
            (playerChoice == "Kaðýt" && computerChoice == "Taþ") ||
            (playerChoice == "Makas" && computerChoice == "Kaðýt"))
        {
            return "Kazandýn!";
        }
        
        return "Kaybettin!";
    }
    
    private void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Skor\nSen: {playerScore}\nBilgisayar: {computerScore}";
            Debug.Log($"Skor güncellendi: Oyuncu {playerScore} - Bilgisayar {computerScore}");
        }
        else
        {
            Debug.LogError("Score Text referansý eksik!");
        }
    }
}