using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    // Enum for choices
    public enum Choice
    {
        None,
        Rock,
        Paper,
        Scissors
    }

    [Header("UI References")]
    public Button rockButton;
    public Button paperButton;
    public Button scissorsButton;
    public Button shootButton;
    public Button replayButton;

    [Header("Display Text")]
    public TextMeshProUGUI playerChoiceText;
    public TextMeshProUGUI computerChoiceText;
    public TextMeshProUGUI resultText;

    [Header("Optional Images")]
    public Image playerChoiceImage;
    public Image computerChoiceImage;
    public Sprite rockSprite;
    public Sprite paperSprite;
    public Sprite scissorsSprite;

    private Choice playerChoice = Choice.None;
    private Choice computerChoice = Choice.None;
    private bool hasShot = false;

    void Start()
    {
        // Setup button listeners
        rockButton.onClick.AddListener(() => SelectChoice(Choice.Rock));
        paperButton.onClick.AddListener(() => SelectChoice(Choice.Paper));
        scissorsButton.onClick.AddListener(() => SelectChoice(Choice.Scissors));
        shootButton.onClick.AddListener(Shoot);
        replayButton.onClick.AddListener(Replay);

        // Initial state
        ResetGame();
    }

    void SelectChoice(Choice choice)
    {
        // Anti-cheat: Can't change after shooting
        if (hasShot) return;

        playerChoice = choice;
        playerChoiceText.text = "You selected: " + choice.ToString();

        // Update image if using sprites
        if (playerChoiceImage != null)
        {
            playerChoiceImage.sprite = GetSpriteForChoice(choice);
            playerChoiceImage.gameObject.SetActive(true);
        }

        // Enable shoot button only if choice is made
        shootButton.interactable = (playerChoice != Choice.None);

        // Play sound effect
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX("select");
        }
    }

    void Shoot()
    {
        if (playerChoice == Choice.None || hasShot) return;

        hasShot = true;

        // Disable choice buttons (anti-cheat)
        rockButton.interactable = false;
        paperButton.interactable = false;
        scissorsButton.interactable = false;
        shootButton.interactable = false;

        // Generate computer choice
        computerChoice = (Choice)Random.Range(1, 4);
        computerChoiceText.text = "Computer selected: " + computerChoice.ToString();

        // Update computer image
        if (computerChoiceImage != null)
        {
            computerChoiceImage.sprite = GetSpriteForChoice(computerChoice);
            computerChoiceImage.gameObject.SetActive(true);
        }

        // Determine winner
        string result = DetermineWinner(playerChoice, computerChoice);
        resultText.text = result;

        // Play result sound
        if (AudioManager.Instance != null)
        {
            if (result.Contains("Win"))
                AudioManager.Instance.PlaySFX("win");
            else if (result.Contains("Lose"))
                AudioManager.Instance.PlaySFX("lose");
            else
                AudioManager.Instance.PlaySFX("draw");
        }

        // Enable replay button
        replayButton.interactable = true;
    }

    string DetermineWinner(Choice player, Choice computer)
    {
        if (player == computer)
        {
            return "It's a Draw!";
        }

        switch (player)
        {
            case Choice.Rock:
                return (computer == Choice.Scissors) ? "You Win! Rock beats Scissors" : "You Lose! Paper beats Rock";
            
            case Choice.Paper:
                return (computer == Choice.Rock) ? "You Win! Paper beats Rock" : "You Lose! Scissors beats Paper";
            
            case Choice.Scissors:
                return (computer == Choice.Paper) ? "You Win! Scissors beats Paper" : "You Lose! Rock beats Scissors";
            
            default:
                return "Error";
        }
    }

    void Replay()
    {
        ResetGame();
    }

    void ResetGame()
    {
        // Reset choices
        playerChoice = Choice.None;
        computerChoice = Choice.None;
        hasShot = false;

        // Reset UI
        playerChoiceText.text = "Select your choice";
        computerChoiceText.text = "Waiting...";
        resultText.text = "";

        // Hide images
        if (playerChoiceImage != null)
            playerChoiceImage.gameObject.SetActive(false);
        if (computerChoiceImage != null)
            computerChoiceImage.gameObject.SetActive(false);

        // Enable choice buttons
        rockButton.interactable = true;
        paperButton.interactable = true;
        scissorsButton.interactable = true;
        shootButton.interactable = false;
        replayButton.interactable = false;
    }

    Sprite GetSpriteForChoice(Choice choice)
    {
        switch (choice)
        {
            case Choice.Rock: return rockSprite;
            case Choice.Paper: return paperSprite;
            case Choice.Scissors: return scissorsSprite;
            default: return null;
        }
    }
}