using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Smelter : MonoBehaviour
{
    //아이템 이름을 받아와야함

    //아이템이 다 구워질 시간
    float CookTime = 60.0f;

    //현재 시간
    float CurrTime = 0.0f;

    //화로의 불 오브젝트
    GameObject FireObject;

    //화로로 구울 아이템 오브젝트
    GameObject RawObject;

    //화로로 구워진 아이템 오브젝트
    GameObject CookedObject;

    //구울 아이템이 있는가 확인하는 플레그
    public bool isRawItem = false;

    //구워진 아이템이 있는가 확인하는 플레그
    public bool isCookItem = false;


    // Start is called before the first frame update
    void Start()
    {
        //불 오브젝트 가져오기
        FireObject = transform.GetChild(2).GetChild(0).gameObject;

        //구울 아이템 오브젝트 가져오기
        float RawCount = transform.GetChild(4).GetChild(1).childCount;

        for(int i = 0; i < RawCount; i++) 
        {
            if(transform.GetChild(4).GetChild(1).GetChild(i).gameObject.activeSelf == true)
            {
                //구울 아이템이 있다면 오브젝트 가져오기
                RawObject = transform.GetChild(4).GetChild(1).GetChild(i).gameObject;

                Debug.Log(RawObject.name);

                //플레그
                isRawItem = true;
            }
        }

    }

    // Update is called once per frame
    void Update()
    {
        // 만약 구울 아이템이 있고 불 오브젝트가 활성화 된 경우
        if(isRawItem && FireObject.activeSelf)
        {
            Debug.Log("Cook" + CurrTime);

            if (CurrTime >= CookTime)
            {
                string searchStr = "";

                if (RawObject.transform.name == "Raw_ExplosiveGoo")
                {
                    searchStr = "ExplosivePowder";
                }

                else
                {
                    searchStr = RawObject.transform.name.Split('_')[1];
                }


                float CookCount = transform.GetChild(4).GetChild(0).childCount;

                for(int i = 0; i < CookCount; i++)
                {
                    if(transform.GetChild(4).GetChild(0).GetChild(i).name.Contains(searchStr))
                    {
                        CookedObject = transform.GetChild(4).GetChild(0).GetChild(i).gameObject;
                    }
                }

                RawObject.gameObject.SetActive(false);
                CookedObject.gameObject.SetActive(true);

                isCookItem = true;
                isRawItem = false;
                CurrTime = 0.0f;
            }

            else
            {
                CurrTime += Time.deltaTime;
            }
        }
    }
}
