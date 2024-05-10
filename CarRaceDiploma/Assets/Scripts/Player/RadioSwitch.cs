using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RadioSwitch : MonoBehaviour, IInteractable
{
    public bool isRadioOn;
    public AudioSource audioSource;

    void Start()
    {
        audioSource.enabled = isRadioOn;
    }

    public string GetDescription()
    {
        if (isRadioOn) return "Нажмите <color=green>[E]</color>, чтобы <color=red>выключить</color> радио";
        return "Нажмите <color=green>[E]</color>, чтобы <color=green>включить</color> радио";
    }

    public void Interact()
    {
        isRadioOn = !isRadioOn;
        audioSource.enabled = isRadioOn;
    }

    
}
