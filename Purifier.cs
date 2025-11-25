using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Purifier : MonoBehaviour
{

    //아이템이 다 구워질 시간
    float CookTime = 30.0f;

    //현재 시간
    float CurrTime = 0.0f;

    //바닷물 오브젝트
    GameObject SaltWaterObject;

    //담수 오브젝트
    GameObject FreshWaterObject;

    //불 오브젝트
    GameObject FireObject;

    //바닷물 오브젝트가 있는가 알리는 플레그
    public bool isSaltWater;

    //담수 오브젝트가 있는가 알리는 플레그
    public bool isFreshWater;


    // Start is called before the first frame update
    void Start()
    {
        //바닷물 오브젝트 가져오기
        SaltWaterObject = transform.GetChild(4).GetChild(1).GetChild(0).gameObject;

        //바닷물 오브젝트 플레그 설정
        isSaltWater = SaltWaterObject.activeSelf;

        //담수 오브젝트 가져오기
        FreshWaterObject = transform.GetChild(4).GetChild(0).GetChild(0).gameObject;

        //담수 오브젝트 플레그 설정
        isFreshWater = FreshWaterObject.activeSelf;

        //불 오브젝트 플레그 설정
        FireObject = transform.GetChild(2).GetChild(0).gameObject;

    }

    // Update is called once per frame
    void Update()
    {
        //바닷물 오브젝트가 존재하고 불 오브젝트가 활성화 되었을 경우
        if(isSaltWater && FireObject.activeSelf == true)
        {

            Debug.Log("Cook" + CurrTime);

            //현재 시간이 요리시간과 같아졌을 경우
            if (CurrTime >= CookTime)
            {
                SaltWaterObject.SetActive(false);
                isSaltWater=false;

                FreshWaterObject.SetActive(true);
                isFreshWater = true;


            }

            else
            {
                CurrTime += Time.deltaTime;
            }
        }
    }
}
