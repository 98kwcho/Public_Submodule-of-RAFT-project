using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Block_Foundation : MonoBehaviour
{
    BuildingMode buildingMode;

    private void Start()
    {
        GameObject newObject = GameObject.Find("Player");

       buildingMode = newObject.GetComponent<BuildingMode>();
    }

    private void Update()
    {
        if(buildingMode.bType == BuildingMode.BuildingType.Block)
        {
            gameObject.GetComponent<BoxCollider>().enabled = true;
        }

        else
        {
            gameObject.GetComponent<BoxCollider>().enabled = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.name.Contains("_model") && other.transform.parent != gameObject.transform.parent)
        {
            gameObject.GetComponent<BoxCollider>().enabled = false;
        }
    }
}
