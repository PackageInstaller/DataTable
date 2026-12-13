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

	public virtual void InitWithNetworkClient(IPlayerContextNetworkClient _1)
	{
		m_networkClient = _1;
		m_networkClient.RegConnectionLogEvent(Debug.Log);
		m_fsm.SetStateWithoutCheck(1);
	}

	public bool IsInited()
	{
		return m_inited;
	}

	public void BlockNetworkClient(bool _1)
	{
		m_isBlockNetwork = _1;
		m_networkClient.BlockProcessMsg(_1);
	}

	public bool IsBlockNetworkClient()
	{
		return m_isBlockNetwork;
	}

	protected void OnPlayerInfoInitEndNtf()
	{
		m_inited = true;
	}

	public abstract bool IsDataCacheDirtyByPlayerInfoInitAck(object _1, out bool _1);

	public abstract bool IsPlayerInfoInitAck4CheckOnly(object _1);

	protected void SyncServerTime(DateTime _1)
	{
		m_serverTimeSynced = _1;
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

	public virtual bool StartGameAuthLogin(string _1, int _1, string _1, string _1, int _1, int _1, string _1)
	{
		Debug.Log($"PlayerContextBase.StartGameAuthLogin serverAddress={_1} serverDomain={_1} port={_1} token={_1}");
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
		m_localization = _1;
		m_loginChannelId = _1;
		m_bornChannelId = _1;
		if (!m_networkClient.LoginByAuthToken(_1, _1, _1, m_clientVersion, m_deviceId, _1, _1, _1, _1))
		{
			Debug.LogError("PlayerContextBase.StartGameAuthLogin m_networkClient.LoginByAuthToken fail");
			return false;
		}
		return true;
	}

	public void SetSessionToken(string _1, int _1, int _1)
	{
		m_sessionToken = _1;
		m_loginChannelId = _1;
		m_bornChannelId = _1;
	}

	public virtual string GetSessionToken()
	{
		return m_sessionToken;
	}

	public void SetECID(string _1)
	{
		m_ecId = _1;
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

	public virtual bool SendPlayerInfoReqOnReloginBySession(bool _1)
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
		return m_fsm.SetStateCheck(PlayerContextStateMachine.EventCode.OnSessionLoginStart, PlayerContextStateMachine.StateCode.Invalid, _1: true) != PlayerContextStateMachine.StateCode.Invalid;
	}

	public static string CreateFakeAuthToken(string _1, string _1)
	{
		return $"1|{_1}|{_1}|{_1}|Self|8888|0|0";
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

	public virtual void OnGameServerError(int _1, string _1 = null)
	{
		Debug.LogError($"PlayerContextBase OnGameServerError {_1}");
		if (_1 != null)
		{
			Debug.LogError($"PlayerContextBase OnGameServerError Msg={_1}");
		}
		m_fsm.SetStateCheck(PlayerContextStateMachine.EventCode.OnDisconnected);
		if (EventOnGameServerNetworkError != null)
		{
			EventOnGameServerNetworkError();
		}
	}

	public virtual void OnLoginByAuthTokenAck(int _1, bool _1, string _1)
	{
		Debug.Log($"PlayerContextBase OnLoginByAuthTokenAck result={_1} sessionToken={_1}");
		if (_1 != 0)
		{
			m_fsm.SetStateCheck(6);
		}
		else
		{
			if (_1)
			{
				m_fsm.SetStateCheck(5);
			}
			else
			{
				m_fsm.SetStateCheck(4);
			}
			m_sessionToken = _1;
		}
		if (EventOnLoginByAuthTokenAck != null)
		{
			EventOnLoginByAuthTokenAck(_1, m_sessionToken, _1);
		}
	}

	public virtual void OnLoginBySessionTokenAck(int _1)
	{
		Debug.Log($"PlayerContextBase OnLoginBySessionTokenAck result={_1}");
		if (_1 != 0)
		{
			m_fsm.SetStateCheck(PlayerContextStateMachine.EventCode.OnSessionLoginAckFail);
		}
		else
		{
			m_fsm.SetStateCheck(PlayerContextStateMachine.EventCode.OnSessionLoginAckOk);
		}
		if (EventOnLoginBySessionTokenAck != null)
		{
			EventOnLoginBySessionTokenAck(_1);
		}
	}

	public virtual void OnGameServerMessage(object _1, int _1)
	{
		if (false)
		{
			OnGameServerMessageExtend(_1, _1);
		}
	}

	protected virtual void OnGameServerMessageExtend(object _1, int _1)
	{
		Debug.LogError($"OnGameServerMessageExtend msgid={_1}");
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
