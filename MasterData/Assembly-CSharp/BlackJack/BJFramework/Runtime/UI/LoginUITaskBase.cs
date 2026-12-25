using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.PlayerContext;

namespace BlackJack.BJFramework.Runtime.UI;

public abstract class LoginUITaskBase : UITaskBase
{
	protected enum LoginState
	{
		None,
		Inited,
		StartSDKInit,
		SDKInitEnd,
		StartSDKLogin,
		SDKLoginEnd,
		ReadyForEnterGame,
		StartLoginAgentLogin,
		LoginAgentLoginEnd,
		StartAuthLogin,
		AuthLoginEnd,
		RedirectWaitDisconnect,
		StartSessionLogin,
		SessionLoginEnd,
		StartPlayerInfoInit,
		ReadyForCharacterUI
	}

	protected LoginState m_loginTaskState;

	protected static bool s_sdkInitEnd;

	protected static bool s_sdkLogined;

	protected static DateTime s_sdkLoginTime;

	protected string m_preCachedGameUserId;

	protected string m_authLoginServerAddress;

	protected int m_authLoginServerPort;

	protected string m_authtoken;

	protected string m_gameUserId;

	protected int m_loginChannelId;

	protected int m_bornChannelId;

	protected string m_ecId;

	protected string m_authLoginServerDomain;

	protected string m_lastSessionToken;

	protected bool m_isWaitingForMsgAck;

	protected DateTime m_timeOutTime;

	protected float m_timeoutDelayTime = 10f;

	public LoginUITaskBase(string p1)
		: base(p1)
	{
		m_loginTaskState = LoginState.None;
	}

