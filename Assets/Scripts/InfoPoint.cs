using System.Collections;
using UnityEngine;

public class InfoPoint : MonoBehaviour
{
    public CameraFocus camFocus;
    public Transform focusPoint;
    public ResetManager resetManager;

    public GameObject labelUI; // drag your UI here

    static InfoPoint currentActive; // 🔥 track active one

    void Start()
    {
        // 🔒 hide at start
        if (labelUI != null)
            labelUI.SetActive(false);
    }

    void OnMouseDown()
    {
        //camFocus.FocusTo(focusPoint);
        if (ModeManager.isPlayerMode) return; // 🔥 STOP EVERYTHING

        // camera focus
        if (resetManager != null)
            resetManager.ResetObjectOnly();


        if (currentActive != null && currentActive != this)
            currentActive.HideUI(); // 🔥 hide previous if different

        StartCoroutine(FocusNextFrame());

        // 🔥 MOBILE ONLY RESET AFTER 3 SEC
        if (Application.isMobilePlatform)
        {
            Invoke(nameof(DelayedReset), 3f);
        }
        // ✅ show this UI
        //ShowUI();
    }
    void DelayedReset()
    {
        if (resetManager != null)
        {
            resetManager.ForceReset();
        }
    }
    IEnumerator FocusNextFrame()
    {
        yield return null; // wait 1 frame

        camFocus.FocusTo(focusPoint);

        currentActive = this;
        ShowUI();
    }

    public void ShowUI()
    {
        if (labelUI != null)
            labelUI.SetActive(true);
    }

    public void HideUI()
    {
        if (labelUI != null)
            labelUI.SetActive(false);
    }

    // 🔥 GLOBAL HIDE (used by Reset / movement)
    public static void HideAll()
    {
        if (currentActive != null)
        {
            currentActive.HideUI();
            currentActive = null;
        }
    }
}