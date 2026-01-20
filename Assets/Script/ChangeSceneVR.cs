using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeSceneVR : MonoBehaviour
{
    [SerializeField] private string sceneName;

    public void LoadScene()
    {
        SceneManager.LoadScene(sceneName);
    }
}
