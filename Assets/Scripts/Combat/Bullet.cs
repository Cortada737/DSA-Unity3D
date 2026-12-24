using UnityEngine;

namespace DSA
{
    public class Bullet : MonoBehaviour
    {
        Material glow;
        bool spent;

        public static void Launch(Vector3 from, Vector3 direction, Material material, Collider owner)
        {
            var shot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            shot.name = "Pols";
            shot.layer = 2;  // Ignore Raycast
            shot.transform.position = from;
            shot.transform.localScale = Vector3.one * .14f;
            shot.GetComponent<Renderer>().sharedMaterial = material;
            Physics.IgnoreCollision(shot.GetComponent<Collider>(), owner);
            var trail = shot.AddComponent<TrailRenderer>();
            trail.sharedMaterial = material;
            trail.startWidth = .09f;
            trail.endWidth = 0;
            trail.time = .08f;
            var body = shot.AddComponent<Rigidbody>();
            body.useGravity = false;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.linearVelocity = direction.normalized * 14;
            shot.AddComponent<Bullet>().glow = material;
            Destroy(shot, 4);
        }

        void OnCollisionEnter(Collision collision)
        {
            if (spent) return;
            spent = true;
            var hp = collision.collider.GetComponentInParent<PlayerHealth>();
            if (hp) hp.TakeDamage(9);
            Effects.Sparks(transform.position, collision.GetContact(0).normal, glow, 4);
            Destroy(gameObject);
        }
    }
}