	protected override void OnStop()
	{
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected virtual void LoginPostUpdateView()
	{
		if (m_loginTaskState != LoginState.None)
		{
			return;
		}
		m_loginTaskState = LoginState.Inited;
		if (IsEditorTestLogin())
		{
			LaunchEnterGameUIWithGameSettingTokenAndServer();
		}
		else if (IsSDKLogin())
		{
			if (s_sdkLogined)
			{
				MakeSDKLoginOut();
			}
			else if (!s_sdkInitEnd)
			{
				StartInitSDK();
			}
			else
			{
				OnSDKInitEnd(p1: true);
			}
		}
		else
		{
			LaunchEnterGameUIWithUIInputAccountAndServer();
		}
	}

	protected virtual bool IsSDKLogin()
	{
		return GameManager.Instance.GameClientSetting.LoginSetting.LoginUseSDK;
	}

	protected virtual bool IsEditorTestLogin()
	{
		return GameManager.Instance.GameClientSetting.LoginSetting.LoginUseSettings;
	}

	protected virtual void StartInitSDK()
	{
		m_loginTaskState = LoginState.StartSDKInit;
		EnableUIInput(p1: false);
	}

	protected virtual void OnSDKInitEnd(bool p1, bool p2 = false)
	{
		m_loginTaskState = LoginState.SDKInitEnd;
		EnableUIInput(p1: true);
		if (p1)
		{
			s_sdkInitEnd = true;
			if (p2)
			{
				m_corutineHelper.StartCorutine(DownloadGameServerLoginAnnouncementBeforeSDKLogin(p1: true, OnDownloadGameServerLoginAnnouncementEndBeforeSDKLogin));
			}
			else if (!s_sdkLogined)
			{
				StartSDKLogin();
			}
			else
			{
				OnSDKLoginEnd(p1: true);
			}
		}
	}

	protected virtual void MakeSDKLoginOut()
	{
		EnableUIInput(p1: false);
	}

	protected virtual void OnSDKLoginOut(bool p1)
	{
		EnableUIInput(p1: true);
		if (p1)
		{
			s_sdkLogined = false;
			if (!s_sdkInitEnd)
			{
				StartInitSDK();
			}
			else
			{
				OnSDKInitEnd(p1: true);
			}
		}
	}

	protected virtual IEnumerator DownloadGameServerLoginAnnouncementBeforeSDKLogin(bool p1, Action<bool, bool> p2)
	{
		EnableUIInput(p1: false);
		if (!IsSDKLogin())
		{
			yield break;
		}
		throw new NotImplementedException();
	}

	protected virtual void OnDownloadGameServerLoginAnnouncementEndBeforeSDKLogin(bool p1, bool p2)
	{
		EnableUIInput(p1: true);
		ShowGameServerLoginAnnouncementUI(() =>
		{
			if (p1)
			{
				if (!s_sdkLogined)
				{
					StartSDKLogin();
				}
				else
				{
					OnSDKLoginEnd(p1: true);
				}
			}
			else
			{
				ShowEnterGameUI();
			}
		});
	}

	protected virtual void StartSDKLogin()
	{
		m_loginTaskState = LoginState.StartSDKLogin;
		EnableUIInput(p1: false);
	}

	protected virtual void OnSDKLoginEnd(bool p1)
	{
		m_loginTaskState = LoginState.SDKLoginEnd;
		EnableUIInput(p1: true);
		if (p1)
		{
			s_sdkLogined = true;
			s_sdkLoginTime = DateTime.Now;
			PostSDKLogin();
		}
	}

	protected virtual void PostSDKLogin()
	{
		if (IsNeedGetPreCachedGameUserId())
		{
			GetPreCachedGameUserId(() =>
			{
				if (IsNeedSelectServer())
				{
					LaunchServerListUI();
				}
				else
				{
					InitServerCtxByServerId(GetLastLoginedServerId());
					LaunchEnterGameUI();
				}
			});
		}
		else if (IsNeedSelectServer())
		{
			LaunchServerListUI();
		}
		else
		{
			InitServerCtxByServerId(GetLastLoginedServerId());
			LaunchEnterGameUI();
		}
	}

	protected virtual bool IsNeedGetPreCachedGameUserId()
	{
		return false;
	}

	protected virtual void GetPreCachedGameUserId(Action p1)
	{
		throw new NotImplementedException();
	}

	protected virtual bool IsNeedSelectServer()
	{
		throw new NotImplementedException();
	}

	protected virtual void LaunchServerListUI()
	{
		m_corutineHelper.StartCorutine(DownloadServerList(OnDownloadServerListEnd));
	}

	protected virtual IEnumerator DownloadServerList(Action<bool> p1)
	{
		EnableUIInput(p1: false);
		throw new NotImplementedException();
	}

	protected virtual void OnDownloadServerListEnd(bool p1)
	{
		EnableUIInput(p1: true);
		if (p1)
		{
			ShowServerListUI();
		}
	}

	protected virtual void ShowServerListUI()
	{
	}

	protected virtual void OnGameServerConfirmed(string p1)
	{
		Debug.Log($"LoginUITask::OnGameServerConfirmed 服务器选择确认: ServerId-{p1}");
		InitServerCtxByServerId(p1);
		LaunchEnterGameUI();
	}

	protected virtual void InitServerCtxByServerId(string p1)
	{
		throw new NotImplementedException();
	}

	protected virtual string GetLastLoginedServerId()
	{
		throw new NotImplementedException();
	}

	protected virtual void LaunchEnterGameUI()
	{
		ShowEnterGameUI();
		m_corutineHelper.StartCorutine(DownloadGameServerLoginAnnouncement(OnDownloadGameServerLoginAnnouncementEnd));
	}

	protected virtual void LaunchEnterGameUIWithGameSettingTokenAndServer()
	{
		GameClientSetting gameClientSetting = GameManager.Instance.GameClientSetting;
		m_gameUserId = gameClientSetting.LoginSetting.LoginAccount;
		m_authtoken = PlayerContextBase.CreateFakeAuthToken(m_gameUserId, "");
		m_authLoginServerAddress = gameClientSetting.LoginSetting.GameServerAddress;
		m_authLoginServerPort = gameClientSetting.LoginSetting.GameServerPort;
		LaunchEnterGameUI();
	}

	protected virtual void LaunchEnterGameUIWithUIInputAccountAndServer()
	{
		if (LoadLastLoginWithUIInputInfo(out m_gameUserId, out m_authLoginServerAddress, out m_authLoginServerPort))
		{
			m_authtoken = PlayerContextBase.CreateFakeAuthToken(m_gameUserId, "");
		}
		LaunchEnterGameUI();
	}

	protected virtual bool LoadLastLoginWithUIInputInfo(out string p1, out string p2, out int p3)
	{
		throw new NotImplementedException();
	}

	protected virtual IEnumerator DownloadGameServerLoginAnnouncement(Action<bool> p1)
	{
		if (!IsSDKLogin())
		{
			yield break;
		}
		throw new NotImplementedException();
	}

	protected virtual void OnDownloadGameServerLoginAnnouncementEnd(bool p1)
	{
		EnableUIInput(p1: true);
		if (p1)
		{
			ShowGameServerLoginAnnouncementUI();
		}
	}

	protected virtual void ShowGameServerLoginAnnouncementUI(Action p1 = null)
	{
		throw new NotImplementedException();
	}

	protected virtual void ShowEnterGameUI()
	{
		m_loginTaskState = LoginState.ReadyForEnterGame;
	}

	protected virtual void OnEnterGameConfirmed()
	{
		EnableUIInput(p1: false);
		m_corutineHelper.StartCorutine(StartLoginAgentLogin(LoginAgentLoginEnd));
	}

	protected virtual IEnumerator StartLoginAgentLogin(Action<int, string, string> p1)
	{
		m_loginTaskState = LoginState.StartLoginAgentLogin;
		throw new NotImplementedException();
	}

	protected virtual void LoginAgentLoginEnd(int p1, string p2, string p3)
	{
		m_loginTaskState = LoginState.LoginAgentLoginEnd;
		if (p1 == 0)
		{
			m_authtoken = p3;
			m_gameUserId = p2;
			StartAuthLogin();
		}
		else
		{
			m_authtoken = null;
			m_gameUserId = null;
		}
	}

	protected virtual void StartAuthLogin()
	{
		m_loginTaskState = LoginState.StartAuthLogin;
		if (!GameManager.Instance.InitlizeBeforeGameAuthLogin(m_gameUserId))
		{
			Debug.LogError($"LoginUITask::InitlizeBeforeGameServerLogin fail: address: {m_authLoginServerAddress},  port: {m_authLoginServerPort} authToken: {m_authtoken}");
			ClearGameServerLoginState();
			ShowEnterGameUI();
			return;
		}
		RegisterNetEvent();
		if (!StartGameAuthLogin())
		{
			Debug.LogError($"StartAuthLogin fail {m_authLoginServerAddress} {m_authLoginServerDomain} {m_authLoginServerPort} {m_authtoken}");
			ClearGameServerLoginState();
			ShowEnterGameUI();
		}
		else
		{
			StartWaitingMsgAck(m_timeoutDelayTime);
		}
	}

	protected virtual bool StartGameAuthLogin()
	{
		return GameManager.Instance.PlayerContext.StartGameAuthLogin(m_authLoginServerAddress, m_authLoginServerPort, m_authtoken, "", m_loginChannelId, m_bornChannelId, m_authLoginServerDomain);
	}

	protected virtual void StartSessionLogin()
	{
		Debug.Log("LoginUITask::StartSessionLogin");
		m_loginTaskState = LoginState.StartSessionLogin;
		PlayerContextBase playerContext = GameManager.Instance.PlayerContext;
		if (playerContext == null)
		{
			if (!GameManager.Instance.InitlizeBeforeGameAuthLogin(m_gameUserId))
			{
				Debug.LogError($"InitlizeBeforeGameServerLogin fail: address {m_authLoginServerAddress}, port {m_authLoginServerPort}, authToken {m_authtoken}");
				ClearGameServerLoginState();
				ShowEnterGameUI();
				return;
			}
			RegisterNetEvent();
			playerContext = GameManager.Instance.PlayerContext;
			playerContext.SetSessionToken(m_lastSessionToken, m_loginChannelId, m_bornChannelId);
		}
		playerContext.SetECID(m_ecId);
		if (!StartGameSessionLogin())
		{
			Debug.LogError("StartGameSessionLogin fail");
			ClearGameServerLoginState();
			ShowEnterGameUI();
		}
		else
		{
			StartWaitingMsgAck(m_timeoutDelayTime);
		}
	}

	protected virtual bool StartGameSessionLogin()
	{
		return GameManager.Instance.PlayerContext.StartGameSessionLogin();
	}

	protected virtual void StartPlayerInfoInitReq()
	{
	}

	protected virtual void LauncheMainUI()
	{
		throw new NotImplementedException();
	}

	protected virtual void OnWaitingMsgAckOutTime()
	{
		throw new NotImplementedException();
	}

	protected void StartWaitingMsgAck(float p1)
	{
		m_isWaitingForMsgAck = true;
		m_timeOutTime = Timer.m_currTime.AddSeconds(p1);
	}

	protected void StopWaitingMsgAck()
	{
		m_isWaitingForMsgAck = false;
	}

	protected void ClearGameServerLoginState()
	{
		Debug.Log("LoginUITaskBase::ClearGameServerLoginState");
		EnableUIInput(p1: true);
		m_loginTaskState = LoginState.ReadyForEnterGame;
		GameManager.Instance.Clear4Return2Login(p1: false);
		m_authtoken = null;
		m_gameUserId = null;
		m_lastSessionToken = null;
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_isWaitingForMsgAck && Timer.m_currTime > m_timeOutTime)
		{
			m_isWaitingForMsgAck = false;
			OnWaitingMsgAckOutTime();
		}
	}

