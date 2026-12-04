#define LOG_PUBLISH
using System;
using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Main.Client;

namespace CSnap.Client;

[Obsolete]
public class NetworkConnectionManager : IDisposable
{
	private enum LanguageId
	{
		BattleEnd = 9121,
		ReconnectTimeOut = 9031,
		Reconnect = 9041
	}

	private enum ReconnectAttemptType
	{
		Silent,
		NonSilent
	}

	private bool isShutDowned;

	private const int MaxNonSilentReconnectAttempts = 3;

	private int nonSilentReconnectAttempts;

	private const int MaxSilentReconnectAttempts = 3;

	private int SilentReconnectAttempts;

	private bool _isNextAttemptSilent = true;

	public uint FocusBackGroupFrame;

	private bool _isCurrentlyReconnecting;

	private ReconnectAttemptType _currentAttemptType;

	private Action ReconnectRequestAction;

	private const float MaxTotalDelayMsPerAttempt = 60f;

	private const float MaxGameOverDelayMsPerAttempt = 150f;

	private const float MaxSingleDelayMsPerAttempt = 20f;

	private const int MaxDelayCountForInitialLoad = 3;

	private float currentReconnectAttemptElapsedTime;

	private float TotalReconnectAttemptElapsedTime;

	private bool isFirstNetworkListenerUpdate = true;

	private World mAttachWorld;

	private int curSilentIndex;

	private const int MaxSilentIndex = 3;

	private bool isForceQuit;

	private bool IsNextAttemptSilent
	{
		get
		{
			return _isNextAttemptSilent;
		}
		set
		{
			_isNextAttemptSilent = value;
		}
	}

	public bool IsCurrentlyReconnecting
	{
		get
		{
			return _isCurrentlyReconnecting;
		}
		private set
		{
			Log.Publish($"[GameFace][Network]:断线重连 Set IsCurrentlyReconnecting newValue:{value},old is {_isCurrentlyReconnecting},same = {_isCurrentlyReconnecting == value}");
			_isCurrentlyReconnecting = value;
		}
	}

	private float MaxDelayQuitMSDuringInitialLoad => 60f;

	public event Action OnSilentReconnectAttemptStarted;

	public event Action OnExplicitlyReconnectAttemptStarted;

	public event Action<bool, bool, int> OnReconnectSucceeded;

	public event Action<bool, int> OnReconnectAttemptFailed;

	public event Action OnAllReconnectsFailed;

	public event Action<int> OnUserPromptRequiredForReconnect;

	public NetworkConnectionManager(World world, Action reconnectRequest)
	{
		isForceQuit = false;
		isShutDowned = false;
		mAttachWorld = world;
		ResetConnectionState();
		ReconnectRequestAction = reconnectRequest;
		CSnap.Core.MonoSingleton<BattleApplicationState>.Instance.OnReconnectionDataNeeded += OnReconnectionDataNeeded_NetWork;
		CSnap.Core.MonoSingleton<BattleApplicationState>.Instance.OnReconnectionDataTimeOut += OnReconnectionDataTimeOut_NetWork;
	}

	private void OnReconnectionDataNeeded_NetWork(uint backgroundDurationFrames, float realBackgroundDuration)
	{
		_ = isForceQuit;
	}

	private void OnReconnectionDataTimeOut_NetWork(uint backgroundDurationFrames, float realBackgroundDuration)
	{
		if (isForceQuit)
		{
			return;
		}
		if (IsCurrentlyReconnecting)
		{
			Log.Publish("[GameFace][Network] HandleDisconnection: 已在重连中，触发后台超时。");
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(LocalizationManager.Instance.GetLanguage(Util.EnumValue(LanguageId.Reconnect)), "", 0, () =>
			{
				HandleDisconnection(resetIsCurrentlyReconnecting: true);
			}, QuitReconect);
		}
		else
		{
			Log.Publish("[GameFace][Network] HandleDisconnection: 已在重连中，忽略本次请求。");
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(LocalizationManager.Instance.GetLanguage(Util.EnumValue(LanguageId.Reconnect)), "", 0, () =>
			{
				HandleDisconnection(resetIsCurrentlyReconnecting: true);
			}, QuitReconect);
		}
	}

