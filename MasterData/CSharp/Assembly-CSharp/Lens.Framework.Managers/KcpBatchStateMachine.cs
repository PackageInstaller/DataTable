using System;

namespace Lens.Framework.Managers;

public sealed class KcpBatchStateMachine
{
	private const int InitialPacketCapacity = 64;

	private readonly IKcpBatchFlushSink m_FlushSink;

	private long[] m_ArrivalTicks = new long[64];

	private int[] m_PacketLengths = new int[64];

	private int m_PendingPacketCount;

	private int m_PendingPayloadBytes;

	private int m_Mss;

	public int Mss => m_Mss;

	public int PendingPacketCount => m_PendingPacketCount;

	public int PendingPayloadBytes => m_PendingPayloadBytes;

	public KcpBatchStateMachine(int mss, IKcpBatchFlushSink flushSink)
	{
		m_Mss = Math.Max(1, mss);
		m_FlushSink = flushSink;
	}

	public void SetMss(int mss)
	{
		m_Mss = Math.Max(1, mss);
	}

	public KcpBatchPacketAction AddPacket(int packetLength, long nowTicks)
	{
		if (packetLength <= 0 || packetLength > m_Mss)
		{
			Flush(nowTicks, KcpBatchFlushReason.Oversized);
			return KcpBatchPacketAction.Standalone;
		}
		if (m_PendingPacketCount > 0 && m_PendingPayloadBytes + packetLength > m_Mss)
		{
			Flush(nowTicks, KcpBatchFlushReason.Capacity);
		}
		EnsurePacketCapacity(m_PendingPacketCount + 1);
		m_ArrivalTicks[m_PendingPacketCount] = nowTicks;
		m_PacketLengths[m_PendingPacketCount] = packetLength;
		m_PendingPacketCount++;
		m_PendingPayloadBytes += packetLength;
		return KcpBatchPacketAction.Buffered;
	}

	public bool Flush(long nowTicks, KcpBatchFlushReason reason)
	{
		if (m_PendingPacketCount == 0)
		{
			return false;
		}
		int pendingPacketCount = m_PendingPacketCount;
		int pendingPayloadBytes = m_PendingPayloadBytes;
		m_FlushSink?.OnBatchFlush(this, reason, pendingPacketCount, pendingPayloadBytes, nowTicks, m_ArrivalTicks, m_PacketLengths);
		m_PendingPacketCount = 0;
		m_PendingPayloadBytes = 0;
		return true;
	}

	public void Reset()
	{
		m_PendingPacketCount = 0;
		m_PendingPayloadBytes = 0;
	}

	private void EnsurePacketCapacity(int required)
	{
		if (required > m_ArrivalTicks.Length)
		{
			int num;
			for (num = m_ArrivalTicks.Length; num < required; num *= 2)
			{
			}
			Array.Resize(ref m_ArrivalTicks, num);
			Array.Resize(ref m_PacketLengths, num);
		}
	}
}
