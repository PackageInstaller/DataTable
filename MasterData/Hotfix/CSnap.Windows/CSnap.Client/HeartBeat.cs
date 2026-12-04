#define LOG_PUBLISH
#define LOG_WARNING
using System;
using System.Threading;
using CSnap.Core;
using CSnap.Util;
using Net;
using ProtoCsmsg;

namespace CSnap.Client;

public class HeartBeat : MonoSingleton<HeartBeat>
{
	private Thread _thread;

	private CS_HeartBeat _heartBeatMsg = new CS_HeartBeat();

	private Action<CS_HeartBeat> _send;

	private bool _isConnected;

	private DateTime _lastSendHeartbeatTime = DateTime.MinValue;

	protected override void Init()
	{
		_send = NetManager.Instance.Send;
		NetManager.Instance.RegisterMessage(typeof(SC_Login), OnSCLogin);
		NetManager.Instance.AddDisconnectListener(OnDisconnected);
	}

	private void OnDisconnected(TcpTransporter.EDisconnectReason reason)
	{
		_isConnected = false;
	}

	private void OnSCLogin<SC_Login>(SC_Login msg)
	{
		_isConnected = true;
		_thread = new Thread(Thread);
		_thread.Name = "HeartBeat";
		_thread.IsBackground = true;
		_thread.Start();
	}

	private void Thread()
	{
		AndroidSysUtils.SetThreadName("HeartBeat");
		int threadId = AndroidSysUtils.GetThreadId();
		GlobalDataStoreManager.ThreadInfoDataStore.RegisterThreadInfo(threadId, "HeartBeat");
		while (_isConnected)
		{
			try
			{
				if (NetManager.Instance.IsTcpConnect)
				{
					_send(_heartBeatMsg);
					_lastSendHeartbeatTime = DateTime.Now;
				}
			}
			catch (Exception ex)
			{
				CSnapLogInstance.Error("[HeartBeat] Error sending heartbeat: " + ex.Message + "\n" + ex.StackTrace);
			}
			System.Threading.Thread.Sleep(10000);
			if ((DateTime.Now - _lastSendHeartbeatTime).TotalSeconds > 20.0)
			{
				CSnapLogInstance.Warning("[HeartBeat] 超过20秒未发送心跳，可能线程已卡死或异常！");
			}
		}
		GlobalDataStoreManager.ThreadInfoDataStore.UnRegisterThreadInfo(threadId);
	}

	protected override void Dispose()
	{
		NetManager.Instance.RemoveDisconnectListener(OnDisconnected);
		_isConnected = false;
		if (_thread != null && _thread.IsAlive)
		{
			_thread.Join(1000);
			if (_thread.IsAlive)
			{
				_thread.Abort();
			}
		}
	}
}
