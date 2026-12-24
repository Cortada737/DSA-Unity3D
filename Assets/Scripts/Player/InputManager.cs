using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace DSA
{
    [RequireComponent(typeof(PlayerMotor), typeof(PlayerLook), typeof(PlayerInteract))]
    public class InputManager : MonoBehaviour
    {
        InputActionAsset controls;
        InputAction move, look, jump, interact, aim, fire, restart, pause;
        PlayerMotor motor;
        PlayerLook view;
        PlayerCombat combat;
        PlayerInteract hands;
        PlayerHealth health;
        public bool Paused { get; private set; }
        public bool Finished => health.HP <= 0 || Enemy.Remaining == 0;
        public bool Gamepad { get; private set; }

        void Awake()
        {
            motor = GetComponent<PlayerMotor>();
            view = GetComponent<PlayerLook>();
            combat = GetComponent<PlayerCombat>();
            hands = GetComponent<PlayerInteract>();
            health = GetComponent<PlayerHealth>();
            controls = Instantiate(Resources.Load<InputActionAsset>("PlayerControls"));
            var map = controls.FindActionMap("OnFoot", true);
            move = map["Movement"];
            look = map["Look"];
            jump = map["Jump"];
            interact = map["Interact"];
            aim = map["Aim"];
            fire = map["Fire"];
            restart = map["Restart"];
            pause = map["Pause"];
        }

        void OnEnable() => controls.Enable();
        void Start() => SetPause(false);

        void Update()
        {
            if (restart.WasPressedThisFrame())
            {
                Time.timeScale = 1;
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                return;
            }
            if (Finished)
            {
                if (!Paused) SetPause(true);
                return;
            }
            if (pause.WasPressedThisFrame()) { SetPause(!Paused); return; }
            if (Paused)
            {
                if (fire.WasPressedThisFrame()) SetPause(false);
                return;
            }
            if (move.IsPressed() || look.activeControl != null || interact.WasPressedThisFrame())
                Gamepad = (interact.activeControl ?? look.activeControl ?? move.activeControl)?.device is UnityEngine.InputSystem.Gamepad;

            bool stick = look.activeControl?.device is UnityEngine.InputSystem.Gamepad;
            view.ProcessLook(look.ReadValue<Vector2>(), stick, aim.IsPressed() && combat.Equipped);
            motor.ProcessMove(move.ReadValue<Vector2>(), jump.WasPressedThisFrame());
            hands.Scan(interact.WasPressedThisFrame());
            combat.ProcessFire(fire.IsPressed(), fire.WasPressedThisFrame(), view.Zoom);
        }

        void SetPause(bool value)
        {
            Paused = value;
            Time.timeScale = value ? 0 : 1;
            Cursor.lockState = value ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = value;
        }

        void OnDisable()
        {
            if (controls != null) controls.Disable();
            Time.timeScale = 1;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        void OnDestroy() { if (controls != null) Destroy(controls); }
    }
}
