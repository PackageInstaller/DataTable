using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using FlyingWormConsole3.LiteNetLib.Utils;

namespace FlyingWormConsole3.LiteNetLib;

public class NetPeer
{
	private class IncomingFragments
	{
		public NetPacket[] Fragments;

		public int ReceivedCount;

		public int TotalSize;

		public byte ChannelId;
	}

	private int _rtt;

	private int _avgRtt;

	private int _rttCount;

	private double _resendDelay = 27.0;

	private int _pingSendTimer;

	private int _rttResetTimer;

	private readonly Stopwatch _pingTimer = new Stopwatch();

	private int _timeSinceLastPacket;

	private long _remoteDelta;

	private readonly NetPacketPool _packetPool;

	private readonly object _shutdownLock = new object();

	internal volatile NetPeer NextPeer;

	internal NetPeer PrevPeer;

	private readonly Queue<NetPacket> _unreliableChannel;

	private readonly Queue<BaseChannel> _channelSendQueue;

	private readonly BaseChannel[] _channels;

	private int _mtu;

	private int _mtuIdx;

	private bool _finishMtu;

	private int _mtuCheckTimer;

	private int _mtuCheckAttempts;

	private const int MtuCheckDelay = 1000;

	private const int MaxMtuCheckAttempts = 4;

	private readonly object _mtuMutex = new object();

	private int _fragmentId;

	private readonly Dictionary<ushort, IncomingFragments> _holdedFragments;

	private readonly Dictionary<ushort, ushort> _deliveredFragments;

	private readonly NetPacket _mergeData;

	private int _mergePos;

	private int _mergeCount;

	private int _connectAttempts;

	private int _connectTimer;

	private long _connectTime;

	private byte _connectNum;

	private ConnectionState _connectionState;

	private NetPacket _shutdownPacket;

	private const int ShutdownDelay = 300;

	private int _shutdownTimer;

	private readonly NetPacket _pingPacket;

	private readonly NetPacket _pongPacket;

	private readonly NetPacket _connectRequestPacket;

	private readonly NetPacket _connectAcceptPacket;

	public readonly IPEndPoint EndPoint;

	public readonly NetManager NetManager;

	public readonly int Id;

	public object Tag;

	public readonly NetStatistics Statistics;

	internal byte ConnectionNum
	{
		get
		{
			return _connectNum;
		}
		private set
		{
			_connectNum = value;
			_mergeData.ConnectionNumber = value;
			_pingPacket.ConnectionNumber = value;
			_pongPacket.ConnectionNumber = value;
		}
	}

	public ConnectionState ConnectionState => _connectionState;

	internal long ConnectTime => _connectTime;

	public int Ping => _avgRtt / 2;

	public int Mtu => _mtu;

	public long RemoteTimeDelta => _remoteDelta;

	public DateTime RemoteUtcTime => new DateTime(DateTime.UtcNow.Ticks + _remoteDelta);

	public int TimeSinceLastPacket => _timeSinceLastPacket;

	internal double ResendDelay => _resendDelay;

	internal NetPeer(NetManager p1, IPEndPoint p2, int p3)
	{
		Id = p3;
		Statistics = new NetStatistics();
		_packetPool = p1.NetPacketPool;
		NetManager = p1;
		if (p1.MtuOverride > 0)
		{
			OverrideMtu(p1.MtuOverride);
		}
		else if (p1.UseSafeMtu)
		{
			SetMtu(0);
		}
		else
		{
			SetMtu(1);
		}
		EndPoint = p2;
		_connectionState = ConnectionState.Connected;
		_mergeData = new NetPacket(PacketProperty.Merged, NetConstants.MaxPacketSize);
		_pongPacket = new NetPacket(PacketProperty.Pong, 0);
		_pingPacket = new NetPacket(PacketProperty.Ping, 0)
		{
			Sequence = 1
		};
		_unreliableChannel = new Queue<NetPacket>(64);
		_holdedFragments = new Dictionary<ushort, IncomingFragments>();
		_deliveredFragments = new Dictionary<ushort, ushort>();
		_channels = new BaseChannel[p1.ChannelsCount * 4];
		_channelSendQueue = new Queue<BaseChannel>(p1.ChannelsCount * 4);
	}

