using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ReturnToMenu : MonoBehaviour
{
    public Button returnButton;

    void Start()
    {
        if (returnButton != null)
        {
            returnButton.onClick.AddListener(GoToMenu);
        }
    }

    void GoToMenu()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX("click");
        }
        
        SceneManager.LoadScene("MenuScene");
    }
}