using System.Runtime.CompilerServices;
using UnityEngine;

public class HealthBar : MonoBehaviour
{
    private readonly int currenthHealth;
    [SerializeField] private HealthBar playerHealth;
    [SerializeField] private Image totalhealthBar;
    [SerializeField] private Image currenthealthBar;

    private void Start()
    {
        totalhealthBar.fillAmount = playerHealth.currenthHealth / 10;
    }

    private void Update()
    {
        currenthealthBar.fillAmount = playerHealth.currenthHealth / 10;
    }


}

internal class Image
{
    internal int fillAmount;
}