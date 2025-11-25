using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamRotate : MonoBehaviour
{
    // 회전 속도
    public float rotSpeed = 200.0f;

    // 회전 값 
    float mx = 0;
    float my = 0;

    void Update()
    {

        // 사용자의 마우스 입력을 전달받는다
        float mouse_X = Input.GetAxis("Mouse X");
        float mouse_Y = Input.GetAxis("Mouse Y");

        // 회전 값 변수에 마우스 입력 값을 누적시킨다
        mx += mouse_X * rotSpeed * Time.deltaTime;
        my += mouse_Y * rotSpeed * Time.deltaTime;

        // 상하 회전 값(my)을 미리 제한한다
        my = Mathf.Clamp(my, -90.0f, 90.0f);

        // 회전과 방향이 결정된 대로 움직인다
        transform.eulerAngles = new Vector3(-my, mx, 0);
    }
}
