using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Lens.Framework.Managers;

public class NetMsgProcessor
{
	public ConcurrentQueue<NetMsgData> receiveMsgQueue = new ConcurrentQueue<NetMsgData>();

	public Action<NetMsgData> receiveHandler;

	private const long FrameTimeThreshold = 2L;

	private const int QueueStackThreshold = 3;

	private const float CurveCoefficient = 0.2f;

	private const int MaxExtraProcessCount = 100;

	private Stopwatch m_Stopwatch = new Stopwatch();

	public void Update()
	{
		ProcessMsgQueue();
	}

	private void ProcessMsgQueue()
	{
		if (receiveMsgQueue.Count == 0 || receiveHandler == null)
		{
			return;
		}
		m_Stopwatch.Restart();
		long elapsedMilliseconds = m_Stopwatch.ElapsedMilliseconds;
		int num = 0;
		bool flag = false;
		int num2 = 0;
		int count = receiveMsgQueue.Count;
		NetMsgData result;
		while (receiveMsgQueue.TryDequeue(out result))
		{
			float num3 = m_Stopwatch.ElapsedMilliseconds;
			try
			{
				receiveHandler?.Invoke(result);
			}
			catch (Exception ex)
			{
				MJLog.LogError("[网络框架] 处理协议[{0}]失败：{1}", result.msgId, ex.Message);
			}
			float num4 = (float)m_Stopwatch.ElapsedMilliseconds - num3;
			num++;
			if (num4 > 2f)
			{
				flag = true;
				break;
			}
			if (m_Stopwatch.ElapsedMilliseconds - elapsedMilliseconds > 2)
			{
				break;
			}
		}
		if (flag && count > 3)
		{
			num2 = Mathf.RoundToInt(0.2f * Mathf.Pow(Mathf.Max(0, count - 3), 2f));
			num2 = Mathf.Clamp(num2, 1, 100);
			int i;
			for (i = 0; i < num2; i++)
			{
				if (!receiveMsgQueue.TryDequeue(out var result2))
				{
					break;
				}
				try
				{
					receiveHandler?.Invoke(result2);
				}
				catch (Exception ex2)
				{
					MJLog.LogError("[网络框架] [泄压处理协议] 处理协议[{0}]失败：{1}", result2.msgId, ex2.Message);
				}
			}
			num += i;
		}
		_ = 0;
	}

	public void EnqueueMsg(NetMsgData msg)
	{
		receiveMsgQueue.Enqueue(msg);
	}

	public void EnqueueTestMsg(int count, NetMsgData data)
	{
		for (int i = 0; i < count; i++)
		{
			receiveMsgQueue.Enqueue(data);
		}
	}
}
