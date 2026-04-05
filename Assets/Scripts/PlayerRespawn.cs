using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private Vector3 currentCheckpoint;
    [SerializeField] float fallPoint = -20f;
    private void Start()
    {
        currentCheckpoint = transform.position;
    }

    private void Update()
    {
        //Debug.Log(currentCheckpoint);
        if (transform.position.y <= fallPoint)
        {
            transform.position = currentCheckpoint;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Checkpoint"))
        {
            currentCheckpoint = other.transform.position;
        }
    }
}