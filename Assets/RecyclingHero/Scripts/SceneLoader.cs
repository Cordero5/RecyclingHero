using UnityEngine;
using UnityEngine.SceneManagement;

namespace RecyclingHero
{
    /// <summary>Loads a scene by name. Used by the Main Menu buttons.</summary>
    public class SceneLoader : MonoBehaviour
    {
        public void Load(string sceneName)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }
    }
}
