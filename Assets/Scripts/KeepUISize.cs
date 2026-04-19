using UnityEngine;

public class KeepUISize : MonoBehaviour
{
    void LateUpdate()
    {
        transform.localScale = Vector3.one * 0.01f;
    }
}
