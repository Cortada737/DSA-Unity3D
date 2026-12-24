using UnityEngine;
using UnityEngine.Events;

namespace DSA
{
    public abstract class Interactable : MonoBehaviour
    {
        [SerializeField] string prompt;
        [SerializeField] UnityEvent onInteract = new UnityEvent();
        public virtual string Prompt => prompt;

        public void Use(GameObject player)
        {
            Interact(player);
            onInteract.Invoke();
        }

        protected virtual void Interact(GameObject player) { }
    }
}
