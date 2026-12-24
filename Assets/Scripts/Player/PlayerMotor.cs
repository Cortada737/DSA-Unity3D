using UnityEngine;

namespace DSA
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMotor : MonoBehaviour
    {
        [SerializeField] float speed = 5, gravity = -18, jumpHeight = 1.15f;
        CharacterController controller;
        float vertical;

        void Awake() => controller = GetComponent<CharacterController>();

        public void ProcessMove(Vector2 input, bool jump)
        {
            Vector3 direction = transform.right * input.x + transform.forward * input.y;
            if (controller.isGrounded && vertical <= 0)
                vertical = jump ? Mathf.Sqrt(-2 * gravity * jumpHeight) : -2f;
            vertical += gravity * Time.deltaTime;
            var velocity = Vector3.ClampMagnitude(direction, 1) * speed + Vector3.up * vertical;
            CollisionFlags flags = controller.Move(velocity * Time.deltaTime);
            if ((flags & CollisionFlags.Above) != 0 && vertical > 0) vertical = 0;
        }
    }
}
