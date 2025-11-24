
using UnityEngine.SceneManagement;

public static class SceneLoader
{
    public static object payload;

    public static void LoadWithPayload(int scene, object data)
    {
        payload = data;
        SceneManager.LoadScene(scene);
    }
}