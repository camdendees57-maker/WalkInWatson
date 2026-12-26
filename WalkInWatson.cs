using MelonLoader;
using UnityEngine;
using UnityEngine.XR;
using System.Collections;
using System.Reflection;

[assembly: MelonInfo(typeof(WalkInWatson), "WalkInWatson", "1.0.0", "Axiom")]
[assembly: MelonGame("Wooster Games", "Animal Company")]

public class WalkInWatson : MelonMod
{
    private GameObject desktopRig;
    private Camera desktopCam;
    private bool isDesktopMode;
    private float moveSpeed = 7f;
    private float lookSpeed = 2.4f;
    private float pitch;

    public override void OnApplicationStart()
    {
        MelonLogger.Msg("Walk-in Watson loaded.");
        MelonCoroutines.Start(CheckAndForceDesktop());
    }

    private IEnumerator CheckAndForceDesktop()
    {
        yield return new WaitForSeconds(2f);

        bool vrOn = XRSettings.enabled && XRSettings.isDeviceActive;

        if (!vrOn)
        {
            MelonLogger.Msg("No VR. Forcing desktop Walk-in Watson. Fuck yeah.");
            isDesktopMode = true;
            ForceDesktopMode();
            SpawnDesktopRig();
        }
    }

    private void ForceDesktopMode()
    {
        XRSettings.enabled = false;
        XRSettings.LoadDeviceByName("None");

        // nuke common VR camera origins
        foreach (var origin in Object.FindObjectsOfType<MonoBehaviour>())
        {
            if (origin.GetType().Name.Contains("XROrigin") || origin.GetType().Name.Contains("SteamVR"))
                origin.enabled = false;
        }
    }

    private void SpawnDesktopRig()
    {
        desktopRig = new GameObject("WalkInWatsonRig");
        desktopCam = desktopRig.AddComponent<Camera>();
        desktopCam.fieldOfView = 78f;
        desktopCam.nearClipPlane = 0.03f;

        var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.transform.SetParent(desktopRig.transform);
        body.transform.localPosition = new Vector3(0, -0.9f, 0);
        body.transform.localScale = new Vector3(0.55f, 0.85f, 0.55f);
        Object.Destroy(body.GetComponent<Collider>());

        desktopRig.transform.position = new Vector3(0, 1.25f, 0);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public override void OnUpdate()
    {
        if (!isDesktopMode || desktopRig == null) return;

        // look
        float mx = Input.GetAxis("Mouse X") * lookSpeed;
        float my = Input.GetAxis("Mouse Y") * lookSpeed;
        pitch = Mathf.Clamp(pitch - my, -89f, 89f);
        desktopRig.transform.Rotate(0, mx, 0);
        desktopCam.transform.localEulerAngles = new Vector3(pitch, 0, 0);

        // move
        Vector3 move = Vector3.zero;
        if (Input.GetKey(KeyCode.W)) move += desktopRig.transform.forward;
        if (Input.GetKey(KeyCode.S)) move -= desktopRig.transform.forward;
        if (Input.GetKey(KeyCode.A)) move -= desktopRig.transform.right;
        if (Input.GetKey(KeyCode.D)) move += desktopRig.transform.right;
        if (Input.GetKey(KeyCode.Space)) move.y += 0.7f;
        if (Input.GetKey(KeyCode.LeftControl)) move.y -= 0.5f;

        desktopRig.transform.position += move.normalized * moveSpeed * Time.deltaTime;

        // simple ground
        if (Physics.Raycast(desktopRig.transform.position, Vector3.down, out var hit, 2.2f) && hit.distance > 1.15f)
            desktopRig.transform.position += Vector3.down * 12f * Time.deltaTime;

        // interact
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = desktopCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            if (Physics.Raycast(ray, out var hitInfo, 3.5f))
            {
                var mb = hitInfo.collider.GetComponentInParent<MonoBehaviour>();
                mb?.GetType().GetMethod("Interact")?.Invoke(mb, null);
                mb?.GetType().GetMethod("OnGrab")?.Invoke(mb, null);
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
