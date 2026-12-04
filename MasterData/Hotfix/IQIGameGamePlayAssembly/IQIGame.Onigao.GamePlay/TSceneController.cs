using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using IQIGame.Rendering;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace IQIGame.Onigao.GamePlay;

public abstract class TSceneController<TSceneLoader> : TModuleController, ISceneBlockAdapter, ISceneController where TSceneLoader : SceneLoaderProcessDefault, new()
{
	private const string SceneExtraRootName = "SceneExtra";

	private const string SpeAssetNightExt = "_night";

	private GameObject _envGo;

	private GameObject _teleportMaskEfxGo;

	private GameObject _teleportFadeOutEfxGo;

	protected TSceneLoader _loaderProcess;

	protected GameObject _envDay;

	protected GameObject _envNight;

	protected Transform _avatarTrans;

	private string _sceneName;

	public GameObject sceneExtraRoot { get; private set; }

	protected Collider groundCollider { get; private set; }

	public ProceduralSkybox skybox { get; protected set; }

	public SceneBlockController blockController { get; protected set; }

	protected abstract int blockSize { get; }

	public bool isAwaitingBlockLoad { get; protected set; }

	public TSceneController()
	{
		_loaderProcess = new TSceneLoader();
	}

	protected abstract CfgScene GetSceneCfg();

	public void AddPreloadAfterScene(Func<UniTask> preloadFunc)
	{
		_loaderProcess.AddAsyncPreload(preloadFunc);
	}

	public void AddFirstPreloadAfterScene(Func<UniTask> preloadFunc)
	{
		_loaderProcess.AddAsyncPreloadFirst(preloadFunc);
	}

	public void AddAsyncPreloadFinal(Func<UniTask> preloadFunc)
	{
		_loaderProcess.AddAsyncPreloadFinal(preloadFunc);
	}

	public void AddAsyncPreloadBeforeClose(Func<UniTask> preloadFunc)
	{
		_loaderProcess.AddAsyncPreloadBeforeClose(preloadFunc);
	}

	public async UniTask LoadScene(string sceneName, LoadSceneMode loadMode = LoadSceneMode.Single)
	{
		_sceneName = sceneName;
		await ManagerCenter.Scene.LoadAbSceneAsync(sceneName, loadMode, _loaderProcess);
		AfterLoadScene();
	}

	protected virtual void AfterLoadScene()
	{
		if (!GameObject.Find("SceneExtra"))
		{
			sceneExtraRoot = new GameObject("SceneExtra");
		}
		_envGo = GameObject.Find("Env");
		if (_envGo == null)
		{
			LogGame.LogError("场景上没有Env节点。_sceneName = " + _sceneName);
		}
		else
		{
			Collider[] array = _envGo?.GetComponentsInChildren<Collider>();
			foreach (Collider collider in array)
			{
				if (collider.gameObject.layer == 6)
				{
					groundCollider = collider;
				}
			}
		}
		if (groundCollider == null)
		{
			LogGame.LogError("场景中未找到layer == Ground的Collider，角色可能会浮空，请确保在Env节点下有已经激活的，layer为Ground的地面碰撞器。_sceneName = " + _sceneName);
		}
		_envDay = _envGo?.transform?.Find("Day")?.gameObject;
		_envNight = _envGo?.transform?.Find("Night")?.gameObject;
		if (_envDay == null && _envNight == null)
		{
			LogGame.LogWarning("场景中未找到Env/(Day|Night)，请确认路径是否符合规范。_sceneName = " + _sceneName);
		}
		skybox = _envGo.GetComponentInChildren<ProceduralSkybox>();
		GameObject gameObject = GetFadeOutEfxPrefab()?.Instantiate();
		if (gameObject != null)
		{
			_teleportMaskEfxGo = gameObject.transform.Find("Loop")?.gameObject;
			_teleportFadeOutEfxGo = gameObject.transform.Find("End")?.gameObject;
			_teleportMaskEfxGo?.SetActive(value: false);
			_teleportFadeOutEfxGo?.SetActive(value: false);
		}
		ChangeDayNightBaseRender(isInit: true);
		GameRender.Instance.enableMainLight = true;
	}

	protected void UnLoadScene(string sceneName)
	{
		ManagerCenter.Scene.UnloadSceneAsync(sceneName);
	}

	public void SetBaseObjActive(bool isActive)
	{
		if (groundCollider != null)
		{
			groundCollider.enabled = isActive;
		}
		_envGo?.SetActive(isActive);
		OnGroundColliderActiveChanged(isActive);
	}

