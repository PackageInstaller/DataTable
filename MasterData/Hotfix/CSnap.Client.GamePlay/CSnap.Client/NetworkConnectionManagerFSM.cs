#define LOG_PUBLISH
#define LOG_WARNING
using System;
using CSnap.Core;

namespace CSnap.Client;

public class NetworkConnectionManagerFSM : IDisposable
{
	private enum State
	{
		Idle,
		AttemptingSilent,
		AttemptingAutoNonSilent,
		AwaitingUserAction,
		Failed,
		FailedAndQuitECS,
		FORBIND
	}

	private const int MaxSilentAttempts = 2;

	private const int MaxAutoNonSilentAttempts = 3;

	private const int MaxUserNonSilentAttempts = 3;

	private const int MAX_Lobby_TCP_Lost = 2;

	private const float AttemptTimeoutSecondsSilent = 4f;

	private const float AttemptTimeoutSecondNonSilent = 8f;

	private const float TotalTimeoutSeconds = 90f;

	private const float SilentPhaseTotalTimeoutSeconds = 12f;

	private State _currentState;

	private int _Lobby_TCP_LostCount;

	private int _silentAttemptsCount;

	private int _autoNonSilentAttemptsCount;

	private int _userNonSilentAttemptsCount;

	private float _currentAttemptTimer;

	private float _totalReconnectTimer;

	private bool _isDisposed;

	private readonly Action _reconnectRequestAction;

	private const float BACKGROUND_SILENT_RECONNECT_THRESHOLD = 30f;

	private const float BACKGROUND_FORCE_QUIT_THRESHOLD = 180f;

	public float LastDisconnectTimes { get; private set; }

	public bool IsReconnecting
	{
		get
		{
			if (_currentState != State.AttemptingSilent && _currentState != State.AttemptingAutoNonSilent)
			{
				return _currentState == State.AwaitingUserAction;
			}
			return true;
		}
	}

	public bool IsFailed
	{
		get
		{
			if (_currentState != State.Failed)
			{
				return _currentState == State.FailedAndQuitECS;
			}
			return true;
		}
	}

	public event Action OnSilentReconnectAttemptStarted;

	public event Action OnAutoNonSilentReconnectStarted;

	public event Action OnUserNonSilentReconnectStarted;

	public event Action<bool, bool, float> OnReconnectSucceeded;

	public event Action OnAllReconnectsFailed;

	public event Action OnForbind;

	public event Action OnECSReconnectsFailed;

	public event Action<int> OnUserPromptRequiredForReconnect;

	public NetworkConnectionManagerFSM(World world, Action reconnectRequest)
	{
		_currentState = State.Idle;
		_isDisposed = false;
		_reconnectRequestAction = reconnectRequest;
		MonoSingleton<BattleApplicationState>.Instance.OnReconnectionDataTimeOut += HandleBackgroundTimeout;
		OnAutoNonSilentReconnectStarted += () =>
		{
			Log.Publish("[NetworkManager] Event: Auto Non-Silent Reconnect Started (Show Spinner).");
		};
		OnUserNonSilentReconnectStarted += () =>
		{
			Log.Publish("[NetworkManager] Event: User-driven Non-Silent Reconnect Started.");
		};
		OnSilentReconnectAttemptStarted += () =>
		{
			Log.Publish("[NetworkManager] Event: Silent Reconnect Started (No UI).");
		};
	}