	private void SetMtu(int p1)
	{
		_mtuIdx = p1;
		_mtu = NetConstants.PossibleMtu[p1] - NetManager.ExtraPacketSizeForLayer;
	}

	private void OverrideMtu(int p1)
	{
		_mtu = p1;
		_finishMtu = true;
	}

	public int GetPacketsCountInReliableQueue(byte p1, bool p2)
	{
		int num = p1 * 4 + (p2 ? 2 : 0);
		BaseChannel baseChannel = _channels[num];
		if (baseChannel == null)
		{
			return 0;
		}
		return ((ReliableChannel)baseChannel).PacketsInQueue;
	}

	private BaseChannel CreateChannel(byte p1)
	{
		BaseChannel baseChannel = _channels[p1];
		if (baseChannel != null)
		{
			return baseChannel;
		}
		switch ((DeliveryMethod)(byte)(p1 % 4))
		{
		case DeliveryMethod.ReliableUnordered:
			baseChannel = new ReliableChannel(this, p2: false, p1);
			break;
		case DeliveryMethod.Sequenced:
			baseChannel = new SequencedChannel(this, p2: false, p1);
			break;
		case DeliveryMethod.ReliableOrdered:
			baseChannel = new ReliableChannel(this, p2: true, p1);
			break;
		case DeliveryMethod.ReliableSequenced:
			baseChannel = new SequencedChannel(this, p2: true, p1);
			break;
		}
		BaseChannel baseChannel2 = Interlocked.CompareExchange(ref _channels[p1], baseChannel, null);
		if (baseChannel2 != null)
		{
			return baseChannel2;
		}
		return baseChannel;
	}

	internal NetPeer(NetManager p1, IPEndPoint p2, int p3, byte p4, NetDataWriter p5)
		: this(p1, p2, p3)
	{
		_connectTime = DateTime.UtcNow.Ticks;
		_connectionState = ConnectionState.Outgoing;
		ConnectionNum = p4;
		_connectRequestPacket = NetConnectRequestPacket.Make(p5, p2.Serialize(), _connectTime);
		_connectRequestPacket.ConnectionNumber = p4;
		NetManager.SendRaw(_connectRequestPacket, EndPoint);
	}

	internal NetPeer(NetManager p1, IPEndPoint p2, int p3, long p4, byte p5)
		: this(p1, p2, p3)
	{
		_connectTime = p4;
		_connectionState = ConnectionState.Connected;
		ConnectionNum = p5;
		_connectAcceptPacket = NetConnectAcceptPacket.Make(_connectTime, p5, p3: false);
		NetManager.SendRaw(_connectAcceptPacket, EndPoint);
	}

	internal void Reject(long p1, byte p2, byte[] p3, int p4, int p5)
	{
		_connectTime = p1;
		_connectNum = p2;
		Shutdown(p3, p4, p5, p4: false);
	}

	internal bool ProcessConnectAccept(NetConnectAcceptPacket p1)
	{
		if (_connectionState != ConnectionState.Outgoing)
		{
			return false;
		}
		if (p1.ConnectionId != _connectTime)
		{
			return false;
		}
		ConnectionNum = p1.ConnectionNumber;
		Interlocked.Exchange(ref _timeSinceLastPacket, 0);
		_connectionState = ConnectionState.Connected;
		return true;
	}

	public int GetMaxSinglePacketSize(DeliveryMethod p1)
	{
		return _mtu - NetPacket.GetHeaderSize((p1 != DeliveryMethod.Unreliable) ? PacketProperty.Channeled : PacketProperty.Unreliable);
	}

	public void SendWithDeliveryEvent(byte[] p1, byte p2, DeliveryMethod p3, object p4)
	{
		if (p3 != DeliveryMethod.ReliableOrdered && p3 != DeliveryMethod.ReliableUnordered)
		{
			throw new ArgumentException("Delivery event will work only for ReliableOrdered/Unordered packets");
		}
		SendInternal(p1, 0, p1.Length, p2, p3, p4);
	}

