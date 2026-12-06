using System;
using System.Collections.Generic;
using UnityEngine;

public class WMSceneManager : HotBehaviour
{
	public delegate void OnEventScene(WMBaseScene lastScene, WMBaseScene currentScene);

	private static WMSceneManager _inst;

	private Stack<WMSceneData> _stackScenes = new Stack<WMSceneData>();

	private float _changeDuration = 0.3f;

	private SceneAnimType _animType;

	private WMBaseScene _curScene;

	private WMBaseScene _loadingScene;

	private WMSceneData _curSceneData;

	private Stack<WMSceneData> _tempStack = new Stack<WMSceneData>();

	private bool _duringHideAnim;

	public static WMSceneManager inst
	{
		get
		{
			if (_inst == null)
			{
				GameObject go = new GameObject("WMSceneManager");
				_inst = go.AddHotComponent<WMSceneManager>();
				UnityEngine.Object.DontDestroyOnLoad(_inst.gameObject);
			}
			return _inst;
		}
	}

	public WMSceneData CurSceneData => _curSceneData;

	public WMBaseScene CurScene => _curScene;

	public bool isLoading => _loadingScene != null;

	public static event OnEventScene onEventSceneCreated;

	public static event OnEventScene onEventSceneForworded;

	private void OnDestroy()
	{
		_inst = null;
	}

	public void Forward(string cmd, object objParam = null, SceneAnimType animType = SceneAnimType.None)
	{
		if (_duringHideAnim)
		{
			return;
		}
		if (_loadingScene != null)
		{
			Debug.LogError("上一个跳转还未处理完成，不允许跳转！");
			return;
		}
		PopToLast(cmd);
		if (_curScene == null)
		{
			confirmForward(cmd, objParam, animType);
			return;
		}
		_curScene.OnSceneWillLeave((bool canLeave) =>
		{
			confirmForward(cmd, objParam, animType);
		});
	}

	private void confirmForward(string cmd, object objParam, SceneAnimType animType)
	{
		string lastCmd = ((CurSceneData != null) ? CurSceneData.cmd : string.Empty);
		WMSceneData data = new WMSceneData(cmd, lastCmd, null, objParam);
		ChangeToScene(data, animType);
	}

	public void ReplaceScene(string cmd, object objParam = null)
	{
		if (!_duringHideAnim)
		{
			if (_loadingScene != null)
			{
				Debug.LogError("上一个跳转还未处理完成，不允许跳转！");
				return;
			}
			PopToLast(cmd);
			string lastCmd = ((CurSceneData != null) ? CurSceneData.cmd : string.Empty);
			WMSceneData data = new WMSceneData(cmd, lastCmd, null, objParam);
			ChangeToScene(data, SceneAnimType.None);
		}
	}

	private void PopToLast(string newCmd)
	{
		if (_stackScenes.Count <= 0)
		{
			return;
		}
		while (_stackScenes.Count > 0)
		{
			WMSceneData wMSceneData = _stackScenes.Pop();
			if (wMSceneData.cmd == newCmd)
			{
				break;
			}
			_tempStack.Push(wMSceneData);
		}
		while (_tempStack.Count > 0)
		{
			_stackScenes.Push(_tempStack.Pop());
		}
	}

	public void ReturnScene(object objParam = null, SceneAnimType animType = SceneAnimType.None)
	{
		if (_duringHideAnim)
		{
			return;
		}
		if (_loadingScene != null)
		{
			Debug.LogError("上一个跳转还未处理完成，不允许跳转！");
			return;
		}
		if (_stackScenes.Count <= 0)
		{
			Debug.LogError("ERR! 没有界面可以返回！");
			return;
		}
		_curScene.OnSceneWillReturn((bool canReturn) =>
		{
			if (canReturn)
			{
				_curScene.OnSceneWillLeave((bool canLeave) =>
				{
					if (canLeave)
					{
						confirmReturn(objParam, animType);
					}
				});
			}
		});
	}

	private void confirmReturn(object objParam, SceneAnimType animType)
	{
		WMSceneData wMSceneData = _stackScenes.Pop();
		string lastCmd = ((CurSceneData != null) ? CurSceneData.cmd : string.Empty);
		wMSceneData.lastCmd = lastCmd;
		if (wMSceneData.cmd == Scenes.BattleScene)
		{
			wMSceneData = _stackScenes.Pop();
			lastCmd = ((CurSceneData != null) ? CurSceneData.cmd : string.Empty);
			wMSceneData.lastCmd = lastCmd;
		}
		if (objParam != null)
		{
			wMSceneData.objParam = objParam;
		}
		ChangeToScene(wMSceneData, animType, isReturn: true);
	}

