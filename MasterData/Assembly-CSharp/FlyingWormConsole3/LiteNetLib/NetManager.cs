using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using FlyingWormConsole3.LiteNetLib.Layers;
using FlyingWormConsole3.LiteNetLib.Utils;

namespace FlyingWormConsole3.LiteNetLib;

public class NetManager : IEnumerable<NetPeer>, IEnumerable
{
	private class IPEndPointComparer : IEqualityComparer<IPEndPoint>
	{
		public bool Equals(IPEndPoint _1, IPEndPoint _1)
		{
			if (_1.Address.Equals(_1.Address))
			{
				return _1.Port == _1.Port;
			}
			return false;
		}

		public int GetHashCode(IPEndPoint _1)
		{
			return _1.GetHashCode();
		}
	}

	public struct NetPeerEnumerator(NetPeer _1) : IEnumerator<NetPeer>, IEnumerator, IDisposable
	{
		private readonly NetPeer _initialPeer = _1;

		private NetPeer _p = null;

		public NetPeer Current => _p;

		object IEnumerator.Current => _p;

		public void Dispose()
		{
		}

		public bool MoveNext()
		{
			_p = ((_p == null) ? _initialPeer : _p.NextPeer);
			return _p != null;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	private readonly NetSocket _socket;

	private Thread _logicThread;

	private bool _manualMode;

	private readonly AutoResetEvent _updateTriggerEvent = new AutoResetEvent(initialState: true);

	private readonly Queue<NetEvent> _netEventsQueue;

	private NetEvent _netEventPoolHead;

	private readonly INetEventListener _netEventListener;

	private readonly IDeliveryEventListener _deliveryEventListener;

	private readonly INtpEventListener _ntpEventListener;

	private readonly Dictionary<IPEndPoint, NetPeer> _peersDict;

	private readonly Dictionary<IPEndPoint, ConnectionRequest> _requestsDict;

	private readonly Dictionary<IPEndPoint, NtpRequest> _ntpRequests;

	private readonly ReaderWriterLockSlim _peersLock;

	private volatile NetPeer _headPeer;

	private volatile int _connectedPeersCount;

	private readonly List<NetPeer> _connectedPeerListCache;

	private NetPeer[] _peersArray;

	private readonly PacketLayerBase _extraPacketLayer;

	private int _lastPeerId;

	private readonly Queue<int> _peerIds;

	private byte _channelsCount = 1;

	private readonly object _eventLock = new object();

	internal readonly NetPacketPool NetPacketPool;

	public bool UnconnectedMessagesEnabled;

	public bool NatPunchEnabled;

	public int UpdateTime = 15;

	public int PingInterval = 1000;

	public int DisconnectTimeout = 5000;

	public bool SimulatePacketLoss;

	public bool SimulateLatency;

	public int SimulationPacketLossChance = 10;

	public int SimulationMinLatency = 30;

	public int SimulationMaxLatency = 100;

	public bool UnsyncedEvents;

	public bool UnsyncedReceiveEvent;

	public bool UnsyncedDeliveryEvent;

	public bool BroadcastReceiveEnabled;

	public int ReconnectDelay = 500;

	public int MaxConnectAttempts = 10;

	public bool ReuseAddress;

	public readonly NetStatistics Statistics;

	public bool EnableStatistics;

	public readonly NatPunchModule NatPunchModule;

	public bool AutoRecycle;

	public IPv6Mode IPv6Enabled = IPv6Mode.SeparateSocket;

	public int MtuOverride;

	public bool UseSafeMtu;

	public bool DisconnectOnUnreachable;

	public bool IsRunning => _socket.IsRunning;

	public int LocalPort => _socket.LocalPort;

	public NetPeer FirstPeer => _headPeer;

	public byte ChannelsCount
	{
		get
		{
			return _channelsCount;
		}
		set
		{
			if (value < 1 || value > 64)
			{
				throw new ArgumentException("Channels count must be between 1 and 64");
			}
			_channelsCount = value;
		}
	}

	public List<NetPeer> ConnectedPeerList
	{
		get
		{
			GetPeersNonAlloc(_connectedPeerListCache, ConnectionState.Connected);
			return _connectedPeerListCache;
		}
	}

	public int ConnectedPeersCount => _connectedPeersCount;

	public int ExtraPacketSizeForLayer
	{
		get
		{
			if (_extraPacketLayer == null)
			{
				return 0;
			}
			return _extraPacketLayer.ExtraPacketSizeForLayer;
		}
	}

	public NetPeer GetPeerById(int _1)
	{
		return _peersArray[_1];
	}

	private bool TryGetPeer(IPEndPoint _1, out NetPeer _1)
	{
		_peersLock.EnterReadLock();
		bool result = _peersDict.TryGetValue(_1, out _1);
		_peersLock.ExitReadLock();
		return result;
	}

	private void AddPeer(NetPeer _1)
	{
		_peersLock.EnterWriteLock();
		if (_headPeer != null)
		{
			_1.NextPeer = _headPeer;
			_headPeer.PrevPeer = _1;
		}
		_headPeer = _1;
		_peersDict.Add(_1.EndPoint, _1);
		if (_1.Id >= _peersArray.Length)
		{
			int num = _peersArray.Length * 2;
			while (_1.Id >= num)
			{
				num *= 2;
			}
			Array.Resize(ref _peersArray, num);
		}
		_peersArray[_1.Id] = _1;
		_peersLock.ExitWriteLock();
	}

	private void RemovePeer(NetPeer _1)
	{
		_peersLock.EnterWriteLock();
		RemovePeerInternal(_1);
		_peersLock.ExitWriteLock();
	}

	private void RemovePeerInternal(NetPeer _1)
	{
		if (!_peersDict.Remove(_1.EndPoint))
		{
			return;
		}
		if (_1 == _headPeer)
		{
			_headPeer = _1.NextPeer;
		}
		if (_1.PrevPeer != null)
		{
			_1.PrevPeer.NextPeer = _1.NextPeer;
		}
		if (_1.NextPeer != null)
		{
			_1.NextPeer.PrevPeer = _1.PrevPeer;
		}
		_1.PrevPeer = null;
		_peersArray[_1.Id] = null;
		lock (_peerIds)
		{
			_peerIds.Enqueue(_1.Id);
		}
	}

	public NetManager(INetEventListener _1, PacketLayerBase _1 = null)
	{
		_socket = new NetSocket(this);
		_netEventListener = _1;
		_deliveryEventListener = _1 as IDeliveryEventListener;
		_ntpEventListener = _1 as INtpEventListener;
		_netEventsQueue = new Queue<NetEvent>();
		NetPacketPool = new NetPacketPool();
		NatPunchModule = new NatPunchModule(_socket);
		Statistics = new NetStatistics();
		_connectedPeerListCache = new List<NetPeer>();
		_peersDict = new Dictionary<IPEndPoint, NetPeer>(new IPEndPointComparer());
		_requestsDict = new Dictionary<IPEndPoint, ConnectionRequest>(new IPEndPointComparer());
		_ntpRequests = new Dictionary<IPEndPoint, NtpRequest>(new IPEndPointComparer());
		_peersLock = new ReaderWriterLockSlim(LockRecursionPolicy.NoRecursion);
		_peerIds = new Queue<int>();
		_peersArray = new NetPeer[32];
		_extraPacketLayer = _1;
	}

	internal void ConnectionLatencyUpdated(NetPeer _1, int _1)
	{
		CreateEvent(NetEvent.EType.ConnectionLatencyUpdated, _1, null, SocketError.Success, _1);
	}

	internal void MessageDelivered(NetPeer _1, object _1)
	{
		if (_deliveryEventListener != null)
		{
			CreateEvent(NetEvent.EType.MessageDelivered, _1, null, SocketError.Success, 0, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, null, _1);
		}
	}

	internal int SendRawAndRecycle(NetPacket _1, IPEndPoint _1)
	{
		int result = SendRaw(_1.RawData, 0, _1.Size, _1);
		NetPacketPool.Recycle(_1);
		return result;
	}

	internal int SendRaw(NetPacket _1, IPEndPoint _1)
	{
		return SendRaw(_1.RawData, 0, _1.Size, _1);
	}

	internal int SendRaw(byte[] _1, int _1, int _1, IPEndPoint _1)
	{
		if (!_socket.IsRunning)
		{
			return 0;
		}
		SocketError _2 = SocketError.Success;
		int num;
		if (_extraPacketLayer != null)
		{
			NetPacket packet = NetPacketPool.GetPacket(_1 + _extraPacketLayer.ExtraPacketSizeForLayer);
			Buffer.BlockCopy(_1, _1, packet.RawData, 0, _1);
			int _3 = 0;
			_extraPacketLayer.ProcessOutBoundPacket(_1, ref packet.RawData, ref _3, ref _1);
			num = _socket.SendTo(packet.RawData, _3, _1, _1, ref _2);
			NetPacketPool.Recycle(packet);
		}
		else
		{
			num = _socket.SendTo(_1, _1, _1, _1, ref _2);
		}
		switch (_2)
		{
		case SocketError.MessageSize:
			return -1;
		case SocketError.NetworkUnreachable:
		case SocketError.HostUnreachable:
		{
			if (DisconnectOnUnreachable && TryGetPeer(_1, out var _4))
			{
				DisconnectPeerForce(_4, (_2 == SocketError.HostUnreachable) ? DisconnectReason.HostUnreachable : DisconnectReason.NetworkUnreachable, _2, null);
			}
			CreateEvent(NetEvent.EType.Error, null, _1, _2);
			return -1;
		}
		default:
			if (num <= 0)
			{
				return 0;
			}
			if (EnableStatistics)
			{
				Statistics.IncrementPacketsSent();
				Statistics.AddBytesSent(_1);
			}
			return num;
		}
	}

	internal void DisconnectPeerForce(NetPeer _1, DisconnectReason _1, SocketError _1, NetPacket _1)
	{
		DisconnectPeer(_1, _1, _1, _1: true, null, 0, 0, _1);
	}

	private void DisconnectPeer(NetPeer _1, DisconnectReason _1, SocketError _1, bool _1, byte[] _1, int _1, int _1, NetPacket _1)
	{
		switch (_1.Shutdown(_1, _1, _1, _1))
		{
		case ShutdownResult.None:
			return;
		case ShutdownResult.WasConnected:
			Interlocked.Decrement(ref _connectedPeersCount);
			break;
		}
		Thread.MemoryBarrier();
		CreateEvent(NetEvent.EType.Disconnect, _1, null, _1, 0, _1, null, DeliveryMethod.Unreliable, _1);
	}

	private void CreateEvent(NetEvent.EType _1, NetPeer _1 = null, IPEndPoint _1 = null, SocketError _1 = SocketError.Success, int _1 = 0, DisconnectReason _1 = DisconnectReason.ConnectionFailed, ConnectionRequest _1 = null, DeliveryMethod _1 = DeliveryMethod.Unreliable, NetPacket _1 = null, object _1 = null)
	{
		bool flag = UnsyncedEvents;
		switch (_1)
		{
		case NetEvent.EType.Connect:
			Interlocked.Increment(ref _connectedPeersCount);
			break;
		case NetEvent.EType.MessageDelivered:
			flag = UnsyncedDeliveryEvent;
			break;
		}
		NetEvent netEvent;
		lock (_eventLock)
		{
			netEvent = _netEventPoolHead;
			if (netEvent == null)
			{
				netEvent = new NetEvent(this);
			}
			else
			{
				_netEventPoolHead = netEvent.Next;
			}
		}
		netEvent.Type = _1;
		netEvent.DataReader.SetSource(_1, _1?.GetHeaderSize() ?? 0);
		netEvent.Peer = _1;
		netEvent.RemoteEndPoint = _1;
		netEvent.Latency = _1;
		netEvent.ErrorCode = _1;
		netEvent.DisconnectReason = _1;
		netEvent.ConnectionRequest = _1;
		netEvent.DeliveryMethod = _1;
		netEvent.UserData = _1;
		if (flag || _manualMode)
		{
			ProcessEvent(netEvent);
			return;
		}
		lock (_netEventsQueue)
		{
			_netEventsQueue.Enqueue(netEvent);
		}
	}

	private void ProcessEvent(NetEvent _1)
	{
		bool isNull = _1.DataReader.IsNull;
		switch (_1.Type)
		{
		case NetEvent.EType.Connect:
			_netEventListener.OnPeerConnected(_1.Peer);
			break;
		case NetEvent.EType.Disconnect:
		{
			DisconnectInfo disconnectInfo = new DisconnectInfo
			{
				Reason = _1.DisconnectReason,
				AdditionalData = _1.DataReader,
				SocketErrorCode = _1.ErrorCode
			};
			_netEventListener.OnPeerDisconnected(_1.Peer, disconnectInfo);
			break;
		}
		case NetEvent.EType.Receive:
			_netEventListener.OnNetworkReceive(_1.Peer, _1.DataReader, _1.DeliveryMethod);
			break;
		case NetEvent.EType.ReceiveUnconnected:
			_netEventListener.OnNetworkReceiveUnconnected(_1.RemoteEndPoint, _1.DataReader, UnconnectedMessageType.BasicMessage);
			break;
		case NetEvent.EType.Broadcast:
			_netEventListener.OnNetworkReceiveUnconnected(_1.RemoteEndPoint, _1.DataReader, UnconnectedMessageType.Broadcast);
			break;
		case NetEvent.EType.Error:
			_netEventListener.OnNetworkError(_1.RemoteEndPoint, _1.ErrorCode);
			break;
		case NetEvent.EType.ConnectionLatencyUpdated:
			_netEventListener.OnNetworkLatencyUpdate(_1.Peer, _1.Latency);
			break;
		case NetEvent.EType.ConnectionRequest:
			_netEventListener.OnConnectionRequest(_1.ConnectionRequest);
			break;
		case NetEvent.EType.MessageDelivered:
			_deliveryEventListener.OnMessageDelivered(_1.Peer, _1.UserData);
			break;
		}
		if (isNull)
		{
			RecycleEvent(_1);
		}
		else if (AutoRecycle)
		{
			_1.DataReader.RecycleInternal();
		}
	}

	internal void RecycleEvent(NetEvent _1)
	{
		_1.Peer = null;
		_1.ErrorCode = SocketError.Success;
		_1.RemoteEndPoint = null;
		_1.ConnectionRequest = null;
		lock (_eventLock)
		{
			_1.Next = _netEventPoolHead;
			_netEventPoolHead = _1;
		}
	}

	private void UpdateLogic()
	{
		List<NetPeer> list = new List<NetPeer>();
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		while (_socket.IsRunning)
		{
			int num = (int)stopwatch.ElapsedMilliseconds;
			num = ((num <= 0) ? 1 : num);
			stopwatch.Reset();
			stopwatch.Start();
			for (NetPeer netPeer = _headPeer; netPeer != null; netPeer = netPeer.NextPeer)
			{
				if (netPeer.ConnectionState == ConnectionState.Disconnected && netPeer.TimeSinceLastPacket > DisconnectTimeout)
				{
					list.Add(netPeer);
				}
				else
				{
					netPeer.Update(num);
				}
			}
			if (list.Count > 0)
			{
				_peersLock.EnterWriteLock();
				for (int i = 0; i < list.Count; i++)
				{
					RemovePeerInternal(list.get_Item(i));
				}
				_peersLock.ExitWriteLock();
				list.Clear();
			}
			ProcessNtpRequests(num);
			int num2 = UpdateTime - (int)stopwatch.ElapsedMilliseconds;
			if (num2 > 0)
			{
				_updateTriggerEvent.WaitOne(num2);
			}
		}
		stopwatch.Stop();
	}

	[Conditional("DEBUG")]
	private void ProcessDelayedPackets()
	{
	}

	private void ProcessNtpRequests(int _1)
	{
		List<IPEndPoint> list = null;
		foreach (KeyValuePair<IPEndPoint, NtpRequest> ntpRequest in _ntpRequests)
		{
			ntpRequest.Value.Send(_socket, _1);
			if (ntpRequest.Value.NeedToKill)
			{
				if (list == null)
				{
					list = new List<IPEndPoint>();
				}
				list.Add(ntpRequest.Key);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (IPEndPoint item in list)
		{
			_ntpRequests.Remove(item);
		}
	}

	public void ManualUpdate(int _1)
	{
		if (!_manualMode)
		{
			return;
		}
		for (NetPeer netPeer = _headPeer; netPeer != null; netPeer = netPeer.NextPeer)
		{
			if (netPeer.ConnectionState == ConnectionState.Disconnected && netPeer.TimeSinceLastPacket > DisconnectTimeout)
			{
				RemovePeerInternal(netPeer);
			}
			else
			{
				netPeer.Update(_1);
			}
		}
		ProcessNtpRequests(_1);
	}

	public void ManualReceive()
	{
		if (_manualMode)
		{
			_socket.ManualReceive();
		}
	}

	internal void OnMessageReceived(NetPacket _1, SocketError _1, IPEndPoint _1)
	{
		if (_1 != SocketError.Success)
		{
			CreateEvent(NetEvent.EType.Error, null, null, _1);
			NetDebug.WriteError("[NM] Receive error: {0}", _1);
			return;
		}
		try
		{
			DataReceived(_1, _1);
		}
		catch (Exception ex)
		{
			NetDebug.WriteError("[NM] SocketReceiveThread error: " + ex);
		}
	}

	internal NetPeer OnConnectionSolved(ConnectionRequest _1, byte[] _1, int _1, int _1)
	{
		NetPeer value = null;
		if (_1.Result == ConnectionRequestResult.RejectForce)
		{
			if (_1 != null && _1 > 0)
			{
				NetPacket withProperty = NetPacketPool.GetWithProperty(PacketProperty.Disconnect, _1);
				withProperty.ConnectionNumber = _1.ConnectionNumber;
				FastBitConverter.GetBytes(withProperty.RawData, 1, _1.ConnectionTime);
				if (withProperty.Size >= NetConstants.PossibleMtu[0])
				{
					NetDebug.WriteError("[Peer] Disconnect additional data size more than MTU!");
				}
				else
				{
					Buffer.BlockCopy(_1, _1, withProperty.RawData, 9, _1);
				}
				SendRawAndRecycle(withProperty, _1.RemoteEndPoint);
			}
		}
		else
		{
			_peersLock.EnterUpgradeableReadLock();
			if (_peersDict.TryGetValue(_1.RemoteEndPoint, out value))
			{
				_peersLock.ExitUpgradeableReadLock();
			}
			else if (_1.Result == ConnectionRequestResult.Reject)
			{
				value = new NetPeer(this, _1.RemoteEndPoint, GetNextPeerId());
				value.Reject(_1.ConnectionTime, _1.ConnectionNumber, _1, _1, _1);
				AddPeer(value);
				_peersLock.ExitUpgradeableReadLock();
			}
			else
			{
				value = new NetPeer(this, _1.RemoteEndPoint, GetNextPeerId(), _1.ConnectionTime, _1.ConnectionNumber);
				AddPeer(value);
				_peersLock.ExitUpgradeableReadLock();
				CreateEvent(NetEvent.EType.Connect, value);
			}
		}
		lock (_requestsDict)
		{
			_requestsDict.Remove(_1.RemoteEndPoint);
			return value;
		}
	}

	private int GetNextPeerId()
	{
		lock (_peerIds)
		{
			return (_peerIds.Count == 0) ? _lastPeerId++ : _peerIds.Dequeue();
		}
	}

	private void ProcessConnectRequest(IPEndPoint _1, NetPeer _1, NetConnectRequestPacket _1)
	{
		byte b = _1.ConnectionNumber;
		if (_1 != null)
		{
			ConnectRequestResult connectRequestResult = _1.ProcessConnectRequest(_1);
			switch (connectRequestResult)
			{
			default:
				return;
			case ConnectRequestResult.Reconnection:
				DisconnectPeerForce(_1, DisconnectReason.Reconnect, SocketError.Success, null);
				RemovePeer(_1);
				break;
			case ConnectRequestResult.NewConnection:
				RemovePeer(_1);
				break;
			case ConnectRequestResult.P2PLose:
				DisconnectPeerForce(_1, DisconnectReason.PeerToPeerConnection, SocketError.Success, null);
				RemovePeer(_1);
				break;
			}
			if (connectRequestResult != ConnectRequestResult.P2PLose)
			{
				b = (byte)((_1.ConnectionNum + 1) % 4);
			}
		}
		ConnectionRequest value;
		lock (_requestsDict)
		{
			if (_requestsDict.TryGetValue(_1, out value))
			{
				value.UpdateRequest(_1);
				return;
			}
			value = new ConnectionRequest(_1.ConnectionTime, b, _1.Data, _1, this);
			_requestsDict.Add(_1, value);
		}
		CreateEvent(NetEvent.EType.ConnectionRequest, null, null, SocketError.Success, 0, DisconnectReason.ConnectionFailed, value);
	}

	private void DataReceived(NetPacket _1, IPEndPoint _1)
	{
		if (EnableStatistics)
		{
			Statistics.IncrementPacketsReceived();
			Statistics.AddBytesReceived(_1.Size);
		}
		if (_ntpRequests.Count > 0 && _ntpRequests.TryGetValue(_1, out var _))
		{
			if (_1.Size < 48)
			{
				return;
			}
			byte[] array = new byte[_1.Size];
			Buffer.BlockCopy(_1.RawData, 0, array, 0, _1.Size);
			NtpPacket ntpPacket = NtpPacket.FromServerResponse(array, DateTime.UtcNow);
			try
			{
				ntpPacket.ValidateReply();
			}
			catch (InvalidOperationException)
			{
				ntpPacket = null;
			}
			if (ntpPacket != null)
			{
				_ntpRequests.Remove(_1);
				if (_ntpEventListener != null)
				{
					_ntpEventListener.OnNtpResponse(ntpPacket);
				}
			}
			return;
		}
		if (_extraPacketLayer != null)
		{
			int _2 = 0;
			_extraPacketLayer.ProcessInboundPacket(_1, ref _1.RawData, ref _2, ref _1.Size);
			if (_1.Size == 0)
			{
				return;
			}
		}
		if (!_1.Verify())
		{
			NetDebug.WriteError("[NM] DataReceived: bad!");
			NetPacketPool.Recycle(_1);
			return;
		}
		switch (_1.Property)
		{
		case PacketProperty.ConnectRequest:
			if (NetConnectRequestPacket.GetProtocolId(_1) != 11)
			{
				SendRawAndRecycle(NetPacketPool.GetWithProperty(PacketProperty.InvalidProtocol), _1);
				return;
			}
			break;
		case PacketProperty.Broadcast:
			if (BroadcastReceiveEnabled)
			{
				CreateEvent(NetEvent.EType.Broadcast, null, _1, SocketError.Success, 0, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, _1);
			}
			return;
		case PacketProperty.UnconnectedMessage:
			if (UnconnectedMessagesEnabled)
			{
				CreateEvent(NetEvent.EType.ReceiveUnconnected, null, _1, SocketError.Success, 0, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, _1);
			}
			return;
		case PacketProperty.NatMessage:
			if (NatPunchEnabled)
			{
				NatPunchModule.ProcessMessage(_1, _1);
			}
			return;
		}
		_peersLock.EnterReadLock();
		bool flag = _peersDict.TryGetValue(_1, out var value2);
		_peersLock.ExitReadLock();
		switch (_1.Property)
		{
		case PacketProperty.ConnectRequest:
		{
			NetConnectRequestPacket netConnectRequestPacket = NetConnectRequestPacket.FromData(_1);
			if (netConnectRequestPacket != null)
			{
				ProcessConnectRequest(_1, value2, netConnectRequestPacket);
			}
			break;
		}
		case PacketProperty.PeerNotFound:
			if (flag)
			{
				if (value2.ConnectionState == ConnectionState.Connected)
				{
					if (_1.Size == 1)
					{
						NetPacket withProperty = NetPacketPool.GetWithProperty(PacketProperty.PeerNotFound, 9);
						withProperty.RawData[1] = 0;
						FastBitConverter.GetBytes(withProperty.RawData, 2, value2.ConnectTime);
						SendRawAndRecycle(withProperty, _1);
					}
					else if (_1.Size == 10 && _1.RawData[1] == 1 && BitConverter.ToInt64(_1.RawData, 2) == value2.ConnectTime)
					{
						DisconnectPeerForce(value2, DisconnectReason.RemoteConnectionClose, SocketError.Success, null);
					}
				}
			}
			else if (_1.Size == 10 && _1.RawData[1] == 0)
			{
				_1.RawData[1] = 1;
				SendRawAndRecycle(_1, _1);
			}
			break;
		case PacketProperty.InvalidProtocol:
			if (flag && value2.ConnectionState == ConnectionState.Outgoing)
			{
				DisconnectPeerForce(value2, DisconnectReason.InvalidProtocol, SocketError.Success, null);
			}
			break;
		case PacketProperty.Disconnect:
			if (flag)
			{
				DisconnectResult disconnectResult = value2.ProcessDisconnect(_1);
				if (disconnectResult == DisconnectResult.None)
				{
					NetPacketPool.Recycle(_1);
					break;
				}
				DisconnectPeerForce(value2, (disconnectResult == DisconnectResult.Disconnect) ? DisconnectReason.RemoteConnectionClose : DisconnectReason.ConnectionRejected, SocketError.Success, _1);
			}
			else
			{
				NetPacketPool.Recycle(_1);
			}
			SendRawAndRecycle(NetPacketPool.GetWithProperty(PacketProperty.ShutdownOk), _1);
			break;
		case PacketProperty.ConnectAccept:
			if (flag)
			{
				NetConnectAcceptPacket netConnectAcceptPacket = NetConnectAcceptPacket.FromData(_1);
				if (netConnectAcceptPacket != null && value2.ProcessConnectAccept(netConnectAcceptPacket))
				{
					CreateEvent(NetEvent.EType.Connect, value2);
				}
			}
			break;
		default:
			if (flag)
			{
				value2.ProcessPacket(_1);
			}
			else
			{
				SendRawAndRecycle(NetPacketPool.GetWithProperty(PacketProperty.PeerNotFound), _1);
			}
			break;
		}
	}

	internal void CreateReceiveEvent(NetPacket _1, DeliveryMethod _1, int _1, NetPeer _1)
	{
		NetEvent netEvent;
		lock (_eventLock)
		{
			netEvent = _netEventPoolHead;
			if (netEvent == null)
			{
				netEvent = new NetEvent(this);
			}
			else
			{
				_netEventPoolHead = netEvent.Next;
			}
		}
		netEvent.Type = NetEvent.EType.Receive;
		netEvent.DataReader.SetSource(_1, _1);
		netEvent.Peer = _1;
		netEvent.DeliveryMethod = _1;
		if (UnsyncedEvents || UnsyncedReceiveEvent || _manualMode)
		{
			ProcessEvent(netEvent);
			return;
		}
		lock (_netEventsQueue)
		{
			_netEventsQueue.Enqueue(netEvent);
		}
	}

	public void SendToAll(NetDataWriter _1, DeliveryMethod _1)
	{
		SendToAll(_1.Data, 0, _1.Length, _1);
	}

	public void SendToAll(byte[] _1, DeliveryMethod _1)
	{
		SendToAll(_1, 0, _1.Length, _1);
	}

	public void SendToAll(byte[] _1, int _1, int _1, DeliveryMethod _1)
	{
		SendToAll(_1, _1, _1, 0, _1);
	}

	public void SendToAll(NetDataWriter _1, byte _1, DeliveryMethod _1)
	{
		SendToAll(_1.Data, 0, _1.Length, _1, _1);
	}

	public void SendToAll(byte[] _1, byte _1, DeliveryMethod _1)
	{
		SendToAll(_1, 0, _1.Length, _1, _1);
	}

	public void SendToAll(byte[] _1, int _1, int _1, byte _1, DeliveryMethod _1)
	{
		try
		{
			_peersLock.EnterReadLock();
			for (NetPeer netPeer = _headPeer; netPeer != null; netPeer = netPeer.NextPeer)
			{
				netPeer.Send(_1, _1, _1, _1, _1);
			}
		}
		finally
		{
			_peersLock.ExitReadLock();
		}
	}

	public void SendToAll(NetDataWriter _1, DeliveryMethod _1, NetPeer _1)
	{
		SendToAll(_1.Data, 0, _1.Length, 0, _1, _1);
	}

	public void SendToAll(byte[] _1, DeliveryMethod _1, NetPeer _1)
	{
		SendToAll(_1, 0, _1.Length, 0, _1, _1);
	}

	public void SendToAll(byte[] _1, int _1, int _1, DeliveryMethod _1, NetPeer _1)
	{
		SendToAll(_1, _1, _1, 0, _1, _1);
	}

	public void SendToAll(NetDataWriter _1, byte _1, DeliveryMethod _1, NetPeer _1)
	{
		SendToAll(_1.Data, 0, _1.Length, _1, _1, _1);
	}

	public void SendToAll(byte[] _1, byte _1, DeliveryMethod _1, NetPeer _1)
	{
		SendToAll(_1, 0, _1.Length, _1, _1, _1);
	}

	public void SendToAll(byte[] _1, int _1, int _1, byte _1, DeliveryMethod _1, NetPeer _1)
	{
		try
		{
			_peersLock.EnterReadLock();
			for (NetPeer netPeer = _headPeer; netPeer != null; netPeer = netPeer.NextPeer)
			{
				if (netPeer != _1)
				{
					netPeer.Send(_1, _1, _1, _1, _1);
				}
			}
		}
		finally
		{
			_peersLock.ExitReadLock();
		}
	}

	public bool Start()
	{
		return Start(0);
	}

	public bool Start(IPAddress _1, IPAddress _1, int _1)
	{
		_manualMode = false;
		if (!_socket.Bind(_1, _1, _1, ReuseAddress, IPv6Enabled, _1: false))
		{
			return false;
		}
		_logicThread = new Thread(UpdateLogic)
		{
			Name = "LogicThread",
			IsBackground = true
		};
		_logicThread.Start();
		return true;
	}

	public bool Start(string _1, string _1, int _1)
	{
		IPAddress iPAddress = NetUtils.ResolveAddress(_1);
		IPAddress iPAddress2 = NetUtils.ResolveAddress(_1);
		return Start(iPAddress, iPAddress2, _1);
	}

	public bool Start(int _1)
	{
		return Start(IPAddress.Any, IPAddress.IPv6Any, _1);
	}

	public bool StartInManualMode(IPAddress _1, IPAddress _1, int _1)
	{
		_manualMode = true;
		if (!_socket.Bind(_1, _1, _1, ReuseAddress, IPv6Enabled, _1: true))
		{
			return false;
		}
		return true;
	}

	public bool StartInManualMode(string _1, string _1, int _1)
	{
		IPAddress iPAddress = NetUtils.ResolveAddress(_1);
		IPAddress iPAddress2 = NetUtils.ResolveAddress(_1);
		return StartInManualMode(iPAddress, iPAddress2, _1);
	}

	public bool StartInManualMode(int _1)
	{
		return StartInManualMode(IPAddress.Any, IPAddress.IPv6Any, _1);
	}

	public bool SendUnconnectedMessage(byte[] _1, IPEndPoint _1)
	{
		return SendUnconnectedMessage(_1, 0, _1.Length, _1);
	}

	public bool SendUnconnectedMessage(NetDataWriter _1, IPEndPoint _1)
	{
		return SendUnconnectedMessage(_1.Data, 0, _1.Length, _1);
	}

	public bool SendUnconnectedMessage(byte[] _1, int _1, int _1, IPEndPoint _1)
	{
		NetPacket withData = NetPacketPool.GetWithData(PacketProperty.UnconnectedMessage, _1, _1, _1);
		return SendRawAndRecycle(withData, _1) > 0;
	}

	public bool SendBroadcast(NetDataWriter _1, int _1)
	{
		return SendBroadcast(_1.Data, 0, _1.Length, _1);
	}

	public bool SendBroadcast(byte[] _1, int _1)
	{
		return SendBroadcast(_1, 0, _1.Length, _1);
	}

	public bool SendBroadcast(byte[] _1, int _1, int _1, int _1)
	{
		NetPacket netPacket;
		if (_extraPacketLayer != null)
		{
			int headerSize = NetPacket.GetHeaderSize(PacketProperty.Broadcast);
			netPacket = NetPacketPool.GetPacket(headerSize + _1 + _extraPacketLayer.ExtraPacketSizeForLayer);
			netPacket.Property = PacketProperty.Broadcast;
			Buffer.BlockCopy(_1, _1, netPacket.RawData, headerSize, _1);
			int _2 = 0;
			int _3 = _1 + headerSize;
			_extraPacketLayer.ProcessOutBoundPacket(null, ref netPacket.RawData, ref _2, ref _3);
		}
		else
		{
			netPacket = NetPacketPool.GetWithData(PacketProperty.Broadcast, _1, _1, _1);
		}
		bool result = _socket.SendBroadcast(netPacket.RawData, 0, netPacket.Size, _1);
		NetPacketPool.Recycle(netPacket);
		return result;
	}

	public void TriggerUpdate()
	{
		_updateTriggerEvent.Set();
	}

	public void PollEvents()
	{
		if (UnsyncedEvents)
		{
			return;
		}
		int count;
		lock (_netEventsQueue)
		{
			count = _netEventsQueue.Count;
		}
		for (int i = 0; i < count; i++)
		{
			NetEvent netEvent;
			lock (_netEventsQueue)
			{
				netEvent = _netEventsQueue.Dequeue();
			}
			ProcessEvent(netEvent);
		}
	}

	public NetPeer Connect(string _1, int _1, string _1)
	{
		return Connect(_1, _1, NetDataWriter.FromString(_1));
	}

	public NetPeer Connect(string _1, int _1, NetDataWriter _1)
	{
		IPEndPoint iPEndPoint;
		try
		{
			iPEndPoint = NetUtils.MakeEndPoint(_1, _1);
		}
		catch
		{
			CreateEvent(NetEvent.EType.Disconnect, null, null, SocketError.Success, 0, DisconnectReason.UnknownHost);
			return null;
		}
		return Connect(iPEndPoint, _1);
	}

	public NetPeer Connect(IPEndPoint _1, string _1)
	{
		return Connect(_1, NetDataWriter.FromString(_1));
	}

	public NetPeer Connect(IPEndPoint _1, NetDataWriter _1)
	{
		if (!_socket.IsRunning)
		{
			throw new InvalidOperationException("Client is not running");
		}
		byte b = 0;
		lock (_requestsDict)
		{
			if (_requestsDict.ContainsKey(_1))
			{
				return null;
			}
		}
		_peersLock.EnterUpgradeableReadLock();
		if (_peersDict.TryGetValue(_1, out var value))
		{
			ConnectionState connectionState = value.ConnectionState;
			if (connectionState == ConnectionState.Outgoing || connectionState == ConnectionState.Connected)
			{
				_peersLock.ExitUpgradeableReadLock();
				return value;
			}
			b = (byte)((value.ConnectionNum + 1) % 4);
			RemovePeer(value);
		}
		value = new NetPeer(this, _1, GetNextPeerId(), b, _1);
		AddPeer(value);
		_peersLock.ExitUpgradeableReadLock();
		return value;
	}

	public void Stop()
	{
		Stop(_1: true);
	}

	public void Stop(bool _1)
	{
		if (!_socket.IsRunning)
		{
			return;
		}
		for (NetPeer netPeer = _headPeer; netPeer != null; netPeer = netPeer.NextPeer)
		{
			netPeer.Shutdown(null, 0, 0, !_1);
		}
		_socket.Close(_1: false);
		_updateTriggerEvent.Set();
		if (!_manualMode)
		{
			_logicThread.Join();
			_logicThread = null;
		}
		_peersLock.EnterWriteLock();
		_headPeer = null;
		_peersDict.Clear();
		_peersArray = new NetPeer[32];
		_peersLock.ExitWriteLock();
		lock (_peerIds)
		{
			_peerIds.Clear();
		}
		_connectedPeersCount = 0;
		lock (_netEventsQueue)
		{
			_netEventsQueue.Clear();
		}
	}

	public int GetPeersCount(ConnectionState _1)
	{
		int num = 0;
		_peersLock.EnterReadLock();
		for (NetPeer netPeer = _headPeer; netPeer != null; netPeer = netPeer.NextPeer)
		{
			if ((netPeer.ConnectionState & _1) != 0)
			{
				num++;
			}
		}
		_peersLock.ExitReadLock();
		return num;
	}

	public void GetPeersNonAlloc(List<NetPeer> _1, ConnectionState _1)
	{
		_1.Clear();
		_peersLock.EnterReadLock();
		for (NetPeer netPeer = _headPeer; netPeer != null; netPeer = netPeer.NextPeer)
		{
			if ((netPeer.ConnectionState & _1) != 0)
			{
				_1.Add(netPeer);
			}
		}
		_peersLock.ExitReadLock();
	}

	public void DisconnectAll()
	{
		DisconnectAll(null, 0, 0);
	}

	public void DisconnectAll(byte[] _1, int _1, int _1)
	{
		_peersLock.EnterReadLock();
		for (NetPeer netPeer = _headPeer; netPeer != null; netPeer = netPeer.NextPeer)
		{
			DisconnectPeer(netPeer, DisconnectReason.DisconnectPeerCalled, SocketError.Success, _1: false, _1, _1, _1, null);
		}
		_peersLock.ExitReadLock();
	}

	public void DisconnectPeerForce(NetPeer _1)
	{
		DisconnectPeerForce(_1, DisconnectReason.DisconnectPeerCalled, SocketError.Success, null);
	}

	public void DisconnectPeer(NetPeer _1)
	{
		DisconnectPeer(_1, null, 0, 0);
	}

	public void DisconnectPeer(NetPeer _1, byte[] _1)
	{
		DisconnectPeer(_1, _1, 0, _1.Length);
	}

	public void DisconnectPeer(NetPeer _1, NetDataWriter _1)
	{
		DisconnectPeer(_1, _1.Data, 0, _1.Length);
	}

	public void DisconnectPeer(NetPeer _1, byte[] _1, int _1, int _1)
	{
		DisconnectPeer(_1, DisconnectReason.DisconnectPeerCalled, SocketError.Success, _1: false, _1, _1, _1, null);
	}

	public void CreateNtpRequest(IPEndPoint _1)
	{
		_ntpRequests.Add(_1, new NtpRequest(_1));
	}

	public void CreateNtpRequest(string _1, int _1)
	{
		IPEndPoint iPEndPoint = NetUtils.MakeEndPoint(_1, _1);
		_ntpRequests.Add(iPEndPoint, new NtpRequest(iPEndPoint));
	}

	public void CreateNtpRequest(string _1)
	{
		IPEndPoint iPEndPoint = NetUtils.MakeEndPoint(_1, 123);
		_ntpRequests.Add(iPEndPoint, new NtpRequest(iPEndPoint));
	}

	public NetPeerEnumerator GetEnumerator()
	{
		return new NetPeerEnumerator(_headPeer);
	}

	IEnumerator<NetPeer> IEnumerable<NetPeer>.GetEnumerator()
	{
		return new NetPeerEnumerator(_headPeer);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new NetPeerEnumerator(_headPeer);
	}
}