	public void SendWithDeliveryEvent(byte[] p1, int p2, int p3, byte p4, DeliveryMethod p5, object p6)
	{
		if (p5 != DeliveryMethod.ReliableOrdered && p5 != DeliveryMethod.ReliableUnordered)
		{
			throw new ArgumentException("Delivery event will work only for ReliableOrdered/Unordered packets");
		}
		SendInternal(p1, p2, p3, p4, p5, p6);
	}

	public void SendWithDeliveryEvent(NetDataWriter p1, byte p2, DeliveryMethod p3, object p4)
	{
		if (p3 != DeliveryMethod.ReliableOrdered && p3 != DeliveryMethod.ReliableUnordered)
		{
			throw new ArgumentException("Delivery event will work only for ReliableOrdered/Unordered packets");
		}
		SendInternal(p1.Data, 0, p1.Length, p2, p3, p4);
	}

	public void Send(byte[] p1, DeliveryMethod p2)
	{
		SendInternal(p1, 0, p1.Length, 0, p2, null);
	}

	public void Send(NetDataWriter p1, DeliveryMethod p2)
	{
		SendInternal(p1.Data, 0, p1.Length, 0, p2, null);
	}

	public void Send(byte[] p1, int p2, int p3, DeliveryMethod p4)
	{
		SendInternal(p1, p2, p3, 0, p4, null);
	}

	public void Send(byte[] p1, byte p2, DeliveryMethod p3)
	{
		SendInternal(p1, 0, p1.Length, p2, p3, null);
	}

	public void Send(NetDataWriter p1, byte p2, DeliveryMethod p3)
	{
		SendInternal(p1.Data, 0, p1.Length, p2, p3, null);
	}

	public void Send(byte[] p1, int p2, int p3, byte p4, DeliveryMethod p5)
	{
		SendInternal(p1, p2, p3, p4, p5, null);
	}

	private void SendInternal(byte[] p1, int p2, int p3, byte p4, DeliveryMethod p5, object p6)
	{
		if (_connectionState != ConnectionState.Connected || p4 >= _channels.Length)
		{
			return;
		}
		BaseChannel baseChannel = null;
		PacketProperty packetProperty;
		if (p5 == DeliveryMethod.Unreliable)
		{
			packetProperty = PacketProperty.Unreliable;
		}
		else
		{
			packetProperty = PacketProperty.Channeled;
			baseChannel = CreateChannel((byte)((uint)(p4 * 4) + (uint)p5));
		}
		int headerSize = NetPacket.GetHeaderSize(packetProperty);
		int mtu = _mtu;
		if (p3 + headerSize > mtu)
		{
			if (p5 != DeliveryMethod.ReliableOrdered && p5 != DeliveryMethod.ReliableUnordered)
			{
				throw new TooBigPacketException("Unreliable or ReliableSequenced packet size exceeded maximum of " + (mtu - headerSize) + " bytes, Check allowed size by GetMaxSinglePacketSize()");
			}
			int num = mtu - headerSize - 6;
			int num2 = p3 / num + ((p3 % num != 0) ? 1 : 0);
			if (num2 > 65535)
			{
				throw new TooBigPacketException("Data was split in " + num2 + " fragments, which exceeds " + ushort.MaxValue);
			}
			ushort fragmentId = (ushort)Interlocked.Increment(ref _fragmentId);
			for (ushort num3 = 0; num3 < num2; num3++)
			{
				int num4 = ((p3 > num) ? num : p3);
				NetPacket packet = _packetPool.GetPacket(headerSize + num4 + 6);
				packet.Property = packetProperty;
				packet.UserData = p6;
				packet.FragmentId = fragmentId;
				packet.FragmentPart = num3;
				packet.FragmentsTotal = (ushort)num2;
				packet.MarkFragmented();
				Buffer.BlockCopy(p1, p2 + num3 * num, packet.RawData, 10, num4);
				baseChannel.AddToQueue(packet);
				p3 -= num4;
			}
			return;
		}
		NetPacket packet2 = _packetPool.GetPacket(headerSize + p3);
		packet2.Property = packetProperty;
		Buffer.BlockCopy(p1, p2, packet2.RawData, headerSize, p3);
		packet2.UserData = p6;
		if (baseChannel == null)
		{
			lock (_unreliableChannel)
			{
				_unreliableChannel.Enqueue(packet2);
				return;
			}
		}
		baseChannel.AddToQueue(packet2);
	}

