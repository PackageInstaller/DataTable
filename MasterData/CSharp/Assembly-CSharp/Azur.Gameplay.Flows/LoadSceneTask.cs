using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.ErrorCode;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using GameStart.WithoutGameplay;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using YooAsset;

namespace Azur.Gameplay.Flows;

public class LoadSceneTask : FlowTask
{
	private LoadSceneTaskArgs _taskArgs;

	private float _progress;

	private bool m_IsLoaded;

	private bool m_PosCorrecting;

	private bool m_FlowStarted;

	private List<SceneHandle> m_WhiteBox;

	private int m_WaitLoadCount;

	private HashSet<string> m_LoadedWhiteBox;

	private bool m_FirstSceneBirthPlaceSaved;

	protected override void OnStart()
	{
		m_IsLoaded = false;
		m_PosCorrecting = false;
		m_FlowStarted = false;
		_taskArgs = GetRunningArgs<LoadSceneTaskArgs>();
		if (_taskArgs == null)
		{
			MJLog.LogError("[LoadSceneTask] _taskArgs 为 null，无法加载场景");
			ErrorCode(EClientErrorCode.MissingLoadSceneArgs);
			return;
		}
		if (!_taskArgs.isNoGameplayLogic)
		{
			UIManager.BackToRoot();
		}
		CameraManager.SetMainCameraRenderState(isActive: false);
		LoadScene();
	}

	private void LoadScene()
	{
		if (_taskArgs.worldId <= 0 && string.IsNullOrEmpty(_taskArgs.sceneName) && (_taskArgs.whiteBoxSceneNames == null || _taskArgs.whiteBoxSceneNames.Count <= 0))
		{
			ErrorCode(EClientErrorCode.LoadSceneDataError, StringTool.Format("WhiteBoxError worldId={0}", _taskArgs.worldId), _pause: true);
			return;
		}
		string text;
		EWorldType eWorldType;
		if (string.IsNullOrEmpty(_taskArgs.sceneName))
		{
			TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(_taskArgs.worldId);
			if (data == null)
			{
				ErrorCode(EClientErrorCode.LoadSceneDataError, StringTool.Format(TDWordsTable.Get("tasks_world_id_not_found"), _taskArgs.worldId), _pause: true);
				return;
			}
			text = data.artScene;
			eWorldType = data.WorldType;
		}
		else
		{
			text = _taskArgs.sceneName;
			eWorldType = EWorldType.World;
		}
		if (string.IsNullOrEmpty(text))
		{
			ErrorCode(EClientErrorCode.LoadSceneDataError, StringTool.Format(TDWordsTable.Get("tasks_scene_path_empty"), _taskArgs.worldId, _taskArgs.sceneName), _pause: true);
			return;
		}
		if (eWorldType == EWorldType.WhiteBox)
		{
			SetGamePathFinderActive(isActive: false);
			m_LoadedWhiteBox = new HashSet<string>();
			m_WhiteBox = new List<SceneHandle>();
			LoadWhiteBox(text);
			WorldSceneManager.SetDefaultLayer();
			return;
		}
		SetGamePathFinderActive(isActive: true);
		TransitionType changeSceneTransitionType = GetChangeSceneTransitionType(text);
		if (!_taskArgs.isNoGameplayLogic)
		{
			SetSceneLoadCameraBirth();
			Singleton<WorldSceneManager>.Instance.PrepareFlow(changeSceneTransitionType, CameraManager.GetLookAtNode().transform, OnLoadSceneUpdate);
		}
		CameraManager.GetLookAtNode();
		if (_taskArgs.isNoGameplayLogic)
		{
			Singleton<WorldSceneManager>.Instance.PrepareFlow(changeSceneTransitionType, GameStartWithoutGameplay.mainCamera.transform, OnLoadSceneUpdate);
			Singleton<WorldSceneManager>.Instance.StartFlow(changeSceneTransitionType, text);
			m_FlowStarted = true;
			return;
		}
		AzurWorld.proxyCenter.curProxy.GetComponent<WorldSceneLayerSPC>()?.ApplyPreloadLayers();
		if (changeSceneTransitionType == TransitionType.ChangeSceneWithoutClear)
		{
			PathFinder.RefreshNavigationForWorldChange(text, AzurWorld.Instance.PreWorldId, _taskArgs.worldId);
		}
		Singleton<WorldSceneManager>.Instance.StartFlow(changeSceneTransitionType, text);
		m_FlowStarted = true;
		AzurWorld.EnemyGroupMgr.DataManager.LoadData(_taskArgs.worldId);
		AzurWorld.worldNpcMgr.LoadNpcConfig(_taskArgs.worldId);
	}

