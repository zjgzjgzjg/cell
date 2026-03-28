using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Transform camTransform;

    void Start()
    {
        // 游戏开始时自动找到主摄像机
        camTransform = Camera.main.transform;
    }

    void LateUpdate()
    {
        // 让 UI 永远和摄像机保持相同的朝向
        if (camTransform != null)
        {
            transform.forward = camTransform.forward;
        }
    }
}