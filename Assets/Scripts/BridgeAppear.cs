using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BridgeAppear : MonoBehaviour
{
    [SerializeField] GameObject button;
    [SerializeField] GameObject bridge;
    [SerializeField] bool buttonPressed;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        buttonPressed = button.GetComponent<ButtonDetect>().buttonPressed;
        if(buttonPressed == true)
        {
            bridge.SetActive(true);
        }
        else if(buttonPressed == false)
        {
            bridge.SetActive(false);
        }
    }
}