	protected virtual void OnGroundColliderActiveChanged(bool isActive)
	{
	}

	public virtual async UniTask EnterScene(LoadSceneMode loadMode = LoadSceneMode.Single)
	{
		AddAsyncPreloadFinal(UpdateBlockOnEnterScene);
		CfgScene sceneCfg = GetSceneCfg();
		_loaderProcess.bgPath = sceneCfg.LoadingBg_fullPath;
		await LoadScene(sceneCfg.SceneName, loadMode);
	}

	protected string GetSceneName(CfgScene cfgScene)
	{
		int curTimeHour = GetCurTimeHour();
		if (CheckIsNight(curTimeHour) && cfgScene.UseSpeAssetAtNight)
		{
			return cfgScene.SceneName + "_night";
		}
		return cfgScene.SceneName;
	}

	protected bool CheckIsNight(int hour)
	{
		return GameScenePlayUtil.IsNight(hour);
	}

	protected virtual int GetCurTimeHour()
	{
		return GameDataCenter.ClientDisplayTime.Hour;
	}

	protected void ChangeDayNightBaseRender(bool isInit)
	{
		if ((!(_envDay == null) && !(_envNight == null)) || isInit)
		{
			int curTimeHour = GetCurTimeHour();
			bool flag = CheckIsNight(curTimeHour);
			if (isInit && (_envDay == null || _envNight == null))
			{
				_envDay?.SetActive(value: true);
				_envNight?.SetActive(value: true);
			}
			else
			{
				_envDay.SetActive(!flag);
				_envNight.SetActive(flag);
			}
		}
	}

	protected async UniTask UpdateBlockOnEnterScene()
	{
		CfgScene sceneCfg = GetSceneCfg();
		if (sceneCfg == null)
		{
			Debug.LogError(GetType().Name + ".UpdateBlockOnEnterScene cfgScene == null");
		}
		if (!sceneCfg.BlockLoad)
		{
			SetCameraFollowPlayer();
			return;
		}
		SceneBlockConfig sceneBlockConfig = new SceneBlockConfig
		{
			originalSceneName = sceneCfg.SceneName,
			sceneName = GetSceneName(sceneCfg),
			sizeX = sceneCfg.BlockCountX,
			sizeY = sceneCfg.BlockCountZ,
			sceneRoot = new GameObject("SceneMap").transform,
			offsetPosition = sceneCfg.BlockOffset.ToVector2(),
			customBlockSize = blockSize
		};
		blockController = new SceneBlockController(this, sceneBlockConfig, OnBlockChanged);
		await blockController.LoadSceneBlockOnceAsync(GetCenterPosition());
		SetCameraFollowPlayer();
	}

	protected abstract void SetCameraFollowPlayer();

	public abstract Vector3 GetCenterPosition();

	public abstract GameObject GetFadeOutEfxPrefab();

	protected abstract void OnBlockChanged(bool isToRemoved, GameObject blockGameObject);

	public async UniTask AwaitBlockLoad(bool isShowLoading = true)
	{
		if (!GetSceneCfg().BlockLoad || _teleportMaskEfxGo == null)
		{
			return;
		}
		isAwaitingBlockLoad = true;
		if (isShowLoading)
		{
			_teleportMaskEfxGo.SetActive(value: true);
		}
		await UniTask.Delay(250);
		await UniTask.DelayFrame(1);
		if (blockController == null)
		{
			return;
		}
		await blockController.AwaitForLoadingOnUpdate();
		if (blockController != null)
		{
			if (isShowLoading)
			{
				_teleportMaskEfxGo.SetActive(value: false);
				_teleportFadeOutEfxGo?.SetActive(value: true);
			}
			isAwaitingBlockLoad = false;
			if (isShowLoading)
			{
				HideTeleportMaskLater().Forget();
			}
		}
	}

	private async UniTaskVoid HideTeleportMaskLater()
	{
		await UniTask.Delay(500);
		if (blockController != null)
		{
			_teleportFadeOutEfxGo?.SetActive(value: false);
		}
	}

	public void SetTemplateCenterPosAvatar(Transform avatarTrans)
	{
		_avatarTrans = avatarTrans;
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (blockController != null)
		{
			blockController.Update(deltaTime);
		}
	}

	protected override void OnDispose()
	{
		if (blockController != null)
		{
			blockController.Dispose();
			blockController = null;
		}
		groundCollider = null;
		_envGo = null;
		_envDay = null;
		_envNight = null;
		_sceneName = null;
		GameRender.Instance.enableMainLight = false;
	}
}
