using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DSA.EditorTools
{
    static class CheckScene
    {
        public const string Path = "Assets/Scenes/Circuit.unity";

        [InitializeOnLoadMethod]
        static void FirstOpen()
        {
            if (Application.isBatchMode || SessionState.GetBool("DSA.opened", false)) return;
            SessionState.SetBool("DSA.opened", true);
            EditorApplication.delayCall += () =>
            {
                Scene current = SceneManager.GetActiveScene();
                if (EditorApplication.isPlayingOrWillChangePlaymode || current.isDirty) return;
                if (string.IsNullOrEmpty(current.path)) EditorSceneManager.OpenScene(Path);
                if (SceneManager.GetActiveScene().path == Path) View();
            };
        }

        [MenuItem("DSA/Obre el circuit")]
        public static void Open()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(Path);
            View();
        }

        static void View()
        {
            var game = System.Type.GetType("UnityEditor.GameView,UnityEditor");
            if (game != null) EditorWindow.GetWindow(game).Focus();
        }
    }
}
