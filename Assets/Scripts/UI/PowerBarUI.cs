using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PowerBarUI : MonoBehaviour
{
    public Image fill;
    public TextMeshProUGUI percentText;
    public PlayerShoot playerShoot;

    void Update()
    {
        float value = playerShoot.GetForcePercent();

        fill.fillAmount = value;
        percentText.text = Mathf.RoundToInt(value * 100) + "%";
    }
}