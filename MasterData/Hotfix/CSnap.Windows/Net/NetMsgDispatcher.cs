#define LOG_PUBLISH
using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Sockets;
using CSnap.Client;
using CSnap.Core;
using CSnap.Setting;
using Google.Protobuf;
using ProtoCsmsg;
using UnityEngine;
using UnityEngine.Networking;

namespace Net;

public class NetMsgDispatcher : MonoSingleton<NetMsgDispatcher>
{
	private Queue _packageQueue = new Queue();

	private Action<TcpTransporter.EDisconnectReason> _onDisconnect;

	private Action<int> _onMsgSend;

	private Action<int> _onMsgDispatch;

	private readonly Dictionary<Type, Action<IMessage>> _msgDict = new Dictionary<Type, Action<IMessage>>();

	private ObjectPool<NetPackage> _packagePool;

	private readonly object _poolLock = new object();

	public HttpClient httpClient { get; private set; }

	public NetClient netClient { get; private set; }

	protected override void Init()
	{
		httpClient = new HttpClient();
		_packagePool = new ObjectPool<NetPackage>(CreatePackage, null, ReleasePackage);
		TcpTransporter tcpTransporter = new TcpTransporter(65535, 1310700, 4, 65535, 67107840, isLittleEndian: false);
		netClient = new NetClient(tcpTransporter, new GameNetProcesser());
		tcpTransporter.onDisconnected += OnDisconnect;
		base.Init();
	}

	private NetPackage CreatePackage()
	{
		return new NetPackage();
	}

	private void ReleasePackage(NetPackage obj)
	{
		obj.bytes = null;
	}

	private void OnDisconnect(TcpTransporter.EDisconnectReason reason)
	{
		XSingleton<UnityThread>.Instance?.Call(() =>
		{
			_onDisconnect?.Invoke(reason);
		});
	}

	public void AddDisconnectListener(Action<TcpTransporter.EDisconnectReason> onDisconnect)
	{
		_onDisconnect = (Action<TcpTransporter.EDisconnectReason>)Delegate.Combine(_onDisconnect, onDisconnect);
	}

	public void RemoveDisconnectListener(Action<TcpTransporter.EDisconnectReason> onDisconnect)
	{
		_onDisconnect = (Action<TcpTransporter.EDisconnectReason>)Delegate.Remove(_onDisconnect, onDisconnect);
	}

	public void AddSendListener(Action<int> action)
	{
		_onMsgSend = (Action<int>)Delegate.Combine(_onMsgSend, action);
	}

	public void RemoveSendListener(Action<int> action)
	{
		_onMsgSend = (Action<int>)Delegate.Remove(_onMsgSend, action);
	}

	public void AddDispatchListener(Action<int> action)
	{
		_onMsgDispatch = (Action<int>)Delegate.Combine(_onMsgDispatch, action);
	}

	public void RemoveDispatchListener(Action<int> action)
	{
		_onMsgDispatch = (Action<int>)Delegate.Remove(_onMsgDispatch, action);
	}

	public void Update()
	{
		if (Input.GetKeyDown(KeyCode.J))
		{
			TcpClientDisconnect(TcpTransporter.EDisconnectReason.Exception, "测试断线重连");
		}
		TryReceive();
	}

	public void Send<T>(T msg) where T : IMessage
	{
		if (netClient == null)
		{
			return;
		}
		Type typeFromHandle = typeof(T);
		int msgId = NetMsgConfig.GetMsgId(typeFromHandle);
		if (msgId == 0)
		{
			CSnapLogInstance.Error("Send msg error {0}", typeFromHandle.ToString());
			return;
		}
		NetPackage netPackage = null;
		try
		{
			lock (_poolLock)
			{
				netPackage = _packagePool.Get();
				netPackage.id = msgId;
				netPackage.bytes = msg.ToByteArray();
				_ = RuntimeSetting<GameSetting>.inst.enableNetLog;
				netClient.Send(netPackage);
			}
		}
		catch (Exception ex)
		{
			CSnapLogInstance.Error("[C# send] Error sending message: " + ex.Message + "\n" + ex.StackTrace);
		}
		finally
		{
			if (netPackage != null)
			{
				lock (_poolLock)
				{
					_packagePool.Release(netPackage, collectionCheck: false);
				}
			}
		}
		if (_onMsgSend != null)
		{
			_onMsgSend(msgId);
		}
	}

