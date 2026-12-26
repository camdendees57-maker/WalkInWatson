using System;
using System.Collections;
namespace UnityEngine {
    public class WaitForSeconds : YieldInstruction { public WaitForSeconds(float s) {} }
    public class YieldInstruction {}
    public class GameObject : Object { public GameObject(string n) {} public T AddComponent<T>() where T : Component, new() => new T(); public Transform transform = new Transform(); public static GameObject CreatePrimitive(PrimitiveType t) => new GameObject(""); public T GetComponent<T>() where T : Component, new() => new T(); }
    public class Component : Object { public GameObject gameObject; public Transform transform = new Transform(); public bool enabled; public T GetComponentInParent<T>() where T : Component, new() => new T(); }
    public class Transform : Component { public Vector3 position; public Vector3 localPosition; public Vector3 localScale; public Quaternion localRotation; public Vector3 localEulerAngles; public Transform parent; public void SetParent(Transform p) { parent = p; } public void Rotate(Vector3 e) {} public void Rotate(float x, float y, float z) {} public Vector3 forward = Vector3.forward; public Vector3 right = Vector3.right; public Vector3 up = Vector3.up; }
    public class Camera : Component { public float fieldOfView; public float nearClipPlane; public float farClipPlane; public CameraClearFlags clearFlags; public Ray ViewportPointToRay(Vector3 v) => new Ray(); }
    public class Vector3 { public float x, y, z; public Vector3() {} public Vector3(float x, float y, float z) { this.x=x; this.y=y; this.z=z; } public static Vector3 zero = new Vector3(); public static Vector3 up = new Vector3(0,1,0); public static Vector3 down = new Vector3(0,-1,0); public static Vector3 forward = new Vector3(0,0,1); public static Vector3 right = new Vector3(1,0,0); public Vector3 normalized => this; public static Vector3 operator +(Vector3 a, Vector3 b) => a; public static Vector3 operator -(Vector3 a, Vector3 b) => a; public static Vector3 operator *(Vector3 a, float f) => a; }
    public class Quaternion { public static Quaternion Euler(float x, float y, float z) => new Quaternion(); public static Quaternion Euler(Vector3 e) => new Quaternion(); }
    public class Ray { }
    public class RaycastHit { public float distance; public Collider collider; }
    public class Collider : Component { }
    public class MonoBehaviour : Component { }
    public class Object { public static void Destroy(Object o) {} public static T[] FindObjectsOfType<T>() => new T[0]; }
    public class Physics { public static bool Raycast(Vector3 o, Vector3 d, out RaycastHit h, float m) { h = new RaycastHit(); return false; } public static bool Raycast(Ray r, out RaycastHit h, float m) { h = new RaycastHit(); return false; } }
    public class Input { public static float GetAxis(string s) => 0; public static bool GetKey(KeyCode k) => false; public static bool GetMouseButtonDown(int b) => false; public static bool GetKeyDown(KeyCode k) => false; }
    public enum KeyCode { W, S, A, D, Space, LeftControl, Escape }
    public enum CameraClearFlags { Skybox }
    public enum CursorLockMode { None, Locked }
    public class Cursor { public static CursorLockMode lockState; public static bool visible; }
    public enum PrimitiveType { Capsule }
    public class Mathf { public static float Clamp(float v, float min, float max) => v; }
    public class Time { public static float deltaTime = 0.016f; }
}
namespace UnityEngine.XR {
    public class XRSettings { public static bool enabled; public static bool isDeviceActive; public static void LoadDeviceByName(string n) {} }
}
namespace MelonLoader {
    public class MelonMod { public virtual void OnApplicationStart() {} public virtual void OnUpdate() {} }
    public class MelonLogger { public static void Msg(string s) {} }
    public class MelonCoroutines { public static void Start(System.Collections.IEnumerator e) {} }
    public class MelonInfoAttribute : Attribute { public MelonInfoAttribute(Type t, string n, string v, string a) {} }
    public class MelonGameAttribute : Attribute { public MelonGameAttribute(string c, string n) {} }
}
