using UnityEngine;
using TMPro;
public class LanguageChanger : MonoBehaviour
{
    [Header("Text Fields")]
    public TMP_Text archaic;
    public TMP_Text classical;
    public TMP_Text hellenistic;

    void Start()
    {
        if (GameSettings.Instance.SelectedLanguage == GameSettings.Language.Finnish)
        {
            archaic.text = "Arkaainen ja varhaisklassinen\n800 eKr - 450 eKr";
            classical.text = "Korkea- ja myöhäisklassinen\n450 eKr - 323 eKr";
            hellenistic.text = "Hellenistinen\n323 eKr - 30 eKr";
        }
        else
        {
            archaic.text = "Archaic and Early Classical\n800 BC - 450 BC";
            classical.text = "High and Late Classical\n450 BC - 323 BC";
            hellenistic.text = "Hellenistic\n323 BC - 30 BC";
        }
    }   
}