	public void Disconnect(byte[] p1)
	{
		NetManager.DisconnectPeer(this, p1);
	}

	public void Disconnect(NetDataWriter p1)
	{
		NetManager.DisconnectPeer(this, p1);
	}

	public void Disconnect(byte[] p1, int p2, int p3)
	{
		NetManager.DisconnectPeer(this, p1, p2, p3);
	}

	public void Disconnect()
	{
		NetManager.DisconnectPeer(this);
	}

	internal DisconnectResult ProcessDisconnect(NetPacket p1)
	{
		if ((_connectionState == ConnectionState.Connected || _connectionState == ConnectionState.Outgoing) && p1.Size >= 9 && BitConverter.ToInt64(p1.RawData, 1) == _connectTime && p1.ConnectionNumber == _connectNum)
		{
			if (_connectionState != ConnectionState.Connected)
			{
				return DisconnectResult.Reject;
			}
			return DisconnectResult.Disconnect;
		}
		return DisconnectResult.None;
	}

	internal void AddToReliableChannelSendQueue(BaseChannel p1)
	{
		lock (_channelSendQueue)
		{
			_channelSendQueue.Enqueue(p1);
		}
	}

	internal ShutdownResult Shutdown(byte[] p1, int p2, int p3, bool p4)
	{
		lock (_shutdownLock)
		{
			if (_connectionState == ConnectionState.Disconnected || _connectionState == ConnectionState.ShutdownRequested)
			{
				return ShutdownResult.None;
			}
			ShutdownResult result = ((_connectionState != ConnectionState.Connected) ? ShutdownResult.Success : ShutdownResult.WasConnected);
			if (p4)
			{
				_connectionState = ConnectionState.Disconnected;
				return result;
			}
			Interlocked.Exchange(ref _timeSinceLastPacket, 0);
			_shutdownPacket = new NetPacket(PacketProperty.Disconnect, p3)
			{
				ConnectionNumber = _connectNum
			};
			FastBitConverter.GetBytes(_shutdownPacket.RawData, 1, _connectTime);
			if (_shutdownPacket.Size >= _mtu)
			{
				NetDebug.WriteError("[Peer] Disconnect additional data size more than MTU - 8!");
			}
			else if (p1 != null && p3 > 0)
			{
				Buffer.BlockCopy(p1, p2, _shutdownPacket.RawData, 9, p3);
			}
			_connectionState = ConnectionState.ShutdownRequested;
			NetManager.SendRaw(_shutdownPacket, EndPoint);
			return result;
		}
	}

	private void UpdateRoundTripTime(int p1)
	{
		_rtt += p1;
		_rttCount++;
		_avgRtt = _rtt / _rttCount;
		_resendDelay = 25.0 + (double)_avgRtt * 2.1;
	}

	internal void AddReliablePacket(DeliveryMethod p1, NetPacket p2)
	{
		if (p2.IsFragmented)
		{
			ushort fragmentId = p2.FragmentId;
			if (!_holdedFragments.TryGetValue(fragmentId, out var value))
			{
				value = new IncomingFragments
				{
					Fragments = new NetPacket[p2.FragmentsTotal],
					ChannelId = p2.ChannelId
				};
				_holdedFragments.Add(fragmentId, value);
			}
			NetPacket[] fragments = value.Fragments;
			if (p2.FragmentPart >= fragments.Length || fragments[p2.FragmentPart] != null || p2.ChannelId != value.ChannelId)
			{
				_packetPool.Recycle(p2);
				NetDebug.WriteError("Invalid fragment packet");
				return;
			}
			fragments[p2.FragmentPart] = p2;
			value.ReceivedCount++;
			value.TotalSize += p2.Size - 10;
			if (value.ReceivedCount != fragments.Length)
			{
				return;
			}
			NetPacket packet = _packetPool.GetPacket(value.TotalSize);
			int num = 0;
			for (int i = 0; i < value.ReceivedCount; i++)
			{
				NetPacket netPacket = fragments[i];
				int num2 = netPacket.Size - 10;
				if (num + num2 > packet.RawData.Length)
				{
					_holdedFragments.Remove(fragmentId);
					NetDebug.WriteError("Fragment error pos: {0} >= resultPacketSize: {1} , totalSize: {2}", num + num2, packet.RawData.Length, value.TotalSize);
					return;
				}
				Buffer.BlockCopy(netPacket.RawData, 10, packet.RawData, num, num2);
				num += num2;
				_packetPool.Recycle(netPacket);
				fragments[i] = null;
			}
			_holdedFragments.Remove(fragmentId);
			NetManager.CreateReceiveEvent(packet, p1, 0, this);
		}
		else
		{
			NetManager.CreateReceiveEvent(p2, p1, 4, this);
		}
	}

