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

	internal NetPeer(NetManager _1, IPEndPoint _1, int _1)
	{
		Id = _1;
		Statistics = new NetStatistics();
		_packetPool = _1.NetPacketPool;
		NetManager = _1;
		if (_1.MtuOverride > 0)
		{
			OverrideMtu(_1.MtuOverride);
		}
		else if (_1.UseSafeMtu)
		{
			SetMtu(0);
		}
		else
		{
			SetMtu(1);
		}
		EndPoint = _1;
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
		_channels = new BaseChannel[_1.ChannelsCount * 4];
		_channelSendQueue = new Queue<BaseChannel>(_1.ChannelsCount * 4);
	}

	private void SetMtu(int _1)
	{
		_mtuIdx = _1;
		_mtu = NetConstants.PossibleMtu[_1] - NetManager.ExtraPacketSizeForLayer;
	}

	private void OverrideMtu(int _1)
	{
		_mtu = _1;
		_finishMtu = true;
	}

	public int GetPacketsCountInReliableQueue(byte _1, bool _1)
	{
		int num = _1 * 4 + (_1 ? 2 : 0);
		BaseChannel baseChannel = _channels[num];
		if (baseChannel == null)
		{
			return 0;
		}
		return ((ReliableChannel)baseChannel).PacketsInQueue;
	}

	private BaseChannel CreateChannel(byte _1)
	{
		BaseChannel baseChannel = _channels[_1];
		if (baseChannel != null)
		{
			return baseChannel;
		}
		switch ((DeliveryMethod)(byte)(_1 % 4))
		{
		case DeliveryMethod.ReliableUnordered:
			baseChannel = new ReliableChannel(this, _1: false, _1);
			break;
		case DeliveryMethod.Sequenced:
			baseChannel = new SequencedChannel(this, _1: false, _1);
			break;
		case DeliveryMethod.ReliableOrdered:
			baseChannel = new ReliableChannel(this, _1: true, _1);
			break;
		case DeliveryMethod.ReliableSequenced:
			baseChannel = new SequencedChannel(this, _1: true, _1);
			break;
		}
		BaseChannel baseChannel2 = Interlocked.CompareExchange(ref _channels[_1], baseChannel, null);
		if (baseChannel2 != null)
		{
			return baseChannel2;
		}
		return baseChannel;
	}

	internal NetPeer(NetManager _1, IPEndPoint _1, int _1, byte _1, NetDataWriter _1)
		: this(_1, _1, _1)
	{
		_connectTime = DateTime.UtcNow.Ticks;
		_connectionState = ConnectionState.Outgoing;
		ConnectionNum = _1;
		_connectRequestPacket = NetConnectRequestPacket.Make(_1, _1.Serialize(), _connectTime);
		_connectRequestPacket.ConnectionNumber = _1;
		NetManager.SendRaw(_connectRequestPacket, EndPoint);
	}

	internal NetPeer(NetManager _1, IPEndPoint _1, int _1, long _1, byte _1)
		: this(_1, _1, _1)
	{
		_connectTime = _1;
		_connectionState = ConnectionState.Connected;
		ConnectionNum = _1;
		_connectAcceptPacket = NetConnectAcceptPacket.Make(_connectTime, _1, _1: false);
		NetManager.SendRaw(_connectAcceptPacket, EndPoint);
	}

	internal void Reject(long _1, byte _1, byte[] _1, int _1, int _1)
	{
		_connectTime = _1;
		_connectNum = _1;
		Shutdown(_1, _1, _1, _1: false);
	}

	internal bool ProcessConnectAccept(NetConnectAcceptPacket _1)
	{
		if (_connectionState != ConnectionState.Outgoing)
		{
			return false;
		}
		if (_1.ConnectionId != _connectTime)
		{
			return false;
		}
		ConnectionNum = _1.ConnectionNumber;
		Interlocked.Exchange(ref _timeSinceLastPacket, 0);
		_connectionState = ConnectionState.Connected;
		return true;
	}

	public int GetMaxSinglePacketSize(DeliveryMethod _1)
	{
		return _mtu - NetPacket.GetHeaderSize((_1 != DeliveryMethod.Unreliable) ? PacketProperty.Channeled : PacketProperty.Unreliable);
	}

	public void SendWithDeliveryEvent(byte[] _1, byte _1, DeliveryMethod _1, object _1)
	{
		if (_1 != DeliveryMethod.ReliableOrdered && _1 != DeliveryMethod.ReliableUnordered)
		{
			throw new ArgumentException("Delivery event will work only for ReliableOrdered/Unordered packets");
		}
		SendInternal(_1, 0, _1.Length, _1, _1, _1);
	}

	public void SendWithDeliveryEvent(byte[] _1, int _1, int _1, byte _1, DeliveryMethod _1, object _1)
	{
		if (_1 != DeliveryMethod.ReliableOrdered && _1 != DeliveryMethod.ReliableUnordered)
		{
			throw new ArgumentException("Delivery event will work only for ReliableOrdered/Unordered packets");
		}
		SendInternal(_1, _1, _1, _1, _1, _1);
	}

	public void SendWithDeliveryEvent(NetDataWriter _1, byte _1, DeliveryMethod _1, object _1)
	{
		if (_1 != DeliveryMethod.ReliableOrdered && _1 != DeliveryMethod.ReliableUnordered)
		{
			throw new ArgumentException("Delivery event will work only for ReliableOrdered/Unordered packets");
		}
		SendInternal(_1.Data, 0, _1.Length, _1, _1, _1);
	}

	public void Send(byte[] _1, DeliveryMethod _1)
	{
		SendInternal(_1, 0, _1.Length, 0, _1, null);
	}

	public void Send(NetDataWriter _1, DeliveryMethod _1)
	{
		SendInternal(_1.Data, 0, _1.Length, 0, _1, null);
	}

	public void Send(byte[] _1, int _1, int _1, DeliveryMethod _1)
	{
		SendInternal(_1, _1, _1, 0, _1, null);
	}

	public void Send(byte[] _1, byte _1, DeliveryMethod _1)
	{
		SendInternal(_1, 0, _1.Length, _1, _1, null);
	}

	public void Send(NetDataWriter _1, byte _1, DeliveryMethod _1)
	{
		SendInternal(_1.Data, 0, _1.Length, _1, _1, null);
	}

	public void Send(byte[] _1, int _1, int _1, byte _1, DeliveryMethod _1)
	{
		SendInternal(_1, _1, _1, _1, _1, null);
	}

	private void SendInternal(byte[] _1, int _1, int _1, byte _1, DeliveryMethod _1, object _1)
	{
		if (_connectionState != ConnectionState.Connected || _1 >= _channels.Length)
		{
			return;
		}
		BaseChannel baseChannel = null;
		PacketProperty packetProperty;
		if (_1 == DeliveryMethod.Unreliable)
		{
			packetProperty = PacketProperty.Unreliable;
		}
		else
		{
			packetProperty = PacketProperty.Channeled;
			baseChannel = CreateChannel((byte)((uint)(_1 * 4) + (uint)_1));
		}
		int headerSize = NetPacket.GetHeaderSize(packetProperty);
		int mtu = _mtu;
		if (_1 + headerSize > mtu)
		{
			if (_1 != DeliveryMethod.ReliableOrdered && _1 != DeliveryMethod.ReliableUnordered)
			{
				throw new TooBigPacketException("Unreliable or ReliableSequenced packet size exceeded maximum of " + (mtu - headerSize) + " bytes, Check allowed size by GetMaxSinglePacketSize()");
			}
			int num = mtu - headerSize - 6;
			int num2 = _1 / num + ((_1 % num != 0) ? 1 : 0);
			if (num2 > 65535)
			{
				throw new TooBigPacketException("Data was split in " + num2 + " fragments, which exceeds " + ushort.MaxValue);
			}
			ushort fragmentId = (ushort)Interlocked.Increment(ref _fragmentId);
			for (ushort num3 = 0; num3 < num2; num3++)
			{
				int num4 = ((_1 > num) ? num : _1);
				NetPacket packet = _packetPool.GetPacket(headerSize + num4 + 6);
				packet.Property = packetProperty;
				packet.UserData = _1;
				packet.FragmentId = fragmentId;
				packet.FragmentPart = num3;
				packet.FragmentsTotal = (ushort)num2;
				packet.MarkFragmented();
				Buffer.BlockCopy(_1, _1 + num3 * num, packet.RawData, 10, num4);
				baseChannel.AddToQueue(packet);
				_1 -= num4;
			}
			return;
		}
		NetPacket packet2 = _packetPool.GetPacket(headerSize + _1);
		packet2.Property = packetProperty;
		Buffer.BlockCopy(_1, _1, packet2.RawData, headerSize, _1);
		packet2.UserData = _1;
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

	public void Disconnect(byte[] _1)
	{
		NetManager.DisconnectPeer(this, _1);
	}

	public void Disconnect(NetDataWriter _1)
	{
		NetManager.DisconnectPeer(this, _1);
	}

	public void Disconnect(byte[] _1, int _1, int _1)
	{
		NetManager.DisconnectPeer(this, _1, _1, _1);
	}

	public void Disconnect()
	{
		NetManager.DisconnectPeer(this);
	}

	internal DisconnectResult ProcessDisconnect(NetPacket _1)
	{
		if ((_connectionState == ConnectionState.Connected || _connectionState == ConnectionState.Outgoing) && _1.Size >= 9 && BitConverter.ToInt64(_1.RawData, 1) == _connectTime && _1.ConnectionNumber == _connectNum)
		{
			if (_connectionState != ConnectionState.Connected)
			{
				return DisconnectResult.Reject;
			}
			return DisconnectResult.Disconnect;
		}
		return DisconnectResult.None;
	}

	internal void AddToReliableChannelSendQueue(BaseChannel _1)
	{
		lock (_channelSendQueue)
		{
			_channelSendQueue.Enqueue(_1);
		}
	}

	internal ShutdownResult Shutdown(byte[] _1, int _1, int _1, bool _1)
	{
		lock (_shutdownLock)
		{
			if (_connectionState == ConnectionState.Disconnected || _connectionState == ConnectionState.ShutdownRequested)
			{
				return ShutdownResult.None;
			}
			ShutdownResult result = ((_connectionState != ConnectionState.Connected) ? ShutdownResult.Success : ShutdownResult.WasConnected);
			if (_1)
			{
				_connectionState = ConnectionState.Disconnected;
				return result;
			}
			Interlocked.Exchange(ref _timeSinceLastPacket, 0);
			_shutdownPacket = new NetPacket(PacketProperty.Disconnect, _1)
			{
				ConnectionNumber = _connectNum
			};
			FastBitConverter.GetBytes(_shutdownPacket.RawData, 1, _connectTime);
			if (_shutdownPacket.Size >= _mtu)
			{
				NetDebug.WriteError("[Peer] Disconnect additional data size more than MTU - 8!");
			}
			else if (_1 != null && _1 > 0)
			{
				Buffer.BlockCopy(_1, _1, _shutdownPacket.RawData, 9, _1);
			}
			_connectionState = ConnectionState.ShutdownRequested;
			NetManager.SendRaw(_shutdownPacket, EndPoint);
			return result;
		}
	}

	private void UpdateRoundTripTime(int _1)
	{
		_rtt += _1;
		_rttCount++;
		_avgRtt = _rtt / _rttCount;
		_resendDelay = 25.0 + (double)_avgRtt * 2.1;
	}

	internal void AddReliablePacket(DeliveryMethod _1, NetPacket _1)
	{
		if (_1.IsFragmented)
		{
			ushort fragmentId = _1.FragmentId;
			if (!_holdedFragments.TryGetValue(fragmentId, out var value))
			{
				value = new IncomingFragments
				{
					Fragments = new NetPacket[_1.FragmentsTotal],
					ChannelId = _1.ChannelId
				};
				_holdedFragments.Add(fragmentId, value);
			}
			NetPacket[] fragments = value.Fragments;
			if (_1.FragmentPart >= fragments.Length || fragments[_1.FragmentPart] != null || _1.ChannelId != value.ChannelId)
			{
				_packetPool.Recycle(_1);
				NetDebug.WriteError("Invalid fragment packet");
				return;
			}
			fragments[_1.FragmentPart] = _1;
			value.ReceivedCount++;
			value.TotalSize += _1.Size - 10;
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
			NetManager.CreateReceiveEvent(packet, _1, 0, this);
		}
		else
		{
			NetManager.CreateReceiveEvent(_1, _1, 4, this);
		}
	}

	private void ProcessMtuPacket(NetPacket _1)
	{
		if (_1.Size < NetConstants.PossibleMtu[0])
		{
			return;
		}
		int num = BitConverter.ToInt32(_1.RawData, 1);
		int num2 = BitConverter.ToInt32(_1.RawData, _1.Size - 4);
		if (num != _1.Size || num != num2 || num > NetConstants.MaxPacketSize)
		{
			NetDebug.WriteError("[MTU] Broken packet. RMTU {0}, EMTU {1}, PSIZE {2}", num, num2, _1.Size);
		}
		else if (_1.Property == PacketProperty.MtuCheck)
		{
			_mtuCheckAttempts = 0;
			_1.Property = PacketProperty.MtuOk;
			NetManager.SendRawAndRecycle(_1, EndPoint);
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

	private void UpdateMtuLogic(int _1)
	{
		if (_finishMtu)
		{
			return;
		}
		_mtuCheckTimer += _1;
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

	internal ConnectRequestResult ProcessConnectRequest(NetConnectRequestPacket _1)
	{
		switch (_connectionState)
		{
		case ConnectionState.Outgoing:
		{
			if (_1.ConnectionTime < _connectTime)
			{
				return ConnectRequestResult.P2PLose;
			}
			if (_1.ConnectionTime != _connectTime)
			{
				break;
			}
			SocketAddress socketAddress = EndPoint.Serialize();
			byte[] targetAddress = _1.TargetAddress;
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
			if (_1.ConnectionTime == _connectTime)
			{
				NetManager.SendRaw(_connectAcceptPacket, EndPoint);
			}
			else if (_1.ConnectionTime > _connectTime)
			{
				return ConnectRequestResult.Reconnection;
			}
			break;
		case ConnectionState.ShutdownRequested:
		case ConnectionState.Disconnected:
			if (_1.ConnectionTime >= _connectTime)
			{
				return ConnectRequestResult.NewConnection;
			}
			break;
		}
		return ConnectRequestResult.None;
	}

	internal void ProcessPacket(NetPacket _1)
	{
		if (_connectionState == ConnectionState.Outgoing || _connectionState == ConnectionState.Disconnected)
		{
			_packetPool.Recycle(_1);
			return;
		}
		if (_1.Property == PacketProperty.ShutdownOk)
		{
			if (_connectionState == ConnectionState.ShutdownRequested)
			{
				_connectionState = ConnectionState.Disconnected;
			}
			_packetPool.Recycle(_1);
			return;
		}
		if (_1.ConnectionNumber != _connectNum)
		{
			_packetPool.Recycle(_1);
			return;
		}
		Interlocked.Exchange(ref _timeSinceLastPacket, 0);
		switch (_1.Property)
		{
		case PacketProperty.Merged:
		{
			int num2 = 1;
			while (num2 < _1.Size)
			{
				ushort num3 = BitConverter.ToUInt16(_1.RawData, num2);
				num2 += 2;
				if (_1.RawData.Length - num2 < num3)
				{
					break;
				}
				NetPacket packet = _packetPool.GetPacket(num3);
				Buffer.BlockCopy(_1.RawData, num2, packet.RawData, 0, num3);
				packet.Size = num3;
				if (!packet.Verify())
				{
					break;
				}
				num2 += num3;
				ProcessPacket(packet);
			}
			_packetPool.Recycle(_1);
			break;
		}
		case PacketProperty.Ping:
			if (NetUtils.RelativeSequenceNumber(_1.Sequence, _pongPacket.Sequence) > 0)
			{
				FastBitConverter.GetBytes(_pongPacket.RawData, 3, DateTime.UtcNow.Ticks);
				_pongPacket.Sequence = _1.Sequence;
				NetManager.SendRaw(_pongPacket, EndPoint);
			}
			_packetPool.Recycle(_1);
			break;
		case PacketProperty.Pong:
			if (_1.Sequence == _pingPacket.Sequence)
			{
				_pingTimer.Stop();
				int num = (int)_pingTimer.ElapsedMilliseconds;
				_remoteDelta = BitConverter.ToInt64(_1.RawData, 3) + (long)num * 10000L / 2 - DateTime.UtcNow.Ticks;
				UpdateRoundTripTime(num);
				NetManager.ConnectionLatencyUpdated(this, num / 2);
			}
			_packetPool.Recycle(_1);
			break;
		case PacketProperty.Channeled:
		case PacketProperty.Ack:
		{
			if (_1.ChannelId > _channels.Length)
			{
				_packetPool.Recycle(_1);
				break;
			}
			BaseChannel baseChannel = _channels[_1.ChannelId] ?? ((_1.Property == PacketProperty.Ack) ? null : CreateChannel(_1.ChannelId));
			if (baseChannel != null && !baseChannel.ProcessPacket(_1))
			{
				_packetPool.Recycle(_1);
			}
			break;
		}
		case PacketProperty.Unreliable:
			NetManager.CreateReceiveEvent(_1, DeliveryMethod.Unreliable, 1, this);
			break;
		case PacketProperty.MtuCheck:
		case PacketProperty.MtuOk:
			ProcessMtuPacket(_1);
			break;
		default:
			NetDebug.WriteError("Error! Unexpected packet type: " + _1.Property);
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

	internal void SendUserData(NetPacket _1)
	{
		_1.ConnectionNumber = _connectNum;
		int num = 1 + _1.Size + 2;
		if (num + 20 >= _mtu)
		{
			int num2 = NetManager.SendRaw(_1, EndPoint);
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
		FastBitConverter.GetBytes(_mergeData.RawData, _mergePos + 1, (ushort)_1.Size);
		Buffer.BlockCopy(_1.RawData, 0, _mergeData.RawData, _mergePos + 1 + 2, _1.Size);
		_mergePos += _1.Size + 2;
		_mergeCount++;
	}

	internal void Update(int _1)
	{
		Interlocked.Add(ref _timeSinceLastPacket, _1);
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
			_shutdownTimer += _1;
			if (_shutdownTimer >= 300)
			{
				_shutdownTimer = 0;
				NetManager.SendRaw(_shutdownPacket, EndPoint);
			}
			return;
		case ConnectionState.Outgoing:
			_connectTimer += _1;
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
		_pingSendTimer += _1;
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
		_rttResetTimer += _1;
		if (_rttResetTimer >= NetManager.PingInterval * 3)
		{
			_rttResetTimer = 0;
			_rtt = _avgRtt;
			_rttCount = 1;
		}
		UpdateMtuLogic(_1);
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
					NetPacket netPacket = _unreliableChannel.Dequeue();
					SendUserData(netPacket);
					NetManager.NetPacketPool.Recycle(netPacket);
				}
			}
		}
		SendMerged();
	}

	internal void RecycleAndDeliver(NetPacket _1)
	{
		if (_1.UserData != null)
		{
			if (_1.IsFragmented)
			{
				_deliveredFragments.TryGetValue(_1.FragmentId, out var value);
				value++;
				if (value == _1.FragmentsTotal)
				{
					NetManager.MessageDelivered(this, _1.UserData);
					_deliveredFragments.Remove(_1.FragmentId);
				}
				else
				{
					_deliveredFragments.set_Item(_1.FragmentId, value);
				}
			}
			else
			{
				NetManager.MessageDelivered(this, _1.UserData);
			}
			_1.UserData = null;
		}
		_packetPool.Recycle(_1);
	}
}
