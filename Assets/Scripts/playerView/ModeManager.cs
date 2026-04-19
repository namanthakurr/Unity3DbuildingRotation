using UnityEngine;

public class ModeManager : MonoBehaviour
{
    [Header("Cameras")]
    public GameObject objectCamera;
    public GameObject playerCamera;

    [Header("Scene Objects")]
    public GameObject player;
    public GameObject ground;
    public Transform plant;

    [Header("Scripts")]
    public MonoBehaviour objectRotationScript;
    public MonoBehaviour playerController;

    [Header("Collider")]
    public Collider plantMainCollider;

    [Header("Plant Positions")]
    public Vector3 objectModePos = new Vector3(0, 0, 0);
    public Quaternion objectModeRot = Quaternion.identity;
    public Vector3 playerModePos = new Vector3(0, 9.3f, 0);
    public Quaternion playerModeRot = Quaternion.identity;
    public static bool isPlayerMode = false;
    bool isUIMode = false;

    void Start()
    {
        // Save default object mode position
        objectModePos = plant.position;
        objectModeRot = plant.rotation;

        playerModePos = new Vector3(0, 9.3f, 0);
        playerModeRot = plant.rotation;

        EnableObjectMode(); // default
    }

    void Update()
    {
        if (!isPlayerMode) return;

        // 🔥 Press TAB to toggle UI mode
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            isUIMode = !isUIMode;

            if (isUIMode)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;

                playerController.enabled = false; // 🔥 stop movement
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;

                playerController.enabled = true;
            }
        }
    }
    public void EnablePlayerMode()
    {
        isPlayerMode = true;
        //ResetEverything();
        // 🔥 SWITCH CAMERAS
        objectCamera.SetActive(false);
        playerCamera.SetActive(true);

        // 🔥 ENABLE PLAYER WORLD
        player.SetActive(true);
        ground.SetActive(true);

        // 🔥 SET PLANT FOR WALK MODE
        plant.position = new Vector3(0, 9.3f, 0);
        plant.rotation = playerModeRot;

        // 🔥 DISABLE BIG COLLIDER
        if (plantMainCollider != null)
            plantMainCollider.enabled = false;

        // 🔥 SWITCH SCRIPTS
        objectRotationScript.enabled = false;
        playerController.enabled = true;

        // 🔥 CURSOR
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    void LateUpdate()
    {
        if (isPlayerMode)
        {
            // 🔥 FORCE position every frame (no override possible)
            plant.position = playerModePos;
            plant.rotation = playerModeRot;
        }
    }
    public void EnableObjectMode()
    {
        isPlayerMode = false;

        //ResetEverything();
        // 🔥 SWITCH CAMERAS
        objectCamera.SetActive(true);
        playerCamera.SetActive(false);

        // 🔥 DISABLE PLAYER WORLD
        player.SetActive(false);
        ground.SetActive(false);

        // 🔥 RESTORE PLANT
        plant.position = objectModePos;
        plant.rotation = objectModeRot;

        // 🔥 ENABLE COLLIDER BACK
        if (plantMainCollider != null)
            plantMainCollider.enabled = true;

        // 🔥 SWITCH SCRIPTS
        objectRotationScript.enabled = true;
        playerController.enabled = false;

        // 🔥 CURSOR
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void ResetEverything()
    {
        // Reset plant
        plant.position = objectModePos;
        plant.rotation = objectModeRot;

        // Reset player
        player.transform.position = new Vector3(0, 1f, -12.68f);
        player.transform.rotation = Quaternion.identity;

        // Reset cameras (just in case)
        // objectCamera.transform.localPosition = Vector3.zero;
        // objectCamera.transform.localRotation = Quaternion.identity;

        // playerCamera.transform.localPosition = Vector3.zero;
        // playerCamera.transform.localRotation = Quaternion.identity;
    }
}