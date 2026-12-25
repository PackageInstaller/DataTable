using System;
using BlackJack.Utils;

namespace BlackJack.BJFramework.Runtime.PlayerContext;

public abstract class PlayerContextBase : ITickable, IPlayerContextNetworkEventHandler
{
	protected IPlayerContextNetworkClient m_networkClient;

	protected TinyCorutineHelper m_tinyCorutineHelper = new TinyCorutineHelper();

	protected PlayerContextStateMachine m_fsm = new PlayerContextStateMachine();

	protected string m_deviceId;

	protected string m_clientVersion;

	private int m_loginChannelId;

	private int m_bornChannelId;

	private string m_localization;

	private string m_ecId;

	protected string m_sessionToken;

	protected bool m_inited;

	private DateTime? m_serverTimeSynced;

	private DateTime m_localTimeAtServerTimeSynced;

	private DateTime m_currTickServerTime = DateTime.MinValue;

	private bool m_isBlockNetwork;

	public event Action EventOnGameServerConnected;

	public event Action EventOnGameServerNetworkError;

	public event Action EventOnGameServerDisconnected;

	public event Func<int, string, bool, bool> EventOnLoginByAuthTokenAck;

	public event Func<int, bool> EventOnLoginBySessionTokenAck;

	public virtual event Action EventOnGameServerDataUnsyncNotify;

	public virtual event Action<object> EventOnPlayerInfoInitAck;

	public virtual event Action EventOnPlayerInfoInitEnd;

	public static PlayerContextBase GetInstance()
	{
		return GameManager.Instance.PlayerContext;
	}

	public virtual void InitWithNetworkClient(IPlayerContextNetworkClient p1)
	{
		m_networkClient = p1;
		m_networkClient.RegConnectionLogEvent(Debug.Log);
		m_fsm.SetStateWithoutCheck(1);
	}

	public bool IsInited()
	{
		return m_inited;
	}

	public void BlockNetworkClient(bool p1)
	{
		m_isBlockNetwork = p1;
		m_networkClient.BlockProcessMsg(p1);
	}

	public bool IsBlockNetworkClient()
	{
		return m_isBlockNetwork;
	}

	protected void OnPlayerInfoInitEndNtf()
	{
		m_inited = true;
	}

	public abstract bool IsDataCacheDirtyByPlayerInfoInitAck(object p1, out bool p2);

	public abstract bool IsPlayerInfoInitAck4CheckOnly(object p1);

	protected void SyncServerTime(DateTime p1)
	{
		m_serverTimeSynced = p1;
		m_localTimeAtServerTimeSynced = DateTime.Now;
	}

	public DateTime GetCurrServerTime()
	{
		if (!m_serverTimeSynced.HasValue)
		{
			return DateTime.Now;
		}
		return m_serverTimeSynced.Value.Add(DateTime.Now - m_localTimeAtServerTimeSynced);
	}

	public DateTime GetCurrTickServerTime()
	{
		return m_currTickServerTime;
	}

	public bool Disconnect()
	{
		return m_networkClient.Disconnect();
	}

	public virtual bool StartGameAuthLogin(string p1, int p2, string p3, string p4, int p5, int p6, string p7)
	{
		Debug.Log($"PlayerContextBase.StartGameAuthLogin serverAddress={p1} serverDomain={p7} port={p2} token={p3}");
		if (m_networkClient == null)
		{
			Debug.LogError("PlayerContextBase.StartGameAuthLogin m_networkClient is null");
			return false;
		}
		if (m_fsm.SetStateCheck(PlayerContextStateMachine.EventCode.OnAuthLoginStart) == PlayerContextStateMachine.StateCode.Invalid)
		{
			Debug.LogError("PlayerContextBase.StartGameAuthLogin state error");
			return false;
		}
		m_deviceId = GetDeviceId();
		m_clientVersion = GetClientVersion();
		m_localization = p4;
		m_loginChannelId = p5;
		m_bornChannelId = p6;
		if (!m_networkClient.LoginByAuthToken(p1, p2, p3, m_clientVersion, m_deviceId, p4, p5, p6, p7))
		{
			Debug.LogError("PlayerContextBase.StartGameAuthLogin m_networkClient.LoginByAuthToken fail");
			return false;
		}
		return true;
	}

	public void SetSessionToken(string p1, int p2, int p3)
	{
		m_sessionToken = p1;
		m_loginChannelId = p2;
		m_bornChannelId = p3;
	}

	public virtual string GetSessionToken()
	{
		return m_sessionToken;
	}

	public void SetECID(string p1)
	{
		m_ecId = p1;
	}

	public virtual bool StartGameSessionLogin()
	{
		Debug.Log("PlayerContextBase.StartGameSessionLogin");
		if (string.IsNullOrEmpty(GetSessionToken()))
		{
			return false;
		}
		if (m_fsm.SetStateCheck(PlayerContextStateMachine.EventCode.OnSessionLoginStart) == PlayerContextStateMachine.StateCode.Invalid)
		{
			Debug.LogError($"PlayerContextBase.StartGameSessionLogin LoginBySessionToken SetStateCheck fail! currState: {m_fsm.StateEnumValue}");
			return false;
		}
		m_clientVersion = GetClientVersion();
		if (!m_networkClient.LoginBySessionToken(GetSessionToken(), m_clientVersion, m_localization, m_loginChannelId, m_bornChannelId, m_ecId))
		{
			Debug.LogError("PlayerContextBase.StartGameSessionLogin LoginBySessionToken fail");
			return false;
		}
		return true;
	}

