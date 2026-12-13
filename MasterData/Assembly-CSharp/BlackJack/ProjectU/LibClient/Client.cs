using System;
using System.Collections.Generic;
using System.IO;
using BlackJack.LibClient;
using BlackJack.ServerFramework.Protocol;
using UnityEngine;

namespace BlackJack.ProjectU.LibClient;

public class Client : IClient
{
	private LibClientStateMachine m_csm = new LibClientStateMachine();

	private IClientEventHandler m_clientEventHandler;

	private string m_authToken;

	private string m_clientVersion;

	private string m_clientDeviceId;

	private string m_localization;

	private int m_loginChannelId;

	private int m_bornChannelId;

	private string m_ecId;

	private string m_sessionToken;

	private Connection m_connect;

	private LibClientProtoProvider m_protoProvider;

	private bool m_isBlockProcessMsg;

	private readonly Func<Stream, Type, int, object> m_messageDeserializeAction;

	private string m_connectedAddress;

	private List<string> m_logList = new List<string>();

	public Client(IClientEventHandler _1, Func<Stream, Type, int, object> _1 = null)
	{
		if (_1 == null)
		{
			throw new Exception("Client::Client, called failed, handler is null");
		}
		m_clientEventHandler = _1;
		m_protoProvider = new LibClientProtoProvider();
		m_messageDeserializeAction = _1;
		m_connect = new Connection(m_protoProvider, _1);
		RegConnectionLogEvent(LogString);
	}

	public void SetClientToInit()
	{
		Close();
		m_csm.SetStateWithoutCheck(0);
	}

	public void BlockProcessMsg(bool _1)
	{
		m_isBlockProcessMsg = _1;
	}

	public bool LoginByAuthToken(string _1, int _1, string _1, string _1, string _1, string _1 = "", int _1 = 0, int _1 = 0, string _1 = "")
	{
		if (m_connect.State != ConnectionState.None && m_connect.State != ConnectionState.Closed)
		{
			return false;
		}
		if (m_csm.SetStateCheck(1, 1, _1: true) == -1)
		{
			return false;
		}
		if (!m_connect.Initialize(_1, _1, _1))
		{
			return false;
		}
		m_authToken = _1;
		m_clientVersion = _1;
		m_clientDeviceId = _1;
		m_localization = _1;
		m_loginChannelId = _1;
		m_bornChannelId = _1;
		m_connectedAddress = _1;
		m_csm.SetStateCheck(1);
		return true;
	}

	public bool LoginBySessionToken(string _1, string _1, string _1, int _1, int _1, string _1)
	{
		if (m_connect.State != ConnectionState.None && m_connect.State != ConnectionState.Closed)
		{
			Close();
			m_connect = new Connection(m_protoProvider, m_messageDeserializeAction);
		}
		if (m_csm.SetStateCheck(8, 4, _1: true) == -1)
		{
			UnityEngine.Debug.LogErrorFormat("Client::LoginBySessionToken SetStateCheck failed, {0}", _1);
			return false;
		}
		SessionToken sessionObject = SessionToken.GetSessionObject(_1);
		if (_1 == null)
		{
			UnityEngine.Debug.LogError("Client::LoginBySessionToken GetSessionObject failed, sessionToken is null");
			return false;
		}
		if (!m_connect.Initialize(sessionObject.ServerAddress, sessionObject.ServerPort, sessionObject.ServerDomain))
		{
			UnityEngine.Debug.LogErrorFormat("Client::LoginBySessionToken call _connect.Initialize failed, {0}", _1);
			return false;
		}
		m_sessionToken = _1;
		m_clientVersion = _1;
		m_localization = _1;
		m_loginChannelId = _1;
		m_bornChannelId = _1;
		m_ecId = _1;
		m_connectedAddress = sessionObject.ServerAddress;
		UnityEngine.Debug.LogFormat("Client::LoginBySessionToken sessionToken = {0} loginChannelId = {1} bornChannelId = {2} connectIp = {3} connectPort = {4} serverDomain = {5}", _1, _1, _1, sessionObject.ServerAddress, sessionObject.ServerPort, sessionObject.ServerDomain);
		m_csm.SetStateCheck(8);
		return true;
	}

