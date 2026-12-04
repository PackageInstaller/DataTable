#define LOG_PUBLISH
#define LOG_WARNING
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.Performance;
using CSnap.Server;
using CSnap.UIFramework;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using Main.Client;
using ProtoCsmsg;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.SceneManagement;
using cfg.client;

namespace CSnap.Client;

public class UIViewManager : CSnap.Core.MonoSingleton<UIViewManager>
{
	public struct RecordFPSData
	{
		public float lowestFPS;

		public float hightestFPS;

		public float averageFPS;

		public float fpsDropTime;
	}

	private World _world;

	private const float _updateInterval = 1f;

	private float _fps;

	private int _frames;

	private float _accumulator;

	private float _timeLeft;

	private bool _recordFPS;

	private List<float> _fpsList;

	private long _maxMemory;

	private float _maxCPU;

	private float _fpsDropTime;

	private int _fpsDropDetectedCount = 3;

	private bool _fpsDropDetected;

	private UIFrame uiFrame;

	private float m_ScaleFactor = 1f;

	public Vector2 DefaultScreenSize = new Vector2(1920f, 1080f);

	private List<BroadcastParamData> m_listLoadingCacheData = new List<BroadcastParamData>();

	private readonly HudStateMask m_HudStateMask = new HudStateMask();

	private bool IsActived;

	private List<IHudStateMaskInterface>[] m_HudStateToControllerArray = new List<IHudStateMaskInterface>[10];

	public string CurrentCrosshair = string.Empty;

	private bool m_IsInWeaponCharge;

	private bool m_IsInMixFireAim;

	private bool m_IsInSkillPrepare;

	private Coroutine _ShowReloadUIEnumerator;

	private Coroutine _HideReloadUIEnumerator;

	public Dictionary<string, ShowHideReason> needHidePanelReasonDict = new Dictionary<string, ShowHideReason>();

	public GameObject GuideMask_Go;

	public bool Guidemask_allowOtherEvent;

	public bool IsWorldValid
	{
		get
		{
			if (_world != null)
			{
				return _world.WorldState == EWorldState.Running;
			}
			return false;
		}
	}

	public int FPS => (int)_fps;

	public float MaxMemory => _maxMemory / 1000000;

	public Action<IUIScreenController> ScreenOpenEvent { get; set; }

	public Action<IUIScreenController> ScreenCloseEvent { get; set; }

	public UIFrame UIFrame => uiFrame;

	public bool IsAllPanelOpen { get; private set; }

	public bool IsUIManagerInit { get; set; }

	public bool IsInWeaponCharge => m_IsInWeaponCharge;

	public bool IsInMixFireAim => m_IsInMixFireAim;

	public bool IsInSkillPrepare => m_IsInSkillPrepare;

	public event Action<World> OnWorldChanged;

	public event Action<World> OnWorldResetChanged;

	public void SetWorld(World world)
	{
		if (world == null)
		{
			Log.Error("[World][UI]:world is null ------------");
			return;
		}
		Log.Publish($"[UIViewManager] SetWorld Hash:{world.GetHashCode()}");
		_world = world;
		if (_world != null && _world.GetSingletonComponent<ReplicatedSessionComponent>().IsLoadOver)
		{
			OnECSWorldCompleted(isInited: true);
		}
		OnWorldChanged?.Invoke(world);
	}

	public void ReleaseBattleWorldAndShutDown()
	{
		uiFrame.OnUIBattleShutDown();
		_world = null;
		Log.Publish("[UIViewManager] ReleaseWorld null ");
	}

	public void SetIsInBattle()
	{
	}

	public void SetIsOutOfInBattle()
	{
	}

	public void OnECSWorldCompleted(bool isInited)
	{
		uiFrame.OnECSWorldCompleted(isInited);
		Log.Publish($"[UIViewManager] OnECSWorldCompleted set isInited = {isInited} ");
	}

	public void OnBattleUIDisconnect()
	{
		uiFrame.OnBattleUIDisconnect();
		OnECSWorldCompleted(isInited: false);
		Log.Publish("[UIViewManager] OnBattleUIDisconnect ");
	}

	public void OnBattleUIReconnectSuccess()
	{
		uiFrame.OnBattleUIReconnectSuccess();
		if (_world != null && _world.GetSingletonComponent<ReplicatedSessionComponent>().IsLoadOver)
		{
			OnECSWorldCompleted(isInited: true);
		}
		Log.Publish("[UIViewManager] OnBattleUIReconnectSuccess ");
	}

	public void OnBattleUIConnected()
	{
		uiFrame.OnBattleUIConnected();
		if (_world != null && _world.GetSingletonComponent<ReplicatedSessionComponent>().IsLoadOver)
		{
			OnECSWorldCompleted(isInited: true);
		}
		Log.Publish("[UIViewManager] OnBattleUIConnected ");
	}

	public void ResetWorld(World world)
	{
		if (world != null)
		{
			Log.Publish($"[UIViewManager] SetWorld Hash:{world.GetHashCode()}");
			OnWorldResetChanged?.Invoke(world);
			_world = world;
		}
	}

	public World GetWorld()
	{
		if (_world != null && _world.WorldState != EWorldState.Running)
		{
			Log.Warning($"[UIViewManager]GetWorld and worldState not equal Running. Return NULL. State:{_world.WorldState}");
			return null;
		}
		return _world;
	}

	protected void OnBattleScreenRegister(IHUDUpdateWithWorld screen)
	{
		screen.Add2ECSInited();
	}

	protected void OnBattleScreenUnRegister(IHUDUpdateWithWorld screen)
	{
		screen.Remove2ECSInited();
	}

	public IMessageSystem GetMessageService()
	{
		return GetWorld()?.GetService<IMessageSystem>("MessageService");
	}

	public PoolService GetPoolService()
	{
		return GetWorld()?.GetService<IService>("NewPoolService") as PoolService;
	}

	public IPbConfigService GetPbConfigService()
	{
		return GetWorld()?.GetService<IPbConfigService>(EServiceType.PbConfig);
	}

	public void SendSurrendMsg(EGameSurrenderValueEnum eValue)
	{
		ReliableEventUtil.ClientSendReliableEvent(GetWorld(), new C2SSurrenderVoteReliableMsg
		{
			VoteValue = eValue
		});
	}

	private void Update()
	{
		UpdateFPS(Time.unscaledDeltaTime);
	}

	public void UpdateFPS(float delta)
	{
		_frames++;
		_accumulator += delta;
		_timeLeft -= delta;
		while (_timeLeft <= 0f)
		{
			_fps = ((_accumulator > 0f) ? ((float)_frames / _accumulator) : 0f);
			_frames = 0;
			_accumulator = 0f;
			_timeLeft++;
			if (_recordFPS)
			{
				GetThinkingAnalyticsData(delta);
			}
		}
	}

	public void GetThinkingAnalyticsData(float delta)
	{
		_fpsList.Add(_fps);
		long totalAllocatedMemoryLong = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong();
		if (totalAllocatedMemoryLong > _maxMemory)
		{
			_maxMemory = totalAllocatedMemoryLong;
		}
		if (_fps < _fpsList.Last())
		{
			_fpsDropDetectedCount--;
			_fpsDropDetected = _fpsDropDetectedCount <= 0;
		}
		else if (_fpsDropDetected)
		{
			_fpsDropDetectedCount++;
			_fpsDropDetected = _fpsDropDetectedCount < 3;
		}
		else
		{
			_fpsDropDetectedCount = 3;
		}
		if (_fpsDropDetected)
		{
			_fpsDropTime += delta;
		}
	}

