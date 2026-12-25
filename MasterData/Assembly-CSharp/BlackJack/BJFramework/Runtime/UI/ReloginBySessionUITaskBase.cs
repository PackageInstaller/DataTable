using System;

namespace BlackJack.BJFramework.Runtime.UI;

public abstract class ReloginBySessionUITaskBase : UITaskBase
{
	public const string ReloginUITaskModeWaitForReloginConfirm = "WaitForReloginConfirm";

	public const string ReloginUITaskModeWaitForReloginProcessing = "WaitForReloginProcessing";

	public const string ReloginUITaskModeWaitReturnToLoginConfirm = "WaitReturnToLoginConfirm";

	public const string ReloginUITaskModePromptToLoginAgain = "PromptToLoginAgain";

	public const string ReloginUITaskModeTryToReconnectAutomatically = "TryToReconnectAutomatically";

	public const string ReloginUITaskModeBundleDataVersionMisMatch = "BundleDataVersionMisMatch";

	protected bool m_waitForStartGameSessionLogin;

	protected bool m_raiseCriticalDataCacheDirty;

	private DateTime m_reloginCoolDownTime = DateTime.MinValue;

	private bool m_isNeedShowWaitForReloginWhenCoolDown;

	private const float ReloginCoolDownTime = 5f;

	public static event Action EventOnReloginSuccess;

	public ReloginBySessionUITaskBase(string p1)
		: base(p1)
	{
	}

