using UnityEngine;

public class CameraZoomScroll : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Zoom Settings")]
    public float zoomSpeed = 10f;
    public float minDistance = 2f;
    public float maxDistance = 15f;

    [Header("Pan Settings")]
    public float panSpeed = 0.5f;

    [Header("Pan Limits")]
    public float minX = -5f;
    public float maxX = 5f;
    public float minY = 1f;
    public float maxY = 5f;

    public ResetManager resetManager;

    private float currentDistance;

    void Start()
    {
        currentDistance = Vector3.Distance(transform.position, target.position);
    }

    void Update()
    {
        currentDistance = Vector3.Distance(transform.position, target.position);

        HandleZoom();
        HandlePan();
        Debug.Log("Zoom: ======= " + currentDistance);
    }

    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0f)
        {
            if (resetManager != null)
                resetManager.isUserInteracting = true;

            currentDistance -= scroll * zoomSpeed;
            currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);

            ApplyZoom();
        }
    }

    void HandlePan()
    {
        if (Input.GetMouseButton(1))
        {
            if (resetManager != null)
                resetManager.isUserInteracting = true;

            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");

            Vector3 move = (-transform.right * mouseX + -transform.up * mouseY) * panSpeed;
            transform.position += move;

            ClampPosition();
        }
    }

    void ApplyZoom()
    {
        Vector3 direction = (transform.position - target.position).normalized;
        transform.position = target.position + direction * currentDistance;
    }

    void ClampPosition()
    {
        Vector3 pos = transform.position;

        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);

        transform.position = pos;
    }
}