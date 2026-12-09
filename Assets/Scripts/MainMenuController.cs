
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text titleText;
    public TMP_Text heightLabel;
    public TMP_Text heightValueText;
    public TMP_Text info;
    public TMP_Text startButtonText;
    public TMP_Text controls;
    public TMP_Text name;

    private int selectedHeight = 175;

    private GameSettings.Language selectedLanguage =
        GameSettings.Language.English;

    private GameSettings settings;

    private void Start()
    {
        // Get or create persistent settings
        settings = GameSettings.Instance;

        if (settings == null)
        {
            GameObject settingsObject =
                new GameObject("GameSettings");

            settings = settingsObject.AddComponent<GameSettings>();
        }

        selectedLanguage = settings.SelectedLanguage;
        selectedHeight = settings.PlayerHeightCm;

        UpdateLanguage();
        UpdateHeightDisplay();
    }

    public void SelectEnglish()
    {
        selectedLanguage = GameSettings.Language.English;

        settings.SetLanguage(selectedLanguage);

        UpdateLanguage();
    }

    public void SelectFinnish()
    {
        selectedLanguage = GameSettings.Language.Finnish;

        settings.SetLanguage(selectedLanguage);

        UpdateLanguage();
    }

    public void IncreaseHeight()
    {
        selectedHeight++;

        selectedHeight = Mathf.Clamp(
            selectedHeight, 50, 250
        );

        settings.SetPlayerHeight(selectedHeight);

        UpdateHeightDisplay();
    }

    public void DecreaseHeight()
    {
        selectedHeight--;

        selectedHeight = Mathf.Clamp(
            selectedHeight, 50, 250
        );

        settings.SetPlayerHeight(selectedHeight);

        UpdateHeightDisplay();
    }

    private void UpdateHeightDisplay()
    {
        heightValueText.text = selectedHeight + "cm";
    }

    private void UpdateLanguage()
    {
        bool finnish =
            selectedLanguage == GameSettings.Language.Finnish;

        if (finnish)
        {
            titleText.text = "Antiikin Kreikka Museo VR";
            heightLabel.text = "Pituus:";
            startButtonText.text = "Aloita";
            info.text = "Pelaa seisaaltaan varmistaaksesi parhaan kokemuksen.";
            controls.text = "Teleportoi käyttäen\nnappia.\nKierrä päätäsi\nkulkeaksesi ovista.\nInfo-ikonit\nlaajentuvat\nkatseella.";
            name.text = "Tekijä Jussi Saariniemi";
        }
        else
        {
            titleText.text = "Ancient Greece Museum VR";
            heightLabel.text = "Height:";
            startButtonText.text = "Start";
            info.text = "Play standing up for the best experience.";
            controls.text = "Use the button\nto teleport.\nTwist your head\nto go through\ndoors.\nInfo icons expand\nby gaze."; 
            name.text = "Created by Jussi Saariniemi";
        }
    }

    public void StartGame()
    {
        settings.SetLanguage(selectedLanguage);
        settings.SetPlayerHeight(selectedHeight);

        Teleport.ClearPreviousScene();
        SceneManager.LoadScene("Lobby");
    }
}
