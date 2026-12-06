using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BuildBaseScence : WMBaseScene
{
	public float Distance = 3f;

	private List<object> _platformUUID;

	private Dictionary<string, object> _platformDic;

	private Dictionary<string, GameObject> _emptyPlatform = new Dictionary<string, GameObject>();

	private List<GameObject> _platformItems = new List<GameObject>();

	private int _platformCount;

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		if (sceneData.objParam != null)
		{
			if (bool.Parse(sceneData.objParam.ToString()))
			{
				WMResources.ClearCache(unloadUnusedAssets: true);
				StartCoroutine(LoadScene());
			}
		}
		else
		{
			GetBuildInfo();
		}
	}

	private void GetBuildInfo()
	{
		RpcClient.inst.RpcWait("main.logic_new_infrastructure.on_getPlayerInfrastructureInfo", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			Dictionary<string, object> dictionary2 = dictionary.get_Item("infrastructureInfo") as Dictionary<string, object>;
			_platformUUID = dictionary2.get_Item("platformUUID") as List<object>;
			_platformDic = dictionary2.get_Item("platformDic") as Dictionary<string, object>;
			_platformCount = int.Parse(dictionary2.get_Item("platform_count").ToString());
		}, (string err) =>
		{
			Debug.LogWarning(string.Empty);
		});
	}

	private IEnumerator LoadScene()
	{
		string sceneName = "construct";
		WMResources.LoadSceneAB("Scenes/Construct/construct.unity");
		AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
		if (asyncLoad == null)
		{
			Debug.LogError("not find scene: " + sceneName);
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
		else
		{
			yield return asyncLoad;
			SceneHelper.ActiveScene(sceneName);
			GetBuildInfo();
		}
	}

	public IEnumerator BeginUnloadBattle(CallbackVoid callback = null)
	{
		AsyncOperation asyncUnload = SceneManager.UnloadSceneAsync(SceneManager.GetSceneByName("construct"));
		while (!asyncUnload.isDone)
		{
			yield return 0;
		}
		callback?.Invoke();
	}

	public void OnClickBuild()
	{
		WMSceneManager.inst.Forward(Scenes.BuildBaseMainScence);
	}

	public void OnClickClose()
	{
		StartCoroutine(BeginUnloadBattle(() =>
		{
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}));
	}
}