	public void StartReconnectionProcess(BaseGame.DisconnectReason disconnectReason)
	{
		if (_currentState == State.FORBIND)
		{
			Log.Warning($"[NetworkManager] FORBIND. Ignoring request return failed in state: {_currentState},DisconnectReason:{disconnectReason}");
			return;
		}
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null || world.IsStandalone)
		{
			Log.Warning($"[NetworkManager] world null or IsStandalone. Ignoring request return failed in state: {_currentState},DisconnectReason:{disconnectReason}");
			return;
		}
		if (IsReconnecting && disconnectReason != BaseGame.DisconnectReason.Lobby_TCP_Lost)
		{
			Log.Warning($"[NetworkManager]  Reconnection process already running. Ignoring request return failed in state: {_currentState},DisconnectReason:{disconnectReason}");
			return;
		}
		if (world.WorldState != EWorldState.Running)
		{
			Log.Warning("[NetworkManager] World state not valid Running for reconnection. Aborting.");
			TransitionTo(State.Failed, "World Not Running");
			return;
		}
		MatchPhaseBaseComponent singletonComponent = world.GetSingletonComponent<MatchPhaseBaseComponent>(createNew: false);
		if (disconnectReason == BaseGame.DisconnectReason.LOGIC_Expection || disconnectReason == BaseGame.DisconnectReason.DS_Kicked || disconnectReason == BaseGame.DisconnectReason.DS_ServerShutdown)
		{
			Log.Warning($"[NetworkManager] Match phase is {singletonComponent.CurrentMatchPhase}.DisconnectReason:{disconnectReason} Game is gameover. Aborting reconnection.");
			TransitionTo(State.Failed, $"{disconnectReason}");
		}
		Log.Publish("[NetworkManager] ------------ Starting reconnection is Real process.");
		if (disconnectReason == BaseGame.DisconnectReason.Lobby_TCP_Lost)
		{
			_Lobby_TCP_LostCount++;
			if (_Lobby_TCP_LostCount <= 2)
			{
				TransitionTo(State.AttemptingAutoNonSilent, "MAX_Lobby_TCP_Lost", forceTransition: false, ignoreAttemptsCount: true);
			}
		}
		else
		{
			TransitionTo(State.AttemptingSilent);
		}
	}

	public void HandleECSInitedFailed(bool isSocketError = false)
	{
		Log.Publish($"[NetworkManager] HandleECSInitedFailed state: {_currentState}");
		TransitionTo(State.FailedAndQuitECS);
	}

	public void HandleConnectionFailed(bool isSocketError = false)
	{
		if (!IsReconnecting)
		{
			Log.Warning($"[NetworkManager] Received HandleConnectionFailed in an invalid state: {_currentState}. Ignoring.");
			return;
		}
		Log.Publish($"[NetworkManager] A connection attempt failed in state: {_currentState}");
		switch (_currentState)
		{
		case State.AttemptingSilent:
			if (_totalReconnectTimer >= 12f)
			{
				Log.Warning("[NetworkManager] Silent phase total timeout reached. Switching to Auto-Non-Silent.");
				TransitionTo(State.AttemptingAutoNonSilent);
			}
			else if (_silentAttemptsCount < 2)
			{
				TransitionTo(State.AttemptingSilent);
			}
			else
			{
				TransitionTo(State.AttemptingAutoNonSilent);
			}
			break;
		case State.AttemptingAutoNonSilent:
			if (_autoNonSilentAttemptsCount < 3)
			{
				TransitionTo(State.AttemptingAutoNonSilent);
			}
			else if (_userNonSilentAttemptsCount >= 3)
			{
				Log.Warning("[NetworkManager] 自动和手动的重连次数均已用尽，不再弹窗询问，直接强制退出。");
				TransitionTo(State.Failed, "AllAttemptsExhausted");
			}
			else
			{
				TransitionTo(State.AwaitingUserAction);
			}
			break;
		}
	}

	public void HandleConnectionSuccess(bool isFirstConnect)
	{
		if (isFirstConnect)
		{
			Log.Publish("[NetworkManager] Ignoring HandleConnectionSuccess for the first connection.");
			return;
		}
		if (!IsReconnecting)
		{
			Log.Warning($"[NetworkManager] Received HandleConnectionSuccess but not in a reconnecting state: {_currentState}. Ignoring.");
			return;
		}
		bool flag = _currentState == State.AttemptingSilent;
		Log.Publish($"[NetworkManager] Reconnect SUCCEEDED. Was silent: {flag}");
		OnReconnectSucceeded?.Invoke(isFirstConnect, flag, LastDisconnectTimes);
		TransitionTo(State.Idle);
	}

	public void UserConfirmedReconnect()
	{
		if (_currentState != State.AwaitingUserAction)
		{
			Log.Warning($"[NetworkManager] Received UserConfirmedReconnect but not in a AwaitingUserAction state: {_currentState}. Ignoring.");
		}
		else if (_userNonSilentAttemptsCount < 3)
		{
			_userNonSilentAttemptsCount++;
			Log.Publish($"[NetworkManager] User confirmed reconnection. Attempt #{_userNonSilentAttemptsCount}/{3}.");
			OnUserNonSilentReconnectStarted?.Invoke();
			TransitionTo(State.AttemptingAutoNonSilent, "UserConfirmedReconnect", forceTransition: true);
		}
		else
		{
			Log.Error("[NetworkManager] Max user reconnect attempts reached. Forcing quit.");
			OnAllReconnectsFailed?.Invoke();
			TransitionTo(State.Idle);
		}
	}

	public void UserCancelledReconnect()
	{
		if (_currentState != State.AwaitingUserAction)
		{
			Log.Warning($"[NetworkManager] Received UserCancelledReconnect but not in a AwaitingUserAction state: {_currentState}...");
		}
		Log.Publish("[NetworkManager] User cancelled reconnection.");
		ForceQuit("UserCancelledReconnect");
	}

	public void ForceQuit(string result)
	{
		Log.Error("[NetworkManager] Force quitting reconnection process,result -> " + result + ".");
		OnAllReconnectsFailed?.Invoke();
		ForceQuitImpl();
	}

	private void ForceQuitImpl()
	{
		TransitionTo(State.Idle);
		ResetStateForNewProcess();
		Signals.Get<PlayerQuitGameStateSignal>().Dispatch();
		CommonClientEntryBase.QuitGame();
	}

	public void ForceQuitINECSLOADING()
	{
		Log.Publish("[NetworkManager] ForceQuitINECSLOADING Force quitting reconnection process.");
		OnECSReconnectsFailed?.Invoke();
		ForceQuitImpl();
	}

	public void TransitionToFORBIND(string reault = "")
	{
		Log.Warning("[Network] TransitionToFORBIND by " + reault);
		if (IsReconnecting)
		{
			OnForbind?.Invoke();
		}
		TransitionTo(State.FORBIND, reault);
	}

	public bool IsForBINDState()
	{
		return _currentState == State.FORBIND;
	}

	private void UnlockTransitionToFORBIND(State newState, string reault = "", bool forceTransition = false, bool ignoreAttemptsCount = false)
	{
		TransitionTo(newState, reault, forceTransition, ignoreAttemptsCount, isUnlockFORBIND: true);
	}

	private void TransitionTo(State newState, string reault = "", bool forceTransition = false, bool ignoreAttemptsCount = false, bool isUnlockFORBIND = false)
	{
		if (_currentState == State.FORBIND && !isUnlockFORBIND)
		{
			return;
		}
		if ((_currentState == State.FORBIND) & isUnlockFORBIND)
		{
			Log.Warning($"[NetworkManager] State transition: {_currentState} -> {newState},isUnlockFORBIND reault:{reault},forceTransition:{forceTransition},ignoreAttemptsCount:{ignoreAttemptsCount}");
		}
		if (newState == State.FORBIND)
		{
			Log.Publish($"[NetworkManager] State transition: {_currentState} -> {newState},reault:{reault},forceTransition:{forceTransition},ignoreAttemptsCount:{ignoreAttemptsCount}");
			_currentState = newState;
			ResetStateForNewProcess();
			_currentState = State.FORBIND;
			return;
		}
		if (_currentState == newState && newState != State.AttemptingSilent && newState != State.AttemptingAutoNonSilent)
		{
			Log.Warning($"[NetworkManager] same State transition: {_currentState} -> {newState} return,reault:{reault},forceTransition:{forceTransition},ignoreAttemptsCount:{ignoreAttemptsCount}");
			return;
		}
		Log.Publish($"[NetworkManager] State transition: {_currentState} -> {newState},reault:{reault},forceTransition:{forceTransition},ignoreAttemptsCount:{ignoreAttemptsCount}");
		State currentState = _currentState;
		_currentState = newState;
		switch (_currentState)
		{
		case State.Idle:
			if (currentState != State.Idle)
			{
				ResetStateForNewProcess();
			}
			break;
		case State.AttemptingSilent:
			if (!ignoreAttemptsCount)
			{
				_silentAttemptsCount++;
			}
			AttemptReconnect(isSilent: true);
			break;
		case State.AttemptingAutoNonSilent:
			if (currentState != State.AwaitingUserAction && !ignoreAttemptsCount)
			{
				_autoNonSilentAttemptsCount++;
			}
			OnAutoNonSilentReconnectStarted?.Invoke();
			AttemptReconnect(isSilent: false);
			break;
		case State.AwaitingUserAction:
			OnUserPromptRequiredForReconnect?.Invoke(_autoNonSilentAttemptsCount);
			break;
		case State.Failed:
			ForceQuit(reault);
			break;
		case State.FailedAndQuitECS:
			ForceQuitINECSLOADING();
			break;
		}
	}

	private void AttemptReconnect(bool isSilent)
	{
		_currentAttemptTimer = 0f;
		if (isSilent)
		{
			OnSilentReconnectAttemptStarted?.Invoke();
			Log.Publish($"[NetworkManager] Attempting silent reconnect #{_silentAttemptsCount}...");
		}
		else
		{
			Log.Publish($"[NetworkManager] Attempting non-silent reconnect Auto #:{_autoNonSilentAttemptsCount}...User#{_userNonSilentAttemptsCount}...");
		}
		_reconnectRequestAction?.Invoke();
	}

	private void ResetStateForNewProcess()
	{
		_autoNonSilentAttemptsCount = 0;
		_userNonSilentAttemptsCount = 0;
		_currentAttemptTimer = 0f;
		_totalReconnectTimer = 0f;
		_currentState = State.Idle;
		_silentAttemptsCount = 0;
		_Lobby_TCP_LostCount = 0;
		_currentAttemptTimer = 0f;
		_totalReconnectTimer = 0f;
	}

	public void MonoUpdate(float deltaTime)
	{
		if (_isDisposed || !IsReconnecting || IsForBINDState())
		{
			return;
		}
		_totalReconnectTimer += deltaTime;
		LastDisconnectTimes = _totalReconnectTimer;
		if (_totalReconnectTimer >= 90f)
		{
			Log.Error("[NetworkManager] Total reconnection time exceeded. Forcing quit.");
			ForceQuit("[NetworkManager] Total reconnection time exceeded");
		}
		else if (_currentState == State.AttemptingSilent && _totalReconnectTimer >= 12f)
		{
			Log.Warning($"[NetworkManager] Silent phase total timeout ({12f}s) reached. Switching to Auto-Non-Silent.");
			TransitionTo(State.AttemptingAutoNonSilent);
		}
		else if (_currentState == State.AttemptingSilent)
		{
			_currentAttemptTimer += deltaTime;
			if (_currentAttemptTimer >= 4f)
			{
				Log.Warning($"[NetworkManager] AttemptingSilent timed out after {4f}s.");
				HandleConnectionFailed();
			}
		}
		else if (_currentState == State.AttemptingAutoNonSilent)
		{
			_currentAttemptTimer += deltaTime;
			if (_currentAttemptTimer >= 8f)
			{
				Log.Warning($"[NetworkManager] AttemptingNonSilent timed out after {8f}s.");
				HandleConnectionFailed();
			}
		}
	}

	private void HandleBackgroundTimeout(uint frames, float duration)
	{
		Log.Publish($"[Network] HandleBackgroundTimeout: App was in background for {duration:F1} seconds.");
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null || world.WorldState != EWorldState.Running)
		{
			Log.Publish("[Network] HandleBackgroundTimeout: World not running, ignoring.");
		}
		else if (duration > 180f)
		{
			Log.Warning($"[Network] Background duration ({duration:F1}s) exceeded threshold ({180f}s). Triggering immediate failure.");
			TriggerImmediateFailure($"Background time too long: {duration:F1}s");
		}
		else if (duration > 30f)
		{
			Log.Publish($"[Network] Background duration ({duration:F1}s) requires user prompt. Current FSM state: {_currentState}");
			if (!IsReconnecting)
			{
				ForceToAwaitingUserAction();
			}
			else
			{
				ForceToAwaitingUserAction();
			}
		}
		else
		{
			Log.Publish($"[Network] Background duration ({duration:F1}s) is short. Attempting silent reconnection if needed.");
			if (!IsReconnecting)
			{
				StartReconnectionProcess(BaseGame.DisconnectReason.DS_Timeout);
			}
		}
	}

	public void ForceToAwaitingUserAction()
	{
		Log.Publish("[NetworkManager] Forcing state to AwaitingUserAction.");
		if (IsReconnecting)
		{
			_silentAttemptsCount = 2;
			_autoNonSilentAttemptsCount = 3;
		}
		TransitionTo(State.AwaitingUserAction);
	}

	public void TriggerImmediateFailure(string reason)
	{
		Log.Error("[NetworkManager] Immediate failure triggered. Reason: " + reason);
		ForceQuit("TriggerImmediateFailure");
	}

	public void Dispose()
	{
		if (!_isDisposed)
		{
			_isDisposed = true;
			MonoSingleton<BattleApplicationState>.Instance.OnReconnectionDataTimeOut -= HandleBackgroundTimeout;
			OnSilentReconnectAttemptStarted = null;
			OnAutoNonSilentReconnectStarted = null;
			OnUserNonSilentReconnectStarted = null;
			OnReconnectSucceeded = null;
			OnAllReconnectsFailed = null;
			OnUserPromptRequiredForReconnect = null;
			Log.Publish("[NetworkManager] Disposed.");
		}
	}

	public void ForbidPeerReconnect()
	{
		Log.Publish("[NetworkManager] Forbinden.");
	}
}