	private static TransitionType GetChangeSceneTransitionType(string artScene)
	{
		if (!artScene.MEquals(WorldSceneManager.currrentSceneName))
		{
			return TransitionType.ChangeScene;
		}
		return TransitionType.ChangeSceneWithoutClear;
	}

	protected override void OnUpdate()
	{
	}

	public override float GetTaskProgress()
	{
		return _progress;
	}

	public override bool IsTaskComplete()
	{
		return _progress >= 1f;
	}

	public override string OvertimeLog()
	{
		return StringTool.Format("加载进度:{0}, [UpdateSource.UpdateCount]:{1},  [UpdateSource.updatePercent]:{2}", _progress, UpdateSource.UpdateCount, UpdateSource.updatePercent);
	}

	protected override void ResetTask()
	{
		if (AzurWorld.playerMgr != null)
		{
			AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.MyPlayerPosUpdate, OnMyPlayerPosUpdate);
		}
		_progress = 0f;
		m_FlowStarted = false;
		m_WaitLoadCount = 0;
		m_LoadedWhiteBox = null;
		m_WhiteBox = null;
		m_FirstSceneBirthPlaceSaved = false;
		_taskArgs = null;
	}

	protected override void OnEnd()
	{
	}

	private void OnLoadSceneUpdate(float progress)
	{
		_progress = progress;
		if (_progress >= 1f)
		{
			OnSceneLoaded();
		}
		else if (m_FlowStarted && WorldSceneManager.GetColliderStreamingState() == ColliderStreamingState.PosNotInBlock && !m_PosCorrecting)
		{
			m_PosCorrecting = true;
			HandleInvalidPosition();
		}
	}

	private void LoadWhiteBox(string sceneName)
	{
		if (!string.IsNullOrEmpty(sceneName) && !m_LoadedWhiteBox.Contains(sceneName))
		{
			m_LoadedWhiteBox.Add(sceneName);
			m_WaitLoadCount++;
			LuaUtility.AsyncOperationHandleSceneInstance asyncOperationHandleSceneInstance = LuaUtility.LoadSceneAsyncAdditive(sceneName, OnWhiteBoxLoaded);
			m_WhiteBox.Add(asyncOperationHandleSceneInstance.handle);
		}
	}

	private void OnWhiteBoxLoaded(Scene scene)
	{
		m_WaitLoadCount--;
		GameObject[] rootGameObjects = scene.GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			EventSystem[] componentsInChildren = rootGameObjects[i].GetComponentsInChildren<EventSystem>();
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				componentsInChildren[j].enabled = false;
			}
		}
		if (m_WaitLoadCount <= 0)
		{
			OnSceneLoaded();
		}
	}

	private void OnSceneLoaded()
	{
		if (!m_IsLoaded)
		{
			m_IsLoaded = true;
			_progress = 1f;
			m_PosCorrecting = false;
			VarList varList = VarList.Get();
			if (m_WhiteBox != null)
			{
				List<SceneHandle> list = new List<SceneHandle>();
				list.AddRange(m_WhiteBox);
				varList.AddObject(list);
			}
			CameraManager.SetMainCameraRenderState(isActive: true);
			GameFlow.flowEvent.Dispatch(EGameFlowEvent.ScenePrepared, varList);
		}
	}

	private void SetGamePathFinderActive(bool isActive)
	{
	}

	private void SetSceneLoadCameraBirth()
	{
		if (AzurWorld.positionMgr.TryGetSceneLoadBirthSnapshotForCamera(out var snapshot))
		{
			CameraManager.PlayCreateVirtualPoint(snapshot.position, snapshot.rotation.eulerAngles);
		}
	}

	private void HandleInvalidPosition()
	{
		if (!_taskArgs.isNoGameplayLogic && AzurWorld.playerMgr != null)
		{
			WorldSceneManager.GetColliderStreamingState();
			CameraManager.GetLookAtNode();
			AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.MyPlayerPosUpdate, OnMyPlayerPosUpdate);
			AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.MyPlayerPosUpdate, OnMyPlayerPosUpdate);
			AzurWorld.playerMgr.myPlayerUnit.TriggerEvent(EPlayerInternalEvent.PlayerToOutStuck);
		}
	}

	private void OnMyPlayerPosUpdate(EPlayerEvent id, VarList args = null)
	{
		if (!_taskArgs.isNoGameplayLogic)
		{
			SetSceneLoadCameraBirth();
		}
	}
}