	public override void InitlizeBeforeManagerStartIt()
	{
		base.InitlizeBeforeManagerStartIt();
		RegisterModesDefine("WaitForReloginConfirm", "WaitForReloginProcessing", "WaitReturnToLoginConfirm", "PromptToLoginAgain", "TryToReconnectAutomatically", "BundleDataVersionMisMatch");
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		EventOnReloginSuccess += (p1 as ReloginBySessionUIIntent).m_onReloginSuccessCallBack;
		RegisterNetworkEvent();
		m_raiseCriticalDataCacheDirty = false;
		return base.OnStart(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		if (p1 is ReloginBySessionUIIntent { m_onReloginSuccessCallBack: not null } reloginBySessionUIIntent)
		{
			EventOnReloginSuccess += reloginBySessionUIIntent.m_onReloginSuccessCallBack;
		}
		return true;
	}

	protected override void OnStop()
	{
		EventOnReloginSuccess = null;
		UnregisterNetworkEvent();
		base.OnStop();
	}

	protected override void OnTick()
	{
		if (m_reloginCoolDownTime != DateTime.MinValue && m_reloginCoolDownTime <= Timer.m_currTime)
		{
			m_reloginCoolDownTime = DateTime.MinValue;
			if (m_isNeedShowWaitForReloginWhenCoolDown)
			{
				m_isNeedShowWaitForReloginWhenCoolDown = false;
				ShowWaitForReloginConfirmUI();
			}
		}
	}

	protected virtual void StartRelogin()
	{
		Debug.Log("ReloginBySessionUITaskBase StartRelogin");
		if (!GameManager.Instance.PlayerContext.CheckForSessionLogin())
		{
			Debug.Log("ReloginBySessionUITaskBase Disconnect first");
			if (GameManager.Instance.PlayerContext.Disconnect())
			{
				m_waitForStartGameSessionLogin = true;
				return;
			}
		}
		m_reloginCoolDownTime = Timer.m_currTime.AddSeconds(5.0);
		if (!GameManager.Instance.PlayerContext.StartGameSessionLogin())
		{
			Debug.LogError("ReloginBySessionUITaskBase StartGameSessionLogin fail");
			ShowErrorMsg("服务器连接超时!");
			ShowWaitReturnToLoginConfirmUI();
			ShowWaitForReloginConfirmUI();
		}
	}

	protected virtual void ShowErrorMsg(string p1)
	{
		throw new NotImplementedException();
	}

	protected virtual void ShowWaitForReloginConfirmUI()
	{
		if (m_reloginCoolDownTime != DateTime.MinValue)
		{
			m_isNeedShowWaitForReloginWhenCoolDown = true;
			ShowWaitForReloginProcessingUI();
		}
		else
		{
			SetCurrentMode("WaitForReloginConfirm");
			StartUpdatePipeLine(null, p2: true);
		}
	}

	protected virtual void ShowCloseUI()
	{
		SetCurrentMode("Close");
		StartUpdatePipeLine(null, p2: true);
	}

	protected virtual void ShowWaitForReloginProcessingUI()
	{
		SetCurrentMode("WaitForReloginProcessing");
		StartUpdatePipeLine(null, p2: true);
	}

	protected void ShowWaitReturnToLoginConfirmUI()
	{
		SetCurrentMode("WaitReturnToLoginConfirm");
		StartUpdatePipeLine(null, p2: true);
	}

	protected void ShowBundleDataVersionMisMatchUI()
	{
		SetCurrentMode("BundleDataVersionMisMatch");
		StartUpdatePipeLine(null, p2: true);
	}

	protected virtual void OnRetryLoginButtonClicked(UIControllerBase p1)
	{
		Debug.Log("OnRetryLoginButtonClicked");
		if (IsUIInputEnable)
		{
			EnableUIInput(p1: false);
			ShowWaitForReloginProcessingUI();
			StartRelogin();
		}
	}

	protected virtual void OnReturnToLoginConfirmButtonClicked(UIControllerBase p1)
	{
		Debug.Log("OnReturnToLoginConfirmButtonClicked");
		EnableUIInput(p1: false);
		Stop();
		GameManager.Instance.Return2Login(m_raiseCriticalDataCacheDirty);
	}

	protected virtual bool IsNeedCheckLocalDataCache()
	{
		return false;
	}

	protected virtual void RegisterNetworkEvent()
	{
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected += OnGameServerDisconnected;
		GameManager.Instance.PlayerContext.EventOnGameServerNetworkError += OnGameServerNetworkError;
		GameManager.Instance.PlayerContext.EventOnLoginBySessionTokenAck += OnLoginBySessionTokenAck;
		GameManager.Instance.PlayerContext.EventOnGameServerDataUnsyncNotify += OnGameServerDataUnsyncNotify;
		GameManager.Instance.PlayerContext.EventOnPlayerInfoInitAck += OnPlayerInfoInitAck;
		GameManager.Instance.PlayerContext.EventOnPlayerInfoInitEnd += OnPlayerInfoInitEnd;
		Debug.Log("ReLogin::RegisterNetworkEvent");
	}

	protected virtual void UnregisterNetworkEvent()
	{
		if (GameManager.Instance.PlayerContext != null)
		{
			GameManager.Instance.PlayerContext.EventOnGameServerDisconnected -= OnGameServerDisconnected;
			GameManager.Instance.PlayerContext.EventOnGameServerNetworkError -= OnGameServerNetworkError;
			GameManager.Instance.PlayerContext.EventOnLoginBySessionTokenAck -= OnLoginBySessionTokenAck;
			GameManager.Instance.PlayerContext.EventOnGameServerDataUnsyncNotify -= OnGameServerDataUnsyncNotify;
			GameManager.Instance.PlayerContext.EventOnPlayerInfoInitAck -= OnPlayerInfoInitAck;
			GameManager.Instance.PlayerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
		}
		Debug.Log("ReLogin::UnregisterNetworkEvent");
	}

	protected virtual bool OnLoginBySessionTokenAck(int p1)
	{
		Debug.Log("ReloginBySessionUITaskBase OnLoginBySessionTokenAck lret=" + p1);
		switch (p1)
		{
		case 0:
			if (!GameManager.Instance.PlayerContext.SendPlayerInfoReqOnReloginBySession(IsNeedCheckLocalDataCache()))
			{
				Debug.LogError("ReloginBySessionUITaskBase SendPlayerInfoReqOnReloginBySession fail");
				ShowWaitForReloginConfirmUI();
				return true;
			}
			return false;
		case -4:
			Debug.LogError("OnLoginBySessionTokenAck -5 login conflict");
			ShowWaitForReloginConfirmUI();
			return false;
		case -13:
			Debug.LogError("OnLoginBySessionTokenAck -13 login queue sign expired");
			ShowWaitForReloginConfirmUI();
			return false;
		default:
			Debug.LogError($"OnLoginBySessionTokenAck {p1}");
			ShowWaitReturnToLoginConfirmUI();
			return false;
		}
	}

	protected virtual void OnPlayerInfoInitAck(object p1)
	{
		Debug.Log("ReloginBySessionUITaskBase OnPlayerInfoInitAck");
		if (!GameManager.Instance.PlayerContext.IsPlayerInfoInitAck4CheckOnly(p1))
		{
			return;
		}
		if (GameManager.Instance.PlayerContext.IsDataCacheDirtyByPlayerInfoInitAck(p1, out m_raiseCriticalDataCacheDirty) && m_raiseCriticalDataCacheDirty)
		{
			Debug.Log("CriticalDataCacheDirty");
			ShowWaitReturnToLoginConfirmUI();
			return;
		}
		GameManager.Instance.Clear4Relogin();
		if (!GameManager.Instance.PlayerContext.SendPlayerInfoReqOnReloginBySession(p1: false))
		{
			Debug.LogError("ReloginBySessionUITaskBase SendPlayerInfoReqOnReloginBySession fail");
			ShowWaitForReloginConfirmUI();
		}
	}

	protected virtual void OnPlayerInfoInitEnd()
	{
		Debug.Log("ReloginBySessionUITaskBase OnPlayerInfoInitEnd");
		Action action = null;
		action = EventOnReloginSuccess;
		Stop();
		action?.Invoke();
	}

	protected virtual void OnGameServerDataUnsyncNotify()
	{
		Debug.LogError("ReloginBySessionUITaskBase OnGameServerDataUnsyncNotify");
		ShowWaitReturnToLoginConfirmUI();
	}

	protected virtual void OnGameServerNetworkError()
	{
		Debug.LogError("ReloginBySessionUITaskBase OnGameServerNetworkError");
		if (m_currMode == "WaitForReloginProcessing")
		{
			ShowWaitForReloginConfirmUI();
		}
		else if (m_currMode == "TryToReconnectAutomatically")
		{
			ShowWaitForReloginConfirmUI();
		}
	}

	protected virtual void OnGameServerDisconnected()
	{
		Debug.LogError("ReloginBySessionUITaskBase OnGameServerDisconnected");
		if (m_waitForStartGameSessionLogin)
		{
			m_waitForStartGameSessionLogin = false;
			if (!GameManager.Instance.PlayerContext.StartGameSessionLogin())
			{
				Debug.LogError("ReloginBySessionUITaskBase StartGameSessionLogin fail");
				ShowErrorMsg("StartGameSessionLoginFail");
				ShowWaitReturnToLoginConfirmUI();
				ShowWaitForReloginConfirmUI();
			}
		}
		else if (m_currMode == "WaitForReloginProcessing")
		{
			ShowWaitForReloginConfirmUI();
		}
		else if (m_currMode == "TryToReconnectAutomatically")
		{
			ShowWaitForReloginConfirmUI();
		}
	}
}
