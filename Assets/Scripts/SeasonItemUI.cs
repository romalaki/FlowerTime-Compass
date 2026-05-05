using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SeasonItemUI : MonoBehaviour
{
    [SerializeField] private Image flowerImage;
    [SerializeField] private TextMeshProUGUI flowerNameText;
    [SerializeField] private TextMeshProUGUI statusText;

    public void Init(FlowerData data, string label)
    {
        flowerImage.sprite = data.image;
        flowerNameText.text = data.flowerName;
        if(statusText!=null) statusText.text = label;

        Color c = data.color;
        c.a = 1f;
        flowerNameText.color = c;
    }
}