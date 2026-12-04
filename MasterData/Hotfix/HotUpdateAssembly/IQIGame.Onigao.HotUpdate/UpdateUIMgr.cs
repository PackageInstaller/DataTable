using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.HotUpdate;

public static class UpdateUIMgr
{
	private const string MainAssetBundlePath = "res/27_updatablebuildin.ab";

	private const string UIPrefabPath = "Assets/Res/27_UpdatableBuildIn/Prefab/UIUpdate.prefab";

	public const string TextAssetPath = "Assets/Res/27_UpdatableBuildIn/I18NAsset.asset";

	private const string UIPrefabPathForResLoadser = "Res/27_UpdatableBuildIn/Prefab/UIUpdate.prefab";

	public const string TextAssetPathForResLoadser = "Res/27_UpdatableBuildIn/I18NAsset.asset";

	private static UIUpdate _uiUpdate;

	private static AssetBundle _mainAB;

	public static ResLoader _resLoader;

	public static bool useResManager;

	public static UITextAsset i18nAset { get; private set; }

	public static void EnsureUI()
	{
		if (_uiUpdate == null)
		{
			ShowUI();
		}
	}

	public static void ShowUI(bool autoPlayVideo = false)
	{
		CloseUI();
		GameObject gameObject = GameObject.Find("UIUpdateRoot");
		if (gameObject == null)
		{
			Debug.LogError("UIUpdateRoot找不到。");
			return;
		}
		Object.DontDestroyOnLoad(gameObject);
		GameObject gameObject2 = ((!useResManager) ? DirectLoadAsset() : LoadAssetByResLoader());
		if (gameObject2 == null)
		{
			Debug.LogError("UIUpdate prefab 加载失败。");
			return;
		}
		gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
		Canvas component = gameObject2.GetComponent<Canvas>();
		GameObject gameObject3 = GameObject.Find("GameLaunch/UICamera");
		if (component != null && gameObject3 != null)
		{
			component.worldCamera = gameObject3.GetComponent<Camera>();
		}
		else
		{
			Debug.LogError("UIUpdate Canvas 或 GameLaunch/UICamera 缺失。");
		}
		_uiUpdate = new UIUpdate();
		_uiUpdate.Init(gameObject2, autoPlayVideo);
	}

	private static GameObject LoadAssetByResLoader()
	{
		_resLoader = ResLoader.Create();
		i18nAset = _resLoader.LoadABAsset<UITextAsset>("Res/27_UpdatableBuildIn/I18NAsset.asset");
		GameObject gameObject = _resLoader.LoadABAsset<GameObject>("Res/27_UpdatableBuildIn/Prefab/UIUpdate.prefab");
		if (!(gameObject == null))
		{
			return Object.Instantiate(gameObject);
		}
		return null;
	}

	private static GameObject DirectLoadAsset()
	{
		GameObject gameObject = null;
		if (1 != 0)
		{
			_mainAB = LoadABUtility.LoadFromFile("res/27_updatablebuildin.ab");
			if (_mainAB == null)
			{
				Debug.LogError("UIUpdate AssetBundle 加载失败: res/27_updatablebuildin.ab");
				return null;
			}
			gameObject = _mainAB.LoadAsset<GameObject>("Assets/Res/27_UpdatableBuildIn/Prefab/UIUpdate.prefab");
			i18nAset = _mainAB.LoadAsset<UITextAsset>("Assets/Res/27_UpdatableBuildIn/I18NAsset.asset");
		}
		if (!(gameObject == null))
		{
			return Object.Instantiate(gameObject);
		}
		return null;
	}

	public static void ShowCurCount(long curCount, long total)
	{
		EnsureUI();
		_uiUpdate?.ShowCurCount(curCount, total);
	}

	public static void ShowCurSpeed(double speed)
	{
		_uiUpdate?.ShowCurSpeed(speed);
	}

	public static void ShowError(string errorMsg)
	{
		EnsureUI();
		_uiUpdate?.ShowError(errorMsg);
	}

	public static void CleanError()
	{
		if (_uiUpdate != null)
		{
			_uiUpdate.ShowError(i18nAset.Empty);
		}
	}

	public static void ShowInfo(string msg)
	{
		EnsureUI();
		_uiUpdate?.ShowInfo(msg);
	}

	public static void UpdateProgress(float value)
	{
		EnsureUI();
		_uiUpdate.progress.value = value;
	}

	public static UniTask<AlertResult> ShowAlert(string msg, string confirmText = null, string cancelText = null)
	{
		EnsureUI();
		return _uiUpdate.ShowAlert(msg, confirmText, cancelText);
	}

	public static void Clean()
	{
		_uiUpdate?.Clean();
	}

	public static void CloseUI()
	{
		_uiUpdate?.Dispose();
		_uiUpdate = null;
		i18nAset = null;
		if (_mainAB != null)
		{
			_mainAB.Unload(unloadAllLoadedObjects: false);
			_mainAB = null;
		}
		if (_resLoader != null)
		{
			_resLoader.Put2Pool();
			_resLoader = null;
		}
	}
}
