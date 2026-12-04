using CSnap.Core;
using CSnap.Performance;
using Main.Client;
using UnityEngine;
using UnityEngine.Profiling;
using XInputTouch;

namespace CSnap.Client;

public class GameEntry : MonoBehaviour
{
	private bool _initedCameraUtil;

	private int _lastScreenWidth;

	private int _lastScreenHeight;

	private ScreenOrientation _lastScreenOrientation;

	private void Awake()
	{
		_initedCameraUtil = false;
		Object.DontDestroyOnLoad(gameObject);
		Init();
	}

	private void Start()
	{
		StartGame();
	}

	private void Init()
	{
		Application.runInBackground = true;
		Application.targetFrameRate = 60;
		Application.lowMemory += OnLowMemory;
		Profiler.maxUsedMemory *= 2;
		gameObject.AddComponent<XInputTouchManager>();
	}

	private void Update()
	{
		XSingleton<UnityThread>.Instance.Update();
		XSingleton<CSnapLogInstance>.Instance.Update();
	}

	private void StartGame()
	{
		Debug.Log("===============StartGame===============");
		StartupAllSingleton();
		GameStateAdapter.Init();
		GameStateAdapter.SetInBattleState(isInBattle: false);
		Object.DontDestroyOnLoad(AssetFacade4Lobby.InstantiateGameObject("MainCamera"));
		GameObject.Find("Camera")?.SetActive(value: false);
		QualityManager.StartUp();
		Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_Prepare>();
	}

	private void OnApplicationPause(bool pause)
	{
	}

	private void OnApplicationFocus(bool focus)
	{
	}

	private void OnApplicationQuit()
	{
		UIUtils.OnShutDown();
		LocalizationManager.Instance.ShutDown();
		NetManager.Instance.ShutDown();
	}

	private static void StartupAllSingleton()
	{
		AudioManager.Instance.StartUp();
		XSingleton<UnityThread>.Instance.Startup();
		NetManager.Instance.Startup();
		CSnap.Core.MonoSingleton<HeartBeat>.Instance.Startup();
		CSnap.Core.MonoSingleton<ConditionManager>.Instance.Startup();
		CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.Startup();
		PreloadManager.StartUp();
	}

	private static void DisposeAllSingleton()
	{
		XSingleton<UnityThread>.Instance.Dispose();
	}

	private void OnLowMemory()
	{
		Debug.LogWarning("[GameCore]OnLowMemory: Memory is low!");
	}

	private void OnDestroy()
	{
		Application.lowMemory -= OnLowMemory;
		DisposeAllSingleton();
	}
}