	protected virtual void OnGameServerConnected()
	{
		throw new NotImplementedException();
	}

	protected virtual void OnGameServerDisconnected()
	{
		if (m_loginTaskState == LoginState.RedirectWaitDisconnect)
		{
			StartSessionLogin();
		}
	}

	protected virtual void OnGameServerNetworkError()
	{
		throw new NotImplementedException();
	}

	protected virtual bool OnLoginByAuthTokenAck(int p1, string p2, bool p3)
	{
		Debug.Log($"LoginUITask::OnLoginByAuthTokenAck ret {p1} sessionToken {p2}");
		if (m_loginTaskState != LoginState.StartAuthLogin)
		{
			Debug.LogError($"LoginUITask::OnLoginByAuthTokenAck state error");
			ClearGameServerLoginState();
			return false;
		}
		StopWaitingMsgAck();
		m_loginTaskState = LoginState.AuthLoginEnd;
		if (p1 != 0)
		{
			ClearGameServerLoginState();
			return false;
		}
		if (p3)
		{
			m_loginTaskState = LoginState.RedirectWaitDisconnect;
			GameManager.Instance.PlayerContext.Disconnect();
			return true;
		}
		StartPlayerInfoInitReq();
		return true;
	}

	protected virtual bool OnLoginBySessionTokenAck(int p1)
	{
		Debug.Log($"LoginUITask::OnLoginBySessionTokenAck: ret {p1} ");
		if (m_loginTaskState != LoginState.StartSessionLogin)
		{
			Debug.LogError("LoginUITask::OnLoginBySessionTokenAck state error");
			return false;
		}
		StopWaitingMsgAck();
		m_loginTaskState = LoginState.SessionLoginEnd;
		if (p1 != 0)
		{
			ClearGameServerLoginState();
			ShowEnterGameUI();
			Debug.LogError($"LoginUITask::OnLoginBySessionTokenAck fail ret={p1}");
			return false;
		}
		StartPlayerInfoInitReq();
		return true;
	}

