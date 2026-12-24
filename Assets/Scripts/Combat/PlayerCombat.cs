using System.Collections;
using UnityEngine;

namespace DSA
{
    public class PlayerCombat : MonoBehaviour
    {
        Camera eyes;
        Weapon gun;
        float nextShot, kick;
        public bool Equipped => gun != null;
        public float HitUntil { get; private set; }

        void Awake() => eyes = GetComponentInChildren<Camera>();

        public void Equip(Weapon pickup)
        {
            if (gun) return;
            gun = Instantiate(pickup, eyes.transform, false);
            gun.transform.localPosition = gun.hip;
            gun.transform.localRotation = Quaternion.identity;
        }

        public void ProcessFire(bool held, bool pressed, float zoom)
        {
            if (!gun) return;
            kick = Mathf.MoveTowards(kick, 0, Time.deltaTime * .36f);
            var position = Vector3.Lerp(gun.hip, gun.aim, Mathf.SmoothStep(0, 1, zoom));
            gun.transform.localPosition = position - Vector3.forward * kick;
            if (Time.time < nextShot || !(gun.automatic ? held : pressed)) return;

            nextShot = Time.time + 1 / Mathf.Max(1, gun.shotsPerSecond);
            kick = .026f;
            Ray ray = eyes.ViewportPointToRay(new Vector3(.5f, .5f, 0));
            bool contact = Physics.Raycast(ray, out var hit, gun.range, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            Vector3 end = contact ? hit.point : ray.GetPoint(gun.range);
            Effects.Sparks(gun.muzzle.position, gun.muzzle.forward, gun.trailMaterial, 4);
            StartCoroutine(Fly(gun.muzzle.position, end, hit, contact));
        }

        IEnumerator Fly(Vector3 origin, Vector3 end, RaycastHit hit, bool contact)
        {
            var tracer = new GameObject("Traça").AddComponent<TrailRenderer>();
            tracer.transform.position = origin;
            tracer.sharedMaterial = gun.trailMaterial;
            tracer.time = .055f;
            tracer.startWidth = .023f;
            tracer.endWidth = .002f;
            tracer.AddPosition(origin);
            while ((end - tracer.transform.position).sqrMagnitude > .0001f)
            {
                yield return null;
                tracer.transform.position = Vector3.MoveTowards(tracer.transform.position, end, gun.bulletSpeed * Time.deltaTime);
            }
            Destroy(tracer.gameObject, tracer.time);
            if (!contact || !hit.collider) yield break;
            var target = hit.collider.GetComponentInParent<Enemy>();
            if (target)
            {
                target.TakeDamage(gun.damage);
                HitUntil = Time.time + .12f;
            }
            else if (hit.rigidbody && !hit.rigidbody.isKinematic)
                hit.rigidbody.AddForceAtPosition((end-origin).normalized * 3, end, ForceMode.Impulse);
            Effects.Sparks(end, hit.normal, target ? gun.hitMaterial : gun.trailMaterial, 8);
        }
    }
}
