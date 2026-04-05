using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonDetect : MonoBehaviour
{
    [SerializeField] GameObject button;
    [SerializeField] public bool buttonPressed;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"ButtonDetect OnTriggerEnter with {other.gameObject.name} (tag={other.gameObject.tag})");
        if (other.gameObject.tag == "Player")
        {
            buttonPressed = true;
            Debug.Log("buttonPressed set true");
            //button.transform.position = new Vector3(button.transform.position.x, button.transform.position.y - 0.1f, button.transform.position.z);
        }
    }
    void OnTriggerExit(Collider other)
    {
        Debug.Log($"ButtonDetect OnTriggerExit with {other.gameObject.name} (tag={other.gameObject.tag})");
        if (other.gameObject.tag == "Player")
        {
            buttonPressed = false;
            Debug.Log("buttonPressed set false");
            //button.transform.position = new Vector3(button.transform.position.x, button.transform.position.y + 0.1f, button.transform.position.z);
        }
    }
}