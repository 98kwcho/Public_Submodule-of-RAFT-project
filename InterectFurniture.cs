using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InterectFurniture : MonoBehaviour
{

    public Text text;

    int count = 0;
    Vector3 originArrow;
    bool bookOpen = true;

    public int Sharkcount = 0;

    // Update is called once per frame
    void Update()
    {

        RaycastHit hitInfo1;

        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hitInfo1, 10.0f))
        {
            Debug.Log(hitInfo1.transform.name);

            if (Input.GetKeyDown(KeyCode.E))
            {

                //라디오 리시버의 레버 상호작용(한 번 당길 시 숫자패드 변경)
                if (hitInfo1.transform.name.Contains("Button_Cycle"))
                {

                    Animator animator = hitInfo1.transform.parent.gameObject.GetComponent<Animator>();

                    animator.SetTrigger("Pull");

                    GameObject arrow = hitInfo1.transform.parent.parent.GetChild(0).gameObject;

                    if (count == 0)
                        originArrow = arrow.transform.position;

                    if (count >= 3)
                    {
                        count = 0;
                        arrow.transform.position = originArrow;
                    }

                    else
                    {
                        arrow.transform.position = new Vector3(arrow.transform.position.x + 0.0697f, arrow.transform.position.y, arrow.transform.position.z);
                        count++;
                    }

                }

                //라디오 리시버의 윗버튼의 구동(숫자 커짐)
                else if (hitInfo1.transform.name.Contains("Button_Up"))
                {
                    Animator animator = hitInfo1.transform.gameObject.GetComponent<Animator>();

                    animator.SetTrigger("Press");

                    GameObject FNumber = hitInfo1.transform.parent.GetChild(7).GetChild(count).gameObject;

                    int cnt = int.Parse(FNumber.GetComponent<TextMeshPro>().text);

                    if (cnt < 9)
                    {
                        int text1 = cnt + 1;

                        FNumber.GetComponent<TextMeshPro>().text = text1.ToString();
                    }
                }

                //라디오 리시버의 아랫버튼의 구동(숫자 작아짐)
                else if (hitInfo1.transform.name.Contains("Button_Down"))
                {
                    Animator animator = hitInfo1.transform.gameObject.GetComponent<Animator>();

                    animator.SetTrigger("Press");

                    GameObject FNumber = hitInfo1.transform.parent.GetChild(7).GetChild(count).gameObject;

                    int cnt = int.Parse(FNumber.GetComponent<TextMeshPro>().text);

                    if (cnt > 0)
                    {

                        int text1 = cnt - 1;

                        FNumber.GetComponent<TextMeshPro>().text = text1.ToString();
                    }
                }

                //정수기(1번)의 불지피는 상호작용(불 켜짐, 꺼짐)
                else if (hitInfo1.transform.name.Contains("Placeable_CookingStand_Purifier_One_model"))
                {
                    GameObject gameObject = hitInfo1.transform.parent.parent.GetChild(2).GetChild(0).gameObject;

                    gameObject.SetActive(!gameObject.activeSelf);
                }

                //요리기구(1번)의 불지피는 상호작용(불 켜짐, 꺼짐)
                else if (hitInfo1.transform.name.Contains("Placeable_CookingStand_Food_One_Floor_model"))
                {
                    GameObject gameObject = hitInfo1.transform.parent.GetChild(1).GetChild(0).gameObject;

                    gameObject.SetActive(!gameObject.activeSelf);
                }

                //리서치테이블의 상호작용(책 펼쳐짐, 닫힘)
                else if (hitInfo1.transform.name.Contains("Placeable_ResearchTable 1"))
                {
                    Animator animator = hitInfo1.transform.GetChild(0).gameObject.GetComponent<Animator>();

                    animator.SetBool("Open", bookOpen);

                    bookOpen = !bookOpen;
                }

                //화로에 불지피는 상호작용(불 켜짐, 꺼짐)
                else if (hitInfo1.transform.name.Contains("Placeable_CookingStand_Smelter_model"))
                {
                    GameObject gameObject = hitInfo1.transform.parent.GetChild(2).GetChild(0).gameObject;

                    gameObject.SetActive(!gameObject.activeSelf);
                }

                else if (hitInfo1.transform.name.Contains("SharkLow"))  //&& hitInfo1.transform.parent.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Dead")
                {
                    Animator animator = hitInfo1.transform.parent.GetComponent<Animator>();

                    if (animator.GetCurrentAnimatorStateInfo(0).IsName("Armature|Dead"))
                    {
                        if (Sharkcount > 3)
                        {
                            Destroy(animator.gameObject);
                        }
                        else
                        {
                            //상어 고기 획득
                            Sharkcount++;
                        }

                    }


                }
            }

        }
    }
}
