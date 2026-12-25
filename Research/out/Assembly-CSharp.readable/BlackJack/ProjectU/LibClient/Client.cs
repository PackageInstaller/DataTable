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

	public Client(IClientEventHandler p1, Func<Stream, Type, int, object> p2 = null)
	{
		if (p1 == null)
		{
			throw new Exception("Client::Client, called failed, handler is null");
		}
		m_clientEventHandler = p1;
		m_protoProvider = new LibClientProtoProvider();
		m_messageDeserializeAction = p2;
		m_connect = new Connection(m_protoProvider, p2);
		RegConnectionLogEvent(LogString);
	}

	public void SetClientToInit()
	{
		Close();
		m_csm.SetStateWithoutCheck(0);
	}

	public void BlockProcessMsg(bool p1)
	{
		m_isBlockProcessMsg = p1;
	}

	public bool LoginByAuthToken(string p1, int p2, string p3, string p4, string p5, string p6 = "", int p7 = 0, int p8 = 0, string p9 = "")
	{
		if (m_connect.State != ConnectionState.None && m_connect.State != ConnectionState.Closed)
		{
			return false;
		}
		if (m_csm.SetStateCheck(1, 1, p3: true) == -1)
		{
			return false;
		}
		if (!m_connect.Initialize(p1, p2, p9))
		{
			return false;
		}
		m_authToken = p3;
		m_clientVersion = p4;
		m_clientDeviceId = p5;
		m_localization = p6;
		m_loginChannelId = p7;
		m_bornChannelId = p8;
		m_connectedAddress = p1;
		m_csm.SetStateCheck(1);
		return true;
	}

	public bool LoginBySessionToken(string p1, string p2, string p3, int p4, int p5, string p6)
	{
		if (m_connect.State != ConnectionState.None && m_connect.State != ConnectionState.Closed)
		{
			Close();
			m_connect = new Connection(m_protoProvider, m_messageDeserializeAction);
		}
		if (m_csm.SetStateCheck(8, 4, p3: true) == -1)
		{
			UnityEngine.Debug.LogErrorFormat("Client::LoginBySessionToken SetStateCheck failed, {0}", p1);
			return false;
		}
		SessionToken sessionObject = SessionToken.GetSessionObject(p1);
		if (p1 == null)
		{
			UnityEngine.Debug.LogError("Client::LoginBySessionToken GetSessionObject failed, sessionToken is null");
			return false;
		}
		if (!m_connect.Initialize(sessionObject.ServerAddress, sessionObject.ServerPort, sessionObject.ServerDomain))
		{
			UnityEngine.Debug.LogErrorFormat("Client::LoginBySessionToken call _connect.Initialize failed, {0}", p1);
			return false;
		}
		m_sessionToken = p1;
		m_clientVersion = p2;
		m_localization = p3;
		m_loginChannelId = p4;
		m_bornChannelId = p5;
		m_ecId = p6;
		m_connectedAddress = sessionObject.ServerAddress;
		UnityEngine.Debug.LogFormat("Client::LoginBySessionToken sessionToken = {0} loginChannelId = {1} bornChannelId = {2} connectIp = {3} connectPort = {4} serverDomain = {5}", p1, p4, p5, sessionObject.ServerAddress, sessionObject.ServerPort, sessionObject.ServerDomain);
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

	public bool SendMessage(object p1)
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
		m_connect.SendMessage(p1);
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
			ProcessMessages((int p1, object p2) =>
			{
				switch (p1)
				{
				case 9001:
				{
					m_csm.SetStateCheck(2);
					m_clientEventHandler.OnConnected();
					LoginByAuthTokenReq p3 = new LoginByAuthTokenReq
					{
						AuthToken = m_authToken,
						ClientVersion = m_clientVersion,
						ClientDeviceId = m_clientDeviceId,
						CurrChannelId = m_loginChannelId,
						BornChannelId = m_bornChannelId
					};
					m_connect.SendMessage(p3);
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
			ProcessMessages((int p1, object p2) =>
			{
				switch (p1)
				{
				case 1:
				{
					LoginByAuthTokenAck loginByAuthTokenAck = (LoginByAuthTokenAck)p2;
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
			ProcessMessages((int p1, object p2) => (uint)(p1 - 9001) > 4u);
			break;
		}
	}

	protected virtual void TickSessionLogin()
	{
		switch (m_csm.State)
		{
		case 4:
			ProcessMessages((int p1, object p2) =>
			{
				switch (p1)
				{
				case 9001:
				{
					m_csm.SetStateCheck(2);
					m_clientEventHandler.OnConnected();
					LoginBySessionTokenReq p3 = new LoginBySessionTokenReq
					{
						SessionToken = m_sessionToken,
						ClientVersion = m_clientVersion,
						CurrChannelId = m_loginChannelId,
						BornChannelId = m_bornChannelId,
						ECID = m_ecId
					};
					m_connect.SendMessage(p3);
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
			ProcessMessages((int p1, object p2) =>
			{
				switch (p1)
				{
				case 3:
				{
					LoginBySessionTokenAck loginBySessionTokenAck = (LoginBySessionTokenAck)p2;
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

	private void DebugWarning(string p1, string p2, string p3)
	{
		Debug.WriteLine($"Client::{p1.ToString()}, {p2.GetType().ToString()} {p3.ToString()}");
	}

	private void ProcessMessages(MessageProc p1 = null)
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
			if (p1 != null && p1(key, messagePair.Value))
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

	public void RegConnectionLogEvent(Action<string> p1)
	{
		m_connect.EventOnLogPrint += p1;
	}

	private void LogString(string p1)
	{
		m_logList.Add(p1);
	}

	public string GetIp()
	{
		return m_connectedAddress;
	}
}
