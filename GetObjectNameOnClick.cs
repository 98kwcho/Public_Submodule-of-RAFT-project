using UnityEngine;
using UnityEngine.EventSystems;

public class GetObjectNameOnClick : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        // 클릭된 오브젝트의 이름을 가져옵니다.
        string clickedObjectName = gameObject.name;
        Debug.Log("Clicked object name: " + clickedObjectName);
    }
}