	private void ChangeToScene(WMSceneData data, SceneAnimType animType, bool isReturn = false)
	{
		if (EditorDebug.NeedShowLog())
		{
			Debug.Log("界面管理器：跳转到界面：" + data.cmd);
		}
		if (_loadingScene != null)
		{
			Debug.LogError("上一个跳转还未处理完成，不允许跳转！");
			return;
		}
		if (_curSceneData != null && !isReturn && _curSceneData.cmd != Scenes.LoginScene && _curSceneData.cmd != Scenes.RoleCreateScene)
		{
			_stackScenes.Push(_curSceneData);
		}
		_animType = animType;
		_curSceneData = data;
		WMBaseScene oldScene = _curScene;
		if (oldScene != null)
		{
			_duringHideAnim = true;
			UIRootCtrl.inst.ShowBlackBG(show: true);
			WMUIAnimationUtil.GetInstance().PlaySceneHideAnimation(oldScene.gameObject, () =>
			{
				UIRootCtrl.inst.ShowBlackBG(show: false);
				_duringHideAnim = false;
				oldScene.OnSceneHideAnimFinish();
				CreateNewScene(_curSceneData.cmd);
			});
		}
		else
		{
			CreateNewScene(_curSceneData.cmd);
		}
	}

	private void CreateNewScene(string scenePrefabPath)
	{
		WMTimeStatistic wMTimeStatistic = new WMTimeStatistic("CreateNewScene");
		Transform transform = Common.AddChild(UIRootCtrl.inst.defaultPanel.transform, scenePrefabPath);
		wMTimeStatistic.Record("load");
		Common.InitFullRect(transform);
		Vector3 localPosition = transform.localPosition;
		transform.localPosition = new Vector3(localPosition.x, localPosition.y, 0f);
		_loadingScene = transform.gameObject.GetHotComponent<WMBaseScene>();
		_loadingScene.sceneData = _curSceneData;
		JudgeDestroyOldDialogs();
		wMTimeStatistic.Record("destroy dialogs");
		if (onEventSceneCreated != null)
		{
			onEventSceneCreated(_curScene, _loadingScene);
		}
		_loadingScene.OnSceneCreated();
		wMTimeStatistic.Record("OnSceneCreated");
		OnCreateSuccess();
		wMTimeStatistic.Record("OnCreateSuccess");
		wMTimeStatistic.Print();
	}

	private void OnCreateSuccess()
	{
		OnForwardSuccess();
	}

	private void OnForwardSuccess()
	{
		if (_loadingScene == null)
		{
			Debug.LogError("上一个跳转还未处理完成，不允许跳转！");
			return;
		}
		WMBaseScene curScene = _curScene;
		JudgeDestroyOldScene(curScene);
		OnForwardFinished();
	}

	private void OnForwardFinished()
	{
		if (onEventSceneForworded != null)
		{
			onEventSceneForworded(_curScene, _loadingScene);
		}
		_curScene = _loadingScene;
		_curScene.OnSceneForwarded();
		_loadingScene = null;
	}

	private void JudgeDestroyOldScene(WMBaseScene scene)
	{
		if (scene != null)
		{
			scene.OnSceneWillDestroy();
			UnityEngine.Object.Destroy(scene.gameObject);
		}
	}

	private void JudgeDestroyOldDialogs()
	{
		Dictionary<int, WMBaseDialog> allDialogs = WMBaseDialog.GetAllDialogs();
		List<WMBaseDialog> list = new List<WMBaseDialog>();
		foreach (KeyValuePair<int, WMBaseDialog> item in allDialogs)
		{
			if (item.Value.AutoDestoryWhenChange)
			{
				list.Add(item.Value);
			}
		}
		try
		{
			for (int i = 0; i < list.Count; i++)
			{
				UnityEngine.Object.Destroy(list.get_Item(i).gameObject);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("ERROR! " + ex.ToString());
		}
	}

	public static void UnloadUnused()
	{
		Resources.UnloadUnusedAssets();
		GC.Collect();
	}
}