	public virtual bool SendPlayerInfoInitReq()
	{
		throw new NotImplementedException();
	}

	public virtual bool SendPlayerInfoReqOnReloginBySession(bool p1)
	{
		throw new NotImplementedException();
	}

	public virtual bool SendWorldEnterReqOnReloginBySession()
	{
		throw new NotImplementedException();
	}

	public virtual bool CheckForSessionLogin()
	{
		Debug.Log($"PlayerContenxtBase::CheckForSessionLogin before state: {m_fsm.StateEnumValue}");
		return m_fsm.SetStateCheck(PlayerContextStateMachine.EventCode.OnSessionLoginStart, PlayerContextStateMachine.StateCode.Invalid, p3: true) != PlayerContextStateMachine.StateCode.Invalid;
	}

	public static string CreateFakeAuthToken(string p1, string p2)
	{
		return $"1|{p1}|{p1}|{p2}|Self|8888|0|0";
	}

	protected virtual string GetDeviceId()
	{
		throw new NotImplementedException();
	}

	public virtual string GetClientVersion()
	{
		throw new NotImplementedException();
	}

	public virtual void OnGameServerConnected()
	{
		Debug.Log("PlayerContextBase OnGameServerConnected");
		m_fsm.SetStateCheck(PlayerContextStateMachine.EventCode.OnConnected);
		if (EventOnGameServerConnected != null)
		{
			EventOnGameServerConnected();
		}
		else
		{
			Debug.Log("PlayerContextBase::OnGameServerConnected::EventOnGameServerConnected == null");
		}
	}

	public virtual void OnGameServerDisconnected()
	{
		Debug.Log("PlayerContextBase OnGameServerDisconnected");
		m_fsm.SetStateCheck(PlayerContextStateMachine.EventCode.OnDisconnected);
		m_networkClient.Close();
		if (EventOnGameServerDisconnected != null)
		{
			EventOnGameServerDisconnected();
		}
		else
		{
			Debug.Log("PlayerContextBase::OnGameServerDisconnected::EventOnGameServerDisconnected == null");
		}
	}

	public virtual void OnGameServerError(int p1, string p2 = null)
	{
		Debug.LogError($"PlayerContextBase OnGameServerError {p1}");
		if (p2 != null)
		{
			Debug.LogError($"PlayerContextBase OnGameServerError Msg={p2}");
		}
		m_fsm.SetStateCheck(PlayerContextStateMachine.EventCode.OnDisconnected);
		if (EventOnGameServerNetworkError != null)
		{
			EventOnGameServerNetworkError();
		}
	}

	public virtual void OnLoginByAuthTokenAck(int p1, bool p2, string p3)
	{
		Debug.Log($"PlayerContextBase OnLoginByAuthTokenAck result={p1} sessionToken={p3}");
		if (p1 != 0)
		{
			m_fsm.SetStateCheck(6);
		}
		else
		{
			if (p2)
			{
				m_fsm.SetStateCheck(5);
			}
			else
			{
				m_fsm.SetStateCheck(4);
			}
			m_sessionToken = p3;
		}
		if (EventOnLoginByAuthTokenAck != null)
		{
			EventOnLoginByAuthTokenAck(p1, m_sessionToken, p2);
		}
	}

	public virtual void OnLoginBySessionTokenAck(int p1)
	{
		Debug.Log($"PlayerContextBase OnLoginBySessionTokenAck result={p1}");
		if (p1 != 0)
		{
			m_fsm.SetStateCheck(PlayerContextStateMachine.EventCode.OnSessionLoginAckFail);
		}
		else
		{
			m_fsm.SetStateCheck(PlayerContextStateMachine.EventCode.OnSessionLoginAckOk);
		}
		if (EventOnLoginBySessionTokenAck != null)
		{
			EventOnLoginBySessionTokenAck(p1);
		}
	}

	public virtual void OnGameServerMessage(object p1, int p2)
	{
		if (false)
		{
			OnGameServerMessageExtend(p1, p2);
		}
	}

	protected virtual void OnGameServerMessageExtend(object p1, int p2)
	{
		Debug.LogError($"OnGameServerMessageExtend msgid={p2}");
	}

	public virtual void Tick()
	{
		DateTime currTickServerTime = m_currTickServerTime;
		m_currTickServerTime = GetCurrServerTime();
		if (currTickServerTime.AddMinutes(1.0) < m_currTickServerTime)
		{
			OnTimeJumped();
		}
		if (m_networkClient != null)
		{
			m_networkClient.Tick();
		}
		m_tinyCorutineHelper.Tick();
	}

	protected virtual void OnTimeJumped()
	{
	}
}