	private void ProcessMtuPacket(NetPacket p1)
	{
		if (p1.Size < NetConstants.PossibleMtu[0])
		{
			return;
		}
		int num = BitConverter.ToInt32(p1.RawData, 1);
		int num2 = BitConverter.ToInt32(p1.RawData, p1.Size - 4);
		if (num != p1.Size || num != num2 || num > NetConstants.MaxPacketSize)
		{
			NetDebug.WriteError("[MTU] Broken packet. RMTU {0}, EMTU {1}, PSIZE {2}", num, num2, p1.Size);
		}
		else if (p1.Property == PacketProperty.MtuCheck)
		{
			_mtuCheckAttempts = 0;
			p1.Property = PacketProperty.MtuOk;
			NetManager.SendRawAndRecycle(p1, EndPoint);
		}
		else if (num > _mtu && !_finishMtu && num == NetConstants.PossibleMtu[_mtuIdx + 1])
		{
			lock (_mtuMutex)
			{
				SetMtu(_mtuIdx + 1);
			}
			if (_mtuIdx == NetConstants.PossibleMtu.Length - 1)
			{
				_finishMtu = true;
			}
		}
	}

	private void UpdateMtuLogic(int p1)
	{
		if (_finishMtu)
		{
			return;
		}
		_mtuCheckTimer += p1;
		if (_mtuCheckTimer < 1000)
		{
			return;
		}
		_mtuCheckTimer = 0;
		_mtuCheckAttempts++;
		if (_mtuCheckAttempts >= 4)
		{
			_finishMtu = true;
			return;
		}
		lock (_mtuMutex)
		{
			if (_mtuIdx < NetConstants.PossibleMtu.Length - 1)
			{
				int num = NetConstants.PossibleMtu[_mtuIdx + 1] - NetManager.ExtraPacketSizeForLayer;
				NetPacket packet = _packetPool.GetPacket(num);
				packet.Property = PacketProperty.MtuCheck;
				FastBitConverter.GetBytes(packet.RawData, 1, num);
				FastBitConverter.GetBytes(packet.RawData, packet.Size - 4, num);
				if (NetManager.SendRawAndRecycle(packet, EndPoint) <= 0)
				{
					_finishMtu = true;
				}
			}
		}
	}

	internal ConnectRequestResult ProcessConnectRequest(NetConnectRequestPacket p1)
	{
		switch (_connectionState)
		{
		case ConnectionState.Outgoing:
		{
			if (p1.ConnectionTime < _connectTime)
			{
				return ConnectRequestResult.P2PLose;
			}
			if (p1.ConnectionTime != _connectTime)
			{
				break;
			}
			SocketAddress socketAddress = EndPoint.Serialize();
			byte[] targetAddress = p1.TargetAddress;
			for (int num = socketAddress.Size - 1; num >= 0; num--)
			{
				byte b = socketAddress.get_Item(num);
				if (b != targetAddress[num] && b < targetAddress[num])
				{
					return ConnectRequestResult.P2PLose;
				}
			}
			break;
		}
		case ConnectionState.Connected:
			if (p1.ConnectionTime == _connectTime)
			{
				NetManager.SendRaw(_connectAcceptPacket, EndPoint);
			}
			else if (p1.ConnectionTime > _connectTime)
			{
				return ConnectRequestResult.Reconnection;
			}
			break;
		case ConnectionState.ShutdownRequested:
		case ConnectionState.Disconnected:
			if (p1.ConnectionTime >= _connectTime)
			{
				return ConnectRequestResult.NewConnection;
			}
			break;
		}
		return ConnectRequestResult.None;
	}

