using UnityEngine;

namespace DSA
{
    public class PlayerLook : MonoBehaviour
    {
        [SerializeField] float sensitivity = .105f;
        Camera eyes;
        float pitch = 8;
        public float Zoom { get; private set; }

        void Awake() => eyes = GetComponentInChildren<Camera>();

        public void ProcessLook(Vector2 input, bool gamepad, bool aiming)
        {
            Zoom = Mathf.MoveTowards(Zoom, aiming ? 1 : 0, Time.deltaTime * 6);
            float scale = (gamepad ? 160 * Time.deltaTime : sensitivity) * Mathf.Lerp(1, .5f, Zoom);
            pitch = Mathf.Clamp(pitch - input.y * scale, -85, 85);
            eyes.transform.localRotation = Quaternion.Euler(pitch, 0, 0);
            transform.Rotate(Vector3.up, input.x * scale);
            eyes.fieldOfView = Mathf.Lerp(60, 30, Zoom);
        }
    }
}
