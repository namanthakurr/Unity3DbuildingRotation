using UnityEngine;

public class InfoCamera : MonoBehaviour
{
    public Transform cam;

    void LateUpdate()
    {
        transform.LookAt(cam);
         transform.rotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y, 0);
    }
}