	internal void ProcessPacket(NetPacket p1)
	{
		if (_connectionState == ConnectionState.Outgoing || _connectionState == ConnectionState.Disconnected)
		{
			_packetPool.Recycle(p1);
			return;
		}
		if (p1.Property == PacketProperty.ShutdownOk)
		{
			if (_connectionState == ConnectionState.ShutdownRequested)
			{
				_connectionState = ConnectionState.Disconnected;
			}
			_packetPool.Recycle(p1);
			return;
		}
		if (p1.ConnectionNumber != _connectNum)
		{
			_packetPool.Recycle(p1);
			return;
		}
		Interlocked.Exchange(ref _timeSinceLastPacket, 0);
		switch (p1.Property)
		{
		case PacketProperty.Merged:
		{
			int num2 = 1;
			while (num2 < p1.Size)
			{
				ushort num3 = BitConverter.ToUInt16(p1.RawData, num2);
				num2 += 2;
				if (p1.RawData.Length - num2 < num3)
				{
					break;
				}
				NetPacket packet = _packetPool.GetPacket(num3);
				Buffer.BlockCopy(p1.RawData, num2, packet.RawData, 0, num3);
				packet.Size = num3;
				if (!packet.Verify())
				{
					break;
				}
				num2 += num3;
				ProcessPacket(packet);
			}
			_packetPool.Recycle(p1);
			break;
		}
		case PacketProperty.Ping:
			if (NetUtils.RelativeSequenceNumber(p1.Sequence, _pongPacket.Sequence) > 0)
			{
				FastBitConverter.GetBytes(_pongPacket.RawData, 3, DateTime.UtcNow.Ticks);
				_pongPacket.Sequence = p1.Sequence;
				NetManager.SendRaw(_pongPacket, EndPoint);
			}
			_packetPool.Recycle(p1);
			break;
		case PacketProperty.Pong:
			if (p1.Sequence == _pingPacket.Sequence)
			{
				_pingTimer.Stop();
				int num = (int)_pingTimer.ElapsedMilliseconds;
				_remoteDelta = BitConverter.ToInt64(p1.RawData, 3) + (long)num * 10000L / 2 - DateTime.UtcNow.Ticks;
				UpdateRoundTripTime(num);
				NetManager.ConnectionLatencyUpdated(this, num / 2);
			}
			_packetPool.Recycle(p1);
			break;
		case PacketProperty.Channeled:
		case PacketProperty.Ack:
		{
			if (p1.ChannelId > _channels.Length)
			{
				_packetPool.Recycle(p1);
				break;
			}
			BaseChannel baseChannel = _channels[p1.ChannelId] ?? ((p1.Property == PacketProperty.Ack) ? null : CreateChannel(p1.ChannelId));
			if (baseChannel != null && !baseChannel.ProcessPacket(p1))
			{
				_packetPool.Recycle(p1);
			}
			break;
		}
		case PacketProperty.Unreliable:
			NetManager.CreateReceiveEvent(p1, DeliveryMethod.Unreliable, 1, this);
			break;
		case PacketProperty.MtuCheck:
		case PacketProperty.MtuOk:
			ProcessMtuPacket(p1);
			break;
		default:
			NetDebug.WriteError("Error! Unexpected packet type: " + p1.Property);
			break;
		}
	}

	private void SendMerged()
	{
		if (_mergeCount != 0)
		{
			int num = ((_mergeCount <= 1) ? NetManager.SendRaw(_mergeData.RawData, 3, _mergePos - 2, EndPoint) : NetManager.SendRaw(_mergeData.RawData, 0, 1 + _mergePos, EndPoint));
			if (NetManager.EnableStatistics)
			{
				Statistics.IncrementPacketsSent();
				Statistics.AddBytesSent(num);
			}
			_mergePos = 0;
			_mergeCount = 0;
		}
	}

