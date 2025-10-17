using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class ButtonFunctions : MonoBehaviour
{
    [SerializeField] private Sprite visibilityOnSprite;
    [SerializeField] private Sprite visibilityOffSprite;

    [SerializeField] private Sprite vibrationOnSprite;
    [SerializeField] private Sprite vibrationOffSprite;
    
    [SerializeField] private Button vibrationButton;
    [SerializeField] private Button visibilityButton;
    
    [SerializeField] public GameObject gameLight;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject tutorialPanel;

    [SerializeField] private Button menuButton;
    [SerializeField] private GameObject visibilityButtonGO;
    [SerializeField] private GameObject vibrationButtonGO;
    [SerializeField] private GameObject exitButtonGO;
    [SerializeField] private GameObject resetButtonGO;
    [SerializeField] private GameObject menuBackgroundGO;
    
    [SerializeField] private Sprite closeMenuSprite;
    [SerializeField] private Sprite openMenuSprite;
    
    public bool visible = false;
    public bool vibration = true;
    public bool menuActive = false;

    private void Start()
    {
        if (PlayerPrefs.HasKey("Vibration"))
        {
            vibration = PlayerPrefs.GetInt("Vibration") == 1;
            
            // VibrationOn is Standard
            if (!vibration)
            {
                vibrationButton.image.sprite = vibrationOffSprite;
            }
            
            gameManager.SetShouldVibrate(vibration);
        }
    }

    public void PressVisibilityButton()
    {
        if (visible)
        {
            visible = false;
            visibilityButton.image.sprite = visibilityOffSprite;
            gameLight.SetActive(false);
        }
        else
        {
            visible = true;
            visibilityButton.image.sprite = visibilityOnSprite;
            gameLight.SetActive(true);
            gameManager.TriggerEyeUsed();
        }
    }

    public void PressVibrationButton()
    {
        if (vibration)
        {
            vibration = false;
            vibrationButton.image.sprite = vibrationOffSprite;
            gameManager.SetShouldVibrate(vibration);
        }
        else
        {
            vibration = true;
            vibrationButton.image.sprite = vibrationOnSprite;
            gameManager.SetShouldVibrate(vibration);
        }
    }

    public void DisableTutorial()
    {
        tutorialPanel.SetActive(false);
        Time.timeScale = 1;
        
        PlayerPrefs.SetInt("HasShownTutorial", 1);
    }

    public void ToggleMenu()
    {
        if (menuActive)
        {
            // Deactivate Menu
            visibilityButtonGO.SetActive(false);
            vibrationButtonGO.SetActive(false);
            exitButtonGO.SetActive(false);
            resetButtonGO.SetActive(false);
            menuBackgroundGO.SetActive(false);
            menuButton.image.sprite = openMenuSprite;
            
            menuActive = false;
        }
        else
        {
            // Activate Menu
            visibilityButtonGO.SetActive(true);
            vibrationButtonGO.SetActive(true);
            exitButtonGO.SetActive(true);
            resetButtonGO.SetActive(true);
            menuBackgroundGO.SetActive(true);
            menuButton.image.sprite = closeMenuSprite;

            menuActive = true;
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void ResetBall()
    {
        gameManager.ResetBall();
    }
}
