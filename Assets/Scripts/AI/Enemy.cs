using UnityEngine;
using UnityEngine.AI;

namespace DSA
{
    public class Enemy : MonoBehaviour
    {
        public enum State { Patrol, Attack, Search }
        public State Current { get; private set; }
        public static int Remaining { get; private set; }

        [SerializeField] Transform[] path;
        [SerializeField] Transform muzzle;
        [SerializeField] Renderer visor;
        [SerializeField] Material patrol, attack, search;
        [SerializeField] float sight = 17, fieldOfView = 110;
        [SerializeField] int health = 50;
        CharacterController player;
        NavMeshAgent agent;
        Vector3 lastSeen;
        int waypoint;
        float wait, nextMove, nextShot, searchEnd;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetCount() => Remaining = 0;

        void OnEnable() => Remaining++;
        void OnDisable() => Remaining--;

        void Start()
        {
            player = GameObject.FindWithTag("Player").GetComponent<CharacterController>();
            agent = gameObject.AddComponent<NavMeshAgent>();
            agent.radius = .47f;
            agent.height = 1.8f;
            agent.speed = 2.45f;
            agent.angularSpeed = 340;
            agent.stoppingDistance = .18f;
            Enter(State.Patrol);
        }

        void Enter(State state)
        {
            Current = state;
            wait = 0;
            agent.updateRotation = state != State.Attack;
            switch (state)
            {
                case State.Patrol:
                    visor.sharedMaterial = patrol;
                    agent.SetDestination(path[waypoint].position);
                    break;
                case State.Attack:
                    visor.sharedMaterial = attack;
                    agent.ResetPath();
                    nextShot = Time.time + .65f;
                    nextMove = Time.time + 1;
                    break;
                case State.Search:
                    visor.sharedMaterial = search;
                    searchEnd = Time.time + 8;
                    nextMove = Time.time + 2;
                    MoveNear(lastSeen);
                    break;
            }
        }

        void MoveNear(Vector3 target)
        {
            if (NavMesh.SamplePosition(target, out var point, 3, NavMesh.AllAreas))
                agent.SetDestination(point.position);
        }

        bool Sees(Vector3 target)
        {
            Vector3 from = transform.position + Vector3.up * 1.25f;
            Vector3 delta = target - from;
            if (delta.sqrMagnitude > sight * sight || Vector3.Angle(transform.forward, delta) > fieldOfView / 2)
                return false;
            return Physics.Raycast(from, delta, out var hit, sight, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                   && hit.collider == player;
        }

        void Update()
        {
            if (Time.timeScale == 0 || !agent.isOnNavMesh) return;
            Vector3 target = player.transform.position + player.center;
            if (Sees(target))
            {
                lastSeen = player.transform.position;
                if (Current != State.Attack) Enter(State.Attack);
            }
            else if (Current == State.Attack) Enter(State.Search);

            bool arrived = !agent.pathPending && agent.remainingDistance <= .3f;
            switch (Current)
            {
                case State.Patrol:
                    if (arrived && (wait += Time.deltaTime) >= 1.6f)
                    {
                        waypoint = (waypoint + 1) % path.Length;
                        Enter(State.Patrol);
                    }
                    break;
                case State.Attack:
                    Attack(target);
                    break;
                case State.Search:
                    if (Time.time >= searchEnd) Enter(State.Patrol);
                    else if (arrived && Time.time >= nextMove)
                    {
                        var offset = Random.insideUnitCircle * 3;
                        MoveNear(lastSeen + new Vector3(offset.x, 0, offset.y));
                        nextMove = Time.time + 1.8f;
                    }
                    break;
            }
        }

        void Attack(Vector3 target)
        {
            Vector3 flat = Vector3.ProjectOnPlane(target - transform.position, Vector3.up);
            if (flat.sqrMagnitude > .001f)
                transform.forward = Vector3.RotateTowards(transform.forward, flat.normalized, 6 * Time.deltaTime, 0);
            if (Time.time >= nextMove)
            {
                MoveNear(transform.position + transform.right * Random.Range(-2f, 2f));
                nextMove = Time.time + Random.Range(2f, 3.5f);
            }
            if (Time.time < nextShot || Vector3.Angle(transform.forward, flat) > 10) return;
            nextShot = Time.time + 1.35f;
            var spread = Quaternion.AngleAxis(Random.Range(-3f, 3f), Vector3.up);
            Bullet.Launch(muzzle.position, spread * (target - muzzle.position), attack, GetComponent<Collider>());
        }

        public void TakeDamage(int amount)
        {
            health -= amount;
            if (health > 0) return;
            Effects.Sparks(visor.transform.position, Vector3.up, attack, 22);
            gameObject.SetActive(false);
        }
    }
}
