using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRotate : MonoBehaviour
{
    public float rotSpeed = 200.0f;

    // 회전 값 
    float mx = 0;

    void Update()
    {
        // 사용자의 마우스 입력을 전달받는다
        float mouse_X = Input.GetAxis("Mouse X");

        // 회전 값 변수에 마우스 입력 값을 누적시킨다
        mx += mouse_X * rotSpeed * Time.deltaTime;

        // 회전과 방향이 결정된 대로 움직인다
        transform.eulerAngles = new Vector3(0, mx, 0);
    }
}