	protected override void Init()
	{
		GameObject gameObject = GameObject.Find("EventSystem_Launch");
		if (gameObject != null)
		{
			UnityEngine.Object.DestroyImmediate(gameObject);
		}
		UIRoot uIRoot = AssetFacadeAdapter.InstantiateGameObject("UIRoot")?.GetComponent<UIRoot>();
		if (uIRoot != null)
		{
			uiFrame = uIRoot.CreateUIFrameByUISettings();
		}
		else
		{
			CSnapLogInstance.Error("defaultUISettings is null ,find and load default ui frame");
			UIRoot uIRoot2 = AssetFacadeAdapter.InstantiateGameObject("UIFrame")?.GetComponent<UIRoot>();
			if (uIRoot2 != null)
			{
				uiFrame = uIRoot2.GetComponent<UIFrame>();
			}
		}
		if (uiFrame != null)
		{
			UnityEngine.Object.DontDestroyOnLoad(uiFrame.gameObject);
			uiFrame.AddWindowHistoryEmpty(ReturnToLobbyMain);
		}
		Signals.Get<InGameAllPanelOpenSignal>().AddListener(OnAllPanelOpen);
		Signals.Get<InGameAllPanelCloseSignal>().AddListener(OnAllPanelClose);
		MainCamera.inst.UICamera = GetUICamera();
		SceneManager.sceneLoaded += SceneLoaded;
		AddUICamera();
		CSnap.Core.MonoSingleton<FullScreenWindowController>.Instance.Startup();
	}

	protected override void Dispose()
	{
		ScreenOpenEvent = null;
		ScreenCloseEvent = null;
		Signals.Get<InGameAllPanelOpenSignal>().RemoveListener(OnAllPanelOpen);
		Signals.Get<InGameAllPanelCloseSignal>().RemoveListener(OnAllPanelClose);
	}

	public void RegisterScreen(string screenIds)
	{
		IUIScreenController iUIScreenController = null;
		if (!uiFrame.IsScreenRegistered(screenIds))
		{
			GameObject gameObject = AssetFacadeAdapter.InstantiateGameObject(screenIds, transform);
			_ = gameObject == null;
			gameObject.name = screenIds;
			iUIScreenController = gameObject.GetComponent<IUIScreenController>();
			if (iUIScreenController != null)
			{
				iUIScreenController.UiFrame = uiFrame;
				IUIScreenController iUIScreenController2 = iUIScreenController;
				iUIScreenController2.OnBattleScreenRegister = (Action<IHUDUpdateWithWorld>)Delegate.Combine(iUIScreenController2.OnBattleScreenRegister, new Action<IHUDUpdateWithWorld>(OnBattleScreenRegister));
				IUIScreenController iUIScreenController3 = iUIScreenController;
				iUIScreenController3.OnBattleScreenUnRegister = (Action<IHUDUpdateWithWorld>)Delegate.Combine(iUIScreenController3.OnBattleScreenUnRegister, new Action<IHUDUpdateWithWorld>(OnBattleScreenUnRegister));
				IUIScreenController iUIScreenController4 = iUIScreenController;
				iUIScreenController4.OutTransitionFinished = (Action<IUIScreenController>)Delegate.Combine(iUIScreenController4.OutTransitionFinished, new Action<IUIScreenController>(OnScreenClose));
				IUIScreenController iUIScreenController5 = iUIScreenController;
				iUIScreenController5.InTransitionFinished = (Action<IUIScreenController>)Delegate.Combine(iUIScreenController5.InTransitionFinished, new Action<IUIScreenController>(OnScreenOpen));
				IUIScreenController iUIScreenController6 = iUIScreenController;
				iUIScreenController6.InTransitionBegin = (Action<IUIScreenController>)Delegate.Combine(iUIScreenController6.InTransitionBegin, new Action<IUIScreenController>(OnScreenBeginOpen));
				IUIScreenController iUIScreenController7 = iUIScreenController;
				iUIScreenController7.OutTransitionBegin = (Action<IUIScreenController>)Delegate.Combine(iUIScreenController7.OutTransitionBegin, new Action<IUIScreenController>(OnScreenBeginClose));
				iUIScreenController.EventOnShow += OnScreenShow;
				iUIScreenController.EventOnHide += OnScreenHide;
				uiFrame.RegisterScreen(screenIds, iUIScreenController);
				uiFrame.ReparentScreenToCache(iUIScreenController, gameObject.transform);
			}
		}
	}

	public IUIScreenController OpenScreen<T>(string screenIds, T param, string parentIds = null, bool isImmediate = false) where T : IParameterData
	{
		IUIScreenController ctl = null;
		if (!uiFrame.IsScreenRegistered(screenIds))
		{
			GameObject gameObject = AssetFacadeAdapter.InstantiateGameObject(screenIds, transform);
			if (gameObject == null)
			{
				return null;
			}
			gameObject.name = screenIds;
			ctl = gameObject.GetComponent<IUIScreenController>();
			if (ctl != null)
			{
				ctl.UiFrame = uiFrame;
				IUIScreenController iUIScreenController = ctl;
				iUIScreenController.OnBattleScreenRegister = (Action<IHUDUpdateWithWorld>)Delegate.Combine(iUIScreenController.OnBattleScreenRegister, new Action<IHUDUpdateWithWorld>(OnBattleScreenRegister));
				IUIScreenController iUIScreenController2 = ctl;
				iUIScreenController2.OnBattleScreenUnRegister = (Action<IHUDUpdateWithWorld>)Delegate.Combine(iUIScreenController2.OnBattleScreenUnRegister, new Action<IHUDUpdateWithWorld>(OnBattleScreenUnRegister));
				IUIScreenController iUIScreenController3 = ctl;
				iUIScreenController3.OutTransitionFinished = (Action<IUIScreenController>)Delegate.Combine(iUIScreenController3.OutTransitionFinished, new Action<IUIScreenController>(OnScreenClose));
				IUIScreenController iUIScreenController4 = ctl;
				iUIScreenController4.InTransitionFinished = (Action<IUIScreenController>)Delegate.Combine(iUIScreenController4.InTransitionFinished, new Action<IUIScreenController>(OnScreenOpen));
				IUIScreenController iUIScreenController5 = ctl;
				iUIScreenController5.InTransitionBegin = (Action<IUIScreenController>)Delegate.Combine(iUIScreenController5.InTransitionBegin, new Action<IUIScreenController>(OnScreenBeginOpen));
				IUIScreenController iUIScreenController6 = ctl;
				iUIScreenController6.OutTransitionBegin = (Action<IUIScreenController>)Delegate.Combine(iUIScreenController6.OutTransitionBegin, new Action<IUIScreenController>(OnScreenBeginClose));
				ctl.EventOnShow += OnScreenShow;
				ctl.EventOnHide += OnScreenHide;
				uiFrame.RegisterScreen(screenIds, ctl);
			}
		}
		else
		{
			uiFrame.GetRegisteredScreen(screenIds, out ctl);
		}
		uiFrame.OpenScreen(screenIds, param, parentIds, isImmediate);
		return ctl;
	}