	internal void SendUserData(NetPacket p1)
	{
		p1.ConnectionNumber = _connectNum;
		int num = 1 + p1.Size + 2;
		if (num + 20 >= _mtu)
		{
			int num2 = NetManager.SendRaw(p1, EndPoint);
			if (NetManager.EnableStatistics)
			{
				Statistics.IncrementPacketsSent();
				Statistics.AddBytesSent(num2);
			}
			return;
		}
		if (_mergePos + num > _mtu)
		{
			SendMerged();
		}
		FastBitConverter.GetBytes(_mergeData.RawData, _mergePos + 1, (ushort)p1.Size);
		Buffer.BlockCopy(p1.RawData, 0, _mergeData.RawData, _mergePos + 1 + 2, p1.Size);
		_mergePos += p1.Size + 2;
		_mergeCount++;
	}

	internal void Update(int p1)
	{
		Interlocked.Add(ref _timeSinceLastPacket, p1);
		switch (_connectionState)
		{
		case ConnectionState.Connected:
			if (_timeSinceLastPacket > NetManager.DisconnectTimeout)
			{
				NetManager.DisconnectPeerForce(this, DisconnectReason.Timeout, SocketError.Success, null);
				return;
			}
			break;
		case ConnectionState.ShutdownRequested:
			if (_timeSinceLastPacket > NetManager.DisconnectTimeout)
			{
				_connectionState = ConnectionState.Disconnected;
				return;
			}
			_shutdownTimer += p1;
			if (_shutdownTimer >= 300)
			{
				_shutdownTimer = 0;
				NetManager.SendRaw(_shutdownPacket, EndPoint);
			}
			return;
		case ConnectionState.Outgoing:
			_connectTimer += p1;
			if (_connectTimer > NetManager.ReconnectDelay)
			{
				_connectTimer = 0;
				_connectAttempts++;
				if (_connectAttempts > NetManager.MaxConnectAttempts)
				{
					NetManager.DisconnectPeerForce(this, DisconnectReason.ConnectionFailed, SocketError.Success, null);
				}
				else
				{
					NetManager.SendRaw(_connectRequestPacket, EndPoint);
				}
			}
			return;
		case ConnectionState.Disconnected:
			return;
		}
		_pingSendTimer += p1;
		if (_pingSendTimer >= NetManager.PingInterval)
		{
			_pingSendTimer = 0;
			_pingPacket.Sequence++;
			if (_pingTimer.IsRunning)
			{
				UpdateRoundTripTime((int)_pingTimer.ElapsedMilliseconds);
			}
			_pingTimer.Reset();
			_pingTimer.Start();
			NetManager.SendRaw(_pingPacket, EndPoint);
		}
		_rttResetTimer += p1;
		if (_rttResetTimer >= NetManager.PingInterval * 3)
		{
			_rttResetTimer = 0;
			_rtt = _avgRtt;
			_rttCount = 1;
		}
		UpdateMtuLogic(p1);
		if (_channelSendQueue.Count > 0)
		{
			lock (_channelSendQueue)
			{
				int count = _channelSendQueue.Count;
				while (count-- > 0)
				{
					BaseChannel baseChannel = _channelSendQueue.Dequeue();
					if (baseChannel.SendAndCheckQueue())
					{
						_channelSendQueue.Enqueue(baseChannel);
					}
				}
			}
		}
		if (_unreliableChannel.Count > 0)
		{
			lock (_unreliableChannel)
			{
				while (_unreliableChannel.Count > 0)
				{
					NetPacket p2 = _unreliableChannel.Dequeue();
					SendUserData(p2);
					NetManager.NetPacketPool.Recycle(p2);
				}
			}
		}
		SendMerged();
	}

	internal void RecycleAndDeliver(NetPacket p1)
	{
		if (p1.UserData != null)
		{
			if (p1.IsFragmented)
			{
				_deliveredFragments.TryGetValue(p1.FragmentId, out var value);
				value++;
				if (value == p1.FragmentsTotal)
				{
					NetManager.MessageDelivered(this, p1.UserData);
					_deliveredFragments.Remove(p1.FragmentId);
				}
				else
				{
					_deliveredFragments.set_Item(p1.FragmentId, value);
				}
			}
			else
			{
				NetManager.MessageDelivered(this, p1.UserData);
			}
			p1.UserData = null;
		}
		_packetPool.Recycle(p1);
	}
}
