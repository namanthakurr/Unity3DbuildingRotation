using UnityEngine;

public class PlantController : MonoBehaviour
{
    public float rotationSpeed = 150f;
    public Camera cam;
    public ResetManager resetManager;

    void Update()
    {
        // 🔥 PC INPUT
        if (Input.GetMouseButton(0))
        {
            Rotate(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
        }

        // 🔥 MOBILE INPUT
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Moved)
            {
                // Normalize touch delta
                float touchX = touch.deltaPosition.x * 0.01f;
                float touchY = touch.deltaPosition.y * 0.01f;

                Rotate(touchX, touchY);
            }
        }
    }

    void Rotate(float inputX, float inputY)
    {
        if (resetManager != null)
            resetManager.isUserInteracting = true;

        float rotX = inputX * rotationSpeed * Time.deltaTime;
        float rotY = inputY * rotationSpeed * Time.deltaTime;

        Vector3 right = Vector3.Cross(cam.transform.up, transform.position - cam.transform.position);
        Vector3 up = Vector3.Cross(transform.position - cam.transform.position, right);

        transform.rotation = Quaternion.AngleAxis(-rotX, up) * transform.rotation;
        transform.rotation = Quaternion.AngleAxis(rotY, right) * transform.rotation;
    }
}