	public IUIScreenController OpenScreen(string screenIds, string parentIds = null, bool isImmediate = false)
	{
		IUIScreenController ctl = null;
		if (!uiFrame.IsScreenRegistered(screenIds))
		{
			GameObject gameObject = AssetFacadeAdapter.InstantiateGameObject(screenIds, uiFrame.CacheTrans);
			if (gameObject == null)
			{
				return null;
			}
			gameObject.name = screenIds;
			ctl = gameObject.GetComponent<IUIScreenController>();
			if (ctl != null)
			{
				ctl.UiFrame = uiFrame;
				IUIScreenController iUIScreenController = ctl;
				iUIScreenController.OnBattleScreenRegister = (Action<IHUDUpdateWithWorld>)Delegate.Combine(iUIScreenController.OnBattleScreenRegister, new Action<IHUDUpdateWithWorld>(OnBattleScreenRegister));
				IUIScreenController iUIScreenController2 = ctl;
				iUIScreenController2.OnBattleScreenUnRegister = (Action<IHUDUpdateWithWorld>)Delegate.Combine(iUIScreenController2.OnBattleScreenUnRegister, new Action<IHUDUpdateWithWorld>(OnBattleScreenUnRegister));
				IUIScreenController iUIScreenController3 = ctl;
				iUIScreenController3.OutTransitionFinished = (Action<IUIScreenController>)Delegate.Combine(iUIScreenController3.OutTransitionFinished, new Action<IUIScreenController>(OnScreenClose));
				IUIScreenController iUIScreenController4 = ctl;
				iUIScreenController4.InTransitionFinished = (Action<IUIScreenController>)Delegate.Combine(iUIScreenController4.InTransitionFinished, new Action<IUIScreenController>(OnScreenOpen));
				IUIScreenController iUIScreenController5 = ctl;
				iUIScreenController5.InTransitionBegin = (Action<IUIScreenController>)Delegate.Combine(iUIScreenController5.InTransitionBegin, new Action<IUIScreenController>(OnScreenBeginOpen));
				IUIScreenController iUIScreenController6 = ctl;
				iUIScreenController6.OutTransitionBegin = (Action<IUIScreenController>)Delegate.Combine(iUIScreenController6.OutTransitionBegin, new Action<IUIScreenController>(OnScreenBeginClose));
				ctl.EventOnShow += OnScreenShow;
				ctl.EventOnHide += OnScreenHide;
				uiFrame.RegisterScreen(screenIds, ctl);
			}
		}
		else
		{
			uiFrame.GetRegisteredScreen(screenIds, out ctl);
		}
		uiFrame.OpenScreen(screenIds, parentIds, isImmediate);
		return ctl;
	}

	private void OnScreenOpen(IUIScreenController screen)
	{
		Signals.Get<OpenWindowOrPanelSignal>().Dispatch(screen.ScreenId);
		ScreenOpenEvent?.Invoke(screen);
	}

	private void OnScreenClose(IUIScreenController screen)
	{
		Signals.Get<CloseWindowOrPanelSignal>().Dispatch(screen.ScreenId);
	}

	private void OnScreenShow(string screenId)
	{
		Signals.Get<ShowWindowOrPanelSignal>().Dispatch(screenId);
	}

	private void OnScreenHide(string screenId)
	{
		Signals.Get<HideWindowOrPanelSignal>().Dispatch(screenId);
	}

	private void OnScreenBeginOpen(IUIScreenController screen)
	{
		Signals.Get<ScreenBeginOpenSignal>().Dispatch(screen.ScreenId);
	}

	private void OnScreenBeginClose(IUIScreenController screen)
	{
		Signals.Get<ScreenBeginCloseSignal>().Dispatch(screen.ScreenId);
		ScreenCloseEvent?.Invoke(screen);
	}

	public void CloseScreen(string screenIds)
	{
		if (uiFrame.IsScreenRegistered(screenIds))
		{
			uiFrame.CloseScreen(screenIds);
		}
	}

