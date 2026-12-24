namespace VGame.ModelView.Profile.SceneProfiling
{
	public class SceneProfileTool
	{
		private static bool HasAddCallback;

		public static void OnSceneProfiling(EProfileSceneName sceneName)
		{
			int num;
			if (!HasAddCallback)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				SceneManager.LoadScene((string)(sceneName.ToString()));
				return;
			}
			SceneManager.sceneLoaded += (UnityAction<UnityEngine.SceneManagement.Scene, LoadSceneMode>)(new UnityAction<UnityEngine.SceneManagement.Scene, LoadSceneMode>(OnSceneLoaded));
			HasAddCallback = (byte)(1) != 0;
			goto IL_0049;
		}

		public static void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode)
		{
			((GameObject)(new GameObject("SceneCameraSetup"))).AddComponent<SceneCameraSetup>();
		}
	}
}
