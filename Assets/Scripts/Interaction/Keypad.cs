using UnityEngine;

namespace DSA
{
    public class Keypad : Interactable
    {
        [SerializeField] Transform leftDoor, rightDoor;
        [SerializeField] GameObject unlocked;
        Vector3 left, right;
        float progress;
        public bool Open { get; private set; }

        void Awake()
        {
            left = leftDoor.localPosition;
            right = rightDoor.localPosition;
        }

        public override string Prompt => Open ? "Porta oberta" : base.Prompt;

        protected override void Interact(GameObject player)
        {
            Open = true;
            unlocked.SetActive(true);
        }

        void Update()
        {
            if (!Open || progress >= 1) return;
            progress = Mathf.MoveTowards(progress, 1, Time.deltaTime * 1.3f);
            float slide = Mathf.SmoothStep(0, 1.85f, progress);
            leftDoor.localPosition = left + Vector3.left * slide;
            rightDoor.localPosition = right + Vector3.right * slide;
        }
    }
}
