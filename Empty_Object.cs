using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Empty_Object : MonoBehaviour
{
    BuildingMode buildingMode;

    private void Start()
    {
        GameObject newObject = GameObject.Find("Player");

        buildingMode = newObject.GetComponent<BuildingMode>();
    }

    private void Update()
    {
        if (buildingMode.bType == BuildingMode.BuildingType.Pillar || buildingMode.bType == BuildingMode.BuildingType.Stair || buildingMode.bType == BuildingMode.BuildingType.Furniture)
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
        if (other.transform.name.Contains("collider") )
        {
            gameObject.GetComponent<BoxCollider>().enabled = false;
        }
    }
}
