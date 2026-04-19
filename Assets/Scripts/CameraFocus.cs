using UnityEngine;

public class CameraFocus : MonoBehaviour
{
    public float moveSpeed = 5f;
    public ResetManager resetManager;

    Vector3 targetPos;
    Quaternion targetRot;
    bool isFocusing = false;

    public bool IsFocusing() => isFocusing;

    void Update()
    {
        if (!isFocusing) return;

        if (resetManager != null)
            resetManager.isFocusing = true;

        transform.position = Vector3.Lerp(transform.position, targetPos, moveSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRot, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPos) < 0.05f)
        {
            transform.position = targetPos;
            transform.rotation = targetRot;
            isFocusing = false;

            if (resetManager != null)
                resetManager.isFocusing = false;
        }
    }

    public void FocusTo(Transform point)
    {
        targetPos = point.position;
        targetRot = point.rotation;
        isFocusing = true;
        //InfoPoint.HideAll();
    }
}