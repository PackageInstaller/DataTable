using System;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime.TaskNs;

public class NetWorkTransactionTask : Task
{
	protected bool m_blockedUI;

	protected bool m_autoRetry;

	protected float m_timeout;

	protected bool m_isTimeOuted;

	protected DateTime? m_timeoutTime;

	protected DateTime m_showWaitingUITime;

	protected bool m_isUIWaitingShown;

	protected bool m_isReturnToLoginByDirtyData;

	protected bool m_isLaunchedReloginUITask;

	public static int m_delayTimeForUIWaiting = 1;

	public const float TimeOutForEditor = 60f;

	private bool m_isNetworkError;

	public bool IsNetworkError => m_isNetworkError;

	public static event Action<bool> EventShowUIWaiting;

	public static event Action<bool> EventReturnToLoginUI;

	public static event Action<Action> EventReLoginBySession;

	public NetWorkTransactionTask(float _1 = 10f, bool _1 = true, bool _1 = false)
		: base(null)
	{
		m_timeout = _1;
		DateTime now = DateTime.Now;
		if ((double)m_timeout > 0.001)
		{
			if (Application.isEditor)
			{
				m_timeoutTime = now.AddSeconds(60.0);
			}
			else
			{
				m_timeoutTime = now.AddSeconds(m_timeout);
			}
		}
		m_blockedUI = _1;
		m_showWaitingUITime = now.AddSeconds(m_delayTimeForUIWaiting);
		m_autoRetry = _1;
	}

	public void SetAutoRetry()
	{
		m_autoRetry = true;
	}

	protected override bool OnStart(object _1, Action<bool> _1)
	{
		Debug.Log($"{GetType().Name}::OnStart");
		RegisterNetworkEvent();
		if (m_blockedUI)
		{
			UIManager.Instance.GlobalUIInputEnable(GetType().Name, _1: false);
		}
		if (!StartNetWorking())
		{
			Debug.Log($"NetWorkTask type = {GetType()}, StartNetWorking failed");
			OnNetworkError();
		}
		UIManager.Instance.EventReturnToLoginUI += OnUIManagerReturnToLoginUI;
		return true;
	}

	protected override void OnStop()
	{
		Debug.Log($"{GetType().Name}::OnStop");
		if (GameManager.Instance.PlayerContext != null)
		{
			UnregisterNetworkEvent();
		}
		if (m_blockedUI)
		{
			UIManager.Instance.GlobalUIInputEnable(GetType().Name, _1: true);
		}
		if (m_isUIWaitingShown)
		{
			m_isUIWaitingShown = false;
			if (EventShowUIWaiting != null)
			{
				EventShowUIWaiting(obj: false);
			}
		}
		UIManager.Instance.EventReturnToLoginUI -= OnUIManagerReturnToLoginUI;
	}

	protected override void OnPause()
	{
		Debug.Log($"{GetType().Name}::OnPause");
		if (m_blockedUI)
		{
			UIManager.Instance.GlobalUIInputEnable(GetType().Name, _1: true);
		}
	}

	protected override bool OnResume(object _1 = null, Action<bool> _1 = null)
	{
		if (m_blockedUI)
		{
			UIManager.Instance.GlobalUIInputEnable(GetType().Name, _1: false);
		}
		return base.OnResume(_1, _1);
	}

	protected virtual bool StartNetWorking()
	{
		return true;
	}

	protected virtual void OnTransactionComplete()
	{
		if (m_isNetworkError && m_isTimeOuted)
		{
			OnRecoverFromNetWorkError();
		}
		Stop();
	}

	protected virtual void RegisterNetworkEvent()
	{
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected += OnGameServerDisconnected;
		GameManager.Instance.PlayerContext.EventOnGameServerNetworkError += OnGameServerNetworkError;
		GameManager.Instance.PlayerContext.EventOnGameServerDataUnsyncNotify += OnGameServerDataUnsyncNotify;
	}

	protected virtual void UnregisterNetworkEvent()
	{
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected -= OnGameServerDisconnected;
		GameManager.Instance.PlayerContext.EventOnGameServerNetworkError -= OnGameServerNetworkError;
		GameManager.Instance.PlayerContext.EventOnGameServerDataUnsyncNotify -= OnGameServerDataUnsyncNotify;
	}

	protected override void OnTick()
	{
		if (m_isReturnToLoginByDirtyData)
		{
			return;
		}
		DateTime now = DateTime.Now;
		if (!m_isUIWaitingShown && now > m_showWaitingUITime)
		{
			m_isUIWaitingShown = true;
			if (EventShowUIWaiting != null)
			{
				EventShowUIWaiting(obj: true);
			}
		}
		if (!m_isTimeOuted && m_timeoutTime.HasValue)
		{
			DateTime value = now;
			DateTime? timeoutTime = m_timeoutTime;
			if (value > timeoutTime)
			{
				m_isTimeOuted = true;
				OnTimeOut();
			}
		}
	}

	protected virtual void OnTimeOut()
	{
		m_isNetworkError = true;
		Debug.Log($"NetWorkTask type = {GetType()}, OnTimeOut");
		OnNetworkError();
	}

	protected virtual void OnGameServerDataUnsyncNotify()
	{
		m_isNetworkError = true;
		m_isReturnToLoginByDirtyData = true;
		Stop();
		if (EventReturnToLoginUI != null)
		{
			EventReturnToLoginUI(obj: true);
		}
	}

	protected virtual void OnGameServerNetworkError()
	{
		Debug.Log($"NetWorkTask type = {GetType()}, OnGameServerNetworkError");
		m_isNetworkError = true;
		OnNetworkError();
	}

	protected virtual void OnGameServerDisconnected()
	{
		Debug.Log($"NetWorkTask type = {GetType()}, OnGameServerDisconnected");
		m_isNetworkError = true;
		OnNetworkError();
	}

	protected void OnNetworkError()
	{
		if (State == TaskState.Paused || State == TaskState.Stopped || m_isLaunchedReloginUITask)
		{
			return;
		}
		if (!m_autoRetry)
		{
			Stop();
			m_isLaunchedReloginUITask = true;
			if (EventReLoginBySession != null)
			{
				EventReLoginBySession(null);
			}
			return;
		}
		Pause();
		if (m_isUIWaitingShown)
		{
			m_isUIWaitingShown = false;
			EventShowUIWaiting(obj: false);
		}
		m_isLaunchedReloginUITask = true;
		if (EventReLoginBySession != null)
		{
			EventReLoginBySession(OnReLoginSuccess);
		}
	}

	protected void OnRecoverFromNetWorkError()
	{
		DateTime now = DateTime.Now;
		m_isLaunchedReloginUITask = false;
		Resume();
		m_isTimeOuted = false;
		if ((double)m_timeout > 0.001)
		{
			m_timeoutTime = now.AddSeconds(m_timeout);
		}
		if (m_isUIWaitingShown)
		{
			m_isUIWaitingShown = false;
			if (EventShowUIWaiting != null)
			{
				EventShowUIWaiting(obj: false);
			}
		}
		m_showWaitingUITime = now.AddSeconds(m_delayTimeForUIWaiting);
		m_isNetworkError = false;
	}

	protected virtual void OnReLoginSuccess()
	{
		if (State == TaskState.Stopped)
		{
			return;
		}
		OnRecoverFromNetWorkError();
		if (!StartNetWorking())
		{
			if (m_autoRetry)
			{
				ExecAfterTicks(OnNetworkError, 1uL);
			}
			m_autoRetry = false;
		}
	}

	protected virtual void OnUIManagerReturnToLoginUI(bool _1)
	{
		Stop();
	}
}