	protected virtual void OnConfigDataMd5InfoNtf(string p1, string p2, string p3)
	{
		Debug.LogError($"{p1} MD5 Not Match!Local MD5 {p2}, Server MD5 {p3}");
	}

	protected virtual void OnPlayerInfoInitEnd()
	{
	}

	private void RegisterNetEvent()
	{
		PlayerContextBase playerContext = GameManager.Instance.PlayerContext;
		playerContext.EventOnGameServerConnected += OnGameServerConnected;
		playerContext.EventOnGameServerDisconnected += OnGameServerDisconnected;
		playerContext.EventOnGameServerNetworkError += OnGameServerNetworkError;
		playerContext.EventOnLoginByAuthTokenAck += OnLoginByAuthTokenAck;
		playerContext.EventOnLoginBySessionTokenAck += OnLoginBySessionTokenAck;
	}

	private void UnRegisterNetEvent()
	{
		PlayerContextBase playerContext = GameManager.Instance.PlayerContext;
		if (playerContext != null)
		{
			playerContext.EventOnGameServerConnected -= OnGameServerConnected;
			playerContext.EventOnGameServerDisconnected -= OnGameServerDisconnected;
			playerContext.EventOnGameServerNetworkError -= OnGameServerNetworkError;
			playerContext.EventOnLoginByAuthTokenAck -= OnLoginByAuthTokenAck;
			playerContext.EventOnLoginBySessionTokenAck -= OnLoginBySessionTokenAck;
		}
	}
}
