using UnityEngine;
using UnityEngine.UI;

public class FuelBarUI : MonoBehaviour
{
    [SerializeField] private Slider fuelSlider;
    [SerializeField] private Lander lander;
    private void Update()
    {
        fuelSlider.value = lander.CurrentFuel / lander.MaxFuel;
    }
}
