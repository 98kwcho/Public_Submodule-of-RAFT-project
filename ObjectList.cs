using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectList : MonoBehaviour
{
    public List<GameObject> objectList = new List<GameObject>();
    public GameObject Block;
    public GameObject Wall;
    public GameObject Block_preview;
    public GameObject Wall_preview;


    private void Start()
    {
        objectList.Add(Block);
        objectList.Add(Wall);
    }



}
