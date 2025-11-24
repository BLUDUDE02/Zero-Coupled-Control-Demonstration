using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SliderController : MonoBehaviour
{
    public TextMeshProUGUI debugText;

    public void OnSliderChanged(float value)
    {
        debugText.text = $"{value:F2}";
    }
}
