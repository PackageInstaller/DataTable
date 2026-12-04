#define LOG_PUBLISH
using System;
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using Google.Protobuf;
using Main.Client;
using Model;
using Net;
using UnityEngine;

namespace CSnap.Client;

public class NetManager
{
	private bool _inited;

	private static NetManager _instance;

	private Action _onReconnect;

	private Action<bool> _onTcpConnect;

	private Action _onTcpConnectd;

	private bool _isTcpConnect;

	public static NetManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new NetManager();
			}
			return _instance;
		}
	}

	public bool IsTcpConnect => _isTcpConnect;

	public void Startup()
	{
		if (!_inited)
		{
			_inited = true;
		}
		_isTcpConnect = false;
		CSnap.Core.MonoSingleton<NetMsgDispatcher>.Instance.Startup();
		CSnap.Core.MonoSingleton<NetMsgDispatcher>.Instance.AddDisconnectListener(OnTcpDisconnect);
	}

	public void ShutDown()
	{
		CSnap.Core.MonoSingleton<NetMsgDispatcher>.Instance.RemoveDisconnectListener(OnTcpDisconnect);
		_isTcpConnect = false;
		UnityEngine.Object.Destroy(CSnap.Core.MonoSingleton<NetMsgDispatcher>.Instance.gameObject);
		_inited = false;
		_onTcpConnect = null;
		_onTcpConnectd = null;
	}

	public void AddDisconnectListener(Action<TcpTransporter.EDisconnectReason> onDisconnect)
	{
		CSnap.Core.MonoSingleton<NetMsgDispatcher>.Instance.AddDisconnectListener(onDisconnect);
	}

	public void RemoveDisconnectListener(Action<TcpTransporter.EDisconnectReason> onDisconnect)
	{
		CSnap.Core.MonoSingleton<NetMsgDispatcher>.Instance.RemoveDisconnectListener(onDisconnect);
	}

	public void AddSendListener(Action<int> action)
	{
		CSnap.Core.MonoSingleton<NetMsgDispatcher>.Instance.AddSendListener(action);
	}

	public void RemoveSendListener(Action<int> action)
	{
		CSnap.Core.MonoSingleton<NetMsgDispatcher>.Instance.RemoveSendListener(action);
	}

	public void AddTcpConnectListener(Action onConnect)
	{
		_onTcpConnectd = (Action)Delegate.Combine(_onTcpConnectd, onConnect);
	}

	public void RemoveTcpConnectListener(Action onConnect)
	{
		_onTcpConnectd = (Action)Delegate.Remove(_onTcpConnectd, onConnect);
	}

	public void AddReconnectListener(Action onReconnect)
	{
		_onReconnect = (Action)Delegate.Combine(_onReconnect, onReconnect);
	}

	public void RemoveReconnectListener(Action onReconnect)
	{
		_onReconnect = (Action)Delegate.Remove(_onReconnect, onReconnect);
	}

	public void Send<T>(T msg) where T : IMessage
	{
		CSnap.Core.MonoSingleton<NetMsgDispatcher>.Instance.Send(msg);
	}

	public int HttpGet(string url, Action<bool, string> callback, int timeout = 5)
	{
		return CSnap.Core.MonoSingleton<NetMsgDispatcher>.Instance.HttpGet(url, callback, timeout);
	}

	public int HttpGetProto(string url, Action<bool, byte[]> callback, int timeout = 5)
	{
		return CSnap.Core.MonoSingleton<NetMsgDispatcher>.Instance.HttpGetProto(url, callback, timeout);
	}

	public void StopHttpGet(int id)
	{
		CSnap.Core.MonoSingleton<NetMsgDispatcher>.Instance.StopHttpGet(id);
	}

	public void TcpConnect(string ip, int port, Action<bool> callback = null)
	{
		_onTcpConnect = callback;
		CSnap.Core.MonoSingleton<NetMsgDispatcher>.Instance.TcpClientConnect(ip, port, OnTcpConnect);
	}

	public void TcpDisconnect(string msg = null, TcpTransporter.EDisconnectReason reason = TcpTransporter.EDisconnectReason.ByClient)
	{
		CSnap.Core.MonoSingleton<NetMsgDispatcher>.Instance.TcpClientDisconnect(reason, msg);
	}

	public void RegisterMessage(Type type, Action<IMessage> callback)
	{
		CSnap.Core.MonoSingleton<NetMsgDispatcher>.Instance.RegisterMessage(type, callback);
	}

	public void RemoveMessage(Type type, Action<IMessage> callback)
	{
		CSnap.Core.MonoSingleton<NetMsgDispatcher>.Instance.RemoveMessage(type, callback);
	}

	public void TryReceive()
	{
		CSnap.Core.MonoSingleton<NetMsgDispatcher>.Instance.TryReceive();
	}

	public void Reconnect(TcpTransporter.EDisconnectReason reason)
	{
		switch (reason)
		{
		case TcpTransporter.EDisconnectReason.Exception:
			DoReconnect();
			break;
		case TcpTransporter.EDisconnectReason.ByServer:
			if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() <= 3)
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(994uL, 9033uL, 7, ReturnToLoginState);
			}
			break;
		case TcpTransporter.EDisconnectReason.Destroy:
			if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() <= 3)
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(994uL, 9033uL, 7, ReturnToLoginState);
			}
			break;
		default:
			_ = 2;
			break;
		}
	}

	public void StartCoroutine(IEnumerator routine)
	{
		CSnap.Core.MonoSingleton<NetMsgDispatcher>.Instance.StartCoroutine(routine);
	}

	private void DoReconnect()
	{
		StartCoroutine(CoDoReconnect());
	}

	private IEnumerator CoDoReconnect()
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() <= 3)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowReConnectPanelController(WaitPanelType.Immediate, WaitTriggerTypes.Tcp);
		}
		ModelLogin _modelLogin = ModelFacade4All.GetModel<ModelLogin>();
		IEnumerator<bool> reconnectCoroutine = _modelLogin.DoReconnect();
		while (reconnectCoroutine.MoveNext())
		{
			yield return null;
		}
		if (reconnectCoroutine.Current)
		{
			LocalizationManager.Instance.GetLanguage(9112uL);
			_onReconnect?.Invoke();
		}
		else if (_modelLogin.TCPCanReconnect)
		{
			string language = LocalizationManager.Instance.GetLanguage(9113uL);
			CSnapLogInstance.Publish(language);
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(language, "", 2, ReturnToLoginState);
		}
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.HideReConnectPanelController(WaitTriggerTypes.Tcp);
	}

	private void OnTcpConnect(bool result)
	{
		_onTcpConnect?.Invoke(result);
		if (result)
		{
			_onTcpConnectd?.Invoke();
		}
		_isTcpConnect = result;
	}

	private void OnTcpDisconnect(TcpTransporter.EDisconnectReason reason)
	{
		_isTcpConnect = false;
	}

	private void ReturnToLoginState()
	{
		Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_Login>();
	}
}
