using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using CSnap.Core;
using CSnap.Util;
using Main.Client;

namespace Net;

public class NetClient
{
	private struct DelayObject
	{
		public long sendTime;

		public DoubleEndStream stream;
	}

	public ITransporter transporter;

	public IProcesser processer;

	public bool enableLog;

	public long sendDelay;

	public long receiveDelay;

	private Queue<DoubleEndStream> _recvQueue;

	private List<DelayObject> _delayList = new List<DelayObject>();

	private Thread _sendThread;

	private bool isDestroyed;

	private ManualResetEvent _threadEvt;

	private Stopwatch _stopwatch;

	public event Action<long, object> onSend;

	public event Action<long, object> onReceived;

	public NetClient(ITransporter transporter, IProcesser processer)
	{
		this.transporter = transporter;
		this.processer = processer;
		_recvQueue = new Queue<DoubleEndStream>(5);
		_threadEvt = new ManualResetEvent(initialState: false);
		_stopwatch = new Stopwatch();
		_stopwatch.Start();
		_sendThread = new Thread(SendThread);
		_sendThread.Name = "NetClient";
		_sendThread.Start();
	}

	private void SendThread()
	{
		AndroidSysUtils.SetThreadName("NetClient");
		int threadId = AndroidSysUtils.GetThreadId();
		GlobalDataStoreManager.ThreadInfoDataStore.RegisterThreadInfo(threadId, "NetClient");
		while (!isDestroyed)
		{
			int num = 0;
			lock (this)
			{
				num = _delayList.Count;
			}
			if (num == 0)
			{
				_threadEvt.Reset();
				_threadEvt.WaitOne();
			}
			lock (this)
			{
				for (int num2 = _delayList.Count - 1; num2 >= 0; num2--)
				{
					if (_delayList.get_Item(num2).sendTime <= _stopwatch.ElapsedMilliseconds)
					{
						transporter.Send(_delayList.get_Item(num2).stream);
						_delayList.RemoveAt(num2);
					}
				}
			}
		}
		GlobalDataStoreManager.ThreadInfoDataStore.UnRegisterThreadInfo(threadId);
	}

	public void Send(object obj)
	{
		DoubleEndStream doubleEndStream = SingletonCtor<StreamPool>.Instance.Generate(transporter.maxSendSize, isReverse: true);
		processer.Marshal(doubleEndStream, obj);
		if (sendDelay > 0)
		{
			DelayObject item = new DelayObject
			{
				sendTime = _stopwatch.ElapsedMilliseconds + sendDelay,
				stream = doubleEndStream
			};
			lock (this)
			{
				_delayList.Add(item);
			}
			_threadEvt.Set();
		}
		else
		{
			transporter.Send(doubleEndStream);
		}
		onSend?.Invoke(doubleEndStream.Length, obj);
		_ = enableLog;
	}

	public bool TryReceive(Queue quque)
	{
		if (transporter.Receive(_recvQueue))
		{
			while (_recvQueue.Count > 0)
			{
				DoubleEndStream doubleEndStream = _recvQueue.Dequeue();
				object obj = processer.Unmarshal(doubleEndStream);
				quque.Enqueue(obj);
				onReceived?.Invoke(doubleEndStream.Length, obj);
				_ = enableLog;
				SingletonCtor<StreamPool>.Instance.Release(doubleEndStream);
			}
		}
		return quque.Count > 0;
	}

	public void Destroy()
	{
		isDestroyed = true;
		_threadEvt.Set();
		_sendThread.Join();
		transporter.Destroy();
	}
}
