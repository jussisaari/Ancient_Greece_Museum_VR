using UnityEngine;
using TMPro;

public class SculptureInfo : Interactive
{
    [Header("Sculpture Reference")]
    public GameObject sculptureObject;

    [Header("UI References")]
    public TextMeshProUGUI informationText;

    private void Start()
    {
        UpdateInformation();
    }

    public new void Interact()
    {
        GazeInfoPanel panel = GetComponent<GazeInfoPanel>();
        if (panel != null && panel.isActiveAndEnabled)
            panel.OpenPanel();
    }

    public void UpdateInformation()
    {
        if (sculptureObject == null)
        {
            Debug.LogWarning("No sculpture GameObject assigned!", this);
            return;
        }

        if (informationText == null)
        {
            Debug.LogError("No information text assigned!", this);
            return;
        }

        if (GameSettings.Instance == null)
        {
            Debug.LogError("GameSettings is missing. Start from the main menu or add GameSettings to the scene.", this);
            return;
        }

        // Get the dictionary key from the GameObject name
        string sculptureName = sculptureObject.name;

        if (!InfoPlate.Sculptures.TryGetValue(sculptureName, out var sculpture))
        {
            Debug.LogWarning(
                "No sculpture data found for: " + sculptureName,
                this
            );
            return;
        }

        if (GameSettings.Instance.SelectedLanguage == GameSettings.Language.English)
        {
            informationText.text =
                $"<b>{sculptureName}</b>\n" +
                $"Artist: {sculpture.Artist}\n" +
                $"{sculpture.Time}\n" +
                $"{sculpture.Height:F2}m\n\n" +
                sculpture.Description;
        }
        else
        {
            informationText.text =
                $"<b>{sculpture.NameFin}</b>\n" +
                $"Taiteilija: {sculpture.ArtistFin}\n" +
                $"{sculpture.TimeFin}\n" +
                $"{sculpture.Height:F2}m\n\n" +
                sculpture.DescriptionFin;
        }
    }
}