	public void TryReceive()
	{
		if (netClient != null && netClient.TryReceive(_packageQueue))
		{
			while (_packageQueue.Count > 0)
			{
				Dispatch(_packageQueue.Dequeue());
			}
		}
	}

	private void Dispatch(object package)
	{
		NetPackage netPackage = (NetPackage)package;
		if (_onMsgDispatch != null)
		{
			_onMsgDispatch(netPackage.id);
		}
		MessageParser msgParser = NetMsgConfig.GetMsgParser(netPackage.id);
		if (msgParser != null)
		{
			IMessage msg = msgParser.ParseFrom(netPackage.bytes);
			if (RuntimeSetting<GameSetting>.inst.enableNetLog)
			{
				_ = netPackage.id;
				NetMsgConfig.GetMsgId(typeof(SC_HeartBeat));
			}
			OnDispatchMessage(msg);
		}
		GameNetProcesser.ReleasePack(netPackage);
	}

	private void OnDispatchMessage(IMessage msg)
	{
		Type type = msg.GetType();
		if (_msgDict.TryGetValue(type, out var value))
		{
			value(msg);
		}
		else
		{
			_ = RuntimeSetting<GameSetting>.inst.enableNetLog;
		}
	}

	protected override void Dispose()
	{
		if (netClient != null)
		{
			(netClient.transporter as TcpTransporter).onDisconnected -= OnDisconnect;
			netClient.Destroy();
			netClient = null;
		}
		if (httpClient != null)
		{
			httpClient.Dispose();
			httpClient = null;
		}
		StopAllCoroutines();
	}

	public int HttpGet(string url, Action<bool, string> callback, int timeOut = 8)
	{
		return httpClient.Get(url, timeOut, (bool isSuccess, string content) =>
		{
			callback?.Invoke(isSuccess, content);
		});
	}

	public int HttpGetProto(string url, Action<bool, byte[]> callback, int timeOut = 8)
	{
		return httpClient.Get(url, timeOut, (UnityWebRequest request) =>
		{
			if (request.result == UnityWebRequest.Result.Success)
			{
				callback?.Invoke(arg1: true, request.downloadHandler.data);
			}
			else
			{
				callback?.Invoke(arg1: false, null);
			}
		});
	}

	public void StopHttpGet(int id)
	{
		httpClient.StopProcess(id);
	}

	public void TcpClientConnect(string ip, int port, Action<bool> callback = null)
	{
		if (!(netClient.transporter is TcpTransporter tcpTransporter))
		{
			CSnapLogInstance.Error("TcpTransporter is null in client ");
		}
		else
		{
			tcpTransporter.Connect(ip, port, 3000, AddressFamily.InterNetwork, callback);
		}
	}

	public void TcpClientDisconnect(TcpTransporter.EDisconnectReason reason, string msg = null)
	{
		if (!(netClient.transporter is TcpTransporter tcpTransporter))
		{
			CSnapLogInstance.Error("TcpTransporter is null in client ");
		}
		else
		{
			tcpTransporter.Disconnect(reason, msg);
		}
	}

	public void RegisterMessage(Type type, Action<IMessage> callback)
	{
		_msgDict.TryAdd(type, null);
		Dictionary<Type, Action<IMessage>> msgDict = _msgDict;
		msgDict.set_Item(type, (Action<IMessage>)Delegate.Combine(msgDict.get_Item(type), callback));
	}

	public void RemoveMessage(Type type, Action<IMessage> callback)
	{
		if (_msgDict.ContainsKey(type))
		{
			Dictionary<Type, Action<IMessage>> msgDict = _msgDict;
			msgDict.set_Item(type, (Action<IMessage>)Delegate.Remove(msgDict.get_Item(type), callback));
			if (_msgDict.get_Item(type) == null)
			{
				_msgDict.Remove(type);
			}
		}
	}
}
