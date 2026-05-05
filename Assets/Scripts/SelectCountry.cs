using UnityEngine;
using TMPro;

public class SelectCountry : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown dropdown;

    void Start()
    {
        string saved = PlayerPrefs.GetString("country", "");
        if (!string.IsNullOrEmpty(saved))
        {
            int index = dropdown.options.FindIndex(o => o.text == saved);
            if (index >= 0)
                dropdown.SetValueWithoutNotify(index);
        }

        // Зберігаємо при зміні
        dropdown.onValueChanged.AddListener(index =>
        {
            string country = dropdown.options[index].text;
            PlayerPrefs.SetString("country", country);
            PlayerPrefs.Save();
        });
    }
}