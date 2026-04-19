using UnityEngine;

public class ResetManager : MonoBehaviour
{
    public Transform target;
    public Camera mainCam;
    public float resetSpeed = 5f;
    public float outDelay = 1.5f;

    [HideInInspector] public bool isFocusing = false;
    [HideInInspector] public bool isUserInteracting = false;

    Vector3 defaultCamPos;
    Quaternion defaultCamRot;
    Vector3 defaultObjPos;
    Quaternion defaultObjRot;

    bool isResetting = false;
    float outTimer = 0f;

    Renderer[] renderers;
    Plane[] frustumPlanes;

    void Start()
    {
        defaultCamPos = transform.position;
        defaultCamRot = transform.rotation;
        defaultObjPos = target.position;
        defaultObjRot = target.rotation;
        renderers = target.GetComponentsInChildren<Renderer>();
    }

    void Update()
    {
        if (ModeManager.isPlayerMode) return; // 🔥 STOP EVERYTHING
        // Any input this frame = freeze everything, clear timer
        if (isUserInteracting)
        {
            isUserInteracting = false; // cleared each frame, must be set again next frame to stay active
            outTimer = 0f;
            isResetting = false;
            return;
        }

        // Camera is moving to infopoint = freeze everything
        if (isFocusing)
        {
            outTimer = 0f;
            isResetting = false;
            return;
        }

        if (isResetting)
        {
            SmoothReset();
            return;
        }

        CheckIfOutOfView();
    }

    void CheckIfOutOfView()
    {
        frustumPlanes = GeometryUtility.CalculateFrustumPlanes(mainCam);

        foreach (Renderer r in renderers)
        {
            if (GeometryUtility.TestPlanesAABB(frustumPlanes, r.bounds))
            {
                outTimer = 0f; // at least one mesh visible, reset timer
                return;
            }
        }

        // Nothing visible at all
        outTimer += Time.deltaTime;
        if (outTimer >= outDelay)
        {
            outTimer = 0f;
            isResetting = true;
        }
    }

    // Called by InfoPoint — instantly snaps object to default pose
    public void ResetObjectOnly()
    {
        target.position = defaultObjPos;
        target.rotation = defaultObjRot;
        outTimer = 0f;
        isResetting = false;
    }

    void SmoothReset()
    {
        InfoPoint.HideAll(); // 🔥 hide UI on reset
        transform.position = Vector3.Lerp(transform.position, defaultCamPos, resetSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Lerp(transform.rotation, defaultCamRot, resetSpeed * Time.deltaTime);
        target.position = Vector3.Lerp(target.position, defaultObjPos, resetSpeed * Time.deltaTime);
        target.rotation = Quaternion.Lerp(target.rotation, defaultObjRot, resetSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, defaultCamPos) < 0.02f &&
            Vector3.Distance(target.position, defaultObjPos) < 0.02f)
        {
            transform.position = defaultCamPos;
            transform.rotation = defaultCamRot;
            target.position = defaultObjPos;
            target.rotation = defaultObjRot;
            isResetting = false;
        }
    }

    public void ForceReset()
    {
        outTimer = 0f;
        isResetting = true;
    }
}