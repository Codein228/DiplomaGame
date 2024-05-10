using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightSwitch : MonoBehaviour, IInteractable
{
    public bool isLightOn;
    public Light m_light;

    void Start()
    {
        m_light.enabled = isLightOn;
    }

    public string GetDescription()
    {
        if (isLightOn) return "Нажмите <color=green>[E]</color>, чтобы <color=red>выключить</color> cвет";
        return "Нажмите <color=green>[E]</color>, чтобы <color=green>включить</color> свет";
    }

    public void Interact()
    {
        isLightOn = !isLightOn;
        m_light.enabled = isLightOn;
    }
}
