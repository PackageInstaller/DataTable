using System;

namespace FlyingWormConsole3.LiteNetLib;

internal sealed class SequencedChannel : BaseChannel
{
	private int _localSequence;

	private ushort _remoteSequence;

	private readonly bool _reliable;

	private NetPacket _lastPacket;

	private readonly NetPacket _ackPacket;

	private bool _mustSendAck;

	private readonly byte _id;

	private long _lastPacketSendTime;

	public SequencedChannel(NetPeer p1, bool p2, byte p3)
		: base(p1)
	{
		_id = p3;
		_reliable = p2;
		if (_reliable)
		{
			_ackPacket = new NetPacket(PacketProperty.Ack, 0)
			{
				ChannelId = p3
			};
		}
	}

	protected override bool SendNextPackets()
	{
		if (_reliable && OutgoingQueue.Count == 0)
		{
			long ticks = DateTime.UtcNow.Ticks;
			if ((double)(ticks - _lastPacketSendTime) >= Peer.ResendDelay * 10000.0)
			{
				NetPacket lastPacket = _lastPacket;
				if (lastPacket != null)
				{
					_lastPacketSendTime = ticks;
					Peer.SendUserData(lastPacket);
				}
			}
		}
		else
		{
			lock (OutgoingQueue)
			{
				while (OutgoingQueue.Count > 0)
				{
					NetPacket netPacket = OutgoingQueue.Dequeue();
					_localSequence = (_localSequence + 1) % 32768;
					netPacket.Sequence = (ushort)_localSequence;
					netPacket.ChannelId = _id;
					Peer.SendUserData(netPacket);
					if (_reliable && OutgoingQueue.Count == 0)
					{
						_lastPacketSendTime = DateTime.UtcNow.Ticks;
						_lastPacket = netPacket;
					}
					else
					{
						Peer.NetManager.NetPacketPool.Recycle(netPacket);
					}
				}
			}
		}
		if (_reliable && _mustSendAck)
		{
			_mustSendAck = false;
			_ackPacket.Sequence = _remoteSequence;
			Peer.SendUserData(_ackPacket);
		}
		return _lastPacket != null;
	}

	public override bool ProcessPacket(NetPacket p1)
	{
		if (p1.IsFragmented)
		{
			return false;
		}
		if (p1.Property == PacketProperty.Ack)
		{
			if (_reliable && _lastPacket != null && p1.Sequence == _lastPacket.Sequence)
			{
				_lastPacket = null;
			}
			return false;
		}
		int num = NetUtils.RelativeSequenceNumber(p1.Sequence, _remoteSequence);
		bool result = false;
		if (p1.Sequence < 32768 && num > 0)
		{
			if (Peer.NetManager.EnableStatistics)
			{
				Peer.Statistics.AddPacketLoss(num - 1);
				Peer.NetManager.Statistics.AddPacketLoss(num - 1);
			}
			_remoteSequence = p1.Sequence;
			Peer.NetManager.CreateReceiveEvent(p1, (!_reliable) ? DeliveryMethod.Sequenced : DeliveryMethod.ReliableSequenced, 4, Peer);
			result = true;
		}
		if (_reliable)
		{
			_mustSendAck = true;
			AddToPeerChannelSendQueue();
		}
		return result;
	}
}
