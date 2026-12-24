using UnityEngine;

namespace DSA
{
    public class PlayerInteract : MonoBehaviour
    {
        [SerializeField] float distance = 3;
        Camera eyes;
        public string Prompt { get; private set; }

        void Awake() => eyes = GetComponentInChildren<Camera>();

        public void Scan(bool use)
        {
            Prompt = null;
            // El primer impacte pot ser una paret. No es pot interactuar a través seu.
            Ray ray = new Ray(eyes.transform.position, eyes.transform.forward);
            if (!Physics.Raycast(ray, out var hit, distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) return;
            var item = hit.collider.GetComponentInParent<Interactable>();
            if (!item || item.gameObject.layer != LayerMask.NameToLayer("Interactable")) return;
            if (use) item.Use(gameObject);
            else Prompt = item.Prompt;
        }
    }
}
