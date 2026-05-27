using UnityEngine;

public class EnergyButtonSwitch : MonoBehaviour
{
    private bool power = false;
    [SerializeField] private EnergyPanel energyPanel;
    
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            power =!power;
            energyPanel.Touch(power);
        }


    }
}
