using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoatManager : MonoBehaviour
{
    public List<GameObject> boat;

    Vector3 originPos;
    Vector3 newPos;

    void Start()
    {
        originPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        newPos = transform.position;

        if (newPos != originPos) 
        {
            Vector3 delta = newPos - originPos;


            for (int i = 0; i < boat.Count; i++)
            {

                GameObject go = boat[i];

                if (i == 2 && (PlayerMove.isSwimming))
                {
                    break;
                }

                go.transform.position = new Vector3(go.transform.position.x + delta.x, go.transform.position.y, go.transform.position.z + delta.z);


            }

            originPos = newPos;
        }

    }
}