	public void HandleDisconnection(bool resetIsCurrentlyReconnecting)
	{
		if (resetIsCurrentlyReconnecting)
		{
			IsCurrentlyReconnecting = false;
		}
		if (IsCurrentlyReconnecting)
		{
			Log.Publish("[GameFace][Network] HandleDisconnection: 已在重连中，忽略本次请求。");
			return;
		}
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null || world.WorldState != EWorldState.Running || world.IsStandalone)
		{
			Log.Publish("[GameFace][Network] HandleDisconnection: World null/Not Running/IsStandalone，无法处理。");
			return;
		}
		MatchPhaseBaseComponent singletonComponent = world.GetSingletonComponent<MatchPhaseBaseComponent>(createNew: false);
		if (singletonComponent != null && singletonComponent.CurrentMatchPhase == EGameMatchPhase.kMatchPhaseGameOver)
		{
			Signals.Get<ReconnectBattleSignal>().Dispatch(arg1: false);
			Log.Publish("[GameFace][Network] HandleDisconnection: 比赛已结束，无需重连。");
			CloseUITimeOutMask();
			return;
		}
		IsCurrentlyReconnecting = true;
		currentReconnectAttemptElapsedTime = 0f;
		Signals.Get<ReconnectTriggerBattleSignal>().Dispatch(arg1: false);
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowReConnectPanelController(WaitPanelType.Immediate, WaitTriggerTypes.Ds);
		if (IsNextAttemptSilent)
		{
			SilentReconnectAttempts++;
			if (SilentReconnectAttempts > 3)
			{
				SilentReconnectAttempts = 0;
				IsNextAttemptSilent = false;
			}
			_currentAttemptType = ReconnectAttemptType.Silent;
			Log.Publish($"[GameFace][Network] HandleDisconnection: 开始静默重连。尝试次数: {SilentReconnectAttempts}");
			OnSilentReconnectAttemptStarted?.Invoke();
			ReconnectRequestAction?.Invoke();
		}
		else
		{
			_currentAttemptType = ReconnectAttemptType.NonSilent;
			nonSilentReconnectAttempts++;
			Log.Publish($"[GameFace][Network] HandleDisconnection: 开始非静默重连，尝试次数 #{nonSilentReconnectAttempts},累计重连时间：{TotalReconnectAttemptElapsedTime}");
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.LockUITouch();
			OnExplicitlyReconnectAttemptStarted?.Invoke();
			ReconnectRequestAction?.Invoke();
		}
	}

	public void HandleConnectionFailed()
	{
		CloseUITimeOutMask();
		Signals.Get<ReconnectBattleSignal>().Dispatch(arg1: false);
		IsCurrentlyReconnecting = false;
		currentReconnectAttemptElapsedTime = 0f;
		int currentState = Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState();
		bool flag = currentState == 5;
		bool flag2 = (_currentAttemptType == ReconnectAttemptType.Silent) | flag;
		if (flag)
		{
			ResetLoadingConnectionState();
		}
		Log.Publish($"[GameFace][Network] 连接尝试失败。是否静默: {flag2}。当前游戏状态: {currentState}");
		OnReconnectAttemptFailed?.Invoke(flag2, nonSilentReconnectAttempts);
		if (currentState < 5 || nonSilentReconnectAttempts >= 3)
		{
			OnAllReconnectsFailed?.Invoke();
			ResetConnectionState();
			if (currentState != 5)
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(LocalizationManager.Instance.GetLanguage(Util.EnumValue(LanguageId.ReconnectTimeOut)), "", 2, QuitReconect);
				Log.Publish($"[GameFace][Network] 非Loading弹窗超过最大限制。已进行静默尝试次数: {SilentReconnectAttempts},wasSilent:{flag2}");
			}
			else
			{
				HandleDisconnection(resetIsCurrentlyReconnecting: false);
				Log.Publish($"[GameFace][Network] Loading中继续静默自动发起重连。已进行静默尝试次数: {SilentReconnectAttempts},wasSilent:{flag2}");
			}
			Log.Publish("[GameFace][Network] 所有重连尝试已耗尽或处于关键阶段，强制退出。");
		}
		else if (!flag2)
		{
			OnUserPromptRequiredForReconnect?.Invoke(nonSilentReconnectAttempts);
			if (currentState != 5)
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(LocalizationManager.Instance.GetLanguage(Util.EnumValue(LanguageId.Reconnect)), "", 0, () =>
				{
					HandleDisconnection(resetIsCurrentlyReconnecting: true);
				}, QuitReconect);
			}
			else
			{
				HandleDisconnection(resetIsCurrentlyReconnecting: false);
			}
		}
		else
		{
			HandleDisconnection(resetIsCurrentlyReconnecting: false);
		}
	}

	private static void CloseUITimeOutMask()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.HideReConnectPanelController(WaitTriggerTypes.Ds);
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.UnLockUITouch();
	}

	public void HandleConnectionSuccess(bool isFirstConnect)
	{
		bool flag = _currentAttemptType == ReconnectAttemptType.Silent;
		Log.Publish($"[GameFace][Network] 连接成功。是否静默: {flag}, 非静默尝试次数: {nonSilentReconnectAttempts},静默次数:{SilentReconnectAttempts},累计时长：{TotalReconnectAttemptElapsedTime}");
		TotalReconnectAttemptElapsedTime = 0f;
		CloseUITimeOutMask();
		OnReconnectSucceeded?.Invoke(isFirstConnect, flag, nonSilentReconnectAttempts);
		ResetConnectionState();
		Signals.Get<ReconnectBattleSignal>().Dispatch(arg1: true);
	}

	public void ForceQuit()
	{
		isForceQuit = true;
		OnAllReconnectsFailed?.Invoke();
		CloseUITimeOutMask();
		ResetConnectionState();
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(LocalizationManager.Instance.GetLanguage(Util.EnumValue(LanguageId.BattleEnd)), "", 2, QuitReconect);
		Log.Publish($"[GameFace][Network] ForceQuit 强制停止断线重连。 非静默尝试次数: {nonSilentReconnectAttempts},静默次数:{SilentReconnectAttempts},累计时长：{TotalReconnectAttemptElapsedTime}");
	}

	public void ForceQuitNotUI()
	{
		isForceQuit = true;
		OnAllReconnectsFailed?.Invoke();
		CloseUITimeOutMask();
		ResetConnectionState();
		QuitReconect();
		Log.Publish($"[GameFace][Network] ForceQuit NotUI 被调用。非静默尝试次数: {nonSilentReconnectAttempts}");
	}

	private void ResetConnectionState(bool success = true)
	{
		Log.Publish($"[GameFace][Network] 连接状态已重置，本次重连类型:{_currentAttemptType},Reconnect success:{success},isShutDowned：{isShutDowned}");
		IsCurrentlyReconnecting = false;
		IsNextAttemptSilent = true;
		SilentReconnectAttempts = 0;
		curSilentIndex = 0;
		nonSilentReconnectAttempts = 0;
		currentReconnectAttemptElapsedTime = 0f;
		_currentAttemptType = ReconnectAttemptType.Silent;
	}

	private void ShutDownConnectionState(bool success = true)
	{
		Log.Publish($"[GameFace][Network] 连接状态已Shutdown，本次重连类型:{_currentAttemptType}");
		isShutDowned = true;
	}

	private void ResetLoadingConnectionState()
	{
		Log.Publish($"[GameFace][Network] Loading中连接状态已重置，本次重连类型:{_currentAttemptType}");
		IsNextAttemptSilent = true;
		SilentReconnectAttempts = 0;
		curSilentIndex = 0;
		nonSilentReconnectAttempts = 0;
		currentReconnectAttemptElapsedTime = 0f;
		_currentAttemptType = ReconnectAttemptType.Silent;
	}

	private void QuitReconect()
	{
		TotalReconnectAttemptElapsedTime = 0f;
		Log.Error($"[GameFace][Network] 重连失败，本次重连类型:{_currentAttemptType}");
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld()?.GetService<IMessageSystem>("MessageService").DoBroadCast(9998u);
	}

	public void MonoUpdate(float deltaTime)
	{
		if (isShutDowned || isForceQuit || !IsCurrentlyReconnecting)
		{
			return;
		}
		TotalReconnectAttemptElapsedTime += deltaTime;
		currentReconnectAttemptElapsedTime += deltaTime;
		isFirstNetworkListenerUpdate = false;
		if (curSilentIndex < 3 && currentReconnectAttemptElapsedTime - (float)curSilentIndex * 20f >= 20f)
		{
			curSilentIndex++;
			HandleDisconnection(resetIsCurrentlyReconnecting: false);
			_ = curSilentIndex;
			_ = 3;
		}
		if (TotalReconnectAttemptElapsedTime >= 150f)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(LocalizationManager.Instance.GetLanguage(Util.EnumValue(LanguageId.ReconnectTimeOut)), "", 2, QuitReconect);
			Log.Publish($"[GameFace][Network] 重连完全超时>150s，退出游戏,非静默尝试次数: {nonSilentReconnectAttempts},静默次数:{SilentReconnectAttempts}");
			TotalReconnectAttemptElapsedTime = 0f;
			ResetLoadingConnectionState();
		}
		else
		{
			if (!(currentReconnectAttemptElapsedTime >= 60f))
			{
				return;
			}
			bool flag = true;
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world != null && world.GetSingletonComponent<GameSceneComponent>()?.FirstMainGameSceneLoaded == false)
			{
				if (currentReconnectAttemptElapsedTime < MaxDelayQuitMSDuringInitialLoad)
				{
					flag = false;
				}
				else
				{
					HandleDisconnection(resetIsCurrentlyReconnecting: true);
				}
			}
			if (flag)
			{
				ResetLoadingConnectionState();
				HandleDisconnection(resetIsCurrentlyReconnecting: true);
			}
		}
	}

	public void Dispose()
	{
		CSnap.Core.MonoSingleton<BattleApplicationState>.Instance.OnReconnectionDataNeeded -= OnReconnectionDataNeeded_NetWork;
		CSnap.Core.MonoSingleton<BattleApplicationState>.Instance.OnReconnectionDataTimeOut -= OnReconnectionDataTimeOut_NetWork;
		mAttachWorld = null;
		ReconnectRequestAction = null;
		OnSilentReconnectAttemptStarted = null;
		OnExplicitlyReconnectAttemptStarted = null;
		OnReconnectSucceeded = null;
		OnReconnectAttemptFailed = null;
		OnAllReconnectsFailed = null;
		OnUserPromptRequiredForReconnect = null;
		CloseUITimeOutMask();
		ShutDownConnectionState();
	}
}
