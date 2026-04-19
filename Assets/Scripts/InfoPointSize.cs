using UnityEngine;

public class InfoPointSize : MonoBehaviour
{
    public Transform cam;
    // public float minScale = 0.5f;
    // public float maxScale = 2f;

    void Update()
    {
        float distance = Vector3.Distance(transform.position, cam.position);

        float scale = Mathf.Clamp(distance * 0.1f, 0.5f, 2f);

        transform.localScale = Vector3.one * scale;
    }
}
