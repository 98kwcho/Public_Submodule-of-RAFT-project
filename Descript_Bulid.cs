using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Descript_Bulid : MonoBehaviour
{
    public ItemBase ItemBase;

    public Transform BuildingSlotParent;

    //아이템 이미지
    public Image itemImage;

    //아이템 이름 텍스트
    [SerializeField]
    private Text itemNameText;

    //아이템 이름
    public string itemName;


    private void Start()
    {
        ItemBase = BuildingSlotParent.gameObject.GetComponent<BuildingUI>().CurrentItemBase;

        itemImage.sprite = ItemBase.itemImage;

        itemName = ItemBase.itemName;

        itemNameText.text = itemName;

        Color color = itemImage.color;

        //투명도 수정
        color.a = 255;

        itemImage.color = color;
    }

    private void Update()
    {
        ItemBase = BuildingSlotParent.gameObject.GetComponent<BuildingUI>().CurrentItemBase;

        itemImage.sprite = ItemBase.itemImage;

        itemName = ItemBase.itemName;

        itemNameText.text = itemName;
    }
}
