using System.Collections.Generic;
using System.Threading;

namespace FlyingWormConsole3.LiteNetLib;

internal abstract class BaseChannel
{
	protected readonly NetPeer Peer;

	protected readonly Queue<NetPacket> OutgoingQueue;

	private int _isAddedToPeerChannelSendQueue;

	public int PacketsInQueue => OutgoingQueue.Count;

	protected BaseChannel(NetPeer p1)
	{
		Peer = p1;
		OutgoingQueue = new Queue<NetPacket>(64);
	}

	public void AddToQueue(NetPacket p1)
	{
		lock (OutgoingQueue)
		{
			OutgoingQueue.Enqueue(p1);
		}
		AddToPeerChannelSendQueue();
	}

	protected void AddToPeerChannelSendQueue()
	{
		if (Interlocked.CompareExchange(ref _isAddedToPeerChannelSendQueue, 1, 0) == 0)
		{
			Peer.AddToReliableChannelSendQueue(this);
		}
	}

	public bool SendAndCheckQueue()
	{
		bool flag = SendNextPackets();
		if (!flag)
		{
			Interlocked.Exchange(ref _isAddedToPeerChannelSendQueue, 0);
		}
		return flag;
	}

	protected abstract bool SendNextPackets();

	public abstract bool ProcessPacket(NetPacket p1);
}
