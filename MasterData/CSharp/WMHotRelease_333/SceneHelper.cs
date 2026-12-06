using UnityEngine.SceneManagement;

public class SceneHelper
{
	private static Scene _lastActiveScene;

	public static void ActiveScene(string sceneName)
	{
		_lastActiveScene = SceneManager.GetActiveScene();
		Scene sceneByName = SceneManager.GetSceneByName(sceneName);
		SceneManager.SetActiveScene(sceneByName);
	}

	public static void RevertActiveScene()
	{
		SceneManager.SetActiveScene(_lastActiveScene);
	}
}