	public bool Disconnect()
	{
		if (m_csm.SetStateCheck(3) != 99)
		{
			return false;
		}
		if (m_connect.State == ConnectionState.None || m_connect.State == ConnectionState.Closed)
		{
			return true;
		}
		m_connect.Disconnect();
		return true;
	}

	public void Close()
	{
		m_connect.Close();
		m_csm.SetStateWithoutCheck(100);
	}

	public bool SendMessage(object _1)
	{
		if (m_csm.State != 6)
		{
			m_clientEventHandler.OnError(9004, "Client::SendMessage state not equal to login_ok");
			return false;
		}
		if (m_connect.State != ConnectionState.Established)
		{
			m_clientEventHandler.OnError(9004, "Client::SendMessage state not equal to established");
			return false;
		}
		m_connect.SendMessage(_1);
		return true;
	}

	public void Tick()
	{
		switch (m_csm.State)
		{
		case 1:
		case 2:
		case 3:
			TickAuthLogin();
			break;
		case 4:
		case 5:
			TickSessionLogin();
			break;
		case 6:
			TickLoginOk();
			break;
		case 99:
			TickDisconnecting();
			break;
		case 100:
			TickDisconnected();
			break;
		}
		string[] array = m_logList.ToArray();
		foreach (string text in array)
		{
			Debug.LogWarning("Client Log: state:" + m_csm.State + ", Connection: " + text);
		}
		m_logList.Clear();
	}

	protected virtual void TickAuthLogin()
	{
		switch (m_csm.State)
		{
		case 1:
			ProcessMessages((int num, object obj) =>
			{
				switch (num)
				{
				case 9001:
				{
					m_csm.SetStateCheck(2);
					m_clientEventHandler.OnConnected();
					LoginByAuthTokenReq loginByAuthTokenReq = new LoginByAuthTokenReq
					{
						AuthToken = m_authToken,
						ClientVersion = m_clientVersion,
						ClientDeviceId = m_clientDeviceId,
						CurrChannelId = m_loginChannelId,
						BornChannelId = m_bornChannelId
					};
					m_connect.SendMessage(loginByAuthTokenReq);
					return true;
				}
				case 9002:
				case 9003:
				case 9004:
				case 9005:
					return false;
				default:
					return true;
				}
			});
			break;
		case 2:
			ProcessMessages((int num, object obj) =>
			{
				switch (num)
				{
				case 1:
				{
					LoginByAuthTokenAck loginByAuthTokenAck = (LoginByAuthTokenAck)obj;
					if (loginByAuthTokenAck.Result != 0)
					{
						m_csm.SetStateCheck(7);
					}
					else if (loginByAuthTokenAck.NeedRedirect)
					{
						m_csm.SetStateCheck(6);
					}
					else
					{
						m_csm.SetStateCheck(5);
					}
					m_clientEventHandler.OnLoginByAuthTokenAck(loginByAuthTokenAck.Result, loginByAuthTokenAck.NeedRedirect, loginByAuthTokenAck.SessionToken);
					return true;
				}
				case 9001:
				case 9002:
				case 9003:
				case 9004:
				case 9005:
					return false;
				default:
					return true;
				}
			});
			break;
		case 3:
			ProcessMessages((int num, object obj) => (uint)(num - 9001) > 4u);
			break;
		}
	}