	public void SafeOpenScreen<T>(string screenId, T param, string parentId = null) where T : IParameterData
	{
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen(screenId))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen(screenId, param, parentId);
		}
	}

	public void SafeOpenScreen(string screenId, string parentId = null)
	{
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen(screenId))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen(screenId, parentId);
		}
	}

	public void SafeCloseScreen(string screenId)
	{
		if (CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen(screenId))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen(screenId);
		}
	}

	public void PreloadScreen(string screenId)
	{
		if (uiFrame.IsScreenRegistered(screenId))
		{
			return;
		}
		GameObject gameObject = AssetFacadeAdapter.InstantiateGameObject(screenId, transform);
		if (!(gameObject == null))
		{
			gameObject.name = screenId;
			IUIScreenController component = gameObject.GetComponent<IUIScreenController>();
			if (component != null)
			{
				component.UiFrame = uiFrame;
				component.OnBattleScreenRegister = (Action<IHUDUpdateWithWorld>)Delegate.Combine(component.OnBattleScreenRegister, new Action<IHUDUpdateWithWorld>(OnBattleScreenRegister));
				component.OnBattleScreenUnRegister = (Action<IHUDUpdateWithWorld>)Delegate.Combine(component.OnBattleScreenUnRegister, new Action<IHUDUpdateWithWorld>(OnBattleScreenUnRegister));
				uiFrame.RegisterScreen(screenId, component);
			}
			uiFrame.ReparentScreenToCache(component, gameObject.transform);
		}
	}

	public void CloseAll(bool animate = false, bool clearCache = false)
	{
		uiFrame.CloseAll(null, animate);
		if (clearCache)
		{
			ClearAllCache();
		}
	}

	public void CloseLayerPanel(PanelPriority layer, bool animate = false)
	{
		uiFrame.ClosePanelByLayer(layer, animate);
	}

	public void CloseAllFunctionPanels()
	{
		CloseLayerPanel(PanelPriority.None);
		CloseLayerPanel(PanelPriority.Prioritary);
		CloseLayerPanel(PanelPriority.Compulsion);
	}

	public void CloseAllPanel(string[] exceptions = null, bool animate = false)
	{
		uiFrame.CloseAllPanels(exceptions, animate);
	}

	public void CloseExcept(string[] exceptions = null, bool animate = false, bool clearCache = false)
	{
		Signals.Get<InGameTipsSignal>().Dispatch(E_INGAME_TIPS_TYPE.Clear);
		uiFrame.CloseAll(exceptions, animate);
		if (clearCache)
		{
			ClearAllCache();
		}
	}

	public void CloseAllScreenInGame(bool clearCache = false)
	{
		string[] exceptions = new string[4] { "LoadingPanelController", "LoadingBossPanelController", "MatchLoadingPanelController", "SystemMessageBoxPanelController" };
		Signals.Get<InGameTipsSignal>().Dispatch(E_INGAME_TIPS_TYPE.Clear);
		uiFrame.CloseAll(exceptions);
		if (clearCache)
		{
			ClearAllCache();
		}
	}

	public void CloseAllScreenOutGame(bool clearCache = false)
	{
		string[] exceptions = new string[7] { "LoadingPanelController", "LoadingBossPanelController", "MatchLoadingPanelController", "SystemMessageBoxPanelController", "WholeMaskPanelController", "BattleResultTipsPanelController", "BattleResultPanelController" };
		Signals.Get<InGameTipsSignal>().Dispatch(E_INGAME_TIPS_TYPE.Clear);
		uiFrame.CloseAll(exceptions);
		if (clearCache)
		{
			ClearAllCache();
		}
	}

	public void ClearAllCache()
	{
		uiFrame.ClearAllCache();
	}

	public bool IsUIScreenOpen(string screenId)
	{
		return uiFrame.IsScreenOpen(screenId);
	}

	public bool IsUIScreenShow(string screenId)
	{
		return uiFrame.IsScreenShow(screenId);
	}

	public bool IsUIScreenHide(string screenId)
	{
		return uiFrame.IsScreenHide(screenId);
	}

	public void HideLayerPanel(PanelPriority layer, bool animate = false)
	{
		uiFrame.HidePanelByLayer(layer);
	}

	public void ShowLayerPanel(PanelPriority layer, bool animate = false)
	{
		uiFrame.ShowPanelByLayer(layer);
	}

	public Transform FindUINodeByPath(string screenId, string path)
	{
		return uiFrame.FindUINodeByPath(screenId, path);
	}

	public void ShowScreen(string screenId)
	{
		uiFrame.ShowScreen(screenId);
	}

	public void HideScreen(string screenId)
	{
		uiFrame.HideScreen(screenId);
	}

	public void ShowAllScreen()
	{
		uiFrame.ShowAllScreen();
	}

	public void HideAllScreen()
	{
		uiFrame.HideAllScreen();
	}

	public void ShowAllPanel()
	{
		uiFrame.ShowAllPanel();
	}

	public void HideAllPanel()
	{
		uiFrame.HideAllPanel();
	}

	private void ReturnToLobbyMain()
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 3)
		{
			ReturnToLobbyMain(clearChildPanel: false);
		}
	}

	public void ReturnToLobbyMain(bool clearChildPanel)
	{
		uiFrame.CloseAllPanels(new string[6] { "MessageTipsPanelController", "GMPanelController", "LoadingPanelController", "LoadingBossPanelController", "SideTipsPanelController", "BattleResultPanelController" });
		if (!IsUIScreenOpen("LobbyMainWindowController"))
		{
			uiFrame.CloseAllWindows();
			OpenScreen("LobbyMainWindowController");
		}
		else
		{
			uiFrame.CloseAllPopWindows();
			if (clearChildPanel && uiFrame.GetRegisteredScreen("LobbyMainWindowController", out var ctl))
			{
				ctl.ClearAllChildPanel();
			}
			Signals.Get<RefreshLobbyStateSignal>().Dispatch();
		}
		if (!IsUIScreenOpen("MessageTipsPanelController"))
		{
			OpenScreen("MessageTipsPanelController");
		}
	}

	public void ClearWindowStack()
	{
		uiFrame.ClearWindowStack();
	}

	public bool GetRegisteredScreen(string screenId, out IUIScreenController ctl)
	{
		if (uiFrame.GetRegisteredScreen(screenId, out ctl))
		{
			return true;
		}
		return false;
	}

	public void ResetAllScreen()
	{
		uiFrame.ResetAllScreen();
	}

	private void AddUICamera()
	{
	}

	private void SceneLoaded(Scene scene, LoadSceneMode loadSceneMode)
	{
		AddUICamera();
	}

	public Camera GetUICamera()
	{
		if ((object)uiFrame == null)
		{
			return null;
		}
		return uiFrame.UICamera;
	}

	public float GetScaleFactor()
	{
		if (uiFrame != null)
		{
			return GetCanvas().scaleFactor;
		}
		return Mathf.Min((float)Screen.width / DefaultScreenSize.x, (float)Screen.height / DefaultScreenSize.y);
	}

	public Canvas GetCanvas()
	{
		return uiFrame.MainCanvas;
	}

	public void LockUITouch()
	{
		uiFrame.LockUITouch();
	}

	public void UnLockUITouch()
	{
		uiFrame.UnLockUITouch();
	}

	public void UnLockAllUITouch()
	{
		uiFrame.UnLockAllUITouch();
	}

	public void SetInGame(bool value)
	{
		uiFrame.SetInGame(value);
	}

	public void SwitchCacheScreensLanguage()
	{
		uiFrame.SwitchCacheScreensLanguage();
	}

	public void ShowErrorTips(int messageId)
	{
		if (messageId != 69)
		{
			cfg.client.ErrorCode errorCode = PbConfigManager.GetTables().TbErrorCode.Get(messageId);
			if (errorCode != null)
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)errorCode.Text.Value, out var value);
				string message = "<color=#E10000>" + value + "</color>";
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(message);
			}
		}
	}

	public void ShowMessageTips(string message, float duration = 0f)
	{
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("MessageTipsPanelController"))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("MessageTipsPanelController");
		}
		MessageTips arg = new MessageTips(message, string.Empty, duration);
		Signals.Get<ShowMessageTipsSignal>().Dispatch(arg);
	}

	public void ShowMessageTips(ulong messageId)
	{
		LocalizationManager.Instance.TryGetLanguage(messageId, out var value);
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(value);
	}

	public void ShowMessageTips(ulong messageId, params ulong[] ary)
	{
		LocalizationManager.Instance.TryGetLanguage(messageId, out var value);
		string[] array = new string[ary.Length];
		int i = 0;
		for (int num = ary.Length; i < num; i++)
		{
			LocalizationManager.Instance.TryGetLanguage(ary[i], out array[i]);
		}
		string format = value;
		object[] args = array;
		string message = string.Format(format, args);
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("MessageTipsPanelController"))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("MessageTipsPanelController");
		}
		MessageTips arg = new MessageTips(message, string.Empty, 0f);
		Signals.Get<ShowMessageTipsSignal>().Dispatch(arg);
	}

	public void ShowMessageTips(ulong messageId, params string[] ary)
	{
		LocalizationManager.Instance.TryGetLanguage(messageId, out var value);
		string message = string.Format(value, ary);
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("MessageTipsPanelController"))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("MessageTipsPanelController");
		}
		MessageTips arg = new MessageTips(message, string.Empty, 0f);
		Signals.Get<ShowMessageTipsSignal>().Dispatch(arg);
	}

	public void ShowMessageTips(RewardData rewardData, float duration = 0f)
	{
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("MessageTipsPanelController"))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("MessageTipsPanelController");
		}
		MessageTips arg = new MessageTips(rewardData, duration);
		Signals.Get<ShowMessageTipsSignal>().Dispatch(arg);
	}

	public void ShowRewardMessageTips(RewardData reward, float duration = 0f)
	{
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("MessageTipsPanelController"))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("MessageTipsPanelController");
		}
		MessageTips arg = new MessageTips(reward, duration);
		Signals.Get<ShowMessageTipsSignal>().Dispatch(arg);
	}

	public void ShowForceMessageTips(ulong messageId, bool isInQueue = true, int priority = 0, float duration = 0f)
	{
		LocalizationManager.Instance.TryGetLanguage(messageId, out var value);
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowForceMessageTips(value, isInQueue, priority, duration);
	}

	public void ShowForceMessageTips(string message, bool isInQueue = true, int priority = 0, float duration = 0f)
	{
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("MessageTipsPanelController"))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("MessageTipsPanelController");
		}
		MessageTips arg = new MessageTips(message, isInQueue, priority, duration);
		Signals.Get<ShowMessageTipsSignal>().Dispatch(arg);
	}

	public void ShowMessageTipsSignal_Marquee(string message, float duration = 0f)
	{
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("MessageTipsPanelController"))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("MessageTipsPanelController");
		}
		MessageTips arg = new MessageTips(message, duration);
		Signals.Get<ShowMessageTipsSignal>().Dispatch(arg);
	}

	public void ShowFunctionDescribe(int id)
	{
		InfoHintWindow infoHintWindow = PbConfigManager.GetTables().TbInfoHintWindow.Get(id);
		if (infoHintWindow != null)
		{
			if (infoHintWindow.Type == 1)
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("GuidePanelController");
				Signals.Get<InfoHintGuideSignal>().Dispatch(id);
			}
			else
			{
				OpenScreen("CommonFunctionDescribePanelController", new InfoHintParamData(id));
			}
		}
	}

	public bool ShowMessageBox(ulong messageid, ulong titleid, int type = 0, Action confirmCallBack = null, Action cancelCallBack = null, Action closeCallBack = null, Action<bool> toggleCallback = null, ulong toggleTipid = 0uL, int confirmTxt = 0, string toggleKey = "")
	{
		LocalizationManager.Instance.TryGetLanguage(messageid, out var value);
		LocalizationManager.Instance.TryGetLanguage(titleid, out var value2);
		string value3 = "";
		if (toggleTipid != 0L)
		{
			LocalizationManager.Instance.TryGetLanguage(toggleTipid, out value3);
		}
		return ShowMessageBox(value, value2, type, confirmCallBack, cancelCallBack, closeCallBack, toggleCallback, value3, confirmTxt, null, toggleKey);
	}

	public bool ShowMessageBox(string message, string title = "", int type = 0, Action confirmCallBack = null, Action cancelCallBack = null, Action closeCallBack = null, Action<bool> toggleCallback = null, string toggleTip = "", int confirmTxt = 0, List<RewardData> rewardList = null, string toggleKey = "")
	{
		if (type == 4 && string.IsNullOrEmpty(toggleTip))
		{
			LocalizationManager.Instance.TryGetLanguage(105uL, out toggleTip);
		}
		MessageBoxData messageBoxData = new MessageBoxData(type, title, message, confirmCallBack, cancelCallBack, closeCallBack, toggleTip, toggleCallback, confirmTxt, rewardList);
		messageBoxData.toggleKey = toggleKey;
		return ShowMessageBox(messageBoxData);
	}

	public bool ShowMessageBox(MessageBoxData messageBoxData)
	{
		if (!string.IsNullOrEmpty(messageBoxData.toggleKey) && PlayerPrefsManager.IsTodayNoTips(messageBoxData.toggleKey))
		{
			return false;
		}
		if (!IsUIScreenOpen("ConfirmPopupCommonPanelController"))
		{
			OpenScreen("ConfirmPopupCommonPanelController");
		}
		Signals.Get<ShowMessageBoxSignal>().Dispatch(messageBoxData);
		return true;
	}

	public void ShowSystemMessageBox(ulong messageid, ulong titleid, int type = 0, Action confirmCallBack = null, Action cancelCallBack = null)
	{
		LocalizationManager.Instance.TryGetLanguage(messageid, out var value);
		LocalizationManager.Instance.TryGetLanguage(titleid, out var value2);
		ShowSystemMessageBox(value, value2, type, confirmCallBack, cancelCallBack);
	}

	public void ShowSystemMessageBox(string message, string title, int type = 0, Action confirmCallBack = null, Action cancelCallBack = null)
	{
		if (!IsUIScreenOpen("SystemMessageBoxPanelController"))
		{
			OpenScreen("SystemMessageBoxPanelController");
		}
		Signals.Get<SystemMessageBoxSignal>().Dispatch(new MessageBoxData(type, title, message, confirmCallBack, cancelCallBack));
	}

	public void ShowUIMask()
	{
		if (!IsUIScreenOpen("UIMaskPanelController"))
		{
			OpenScreen("UIMaskPanelController");
		}
	}

	public void HideUIMask()
	{
		if (IsUIScreenOpen("UIMaskPanelController"))
		{
			CloseScreen("UIMaskPanelController");
		}
	}

	public void ShowScreenMask(WaitPanelType type)
	{
		if (!IsUIScreenOpen("WaitPanelController"))
		{
			WaitPanelParamData waitPanelParamData = new WaitPanelParamData(type);
			waitPanelParamData.type = type;
			OpenScreen("WaitPanelController", waitPanelParamData);
		}
	}

	public void HideScreenMask()
	{
		if (IsUIScreenOpen("WaitPanelController"))
		{
			CloseScreen("WaitPanelController");
		}
	}

	public void ShowReConnectPanelController(WaitPanelType type, WaitTriggerTypes triggerType, int customTime = 30)
	{
		if (IsUIScreenOpen("ReConnectPanelController"))
		{
			Signals.Get<ReConnectPanelSignal>().Dispatch((int)triggerType, arg2: false);
			return;
		}
		WaitPanelParamData waitPanelParamData = new WaitPanelParamData(type, triggerType);
		waitPanelParamData.type = type;
		waitPanelParamData.CountdownTime = customTime;
		OpenScreen("ReConnectPanelController", waitPanelParamData);
	}

	public void HideReConnectPanelController(WaitTriggerTypes triggerType)
	{
		if (IsUIScreenOpen("ReConnectPanelController"))
		{
			Signals.Get<ReConnectPanelSignal>().Dispatch((int)triggerType, arg2: true);
		}
	}

	public IUIScreenController OpenLoadingPanel()
	{
		if (!IsUIScreenOpen("LoadingPanelController"))
		{
			IUIScreenController result = OpenScreen("LoadingPanelController");
			CSnap.Core.MonoSingleton<QualityManager>.Instance.SetAsyncUploadTimeSliceToHighLevel();
			return result;
		}
		uiFrame.GetRegisteredScreen("LoadingPanelController", out var ctl);
		return ctl;
	}

	public void OpenLoadingPanel(Action callBack)
	{
		IUIScreenController ctl;
		if (!IsUIScreenOpen("LoadingPanelController"))
		{
			ctl = OpenScreen("LoadingPanelController");
			CSnap.Core.MonoSingleton<QualityManager>.Instance.SetAsyncUploadTimeSliceToHighLevel();
		}
		else
		{
			uiFrame.GetRegisteredScreen("LoadingPanelController", out ctl);
		}
		if (ctl != null)
		{
			IUIScreenController iUIScreenController = ctl;
			iUIScreenController.InTransitionFinished = (Action<IUIScreenController>)Delegate.Combine(iUIScreenController.InTransitionFinished, new Action<IUIScreenController>(OnFadeInFinish));
		}
		else
		{
			callBack?.Invoke();
		}
		void OnFadeInFinish(IUIScreenController screen)
		{
			screen.InTransitionFinished = (Action<IUIScreenController>)Delegate.Remove(screen.InTransitionFinished, new Action<IUIScreenController>(OnFadeInFinish));
			callBack?.Invoke();
		}
	}

	public IUIScreenController OpenBossLoadingPanel()
	{
		if (!IsUIScreenOpen("LoadingBossPanelController"))
		{
			IUIScreenController result = OpenScreen("LoadingBossPanelController");
			CSnap.Core.MonoSingleton<QualityManager>.Instance.SetAsyncUploadTimeSliceToHighLevel();
			return result;
		}
		uiFrame.GetRegisteredScreen("LoadingBossPanelController", out var ctl);
		return ctl;
	}

	public void OpenBossLoadingPanel(Action callBack)
	{
		IUIScreenController ctl;
		if (!IsUIScreenOpen("LoadingBossPanelController"))
		{
			ctl = OpenScreen("LoadingBossPanelController");
			CSnap.Core.MonoSingleton<QualityManager>.Instance.SetAsyncUploadTimeSliceToHighLevel();
		}
		else
		{
			uiFrame.GetRegisteredScreen("LoadingBossPanelController", out ctl);
		}
		if (ctl != null)
		{
			IUIScreenController iUIScreenController = ctl;
			iUIScreenController.InTransitionFinished = (Action<IUIScreenController>)Delegate.Combine(iUIScreenController.InTransitionFinished, new Action<IUIScreenController>(OnFadeInFinish));
		}
		else
		{
			callBack?.Invoke();
		}
		void OnFadeInFinish(IUIScreenController screen)
		{
			screen.InTransitionFinished = (Action<IUIScreenController>)Delegate.Remove(screen.InTransitionFinished, new Action<IUIScreenController>(OnFadeInFinish));
			callBack?.Invoke();
		}
	}

	public void ShowLoadingSceneMask(float value)
	{
		Signals.Get<LoadingPanelSignal>().Dispatch(value, arg2: false);
	}

	public void HideLoadingSceneMask()
	{
		if (IsUIScreenOpen("LoadingPanelController"))
		{
			CSnap.Core.MonoSingleton<QualityManager>.Instance.ResumeAsyncUploadTimeSlice();
			Signals.Get<LoadingPanelSignal>().Dispatch(1f, arg2: true);
			Signals.Get<GameReadySignal>().Dispatch(arg1: true);
		}
		if (IsUIScreenOpen("LoadingBossPanelController"))
		{
			CSnap.Core.MonoSingleton<QualityManager>.Instance.ResumeAsyncUploadTimeSlice();
			Signals.Get<LoadingPanelSignal>().Dispatch(1f, arg2: true);
		}
		if (IsUIScreenOpen("MatchLoadingPanelController"))
		{
			CSnap.Core.MonoSingleton<QualityManager>.Instance.ResumeAsyncUploadTimeSlice();
			Signals.Get<GameReadySignal>().Dispatch(arg1: true);
		}
		CloseScreen("BattleResultTipsPanelController");
		CloseScreen("BattleResultPanelController");
	}

	public void StartMatchLoadingFadeIn(Action callBack, SC_AllowJoinBattle joinBattleInfo, int mapId = 0)
	{
		if (!IsUIScreenOpen("MatchLoadingPanelController"))
		{
			OpenScreen("MatchLoadingPanelController");
			CSnap.Core.MonoSingleton<QualityManager>.Instance.SetAsyncUploadTimeSliceToHighLevel();
		}
		Signals.Get<MatchLoadingStartSignal>().Dispatch(callBack, joinBattleInfo, mapId);
	}

	public void StartMatchLoadingFadeIn(Action callBack, int mapId = 0)
	{
		if (!IsUIScreenOpen("LoadingPanelController"))
		{
			OpenScreen("LoadingPanelController");
			CSnap.Core.MonoSingleton<QualityManager>.Instance.SetAsyncUploadTimeSliceToHighLevel();
		}
		Signals.Get<MatchLoadingStartSignal>().Dispatch(callBack, null, mapId);
	}

	public void StartLoadingFadeIn(Action callBack, int mapId = 0)
	{
		if (!IsUIScreenOpen("LoadingPanelController"))
		{
			OpenScreen("LoadingPanelController");
		}
		Signals.Get<LoadingStartSignal>().Dispatch(callBack, null, mapId);
	}

	public void ShowMatchLoadingSceneMask(float value, bool openNew = false)
	{
		if (!IsUIScreenOpen("MatchLoadingPanelController") & openNew)
		{
			OpenScreen("MatchLoadingPanelController");
			CSnap.Core.MonoSingleton<QualityManager>.Instance.SetAsyncUploadTimeSliceToHighLevel();
		}
		Signals.Get<LoadingPanelSignal>().Dispatch(value, arg2: false);
	}

	public void ShowMatchLoadingSceneMask(LoadingPercentParameter value, bool openNew = false)
	{
		if (!IsUIScreenOpen("MatchLoadingPanelController") & openNew)
		{
			OpenScreen("MatchLoadingPanelController");
			CSnap.Core.MonoSingleton<QualityManager>.Instance.SetAsyncUploadTimeSliceToHighLevel();
		}
		Signals.Get<LoadingMatchPanelSignal>().Dispatch(value);
	}

	public void ShowMotionBlur(Action callBack, bool autoClose = true)
	{
		if (!IsUIScreenOpen("MotionBlurPanelController"))
		{
			OpenScreen("MotionBlurPanelController");
		}
		Signals.Get<ShowMontionBlurSignal>().Dispatch(callBack, autoClose);
	}

	public string GetCurrentWindowScreenId()
	{
		return uiFrame.GetCurrentWindowByScreenId();
	}

	public IUIScreenController GetPanelInstanceByScreenId(string panelId)
	{
		return uiFrame.GetPanelInstanceByScreenId(panelId);
	}

	public T GetPanelInstanceByScreenId<T>(string panelId) where T : class
	{
		return uiFrame.GetPanelInstanceByScreenId(panelId) as T;
	}

	public void CloseBroadCast(int tipsConfigId)
	{
		BroadcastParamData data = new BroadcastParamData
		{
			tipsConfigId = tipsConfigId
		};
		Signals.Get<InGameTipsSignal>().Dispatch(E_INGAME_TIPS_TYPE.Remove, data);
	}

	public void ShowBroadCast(int tipsConfigId)
	{
		ShowBroadCast(new BroadcastParamData
		{
			tipsConfigId = tipsConfigId
		});
	}

	public void ShowBroadCast(BroadcastParamData data)
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 10)
		{
			m_listLoadingCacheData.Add(data);
		}
		else
		{
			showBroadcast(data);
		}
	}

	private void showBroadcast(BroadcastParamData data)
	{
		Signals.Get<InGameTipsSignal>().Dispatch(E_INGAME_TIPS_TYPE.Add, data);
	}

	public void ShowBroadCast(int tipsConfigId, params object[] userData)
	{
		ShowBroadCast(new BroadcastParamData
		{
			tipsConfigId = tipsConfigId,
			userData = userData
		});
	}

	public void ShowBroadCastIntFormat(BroadcastParamData data, params int[] userData)
	{
		string[] array = new string[userData.Length];
		int i = 0;
		for (int num = userData.Length; i < num; i++)
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)userData[i], out array[i]);
		}
		object[] userData2 = array;
		data.userData = userData2;
		ShowBroadCast(data);
	}

	public void ClearBroadcastDataCache()
	{
		foreach (BroadcastParamData listLoadingCacheDatum in m_listLoadingCacheData)
		{
			showBroadcast(listLoadingCacheDatum);
		}
		m_listLoadingCacheData.Clear();
	}

	public void ShowKillBroadcast(DeathInfoReliableMsg notify)
	{
		if (notify != null && IsUIScreenOpen("InGameWindowController"))
		{
			if (!IsUIScreenOpen("BattleKillTipsPanelController"))
			{
				OpenScreen("BattleKillTipsPanelController");
			}
			Signals.Get<InGameKillBroadCastSignal>().Dispatch(notify);
		}
	}

	public void ShowKillFeedBack(uint playerEntityId, uint KillStreak)
	{
		if (!IsUIScreenOpen("PVPKillFeedbackPanelController"))
		{
			OpenScreen("PVPKillFeedbackPanelController");
		}
		Signals.Get<PVPKillFeedBackSignal>().Dispatch(playerEntityId, KillStreak);
	}

	private void OnInteractARAMBuffTipsSignal(int tipsConfigId, int param)
	{
		ShowBroadCastIntFormat(new BroadcastParamData
		{
			tipsConfigId = tipsConfigId
		}, param);
	}

	public bool IsScreenRegistered(string screenIds)
	{
		return uiFrame.IsScreenRegistered(screenIds);
	}

	public bool IsInResultState()
	{
		if (!IsUIScreenOpen("BattleResultDisplayWindowController"))
		{
			return IsUIScreenOpen("BattleResultMainWindowController");
		}
		return true;
	}

	private void OnAllPanelOpen()
	{
		IsAllPanelOpen = true;
	}

	private void OnAllPanelClose()
	{
		IsAllPanelOpen = false;
	}

	public void InitHud()
	{
		needHidePanelReasonDict.Clear();
		m_HudStateMask.HudStateChangeCallBack += HandleHudStateMonitor;
		IMessageSystem service = _world.GetService<IMessageSystem>("MessageService");
		if (service != null)
		{
			service.AddListenerCB<FBattleOnDeath>(9009u, OnLocalRoleEntityDeath);
			service.AddListenerCB<uint>(9010u, OnLocalRoleEntityRespawn);
			service.AddListenerCB(9998u, OnQuitBattle);
			service.AddListenerCB(9989u, OnReplayRecordOver);
			service.AddListenerCB(40032u, OnGameFail);
			service.AddListenerCB(40031u, OnGameSuccess);
			service.AddListenerCB<ItemDataTipInfo>(11002u, OnShowObtainItemTip);
			service.AddListenerCB<int>(31010u, ShowBroadCast);
			service.AddListenerCB<int>(12001u, ShowBroadCast);
			service.AddListenerCB<string>(50001u, OnAbilityOpenUI);
			service.AddListenerCB<string>(50003u, OnAbilityOpenUI);
			service.AddListenerCB<string>(50002u, OnAbilityCloseUI);
			service.AddListenerCB<string>(50004u, OnAbilityCloseUI);
			service.AddListenerCB<uint>(4011u, ShowCancelChargeUI);
			service.AddListenerCB<uint>(4012u, HideCancelChargeUI);
			service.AddListenerCB<uint>(4020u, OnCurrentRoleWeaponChanged);
			service.AddListenerCB<int, int>(32002u, OnInteractARAMBuffTipsSignal);
			service.AddListenerCB<FAbilityPhaseChangeEventParam>(9106u, HandleCancelBigSkillUI);
			service.AddListenerCB<FAbilityDeactiveEventParam>(9101u, HandleDeactiveBigSkillUI);
		}
		IsActived = true;
	}

	public string GetCurrentCrosshair()
	{
		return CurrentCrosshair;
	}

	private void OnGameFail()
	{
		SetHudState(HudState.GameResultHideUI, value: true);
	}

	private void OnGameSuccess()
	{
		SetHudState(HudState.GameResultHideUI, value: true);
	}

	private void OnLocalRoleEntityRespawn(uint arg1)
	{
		SetHudState(HudState.PlayerDead, value: false);
	}

	private void OnLocalRoleEntityDeath(FBattleOnDeath arg1)
	{
		SetHudState(HudState.PlayerDead, value: true);
	}

	private void ShowCancelChargeUI(uint weaponEntityId)
	{
		m_IsInWeaponCharge = true;
		HandelCancelBtn();
	}

	private void HideCancelChargeUI(uint weaponEntityId)
	{
		m_IsInWeaponCharge = false;
		HandelCancelBtn();
	}

	public void SetMixAimFireUI(bool value)
	{
		m_IsInMixFireAim = value;
		HandelCancelBtn();
	}

	private void HandelCancelBtn()
	{
		if (!m_IsInWeaponCharge && !m_IsInSkillPrepare && !IsInMixFireAim)
		{
			SafeCloseScreen("CancelTotalPanelController");
			SafeCloseScreen("RightCancelTotalPanelController");
		}
		else
		{
			OpenScreen("CancelTotalPanelController");
			OpenScreen("RightCancelTotalPanelController");
			Signals.Get<CancelBtnStateChangeSignal>().Dispatch();
		}
	}

	private void HandleDeactiveBigSkillUI(FAbilityDeactiveEventParam param)
	{
		Entity entity = _world.GetEntity(param.Ability.CasterEntityID);
		if (entity != null && entity.IsLocalRoleEntity() && AbilityUtils.GetAbilitySlotAbility(_world, entity.ID, EAbilitySlotType.BigSkill) is AbilityBase abilityBase && abilityBase.AbilityID == param.Ability.AbilityID)
		{
			m_IsInSkillPrepare = false;
			HandelCancelBtn();
		}
	}

	private void HandleCancelBigSkillUI(FAbilityPhaseChangeEventParam param)
	{
		if (_world == null)
		{
			return;
		}
		Entity entity = _world.GetEntity(param.Ability.CasterEntityID);
		if (!entity.IsLocalRoleEntity() || entity == null)
		{
			return;
		}
		EAbilityPhaseInputType abilityInputTypeBySlot = AbilityUtils.GetAbilityInputTypeBySlot(_world, entity.ID, EAbilitySlotType.BigSkill);
		if (AbilityUtils.GetAbilitySlotAbility(_world, entity.ID, EAbilitySlotType.BigSkill) is AbilityBase abilityBase && abilityBase.AbilityID == param.Ability.AbilityID)
		{
			if (abilityInputTypeBySlot == EAbilityPhaseInputType.Prepare)
			{
				m_IsInSkillPrepare = true;
			}
			else
			{
				m_IsInSkillPrepare = false;
			}
			HandelCancelBtn();
		}
	}

	private void OnCurrentRoleWeaponChanged(uint weaponEntityId)
	{
		if (_world == null)
		{
			return;
		}
		Entity entity = _world.GetEntity(weaponEntityId);
		if (entity != null)
		{
			bool flag = WeaponFireUtil.CantReload(_world, entity);
			if (_ShowReloadUIEnumerator != null)
			{
				CoroutineManager.Instance.StopCoroutine(_ShowReloadUIEnumerator);
			}
			if (_HideReloadUIEnumerator != null)
			{
				CoroutineManager.Instance.StopCoroutine(_HideReloadUIEnumerator);
			}
			if (flag)
			{
				_HideReloadUIEnumerator = CoroutineManager.Instance.StartCoroutine(HideReloadUI(weaponEntityId));
			}
			else
			{
				_ShowReloadUIEnumerator = CoroutineManager.Instance.StartCoroutine(ShowReloadUI(weaponEntityId));
			}
		}
	}

	private IEnumerator ShowReloadUI(uint weaponEntityId)
	{
		yield return new WaitUntil(() => IsUIManagerInit);
		SafeOpenScreen("ReloadAmmoPanelController");
		yield return null;
	}

	private IEnumerator HideReloadUI(uint weaponEntityId)
	{
		yield return new WaitUntil(() => IsUIManagerInit);
		SafeCloseScreen("ReloadAmmoPanelController");
		yield return null;
	}

	private void OnShowObtainItemTip(ItemDataTipInfo arg1)
	{
		ShowMessageTips(new RewardData(arg1.id, arg1.count));
	}

	private void OnQuitBattle()
	{
		Log.Publish("[GameState][UIViewManager] ============= OnQuitBattle");
		Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState("CSnap.Windows", "CSnap.Client.GameState_ExitGameLoading");
	}

	private void OnReplayRecordOver()
	{
		ShowMessageBox(9189uL, 104uL, 2, () =>
		{
			Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState("CSnap.Windows", "CSnap.Client.GameState_Lobby");
		}, null, null, null, 0uL);
	}

	public void ClearHud()
	{
		Log.Publish("[ShutDown]:UIViewManager ClearHud");
		IMessageSystem messageSystem = _world?.GetService<IMessageSystem>("MessageService");
		if (messageSystem != null)
		{
			messageSystem.RemoveListenerCB<FBattleOnDeath>(9009u, OnLocalRoleEntityDeath);
			messageSystem.RemoveListenerCB<uint>(9010u, OnLocalRoleEntityRespawn);
			messageSystem.RemoveListenerCB(9998u, OnQuitBattle);
			messageSystem.RemoveListenerCB(9989u, OnReplayRecordOver);
			messageSystem.RemoveListenerCB(40032u, OnGameFail);
			messageSystem.RemoveListenerCB(40031u, OnGameSuccess);
			messageSystem.RemoveListenerCB<BroadcastParamData>(31010u, ShowBroadCast);
			messageSystem.RemoveListenerCB<int>(12001u, ShowBroadCast);
			messageSystem.RemoveListenerCB<string>(50001u, OnAbilityOpenUI);
			messageSystem.RemoveListenerCB<string>(50003u, OnAbilityOpenUI);
			messageSystem.RemoveListenerCB<string>(50002u, OnAbilityCloseUI);
			messageSystem.RemoveListenerCB<string>(50004u, OnAbilityCloseUI);
			messageSystem.RemoveListenerCB<uint>(4011u, ShowCancelChargeUI);
			messageSystem.RemoveListenerCB<uint>(4012u, HideCancelChargeUI);
			messageSystem.RemoveListenerCB<uint>(4020u, OnCurrentRoleWeaponChanged);
			messageSystem.RemoveListenerCB<int, int>(32002u, OnInteractARAMBuffTipsSignal);
			messageSystem.RemoveListenerCB<FAbilityPhaseChangeEventParam>(9106u, HandleCancelBigSkillUI);
			messageSystem.RemoveListenerCB<FAbilityDeactiveEventParam>(9101u, HandleDeactiveBigSkillUI);
		}
		SetHudState(HudState.GameResultHideUI, value: false);
		IsActived = false;
		_world = null;
		if (m_HudStateMask != null)
		{
			needHidePanelReasonDict.Clear();
			m_HudStateMask.HudStateChangeCallBack -= HandleHudStateMonitor;
		}
	}

	private void OnAbilityOpenUI(string screenId)
	{
		if (!string.IsNullOrEmpty(screenId))
		{
			OpenScreen(screenId);
		}
	}

	private void OnAbilityCloseUI(string screenId)
	{
		if (!string.IsNullOrEmpty(screenId))
		{
			CloseScreen(screenId);
		}
	}

	public HudStateMask GetHudStateMask()
	{
		return m_HudStateMask;
	}

	public void SetHudState(HudState state, bool value)
	{
		m_HudStateMask?.SetHudState(state, value);
	}

	public void Tick(World world, float deltaTime)
	{
		if (IsActived)
		{
			Entity entity = PawnUtil.LocalRoleEntity(_world);
			if (entity != null)
			{
				TickState(_world, entity);
				m_HudStateMask?.CompareToStorageSample();
			}
		}
	}

	public void MonoTick(World world, float deltaTime)
	{
	}

	private void TickState(World world, Entity localPawnEntity)
	{
		m_HudStateMask.IsPlayerDead = !PawnUtil.IsAlive(localPawnEntity);
	}

	public void SetSingleNeedHidePanel(string panelId, bool add, LockHideHUDFlag flag = LockHideHUDFlag.None)
	{
		if (needHidePanelReasonDict.TryGetValue(panelId, out var value))
		{
			value.SetSingleReason(flag, add);
			needHidePanelReasonDict.set_Item(panelId, value);
		}
		else
		{
			value = default;
			value.SetSingleReason(flag, add);
			needHidePanelReasonDict.set_Item(panelId, value);
		}
	}

	public void SetGlobalNeedHidePanel(APanelController controller, bool add, HudState flag)
	{
		if (needHidePanelReasonDict != null)
		{
			if (needHidePanelReasonDict.TryGetValue(controller.ScreenId, out var value))
			{
				value.SetGlobalReason(flag, add);
				needHidePanelReasonDict.set_Item(controller.ScreenId, value);
			}
			else
			{
				value = default;
				value.SetGlobalReason(flag, add);
				needHidePanelReasonDict.set_Item(controller.ScreenId, value);
			}
			if (add)
			{
				RegisterHudStateMonitor(controller, flag);
			}
			else
			{
				UnRegisterHudStateMonitor(controller, flag);
			}
		}
	}

	public bool CheckCanShow(string panelId)
	{
		if (needHidePanelReasonDict.TryGetValue(panelId, out var value))
		{
			return value.CheckCanShow();
		}
		return true;
	}

	private void RegisterHudStateMonitor(IHudStateMaskInterface controller, HudState hudState)
	{
		for (int i = 0; i < 10; i++)
		{
			int num = 1 << i;
			if (((uint)num & (uint)hudState) == (uint)num)
			{
				if (m_HudStateToControllerArray[i] == null)
				{
					m_HudStateToControllerArray[i] = new List<IHudStateMaskInterface>();
				}
				m_HudStateToControllerArray[i].Add(controller);
			}
		}
	}

	private void UnRegisterHudStateMonitor(IHudStateMaskInterface controller, HudState hudState)
	{
		for (int i = 0; i < 10; i++)
		{
			int num = 1 << i;
			if (((uint)num & (uint)hudState) != (uint)num)
			{
				continue;
			}
			List<IHudStateMaskInterface> list = m_HudStateToControllerArray[i];
			if (list == null)
			{
				continue;
			}
			for (int num2 = list.Count - 1; num2 >= 0; num2--)
			{
				if (list.get_Item(num2) == controller)
				{
					list.RemoveAt(num2);
				}
			}
		}
	}

	public void HandleHudStateMonitor(uint hudChangeMask)
	{
		for (int i = 0; i < 10; i++)
		{
			int num = 1 << i;
			if ((num & hudChangeMask) != num)
			{
				continue;
			}
			List<IHudStateMaskInterface> list = m_HudStateToControllerArray[i];
			if (list == null)
			{
				continue;
			}
			for (int num2 = list.Count - 1; num2 >= 0; num2--)
			{
				if (list.Count > num2)
				{
					list.get_Item(num2).OnMonitoredHudStateChange();
				}
			}
		}
	}

	public bool ShowAIHud(Entity entity)
	{
		if (entity == null)
		{
			return false;
		}
		FAIHudInfo arg = new FAIHudInfo
		{
			OwnerEntityId = entity.ID
		};
		if (!MonsterUtility.IsBossType(entity))
		{
			if (!IsUIScreenOpen("HUDPanelController"))
			{
				return false;
			}
			Signals.Get<ShowAIHudSignal>().Dispatch(arg);
		}
		else
		{
			if (!IsUIScreenOpen("BossProgressPanelController"))
			{
				return false;
			}
			Signals.Get<ShowAIBossHudPanelSignal>().Dispatch(arg);
		}
		if (entity.HasTag(1018))
		{
			Signals.Get<ShowTurretSignal>().Dispatch(arg);
		}
		return true;
	}

	public void CloseAIHud(Entity entity)
	{
		if (entity != null)
		{
			FAIHudInfo arg = new FAIHudInfo
			{
				OwnerEntityId = entity.ID
			};
			if (!MonsterUtility.IsBossType(entity))
			{
				Signals.Get<CloseAIHudSignal>().Dispatch(arg);
			}
			else
			{
				Signals.Get<CloseAIBossHudPanelSignal>().Dispatch(arg);
			}
			if (entity.HasTag(1018))
			{
				Signals.Get<CloseTurretSignal>().Dispatch(arg);
			}
		}
	}
}
