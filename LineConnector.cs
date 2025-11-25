using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LineConnector : MonoBehaviour
{
    public Transform startPoint; // 시작 지점 오브젝트
    public Transform endPoint; // 끝 지점 오브젝트
    public Material material;
    private LineRenderer lineRenderer;

    void Start()
    {
        // LineRenderer 컴포넌트를 가져옵니다.
        lineRenderer = GetComponent<LineRenderer>();

        // LineRenderer의 포인트 개수를 2로 설정합니다.
        lineRenderer.positionCount = 2;

        // 선의 너비를 설정합니다.
        lineRenderer.startWidth = 0.05f;
        lineRenderer.endWidth = 0.05f;

        // 선의 색을 설정합니다.
        lineRenderer.startColor = Color.white;
        lineRenderer.endColor = Color.white;

        lineRenderer.material = material;
    }

    void Update()
    {
        // LineRenderer의 시작점과 끝점을 설정합니다.
        if (startPoint != null && endPoint != null)
        {
            lineRenderer.SetPosition(0, startPoint.position);
            lineRenderer.SetPosition(1, endPoint.position);
        }
    }
}
