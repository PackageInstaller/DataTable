using System;
using CircularBuffer;

namespace Azur.Gameplay.Core.Net;

public class MainHeartPingCache
{
	private const int DEFAULT_CAPACITY = 30;

	private readonly object m_SyncRoot;

	private readonly CircularBuffer<int> m_PingBuffer;

	private int m_TotalPing;

	private static MainHeartPingCache _instance;

	public int Count => m_PingBuffer.Size;

	public static MainHeartPingCache GetInstance()
	{
		if (_instance == null)
		{
			_instance = new MainHeartPingCache();
		}
		return _instance;
	}

	public MainHeartPingCache()
	{
		m_PingBuffer = new CircularBuffer<int>(30);
		m_TotalPing = 0;
		m_SyncRoot = new object();
	}

	public void Add(int ping)
	{
		lock (m_SyncRoot)
		{
			if (m_PingBuffer.IsFull)
			{
				m_TotalPing -= m_PingBuffer.Front();
			}
			m_PingBuffer.PushBack(ping);
			m_TotalPing += ping;
		}
	}

	public float GetAveragePing()
	{
		int size = m_PingBuffer.Size;
		if (size == 0)
		{
			return 0f;
		}
		return (float)m_TotalPing / (float)size;
	}

	public float GetAverageOfLast(int n)
	{
		if (n <= 0)
		{
			return 0f;
		}
		int size = m_PingBuffer.Size;
		if (size == 0)
		{
			return 0f;
		}
		int num = Math.Min(n, size);
		int num2 = size - num;
		int num3 = 0;
		for (int i = num2; i < size; i++)
		{
			num3 += m_PingBuffer[i];
		}
		if (num <= 0)
		{
			return 0f;
		}
		return (float)num3 / (float)num;
	}

	public float GetLastPing()
	{
		return (!m_PingBuffer.IsEmpty) ? m_PingBuffer.Back() : 0;
	}

	public int GetMinPing()
	{
		if (m_PingBuffer.IsEmpty)
		{
			return 0;
		}
		int num = int.MaxValue;
		int size = m_PingBuffer.Size;
		for (int i = 0; i < size; i++)
		{
			int num2 = m_PingBuffer[i];
			if (num2 < num)
			{
				num = num2;
			}
		}
		return num;
	}

	public int GetMaxPing()
	{
		if (m_PingBuffer.IsEmpty)
		{
			return 0;
		}
		int num = int.MinValue;
		int size = m_PingBuffer.Size;
		for (int i = 0; i < size; i++)
		{
			int num2 = m_PingBuffer[i];
			if (num2 > num)
			{
				num = num2;
			}
		}
		return num;
	}

	public void Clear()
	{
		lock (m_SyncRoot)
		{
			m_PingBuffer.Clear();
			m_TotalPing = 0;
		}
	}
}
