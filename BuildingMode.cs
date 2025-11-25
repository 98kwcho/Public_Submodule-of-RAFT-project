using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class BuildingMode : MonoBehaviour
{
    public GameObject inventory;

    public bool isBuildingMode = false;

    public PlayerFire PlayerFire;               //손에 쥐는 오브젝트를 확인

    public Transform BuildingSlotParent;        //빌딩 슬롯들의 부모 오브젝트

    public ItemBase ItemBase;

    public GameObject BuildingUI;               //빌딩 ui

    public GameObject boatManager;

    public enum BuildingType { Block, Wall, Floor, Stair, Pillar, Furniture }
    public enum FurnitureType { Anchor, Bed, Cook_food, Cook_purifier, ResearchTable, Reciever, Smelter }

    public BuildingType bType;
    public FurnitureType ftype;

    //보트 움직임을 위한 타겟
    List<GameObject> boatObj;

    GameObject tileBase;
    GameObject previewObject;
    GameObject previewTile;

    Vector3 installPos;
    Quaternion installRot;
    Material OutLine_Green;
    Material OutLine_Red;


    bool isFurniture = false;

    // Start is called before the first frame update
    void Start()
    {
        ItemBase = BuildingSlotParent.gameObject.GetComponent<BuildingUI>().CurrentItemBase;

        switch (ItemBase.buildingType)
        {
            case EBuildingType.Block:
                bType = BuildingType.Block;
                break;
            case EBuildingType.Wall:
                bType = BuildingType.Wall;
                break;
            case EBuildingType.Floor:
                bType = BuildingType.Floor;
                break;
            case EBuildingType.Stair:
                bType = BuildingType.Stair;
                break;
            case EBuildingType.Pillar:
                bType = BuildingType.Pillar;
                break;
            case EBuildingType.Furniture:
                bType = BuildingType.Furniture;
                break;
        }

        tileBase = ItemBase.bulid_prefab;
        previewObject = ItemBase.preview;
        OutLine_Green = ItemBase.preview_Green;
        OutLine_Red = ItemBase.preview_Red;

        previewTile = Instantiate(previewObject, new Vector3(0, 0, 0), Quaternion.identity);
        previewTile.SetActive(false);

        boatObj = boatManager.GetComponent<BoatManager>().boat;
    }

    // Update is called once per frame
    void Update()
    {

        //빌딩 모드로 들어갈 시
        if (PlayerFire.currentSlot.item.name == "Hammer")
        {
            if (isFurniture)
            {
                Destroy(previewTile);
                ItemBase = BuildingSlotParent.gameObject.GetComponent<BuildingUI>().CurrentItemBase;


                switch (ItemBase.buildingType)
                {
                    case EBuildingType.Block:
                        bType = BuildingType.Block;
                        break;
                    case EBuildingType.Wall:
                        bType = BuildingType.Wall;
                        break;
                    case EBuildingType.Floor:
                        bType = BuildingType.Floor;
                        break;
                    case EBuildingType.Stair:
                        bType = BuildingType.Stair;
                        break;
                    case EBuildingType.Pillar:
                        bType = BuildingType.Pillar;
                        break;
                }


                tileBase = ItemBase.bulid_prefab;
                previewObject = ItemBase.preview;
                OutLine_Green = ItemBase.preview_Green;
                OutLine_Red = ItemBase.preview_Red;

                previewTile = Instantiate(previewObject, new Vector3(0, 0, 0), Quaternion.identity);
                previewTile.SetActive(false);

                isFurniture = false;
            }

            BuildingUI.SetActive(isBuildingMode);

            if (isBuildingMode && inventory.activeSelf == false)
            {

                if(Input.GetKeyDown(KeyCode.Escape)) 
                {
                    isBuildingMode = false;
                }

                previewTile.SetActive(false);

                if (ItemBase != BuildingSlotParent.gameObject.GetComponent<BuildingUI>().CurrentItemBase)
                {
                    Destroy(previewTile);
                    ItemBase = BuildingSlotParent.gameObject.GetComponent<BuildingUI>().CurrentItemBase;


                    switch (ItemBase.buildingType)
                    {
                        case EBuildingType.Block:
                            bType = BuildingType.Block;
                            break;
                        case EBuildingType.Wall:
                            bType = BuildingType.Wall;
                            break;
                        case EBuildingType.Floor:
                            bType = BuildingType.Floor;
                            break;
                        case EBuildingType.Stair:
                            bType = BuildingType.Stair;
                            break;
                        case EBuildingType.Pillar:
                            bType = BuildingType.Pillar;
                            break;
                    }


                    tileBase = ItemBase.bulid_prefab;
                    previewObject = ItemBase.preview;
                    OutLine_Green = ItemBase.preview_Green;
                    OutLine_Red = ItemBase.preview_Red;

                    previewTile = Instantiate(previewObject, new Vector3(0, 0, 0), Quaternion.identity);
                    previewTile.SetActive(false);
                }

                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;

            }

            else
            {

                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;


                if (previewTile == null)
                {

                }

                RaycastHit hitInfo;

                if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hitInfo, 30.0f))
                {
                    //Debug.Log(hitInfo.transform.name);

                    //설치
                    if (Input.GetMouseButtonDown(0))
                    {
                        switch (bType)
                        {
                            case BuildingType.Block:
                                {
                                    if (hitInfo.transform.name.Contains("EmptyBlock"))
                                    {
                                        // 게임 오브젝트를 생성하고 위치를 조정합니다.
                                        GameObject BlockObject = Instantiate(tileBase, installPos, Quaternion.identity);
                                        boatObj.Add(BlockObject);
                                    }
                                }
                                break;

                            case BuildingType.Wall:
                                {
                                    if (hitInfo.transform.name.Contains("EmptyWall"))
                                    {
                                        if (hitInfo.transform.name.Contains("Up"))
                                        {

                                            // 게임 오브젝트를 생성하고 위치를 조정합니다.
                                            GameObject WallObject = Instantiate(tileBase, installPos, installRot);
                                            WallObject.transform.rotation = Quaternion.Euler(0, 180, 0);
                                            boatObj.Add(WallObject);
                                        }

                                        else if (hitInfo.transform.name.Contains("Right"))
                                        {
                                            // 게임 오브젝트를 생성하고 위치를 조정합니다.
                                            GameObject WallObject = Instantiate(tileBase, installPos, installRot);
                                            WallObject.transform.rotation = Quaternion.Euler(0, -90, 0);
                                            boatObj.Add(WallObject);
                                        }

                                        else
                                        {
                                            // 게임 오브젝트를 생성하고 위치를 조정합니다.
                                            GameObject WallObject = Instantiate(tileBase, installPos, installRot);
                                            boatObj.Add(WallObject);
                                        }
                                    }
                                }
                                break;

                            case BuildingType.Floor:
                                {
                                    if (hitInfo.transform.name.Contains("EmptyFloor"))
                                    {
                                        // 게임 오브젝트를 생성하고 위치를 조정합니다.
                                        GameObject FloorObject = Instantiate(tileBase, installPos, Quaternion.identity);
                                        boatObj.Add(FloorObject);
                                    }
                                }
                                break;

                            case BuildingType.Stair:
                                {
                                    if (hitInfo.transform.name.Contains("EmptyObject"))
                                    {
                                        GameObject StairObject = Instantiate(tileBase, installPos, installRot);
                                        boatObj.Add(StairObject);
                                    }
                                }
                                break;

                            case BuildingType.Pillar:
                                {
                                    if (hitInfo.transform.name.Contains("EmptyObject"))
                                    {
                                        GameObject StairObject = Instantiate(tileBase, installPos, Quaternion.identity);
                                        boatObj.Add(StairObject);
                                    }
                                }
                                break;
                        }
                    }

                    //프리뷰 보이기
                    else
                    {
                        switch (bType)
                        {
                            case BuildingType.Block:
                                {
                                    if (hitInfo.transform.name.Contains("EmptyBlock"))
                                    {
                                        if (!previewTile.activeSelf)
                                        {
                                            previewTile.SetActive(true);
                                        }

                                        installPos = hitInfo.transform.position;
                                        previewTile.transform.position = installPos;
                                        previewTile.transform.GetChild(0).gameObject.GetComponent<MeshRenderer>().material = OutLine_Green;
                                    }

                                    else if (hitInfo.transform.name.Contains("_model"))
                                    {
                                        if (!previewTile.activeSelf)
                                        {
                                            previewTile.SetActive(true);
                                        }


                                        installPos = hitInfo.transform.position;
                                        previewTile.transform.position = installPos;
                                        previewTile.transform.GetChild(0).gameObject.GetComponent<MeshRenderer>().material = OutLine_Red;
                                    }
                                }
                                break;

                            case BuildingType.Wall:
                                {
                                    if (hitInfo.transform.name.Contains("EmptyWall"))
                                    {
                                        if (!previewTile.activeSelf)
                                        {
                                            previewTile.SetActive(true);
                                        }

                                        installPos = hitInfo.transform.position;
                                        installRot = hitInfo.transform.rotation;
                                        previewTile.transform.position = installPos;
                                        previewTile.transform.rotation = installRot;
                                        previewTile.transform.GetChild(0).gameObject.GetComponent<MeshRenderer>().material = OutLine_Green;
                                    }

                                    else if (hitInfo.transform.name.Contains("wall collider"))
                                    {
                                        if (!previewTile.activeSelf)
                                        {
                                            previewTile.SetActive(true);
                                        }

                                        installPos = hitInfo.transform.position;
                                        previewTile.transform.position = installPos;
                                        previewTile.transform.GetChild(0).gameObject.GetComponent<MeshRenderer>().material = OutLine_Red;
                                    }
                                }
                                break;

                            case BuildingType.Floor:
                                {
                                    if (hitInfo.transform.name.Contains("EmptyFloor"))
                                    {
                                        if (!previewTile.activeSelf)
                                        {
                                            previewTile.SetActive(true);
                                        }

                                        installPos = hitInfo.transform.position;
                                        previewTile.transform.position = installPos;
                                        previewTile.transform.GetChild(0).gameObject.GetComponent<MeshRenderer>().material = OutLine_Green;
                                    }

                                    else if (hitInfo.transform.name.Contains("floor collider"))
                                    {
                                        if (!previewTile.activeSelf)
                                        {
                                            previewTile.SetActive(true);
                                        }

                                        installPos = hitInfo.transform.position;
                                        previewTile.transform.position = installPos;
                                        previewTile.transform.GetChild(0).gameObject.GetComponent<MeshRenderer>().material = OutLine_Red;
                                    }
                                }
                                break;

                            case BuildingType.Stair:
                                {
                                    if (Input.GetKeyDown(KeyCode.R))
                                    {
                                        previewTile.transform.Rotate(new Vector3(previewTile.transform.rotation.x, previewTile.transform.rotation.y + 90, previewTile.transform.rotation.z));
                                        installRot = previewTile.transform.rotation;
                                    }

                                    if (hitInfo.transform.name.Contains("EmptyObject"))
                                    {
                                        if (!previewTile.activeSelf)
                                        {
                                            previewTile.SetActive(true);
                                        }

                                        installPos = hitInfo.transform.position;
                                        previewTile.transform.position = installPos;
                                        previewTile.transform.GetChild(0).gameObject.GetComponent<MeshRenderer>().material = OutLine_Green;
                                    }

                                    else
                                    {
                                        previewTile.transform.GetChild(0).gameObject.GetComponent<MeshRenderer>().material = OutLine_Red;
                                    }
                                }
                                break;

                            case BuildingType.Pillar:
                                {
                                    if (hitInfo.transform.name == "EmptyObject")
                                    {
                                        if (!previewTile.activeSelf)
                                        {
                                            previewTile.SetActive(true);
                                        }

                                        installPos = hitInfo.transform.position;
                                        previewTile.transform.position = installPos;
                                        previewTile.transform.GetChild(0).gameObject.GetComponent<MeshRenderer>().material = OutLine_Green;
                                    }

                                    else
                                    {
                                        previewTile.transform.GetChild(0).gameObject.GetComponent<MeshRenderer>().material = OutLine_Red;
                                    }
                                }
                                break;

                            case BuildingType.Furniture:
                                {

                                }
                                break;
                        }
                    }
                }

                else
                {
                    previewTile.SetActive(false);
                }
            }

        }

        else if (PlayerFire.currentSlot.item.furnitureType != EFurnitureType.None)
        {
            isFurniture = true;

            if (ItemBase != PlayerFire.currentSlot.item)
            {
                Destroy(previewTile);
                ItemBase = PlayerFire.currentSlot.item;

                switch (ItemBase.furnitureType)
                {
                    case EFurnitureType.None:
                        break;
                    case EFurnitureType.Anchor:
                        ftype = FurnitureType.Anchor;
                        break;
                    case EFurnitureType.Bed:
                        ftype = FurnitureType.Bed;
                        break;
                    case EFurnitureType.Cook_food:
                        ftype = FurnitureType.Cook_food;
                        break;
                    case EFurnitureType.Cook_purifier:
                        ftype = FurnitureType.Cook_purifier;
                        break;
                    case EFurnitureType.ResearchTable:
                        ftype = FurnitureType.ResearchTable;
                        break;
                    case EFurnitureType.Reciever:
                        ftype = FurnitureType.Reciever;
                        break;
                    case EFurnitureType.Smelter:
                        ftype = FurnitureType.Smelter;
                        break;
                }


                tileBase = ItemBase.bulid_prefab;
                previewObject = ItemBase.preview;
                OutLine_Green = ItemBase.preview_Green;
                OutLine_Red = ItemBase.preview_Red;

                previewTile = Instantiate(previewObject, new Vector3(0, 0, 0), Quaternion.identity);
                previewTile.SetActive(false);
            }

            RaycastHit hitInfo;

            if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hitInfo, 30.0f))
            {
                if (Input.GetMouseButtonDown(0))
                {
                    GameObject FurnitureObject = Instantiate(tileBase, installPos, installRot);
                    boatObj.Add(FurnitureObject);
                }

                else
                {

                    if (Input.GetKeyDown(KeyCode.R))
                    {
                        previewTile.transform.Rotate(new Vector3(previewTile.transform.rotation.x, previewTile.transform.rotation.y + 90, previewTile.transform.rotation.z));
                        installRot = previewTile.transform.rotation;
                    }

                    previewTile.SetActive(true);
                    installPos = hitInfo.point;
                    previewTile.transform.position = installPos;

                    if (hitInfo.transform.name.Contains(tileBase.transform.name))
                    {
                        switch (ftype)
                        {
                            case FurnitureType.Anchor:
                                {
                                    previewTile.transform.GetChild(0).gameObject.GetComponent<MeshRenderer>().material = OutLine_Red;
                                    previewTile.transform.GetChild(1).gameObject.GetComponent<MeshRenderer>().material = OutLine_Red;
                                }
                                break;

                            case FurnitureType.Bed:
                                {
                                    previewTile.gameObject.GetComponent<MeshRenderer>().material = OutLine_Red;
                                }
                                break;

                            case FurnitureType.Cook_food:
                                {
                                    previewTile.transform.GetChild(0).gameObject.GetComponent<MeshRenderer>().material = OutLine_Red;
                                }
                                break;

                            case FurnitureType.Cook_purifier:
                                {
                                    previewTile.transform.GetChild(0).GetChild(0).gameObject.GetComponent<MeshRenderer>().material = OutLine_Red;
                                }
                                break;

                            case FurnitureType.ResearchTable:
                                {
                                    previewTile.transform.GetChild(0).GetChild(1).gameObject.GetComponent<SkinnedMeshRenderer>().material = OutLine_Red;
                                    previewTile.transform.GetChild(0).GetChild(3).gameObject.GetComponent<MeshRenderer>().material = OutLine_Red;
                                }
                                break;

                            case FurnitureType.Reciever:
                                {
                                    previewTile.transform.GetChild(4).GetChild(2).gameObject.GetComponent<MeshRenderer>().material = OutLine_Red;
                                }
                                break;

                            case FurnitureType.Smelter:
                                {
                                    previewTile.transform.GetChild(0).gameObject.GetComponent<MeshRenderer>().material = OutLine_Red;
                                }
                                break;
                        }
                    }

                    else
                    {
                        switch (ftype)
                        {
                            case FurnitureType.Anchor:
                                {
                                    previewTile.transform.GetChild(0).gameObject.GetComponent<MeshRenderer>().material = OutLine_Green;
                                    previewTile.transform.GetChild(1).gameObject.GetComponent<MeshRenderer>().material = OutLine_Green;
                                }
                                break;

                            case FurnitureType.Bed:
                                {
                                    previewTile.gameObject.GetComponent<MeshRenderer>().material = OutLine_Green;
                                }
                                break;

                            case FurnitureType.Cook_food:
                                {
                                    previewTile.transform.GetChild(0).gameObject.GetComponent<MeshRenderer>().material = OutLine_Green;
                                }
                                break;

                            case FurnitureType.Cook_purifier:
                                {
                                    previewTile.transform.GetChild(0).GetChild(0).gameObject.GetComponent<MeshRenderer>().material = OutLine_Green;
                                }
                                break;

                            case FurnitureType.ResearchTable:
                                {
                                    previewTile.transform.GetChild(0).GetChild(1).gameObject.GetComponent<SkinnedMeshRenderer>().material = OutLine_Green;
                                    previewTile.transform.GetChild(0).GetChild(3).gameObject.GetComponent<MeshRenderer>().material = OutLine_Green;
                                }
                                break;

                            case FurnitureType.Reciever:
                                {
                                    previewTile.transform.GetChild(4).GetChild(2).gameObject.GetComponent<MeshRenderer>().material = OutLine_Green;
                                }
                                break;

                            case FurnitureType.Smelter:
                                {
                                    previewTile.transform.GetChild(0).gameObject.GetComponent<MeshRenderer>().material = OutLine_Green;
                                }
                                break;
                        }
                    }
                }
            }
        }

        else
        {
            previewTile.SetActive(false);
        }

        if (Input.GetMouseButtonDown(1))
        {
            isBuildingMode = !isBuildingMode;
        }

    }
}
