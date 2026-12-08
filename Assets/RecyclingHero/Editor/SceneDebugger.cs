using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.EventSystems;
using System.Linq;

namespace RecyclingHero.Editor
{
    public static class SceneDebugger
    {
        [MenuItem("Tools/Debug/Print Hierarchy")]
        public static void PrintHierarchy()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", OpenSceneMode.Single);
            var rootObjects = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
            Debug.Log($"--- Scene: {UnityEngine.SceneManagement.SceneManager.GetActiveScene().name} ---");
            foreach (var root in rootObjects)
            {
                PrintChildren(root.transform, 0);
            }

            var es = Object.FindObjectOfType<EventSystem>();
            Debug.Log(es != null ? "EventSystem found." : "EventSystem NOT FOUND.");
        }

        private static void PrintChildren(Transform t, int depth)
        {
            string indent = new string(' ', depth * 2);
            Debug.Log($"{indent}- {t.name} (Active: {t.gameObject.activeSelf})");
            foreach (Transform child in t)
            {
                PrintChildren(child, depth + 1);
            }
        }
    }
}
