using UnityEngine;

namespace DSA
{
    public class PlayerUI : MonoBehaviour
    {
        [SerializeField] Keypad keypad;
        PlayerHealth health;
        PlayerInteract hands;
        PlayerCombat combat;
        InputManager input;
        GUIStyle style;
        readonly Color dark = new Color(.035f, .09f, .14f, .91f);
        readonly Color mint = new Color(.29f, .97f, .79f);
        readonly Color amber = new Color(1, .73f, .22f);

        void Awake()
        {
            health = GetComponent<PlayerHealth>();
            hands = GetComponent<PlayerInteract>();
            combat = GetComponent<PlayerCombat>();
            input = GetComponent<InputManager>();
        }

        static void Box(float x, float y, float w, float h, Color color)
        {
            GUI.color = color;
            GUI.DrawTexture(new Rect(x, y, w, h), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        void Label(float x, float y, float width, string text, Color color, int size = 17)
        {
            style.normal.textColor = color;
            style.fontSize = size;
            GUI.Label(new Rect(x, y, width, 38), text, style);
        }

        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint) return;
            if (style == null) style = new GUIStyle(GUI.skin.label) {
                alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            float scale = Mathf.Min(Screen.width / 1152f, Screen.height / 648f);
            if (scale <= 0) return;
            float w = Screen.width / scale, h = Screen.height / scale;
            float x = w / 2, y = h / 2;
            var old = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
            if (health.Flash > 0)
            {
                Color red = new Color(1, .12f, .05f, .32f * health.Flash);
                Box(0, 0, w, h, new Color(1, .12f, .05f, .1f * health.Flash));
                Box(0, 0, w, 14, red); Box(0, h-14, w, 14, red);
                Box(0, 0, 14, h, red); Box(w-14, 0, 14, h, red);
            }

            string goal = !combat.Equipped ? "Recull el fusell" :
                !keypad.Open ? "Activa el teclat de la porta" : "Desactiva els robots";
            Box(24, 24, 286, 44, dark);
            Box(24, 24, 5, 44, amber);
            Label(29, 27, 278, goal, Color.white);
            Box(w-178, 24, 154, 44, dark);
            Label(w-178, 27, 154, "ROBOTS    " + Enemy.Remaining + " / 3", mint);
            Box(24, h-74, 248, 50, dark);
            Label(27, h-68, 64, health.HP.ToString(), Color.white, 21);
            Box(92, h-55, 162, 12, new Color(.16f, .24f, .29f));
            Box(92, h-55, 162 * health.Back, 12, health.Front > health.Back ? mint : new Color(1, .3f, .17f));
            Box(92, h-55, 162 * health.Front, 12, health.HP > 25 ? mint : amber);
            bool pad = input.Gamepad;
            string help = combat.Equipped ? (pad ? "LT   Apunta      RT   Dispara" : "Clic dret   Apunta      Clic esquerre   Dispara")
                : (pad ? "Palanca   Mou-te      A   Salta" : "WASD   Mou-te      Espai   Salta");
            Box(w-408, h-69, 384, 44, dark);
            Label(w-408, h-66, 384, help, Color.white, 15);

            if (!input.Paused)
            {
                Color reticle = combat.HitUntil > Time.time ? amber : Color.white;
                Box(x-3, y-3, 6, 6, dark);
                Box(x-1.6f, y-1.6f, 3.2f, 3.2f, reticle);
                if (combat.HitUntil > Time.time)
                    for (int i = -1; i <= 1; i += 2)
                        for (int j = -1; j <= 1; j += 2)
                            Box(x + 7*i - 2, y + 7*j - 2, 4, 4, amber);
                if (!string.IsNullOrEmpty(hands.Prompt))
                {
                    Box(x-150, y+52, 300, 44, dark);
                    Label(x-150, y+55, 300, (pad ? "[ X ]   " : "[ E ]   ") + hands.Prompt, mint);
                }
            }
            else
            {
                Box(0, 0, w, h, new Color(.01f, .04f, .09f, .68f));
                Box(x-260, y-80, 520, 160, dark);
                string title = health.HP == 0 ? "Fi de partida" : input.Finished ? "Circuit completat" : "Pausa";
                Label(x-260, y-47, 520, title, mint, 30);
                string next = input.Finished ? (pad ? "Y per tornar a jugar" : "R per tornar a jugar")
                    : (pad ? "Menú per continuar" : "Esc per continuar    ·    R per reiniciar");
                Label(x-260, y+8, 520, next, Color.white);
            }
            GUI.matrix = old;
        }
    }
}
