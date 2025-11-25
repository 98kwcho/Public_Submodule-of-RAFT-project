using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Floor_Object : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.name.Contains("floor collider"))
        {
            gameObject.GetComponent<BoxCollider>().enabled = false;
        }
    }
}
