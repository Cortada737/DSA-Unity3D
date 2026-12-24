using UnityEngine;

namespace DSA
{
    public class PlayerHealth : MonoBehaviour
    {
        public const int Maximum = 100;
        public int HP { get; private set; } = Maximum;
        public float Front { get; private set; } = 1;
        public float Back { get; private set; } = 1;
        public float Flash { get; private set; }
        float delay;

        public void TakeDamage(int amount)
        {
            if (HP <= 0 || Enemy.Remaining == 0) return;
            HP = Mathf.Max(0, HP - amount);
            Front = (float)HP / Maximum;
            Back = Mathf.Max(Back, Front);
            delay = .36f;
            Flash = 1;
        }

        public void Restore()
        {
            if (HP <= 0) return;
            HP = Mathf.Min(Maximum, HP + 45);
            Back = (float)HP / Maximum;
            Flash = delay = 0;
        }

        void Update()
        {
            delay -= Time.deltaTime;
            if (delay > 0) return;
            float target = (float)HP / Maximum;
            Front = Mathf.MoveTowards(Front, target, Time.deltaTime * .66f);
            Back = Mathf.MoveTowards(Back, target, Time.deltaTime * .4f);
            Flash = Mathf.MoveTowards(Flash, 0, Time.deltaTime * 1.8f);
        }
    }
}
