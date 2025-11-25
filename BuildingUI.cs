using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingUI : MonoBehaviour
{
    public ItemBase CurrentItemBase;

    public Descript_Bulid Descript_Bulid;

    private void Start()
    {
       
    }


    public void OnButtonClick(ItemBase _item)
    {
        //print(CurrentItemBase.name);

        if (CurrentItemBase != null && _item != null)
        {
            CurrentItemBase = _item;

            Descript_Bulid.itemImage.sprite = _item.itemImage;
            Descript_Bulid.itemName = _item.name;
        }
    }
}
