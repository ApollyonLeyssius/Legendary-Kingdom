using UnityEngine;
using UnityEngine.UIElements;

public class HealthSlider : MonoBehaviour
{
    private PlayerData playerData;
    [SerializeField] private Slider slider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SliderInit(3, 3);
    }

    // Update is called once per frame
    void Update()
    {
        UpdateHealth(1);
    }
    private void SliderInit(int MaxHealth, int CurrentHealth)
    {
        if (slider == null)
        {
            return;
        }

        slider.highValue = MaxHealth;
        slider.value = CurrentHealth;
    }
    private void UpdateHealth(int CurrentHealth)
    {
        slider.value = CurrentHealth;
    }
}
