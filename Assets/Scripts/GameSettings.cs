using UnityEngine;

public class GameSettings : MonoBehaviour
{
    public static GameSettings Instance { get; private set; }

    public enum Language
    {
        English,
        Finnish
    }

    public Language SelectedLanguage { get; private set; }

    public int PlayerHeightCm { get; private set; }

    public float EyeHeightMeters { get; private set; }

    private void Awake()
    {
        // Prevent multiple settings objects
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Default values
        SelectedLanguage = Language.English;
        PlayerHeightCm = 175;

        CalculateEyeHeight();
    }

    public void SetLanguage(Language language)
    {
        SelectedLanguage = language;
    }

    public void SetPlayerHeight(int heightCm)
    {
        PlayerHeightCm = Mathf.Clamp(heightCm, 50, 250);

        CalculateEyeHeight();
    }

    private void CalculateEyeHeight()
    {
        float eyeHeightCm = PlayerHeightCm * 0.92f;

        // Convert centimeters to meters and round to 2 decimals
        EyeHeightMeters = Mathf.Round(
            (eyeHeightCm / 100f) * 100f
        ) / 100f;
    }
}
