using AK.Wwise;
using Azur.Gameplay.Core.GameCoroutine;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Managers.WorldScene.Streaming;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens;

public class DialoguePreviewStart : MonoBehaviour
{
	public bool openOnGUI;

	public bool openOnGizmos;

	public string luaMainFile = "modules.dialogue.preview.previewMain";

	public bool openLuaDebug;

	private LuaManager m_luaManager;

	private CameraManager m_cameraManager;

	private DeviceGradingManager m_deviceGradingManager;

	private TriggerManager m_triggerManager;

	private CoroutineManager m_coroutineManager;

	private AudioManager m_audioManager;

	private WorldSceneManager m_worldSceneManager;

	private WorldSceneSoundManager m_worldSceneSoundManager;

	private WorldProxy m_worldProxy;

	private void Awake()
	{
		FrameworkEntry.Initialize(transform);
		m_triggerManager = Singleton<TriggerManager>.GetInstance();
		m_coroutineManager = CoroutineManager.CreateInstance();
		m_audioManager = AudioManager.CreateInstance();
		m_worldSceneManager = Singleton<WorldSceneManager>.GetInstance();
		m_worldSceneSoundManager = Singleton<WorldSceneSoundManager>.GetInstance();
	}

	private void Start()
	{
		Screen.sleepTimeout = -1;
		QualitySettings.vSyncCount = 0;
		WorldSceneManager.SetFrameRate(60);
		Application.runInBackground = true;
		m_coroutineManager.Initialize(gameObject);
		m_cameraManager = SingletonMono<CameraManager>.GetInstance("[Main Camera]");
		m_deviceGradingManager = Singleton<DeviceGradingManager>.GetInstance();
		m_luaManager = Singleton<LuaManager>.GetInstance();
		UIBinding.Register();
		OnUpdateComplete();
	}

	private void OnUpdate()
	{
		m_cameraManager?.ToUpdate();
		m_luaManager.Update();
	}

	private void OnLateUpdate()
	{
		m_cameraManager?.ToLateUpdate();
		m_luaManager.LateUpdate();
	}

	private void OnDestroy()
	{
		m_luaManager?.Dispose();
		m_deviceGradingManager?.Dispose();
		m_worldSceneManager?.Dispose();
	}

	private void OnDrawGizmos()
	{
		if (m_worldSceneManager != null)
		{
			m_worldSceneManager.OnDrawGizmos();
		}
	}

	private void OnApplicationFocus(bool focus)
	{
	}

	private void OnApplicationPause(bool pause)
	{
	}

	private void OnUpdateComplete()
	{
		m_deviceGradingManager.Initialize();
		m_cameraManager.Initialize();
		m_cameraManager.InitCameraConfig();
		m_worldProxy = WorldProxy.GetInstance();
		m_worldProxy.Ctor();
		m_worldProxy.Initialize();
		m_luaManager.Initialize(new LuaManager.MyOptions
		{
			initializedHandler = () =>
			{
				m_luaManager.Start(luaMainFile, openLuaDebug);
				UpdateSource.AddUpdateEventHandler(OnUpdate, "DialoguePreviewStart.OnUpdate");
				UpdateSource.AddLateUpdateEventHandler(OnLateUpdate, "DialoguePreviewStart.OnLateUpdate");
			}
		});
	}
}
