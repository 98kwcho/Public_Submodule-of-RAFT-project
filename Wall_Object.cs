using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wall_Object : MonoBehaviour
{
    BuildingMode buildingMode;

    private void Start()
    {
        GameObject newObject = GameObject.Find("Player");

        buildingMode = newObject.GetComponent<BuildingMode>();
    }

    private void Update()
    {
        if (buildingMode.bType == BuildingMode.BuildingType.Wall)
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
        if (other.transform.name.Contains("wall collider"))
        {
            gameObject.GetComponent<BoxCollider>().enabled = false;
        }
    }
}