	protected virtual void TickSessionLogin()
	{
		switch (m_csm.State)
		{
		case 4:
			ProcessMessages((int num, object obj) =>
			{
				switch (num)
				{
				case 9001:
				{
					m_csm.SetStateCheck(2);
					m_clientEventHandler.OnConnected();
					LoginBySessionTokenReq loginBySessionTokenReq = new LoginBySessionTokenReq
					{
						SessionToken = m_sessionToken,
						ClientVersion = m_clientVersion,
						CurrChannelId = m_loginChannelId,
						BornChannelId = m_bornChannelId,
						ECID = m_ecId
					};
					m_connect.SendMessage(loginBySessionTokenReq);
					return true;
				}
				case 9002:
				case 9003:
				case 9004:
				case 9005:
					return false;
				default:
					return true;
				}
			});
			break;
		case 5:
			ProcessMessages((int num, object obj) =>
			{
				switch (num)
				{
				case 3:
				{
					LoginBySessionTokenAck loginBySessionTokenAck = (LoginBySessionTokenAck)obj;
					if (loginBySessionTokenAck.Result != 0)
					{
						m_csm.SetStateCheck(10);
					}
					else
					{
						m_csm.SetStateCheck(9);
					}
					m_clientEventHandler.OnLoginBySessionTokenAck(loginBySessionTokenAck.Result);
					return true;
				}
				case 9001:
				case 9002:
				case 9003:
				case 9004:
				case 9005:
					return false;
				default:
					return true;
				}
			});
			break;
		}
	}

	protected virtual void TickLoginOk()
	{
		ProcessMessages();
	}

	protected virtual void TickDisconnecting()
	{
		ProcessMessages();
	}

	protected virtual void TickDisconnected()
	{
		ProcessMessages();
	}

	private void DebugWarning(string _1, string _1, string _1)
	{
		Debug.WriteLine($"Client::{_1.ToString()}, {_1.GetType().ToString()} {_1.ToString()}");
	}

	private void ProcessMessages(MessageProc _1 = null)
	{
		while (!m_isBlockProcessMsg)
		{
			KeyValuePair<int, object> messagePair;
			try
			{
				messagePair = m_connect.GetMessagePair();
			}
			catch (Exception ex)
			{
				Close();
				m_connect = new Connection(m_protoProvider, m_messageDeserializeAction);
				RegConnectionLogEvent(LogString);
				UnityEngine.Debug.LogError("Client::ProcessMessages decode failed: " + ex);
				m_clientEventHandler.OnDisconnected();
				break;
			}
			if (messagePair.Value == null)
			{
				break;
			}
			int key = messagePair.Key;
			int state = m_csm.State;
			if (_1 != null && _1(key, messagePair.Value))
			{
				if (state != m_csm.State)
				{
					break;
				}
				continue;
			}
			switch (key)
			{
			case 9001:
				m_csm.SetStateCheck(2);
				m_clientEventHandler.OnConnected();
				return;
			case 9003:
				m_csm.SetStateCheck(4);
				m_clientEventHandler.OnError(key, "connection disconnected");
				return;
			case 9002:
				m_csm.SetStateCheck(4);
				m_clientEventHandler.OnDisconnected();
				return;
			case 9005:
			{
				m_csm.SetStateCheck(4);
				CCMSGConnectionRecvFailure cCMSGConnectionRecvFailure = messagePair.Value as CCMSGConnectionRecvFailure;
				m_clientEventHandler.OnError(key, cCMSGConnectionRecvFailure.ExceptionInfo);
				if (m_connect.State == ConnectionState.Connecting || m_connect.State == ConnectionState.Established)
				{
					Close();
				}
				return;
			}
			case 9004:
			{
				m_csm.SetStateCheck(4);
				CCMSGConnectionSendFailure cCMSGConnectionSendFailure = messagePair.Value as CCMSGConnectionSendFailure;
				m_clientEventHandler.OnError(key, cCMSGConnectionSendFailure.ExceptionInfo);
				if (m_connect.State == ConnectionState.Connecting || m_connect.State == ConnectionState.Established)
				{
					Close();
				}
				return;
			}
			default:
				m_clientEventHandler.OnMessage(messagePair.Value, key);
				break;
			}
		}
	}

	public int GetEndPoint()
	{
		if (m_connect == null)
		{
			return 0;
		}
		return m_connect.GetEndpoint();
	}

	public void RegConnectionLogEvent(Action<string> _1)
	{
		m_connect.EventOnLogPrint += _1;
	}

	private void LogString(string _1)
	{
		m_logList.Add(_1);
	}

	public string GetIp()
	{
		return m_connectedAddress;
	}
}
