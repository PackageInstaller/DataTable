using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;
using XLua;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldProxy
{
	public class WorldProxyLogicUpdateContex
	{
		public enum EProgress
		{
			BEGIN = 0,
			em_m_worldManager_LogicUpdate = BEGIN,
			em_m_uiManager_Update = 1,
			em_m_cameraManager_ToUpdate = 2,
			em_MonoUpdate = 3,
			FINISH = 4
		}

		public int lastBeginFrame;

		public int curBeginFrame;

		public EProgress progress;

		private static bool _IsRingUpdateAble(EProgress _progress)
		{
			bool result = false;
			if (_progress == EProgress.BEGIN)
			{
				result = true;
			}
			return result;
		}

		public bool CheckCurProgressRingUpdate()
		{
			if (lastBeginFrame != 0 && lastBeginFrame == curBeginFrame)
			{
				return _IsRingUpdateAble(progress);
			}
			return true;
		}
	}

	protected static WorldProxy p_instance;

	private WorldManager m_worldManager;

	private CameraManager m_cameraManager;

	private UIManager m_uiManager;

	private InputManager m_inputManager;

	public readonly WorldProxyLogicUpdateContex logicUpdateContex = new WorldProxyLogicUpdateContex();

	private bool isInGame { get; set; }

	public static bool _isInGame => p_instance?.isInGame ?? false;

	public bool AllModuleInited { get; private set; }

	public static WorldProxy GetInstance()
	{
		if (p_instance != null)
		{
			return p_instance;
		}
		p_instance = new WorldProxy();
		p_instance.AllModuleInited = false;
		return p_instance;
	}

	public void Ctor()
	{
		isInGame = true;
		m_uiManager = Singleton<UIManager>.GetInstance();
		m_worldManager = Singleton<WorldManager>.GetInstance();
		m_cameraManager = SingletonMono<CameraManager>.GetInstance("[Main Camera]");
		m_cameraManager.Initialize();
		m_inputManager = InputManager.GetSelfInstance();
		m_worldManager.Ctor();
		m_uiManager.Ctor();
	}

	public void Initialize()
	{
		if (!AllModuleInited)
		{
			ExternalManager.loadAssetByteAsyncHandler = OnLoadAssetBytes;
			ExternalManager.LoadAssetByteByteSyncHandler = OnLoadAssetSyncHandler;
			ExternalManager.loadAssetByteTaskHandler = OnLoadAssetBytesTask;
			ExternalManager.loadAssetAsyncHandler = OnLoadAssetAsync;
			ExternalManager.loadAssetSyncHandler = OnLoadAssetSync;
			ExternalManager.loadAssetAsyncHandlerNew = OnLoadAssetAsyncNew;
			ExternalManager.loadAssetSyncHandlerNew = OnLoadAssetSyncNew;
			m_worldManager.Initialize();
			m_uiManager.Initialize();
			UpdateSource.AddFixedUpdateEventHandler(OnFixedUpdate, "WorldProxy.FixedUpdate");
			UpdateSource.AddIndependentUpdate(OnUpdate, "WorldProxy.Update");
			LogicUpdateCtrl.Instance.AddLogicUpdate(OnLogicUpdate, canRepeatInFrame: true);
			UpdateSource.AddIndependentLateUpdate(OnLateUpdate, "WorldProxy.LateUpdate");
			Start();
			AllModuleInited = true;
		}
	}

	private void Start()
	{
		UpdateSource.EnableLateFixedUpdate(enable: true);
		m_uiManager.Start();
		UpdateSource.lateFixedUpdateEventHandler += OnLateFixedUpdate;
		m_worldManager.Start();
		m_cameraManager.InitCameraConfig();
	}

	public void EnterGame()
	{
		try
		{
			m_uiManager.EnterGame();
			m_cameraManager.EnterGame();
			m_worldManager.EnterGame();
			m_inputManager.EnterGame();
			ServiceProxy.Instance.InitService();
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.ToString());
		}
	}

	public void ExitGame()
	{
		m_uiManager.ExitGame();
		ServiceProxy.Instance.Dispose();
		m_worldManager.ExitGame();
		m_cameraManager.ExitGame();
		m_inputManager.ExitGame();
		VolumeProfileManager.Release();
	}

	private void OnUpdate()
	{
		if (AllModuleInited)
		{
			m_worldManager.Update();
			SingletonMono<InputManager>.Instance.InputUpdate();
			MonoUpdateEveryFrame();
		}
	}

	private bool _OnLogicUpdate(UpdateMonitor monitor)
	{
		if (!AllModuleInited)
		{
			return true;
		}
		logicUpdateContex.lastBeginFrame = logicUpdateContex.curBeginFrame;
		logicUpdateContex.curBeginFrame = Time.frameCount;
		if (logicUpdateContex.progress == WorldProxyLogicUpdateContex.EProgress.BEGIN)
		{
			if (!logicUpdateContex.CheckCurProgressRingUpdate())
			{
				return false;
			}
			WorldManager.LogicUpdateResult logicUpdateResult = m_worldManager.LogicUpdate(new WorldManager.LogicUpdateRequest
			{
				availableTicks = monitor.ExecutableTicks,
				logicFramerateEnabled = monitor.logicFramerateEnabled,
				logicFramerateActiveRound = monitor.logicFramerateActiveRound,
				logicFramerateWaitingCompletionCredit = monitor.logicFramerateWaitingCompletionCredit
			});
			monitor.logicFramerateRoundFinished = logicUpdateResult.roundFinished;
			monitor.logicFramerateRoundCostTicks = logicUpdateResult.roundCostTicks;
			if (logicUpdateResult.sliceState != WorldManager.LogicUpdateSliceState.Completed)
			{
				return false;
			}
			logicUpdateContex.progress++;
		}
		if (logicUpdateContex.progress == WorldProxyLogicUpdateContex.EProgress.em_m_uiManager_Update)
		{
			if (!logicUpdateContex.CheckCurProgressRingUpdate())
			{
				return false;
			}
			m_uiManager?.Update();
			logicUpdateContex.progress++;
		}
		if (logicUpdateContex.progress == WorldProxyLogicUpdateContex.EProgress.em_m_cameraManager_ToUpdate)
		{
			if (!logicUpdateContex.CheckCurProgressRingUpdate())
			{
				return false;
			}
			using (new ProfilerScopeName("m_cameraManager"))
			{
				m_cameraManager.ToUpdate();
			}
			logicUpdateContex.progress++;
		}
		if (logicUpdateContex.progress == WorldProxyLogicUpdateContex.EProgress.em_MonoUpdate)
		{
			if (!logicUpdateContex.CheckCurProgressRingUpdate())
			{
				return false;
			}
			MonoUpdate();
			logicUpdateContex.progress++;
		}
		logicUpdateContex.progress = WorldProxyLogicUpdateContex.EProgress.BEGIN;
		return true;
	}

	private void OnLogicUpdate(UpdateMonitor monitor)
	{
		if (AllModuleInited)
		{
			monitor.complete = _OnLogicUpdate(monitor);
		}
	}

	private void MonoUpdate()
	{
		if (AllModuleInited)
		{
			m_worldManager.MonoUpdate();
		}
	}

	private void MonoUpdateEveryFrame()
	{
		if (AllModuleInited)
		{
			m_uiManager.MonoUpdate();
		}
	}

	private void OnFixedUpdate()
	{
		if (AllModuleInited)
		{
			m_worldManager.FixedUpdate();
		}
	}

	private void OnLateFixedUpdate()
	{
		if (AllModuleInited)
		{
			m_worldManager.LateFixedUpdate();
		}
	}

	private void OnLateUpdate()
	{
		if (AllModuleInited)
		{
			m_worldManager.LateUpdate();
			m_cameraManager.ToLateUpdate();
		}
	}

	[BlackList]
	public void Reset()
	{
		m_worldManager.Reset();
		m_uiManager.Reset();
	}

	[BlackList]
	public void Dispose()
	{
		if (AllModuleInited)
		{
			AllModuleInited = false;
			UpdateSource.RemoveFixedUpdateEventHandler(OnFixedUpdate);
			UpdateSource.RemoveIndependentUpdate(OnUpdate);
			UpdateSource.RemoveIndependentLateUpdate(OnLateUpdate);
			UpdateSource.lateFixedUpdateEventHandler -= OnLateFixedUpdate;
			if (LogicUpdateCtrl.IsCreated)
			{
				LogicUpdateCtrl.Instance.RemoveLogicUpdate(OnLogicUpdate);
			}
		}
		m_uiManager.Dispose();
		m_worldManager.Dispose();
		p_instance = null;
	}

	public void Pause(object o = null)
	{
		m_worldManager.Pause();
	}

	public void Resume(object o = null)
	{
		m_worldManager.Resume();
	}

	public void RegisterMonoLateUpdate<T>(Action<float> updateAction) where T : MonoBehaviour
	{
		m_worldManager?.RegisterMonoLateUpdate<T>(updateAction);
	}

	public void DeregisterMonoLateUpdate<T>(Action<float> updateAction) where T : MonoBehaviour
	{
		m_worldManager?.DeregisterMonoLateUpdate<T>(updateAction);
	}

	public void RegisterMonoLateUpdateEveryFrame<T>(Action<float> updateAction) where T : MonoBehaviour
	{
		m_worldManager?.RegisterMonoLateUpdateEveryFrame<T>(updateAction);
	}

	public void DeregisterMonoLateUpdateEveryFrame<T>(Action<float> updateAction) where T : MonoBehaviour
	{
		m_worldManager?.DeregisterMonoLateUpdateEveryFrame<T>(updateAction);
	}

	public void ChangeUpdateInterval()
	{
		m_worldManager?.ChangeUpdateInterval();
	}

	public static bool IsInitDone()
	{
		if (p_instance == null)
		{
			return false;
		}
		return true;
	}

	private byte[] OnLoadAssetSyncHandler(string path)
	{
		return OnLoadAssetBytesTask(path);
	}

	private AssetOperation OnLoadAssetBytes(string path, Action<byte[]> handler)
	{
		AssetOperation result = AssetManager.Instance.LoadAssetSync<TextAsset>(path, EAssetOperationModule.World);
		if (!result.IsValid && Macro.log)
		{
			Debug.LogError("load lua failed:" + path);
		}
		handler(result.GetAsset<TextAsset>().bytes);
		return result;
	}

	private byte[] OnLoadAssetBytesTask(string path)
	{
		return LoadBytesSync(path);
	}

	private byte[] LoadBytesSync(string key)
	{
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<TextAsset>(key, EAssetOperationModule.World);
		if (!assetOperation.Success && Macro.log)
		{
			Debug.LogError("load lua failed:" + key);
		}
		byte[] bytes = assetOperation.GetAsset<TextAsset>().bytes;
		assetOperation.Dispose();
		return bytes;
	}

	private AssetOperation OnLoadAssetAsyncNew(string path, Action<UnityEngine.Object, AssetOperation> callback, LoadPriority priority = LoadPriority.Low)
	{
		if (callback != null)
		{
			return AssetManager.Instance.LoadAssetAsync<UnityEngine.Object>(path, EAssetOperationModule.Battle, (AssetOperation handle) =>
			{
				if (handle.Success)
				{
					callback(handle.GetAsset<UnityEngine.Object>(), handle);
				}
				else
				{
					callback(null, handle);
				}
			}, priority);
		}
		return AssetManager.Instance.LoadAssetAsync<UnityEngine.Object>(path, EAssetOperationModule.Battle, null, priority);
	}

	private AssetOperation OnLoadAssetSyncNew(string path, Action<UnityEngine.Object, AssetOperation> callback, LoadPriority priority = LoadPriority.Low)
	{
		_ = Macro.log;
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<UnityEngine.Object>(path, EAssetOperationModule.Battle);
		if (!assetOperation.Success && Macro.log)
		{
			Debug.LogError("load object failed:" + path);
		}
		callback?.Invoke(assetOperation.GetAsset<UnityEngine.Object>(), assetOperation);
		return assetOperation;
	}

	private AssetOperation OnLoadAssetAsync(string path, Action<UnityEngine.Object, AssetOperation> callback)
	{
		return AssetManager.Instance.LoadAssetAsync<UnityEngine.Object>(path, EAssetOperationModule.World, (AssetOperation o) =>
		{
			if (o.Success)
			{
				callback(o.GetAsset<UnityEngine.Object>(), o);
			}
			else
			{
				callback(null, o);
			}
		});
	}

	private AssetOperation OnLoadAssetSync(string path, Action<UnityEngine.Object, AssetOperation> callback)
	{
		_ = Macro.log;
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<UnityEngine.Object>(path, EAssetOperationModule.World);
		if (assetOperation.GetAsset<UnityEngine.Object>() == null && Macro.log)
		{
			Debug.LogError("load object failed:" + path);
		}
		callback?.Invoke(assetOperation.GetAsset<UnityEngine.Object>(), assetOperation);
		return assetOperation;
	}
}
