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
		public bool Equals(IPEndPoint p1, IPEndPoint p2)
		{
			if (p1.Address.Equals(p2.Address))
			{
				return p1.Port == p2.Port;
			}
			return false;
		}

		public int GetHashCode(IPEndPoint p1)
		{
			return p1.GetHashCode();
		}
	}

	public struct NetPeerEnumerator(NetPeer p1) : IEnumerator<NetPeer>, IEnumerator, IDisposable
	{
		private readonly NetPeer _initialPeer = p1;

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

	public NetPeer GetPeerById(int p1)
	{
		return _peersArray[p1];
	}

	private bool TryGetPeer(IPEndPoint p1, out NetPeer p2)
	{
		_peersLock.EnterReadLock();
		bool result = _peersDict.TryGetValue(p1, out p2);
		_peersLock.ExitReadLock();
		return result;
	}

	private void AddPeer(NetPeer p1)
	{
		_peersLock.EnterWriteLock();
		if (_headPeer != null)
		{
			p1.NextPeer = _headPeer;
			_headPeer.PrevPeer = p1;
		}
		_headPeer = p1;
		_peersDict.Add(p1.EndPoint, p1);
		if (p1.Id >= _peersArray.Length)
		{
			int num = _peersArray.Length * 2;
			while (p1.Id >= num)
			{
				num *= 2;
			}
			Array.Resize(ref _peersArray, num);
		}
		_peersArray[p1.Id] = p1;
		_peersLock.ExitWriteLock();
	}

	private void RemovePeer(NetPeer p1)
	{
		_peersLock.EnterWriteLock();
		RemovePeerInternal(p1);
		_peersLock.ExitWriteLock();
	}

	private void RemovePeerInternal(NetPeer p1)
	{
		if (!_peersDict.Remove(p1.EndPoint))
		{
			return;
		}
		if (p1 == _headPeer)
		{
			_headPeer = p1.NextPeer;
		}
		if (p1.PrevPeer != null)
		{
			p1.PrevPeer.NextPeer = p1.NextPeer;
		}
		if (p1.NextPeer != null)
		{
			p1.NextPeer.PrevPeer = p1.PrevPeer;
		}
		p1.PrevPeer = null;
		_peersArray[p1.Id] = null;
		lock (_peerIds)
		{
			_peerIds.Enqueue(p1.Id);
		}
	}

	public NetManager(INetEventListener p1, PacketLayerBase p2 = null)
	{
		_socket = new NetSocket(this);
		_netEventListener = p1;
		_deliveryEventListener = p1 as IDeliveryEventListener;
		_ntpEventListener = p1 as INtpEventListener;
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
		_extraPacketLayer = p2;
	}

	internal void ConnectionLatencyUpdated(NetPeer p1, int p2)
	{
		CreateEvent(NetEvent.EType.ConnectionLatencyUpdated, p1, null, SocketError.Success, p2);
	}

	internal void MessageDelivered(NetPeer p1, object p2)
	{
		if (_deliveryEventListener != null)
		{
			CreateEvent(NetEvent.EType.MessageDelivered, p1, null, SocketError.Success, 0, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, null, p2);
		}
	}

	internal int SendRawAndRecycle(NetPacket p1, IPEndPoint p2)
	{
		int result = SendRaw(p1.RawData, 0, p1.Size, p2);
		NetPacketPool.Recycle(p1);
		return result;
	}

	internal int SendRaw(NetPacket p1, IPEndPoint p2)
	{
		return SendRaw(p1.RawData, 0, p1.Size, p2);
	}

	internal int SendRaw(byte[] p1, int p2, int p3, IPEndPoint p4)
	{
		if (!_socket.IsRunning)
		{
			return 0;
		}
		SocketError p5 = SocketError.Success;
		int num;
		if (_extraPacketLayer != null)
		{
			NetPacket packet = NetPacketPool.GetPacket(p3 + _extraPacketLayer.ExtraPacketSizeForLayer);
			Buffer.BlockCopy(p1, p2, packet.RawData, 0, p3);
			int p6 = 0;
			_extraPacketLayer.ProcessOutBoundPacket(p4, ref packet.RawData, ref p6, ref p3);
			num = _socket.SendTo(packet.RawData, p6, p3, p4, ref p5);
			NetPacketPool.Recycle(packet);
		}
		else
		{
			num = _socket.SendTo(p1, p2, p3, p4, ref p5);
		}
		switch (p5)
		{
		case SocketError.MessageSize:
			return -1;
		case SocketError.NetworkUnreachable:
		case SocketError.HostUnreachable:
		{
			if (DisconnectOnUnreachable && TryGetPeer(p4, out var p7))
			{
				DisconnectPeerForce(p7, (p5 == SocketError.HostUnreachable) ? DisconnectReason.HostUnreachable : DisconnectReason.NetworkUnreachable, p5, null);
			}
			CreateEvent(NetEvent.EType.Error, null, p4, p5);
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
				Statistics.AddBytesSent(p3);
			}
			return num;
		}
	}

	internal void DisconnectPeerForce(NetPeer p1, DisconnectReason p2, SocketError p3, NetPacket p4)
	{
		DisconnectPeer(p1, p2, p3, p4: true, null, 0, 0, p4);
	}

	private void DisconnectPeer(NetPeer p1, DisconnectReason p2, SocketError p3, bool p4, byte[] p5, int p6, int p7, NetPacket p8)
	{
		switch (p1.Shutdown(p5, p6, p7, p4))
		{
		case ShutdownResult.None:
			return;
		case ShutdownResult.WasConnected:
			Interlocked.Decrement(ref _connectedPeersCount);
			break;
		}
		Thread.MemoryBarrier();
		CreateEvent(NetEvent.EType.Disconnect, p1, null, p3, 0, p2, null, DeliveryMethod.Unreliable, p8);
	}

	private void CreateEvent(NetEvent.EType p1, NetPeer p2 = null, IPEndPoint p3 = null, SocketError p4 = SocketError.Success, int p5 = 0, DisconnectReason p6 = DisconnectReason.ConnectionFailed, ConnectionRequest p7 = null, DeliveryMethod p8 = DeliveryMethod.Unreliable, NetPacket p9 = null, object p10 = null)
	{
		bool flag = UnsyncedEvents;
		switch (p1)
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
		netEvent.Type = p1;
		netEvent.DataReader.SetSource(p9, p9?.GetHeaderSize() ?? 0);
		netEvent.Peer = p2;
		netEvent.RemoteEndPoint = p3;
		netEvent.Latency = p5;
		netEvent.ErrorCode = p4;
		netEvent.DisconnectReason = p6;
		netEvent.ConnectionRequest = p7;
		netEvent.DeliveryMethod = p8;
		netEvent.UserData = p10;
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

	private void ProcessEvent(NetEvent p1)
	{
		bool isNull = p1.DataReader.IsNull;
		switch (p1.Type)
		{
		case NetEvent.EType.Connect:
			_netEventListener.OnPeerConnected(p1.Peer);
			break;
		case NetEvent.EType.Disconnect:
		{
			DisconnectInfo p2 = new DisconnectInfo
			{
				Reason = p1.DisconnectReason,
				AdditionalData = p1.DataReader,
				SocketErrorCode = p1.ErrorCode
			};
			_netEventListener.OnPeerDisconnected(p1.Peer, p2);
			break;
		}
		case NetEvent.EType.Receive:
			_netEventListener.OnNetworkReceive(p1.Peer, p1.DataReader, p1.DeliveryMethod);
			break;
		case NetEvent.EType.ReceiveUnconnected:
			_netEventListener.OnNetworkReceiveUnconnected(p1.RemoteEndPoint, p1.DataReader, UnconnectedMessageType.BasicMessage);
			break;
		case NetEvent.EType.Broadcast:
			_netEventListener.OnNetworkReceiveUnconnected(p1.RemoteEndPoint, p1.DataReader, UnconnectedMessageType.Broadcast);
			break;
		case NetEvent.EType.Error:
			_netEventListener.OnNetworkError(p1.RemoteEndPoint, p1.ErrorCode);
			break;
		case NetEvent.EType.ConnectionLatencyUpdated:
			_netEventListener.OnNetworkLatencyUpdate(p1.Peer, p1.Latency);
			break;
		case NetEvent.EType.ConnectionRequest:
			_netEventListener.OnConnectionRequest(p1.ConnectionRequest);
			break;
		case NetEvent.EType.MessageDelivered:
			_deliveryEventListener.OnMessageDelivered(p1.Peer, p1.UserData);
			break;
		}
		if (isNull)
		{
			RecycleEvent(p1);
		}
		else if (AutoRecycle)
		{
			p1.DataReader.RecycleInternal();
		}
	}

	internal void RecycleEvent(NetEvent p1)
	{
		p1.Peer = null;
		p1.ErrorCode = SocketError.Success;
		p1.RemoteEndPoint = null;
		p1.ConnectionRequest = null;
		lock (_eventLock)
		{
			p1.Next = _netEventPoolHead;
			_netEventPoolHead = p1;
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

	private void ProcessNtpRequests(int p1)
	{
		List<IPEndPoint> list = null;
		foreach (KeyValuePair<IPEndPoint, NtpRequest> ntpRequest in _ntpRequests)
		{
			ntpRequest.Value.Send(_socket, p1);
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

	public void ManualUpdate(int p1)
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
				netPeer.Update(p1);
			}
		}
		ProcessNtpRequests(p1);
	}

	public void ManualReceive()
	{
		if (_manualMode)
		{
			_socket.ManualReceive();
		}
	}

	internal void OnMessageReceived(NetPacket p1, SocketError p2, IPEndPoint p3)
	{
		if (p2 != SocketError.Success)
		{
			CreateEvent(NetEvent.EType.Error, null, null, p2);
			NetDebug.WriteError("[NM] Receive error: {0}", p2);
			return;
		}
		try
		{
			DataReceived(p1, p3);
		}
		catch (Exception ex)
		{
			NetDebug.WriteError("[NM] SocketReceiveThread error: " + ex);
		}
	}

	internal NetPeer OnConnectionSolved(ConnectionRequest p1, byte[] p2, int p3, int p4)
	{
		NetPeer value = null;
		if (p1.Result == ConnectionRequestResult.RejectForce)
		{
			if (p2 != null && p4 > 0)
			{
				NetPacket withProperty = NetPacketPool.GetWithProperty(PacketProperty.Disconnect, p4);
				withProperty.ConnectionNumber = p1.ConnectionNumber;
				FastBitConverter.GetBytes(withProperty.RawData, 1, p1.ConnectionTime);
				if (withProperty.Size >= NetConstants.PossibleMtu[0])
				{
					NetDebug.WriteError("[Peer] Disconnect additional data size more than MTU!");
				}
				else
				{
					Buffer.BlockCopy(p2, p3, withProperty.RawData, 9, p4);
				}
				SendRawAndRecycle(withProperty, p1.RemoteEndPoint);
			}
		}
		else
		{
			_peersLock.EnterUpgradeableReadLock();
			if (_peersDict.TryGetValue(p1.RemoteEndPoint, out value))
			{
				_peersLock.ExitUpgradeableReadLock();
			}
			else if (p1.Result == ConnectionRequestResult.Reject)
			{
				value = new NetPeer(this, p1.RemoteEndPoint, GetNextPeerId());
				value.Reject(p1.ConnectionTime, p1.ConnectionNumber, p2, p3, p4);
				AddPeer(value);
				_peersLock.ExitUpgradeableReadLock();
			}
			else
			{
				value = new NetPeer(this, p1.RemoteEndPoint, GetNextPeerId(), p1.ConnectionTime, p1.ConnectionNumber);
				AddPeer(value);
				_peersLock.ExitUpgradeableReadLock();
				CreateEvent(NetEvent.EType.Connect, value);
			}
		}
		lock (_requestsDict)
		{
			_requestsDict.Remove(p1.RemoteEndPoint);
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

	private void ProcessConnectRequest(IPEndPoint p1, NetPeer p2, NetConnectRequestPacket p3)
	{
		byte p4 = p3.ConnectionNumber;
		if (p2 != null)
		{
			ConnectRequestResult connectRequestResult = p2.ProcessConnectRequest(p3);
			switch (connectRequestResult)
			{
			default:
				return;
			case ConnectRequestResult.Reconnection:
				DisconnectPeerForce(p2, DisconnectReason.Reconnect, SocketError.Success, null);
				RemovePeer(p2);
				break;
			case ConnectRequestResult.NewConnection:
				RemovePeer(p2);
				break;
			case ConnectRequestResult.P2PLose:
				DisconnectPeerForce(p2, DisconnectReason.PeerToPeerConnection, SocketError.Success, null);
				RemovePeer(p2);
				break;
			}
			if (connectRequestResult != ConnectRequestResult.P2PLose)
			{
				p4 = (byte)((p2.ConnectionNum + 1) % 4);
			}
		}
		ConnectionRequest value;
		lock (_requestsDict)
		{
			if (_requestsDict.TryGetValue(p1, out value))
			{
				value.UpdateRequest(p3);
				return;
			}
			value = new ConnectionRequest(p3.ConnectionTime, p4, p3.Data, p1, this);
			_requestsDict.Add(p1, value);
		}
		CreateEvent(NetEvent.EType.ConnectionRequest, null, null, SocketError.Success, 0, DisconnectReason.ConnectionFailed, value);
	}

	private void DataReceived(NetPacket p1, IPEndPoint p2)
	{
		if (EnableStatistics)
		{
			Statistics.IncrementPacketsReceived();
			Statistics.AddBytesReceived(p1.Size);
		}
		if (_ntpRequests.Count > 0 && _ntpRequests.TryGetValue(p2, out var _))
		{
			if (p1.Size < 48)
			{
				return;
			}
			byte[] array = new byte[p1.Size];
			Buffer.BlockCopy(p1.RawData, 0, array, 0, p1.Size);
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
				_ntpRequests.Remove(p2);
				if (_ntpEventListener != null)
				{
					_ntpEventListener.OnNtpResponse(ntpPacket);
				}
			}
			return;
		}
		if (_extraPacketLayer != null)
		{
			int p3 = 0;
			_extraPacketLayer.ProcessInboundPacket(p2, ref p1.RawData, ref p3, ref p1.Size);
			if (p1.Size == 0)
			{
				return;
			}
		}
		if (!p1.Verify())
		{
			NetDebug.WriteError("[NM] DataReceived: bad!");
			NetPacketPool.Recycle(p1);
			return;
		}
		switch (p1.Property)
		{
		case PacketProperty.ConnectRequest:
			if (NetConnectRequestPacket.GetProtocolId(p1) != 11)
			{
				SendRawAndRecycle(NetPacketPool.GetWithProperty(PacketProperty.InvalidProtocol), p2);
				return;
			}
			break;
		case PacketProperty.Broadcast:
			if (BroadcastReceiveEnabled)
			{
				CreateEvent(NetEvent.EType.Broadcast, null, p2, SocketError.Success, 0, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, p1);
			}
			return;
		case PacketProperty.UnconnectedMessage:
			if (UnconnectedMessagesEnabled)
			{
				CreateEvent(NetEvent.EType.ReceiveUnconnected, null, p2, SocketError.Success, 0, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, p1);
			}
			return;
		case PacketProperty.NatMessage:
			if (NatPunchEnabled)
			{
				NatPunchModule.ProcessMessage(p2, p1);
			}
			return;
		}
		_peersLock.EnterReadLock();
		bool flag = _peersDict.TryGetValue(p2, out var value2);
		_peersLock.ExitReadLock();
		switch (p1.Property)
		{
		case PacketProperty.ConnectRequest:
		{
			NetConnectRequestPacket netConnectRequestPacket = NetConnectRequestPacket.FromData(p1);
			if (netConnectRequestPacket != null)
			{
				ProcessConnectRequest(p2, value2, netConnectRequestPacket);
			}
			break;
		}
		case PacketProperty.PeerNotFound:
			if (flag)
			{
				if (value2.ConnectionState == ConnectionState.Connected)
				{
					if (p1.Size == 1)
					{
						NetPacket withProperty = NetPacketPool.GetWithProperty(PacketProperty.PeerNotFound, 9);
						withProperty.RawData[1] = 0;
						FastBitConverter.GetBytes(withProperty.RawData, 2, value2.ConnectTime);
						SendRawAndRecycle(withProperty, p2);
					}
					else if (p1.Size == 10 && p1.RawData[1] == 1 && BitConverter.ToInt64(p1.RawData, 2) == value2.ConnectTime)
					{
						DisconnectPeerForce(value2, DisconnectReason.RemoteConnectionClose, SocketError.Success, null);
					}
				}
			}
			else if (p1.Size == 10 && p1.RawData[1] == 0)
			{
				p1.RawData[1] = 1;
				SendRawAndRecycle(p1, p2);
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
				DisconnectResult disconnectResult = value2.ProcessDisconnect(p1);
				if (disconnectResult == DisconnectResult.None)
				{
					NetPacketPool.Recycle(p1);
					break;
				}
				DisconnectPeerForce(value2, (disconnectResult == DisconnectResult.Disconnect) ? DisconnectReason.RemoteConnectionClose : DisconnectReason.ConnectionRejected, SocketError.Success, p1);
			}
			else
			{
				NetPacketPool.Recycle(p1);
			}
			SendRawAndRecycle(NetPacketPool.GetWithProperty(PacketProperty.ShutdownOk), p2);
			break;
		case PacketProperty.ConnectAccept:
			if (flag)
			{
				NetConnectAcceptPacket netConnectAcceptPacket = NetConnectAcceptPacket.FromData(p1);
				if (netConnectAcceptPacket != null && value2.ProcessConnectAccept(netConnectAcceptPacket))
				{
					CreateEvent(NetEvent.EType.Connect, value2);
				}
			}
			break;
		default:
			if (flag)
			{
				value2.ProcessPacket(p1);
			}
			else
			{
				SendRawAndRecycle(NetPacketPool.GetWithProperty(PacketProperty.PeerNotFound), p2);
			}
			break;
		}
	}

	internal void CreateReceiveEvent(NetPacket p1, DeliveryMethod p2, int p3, NetPeer p4)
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
		netEvent.DataReader.SetSource(p1, p3);
		netEvent.Peer = p4;
		netEvent.DeliveryMethod = p2;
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

	public void SendToAll(NetDataWriter p1, DeliveryMethod p2)
	{
		SendToAll(p1.Data, 0, p1.Length, p2);
	}

	public void SendToAll(byte[] p1, DeliveryMethod p2)
	{
		SendToAll(p1, 0, p1.Length, p2);
	}

	public void SendToAll(byte[] p1, int p2, int p3, DeliveryMethod p4)
	{
		SendToAll(p1, p2, p3, 0, p4);
	}

	public void SendToAll(NetDataWriter p1, byte p2, DeliveryMethod p3)
	{
		SendToAll(p1.Data, 0, p1.Length, p2, p3);
	}

	public void SendToAll(byte[] p1, byte p2, DeliveryMethod p3)
	{
		SendToAll(p1, 0, p1.Length, p2, p3);
	}

	public void SendToAll(byte[] p1, int p2, int p3, byte p4, DeliveryMethod p5)
	{
		try
		{
			_peersLock.EnterReadLock();
			for (NetPeer netPeer = _headPeer; netPeer != null; netPeer = netPeer.NextPeer)
			{
				netPeer.Send(p1, p2, p3, p4, p5);
			}
		}
		finally
		{
			_peersLock.ExitReadLock();
		}
	}

	public void SendToAll(NetDataWriter p1, DeliveryMethod p2, NetPeer p3)
	{
		SendToAll(p1.Data, 0, p1.Length, 0, p2, p3);
	}

	public void SendToAll(byte[] p1, DeliveryMethod p2, NetPeer p3)
	{
		SendToAll(p1, 0, p1.Length, 0, p2, p3);
	}

	public void SendToAll(byte[] p1, int p2, int p3, DeliveryMethod p4, NetPeer p5)
	{
		SendToAll(p1, p2, p3, 0, p4, p5);
	}

	public void SendToAll(NetDataWriter p1, byte p2, DeliveryMethod p3, NetPeer p4)
	{
		SendToAll(p1.Data, 0, p1.Length, p2, p3, p4);
	}

	public void SendToAll(byte[] p1, byte p2, DeliveryMethod p3, NetPeer p4)
	{
		SendToAll(p1, 0, p1.Length, p2, p3, p4);
	}

	public void SendToAll(byte[] p1, int p2, int p3, byte p4, DeliveryMethod p5, NetPeer p6)
	{
		try
		{
			_peersLock.EnterReadLock();
			for (NetPeer netPeer = _headPeer; netPeer != null; netPeer = netPeer.NextPeer)
			{
				if (netPeer != p6)
				{
					netPeer.Send(p1, p2, p3, p4, p5);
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

	public bool Start(IPAddress p1, IPAddress p2, int p3)
	{
		_manualMode = false;
		if (!_socket.Bind(p1, p2, p3, ReuseAddress, IPv6Enabled, p6: false))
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

	public bool Start(string p1, string p2, int p3)
	{
		IPAddress p4 = NetUtils.ResolveAddress(p1);
		IPAddress p5 = NetUtils.ResolveAddress(p2);
		return Start(p4, p5, p3);
	}

	public bool Start(int p1)
	{
		return Start(IPAddress.Any, IPAddress.IPv6Any, p1);
	}

	public bool StartInManualMode(IPAddress p1, IPAddress p2, int p3)
	{
		_manualMode = true;
		if (!_socket.Bind(p1, p2, p3, ReuseAddress, IPv6Enabled, p6: true))
		{
			return false;
		}
		return true;
	}

	public bool StartInManualMode(string p1, string p2, int p3)
	{
		IPAddress p4 = NetUtils.ResolveAddress(p1);
		IPAddress p5 = NetUtils.ResolveAddress(p2);
		return StartInManualMode(p4, p5, p3);
	}

	public bool StartInManualMode(int p1)
	{
		return StartInManualMode(IPAddress.Any, IPAddress.IPv6Any, p1);
	}

	public bool SendUnconnectedMessage(byte[] p1, IPEndPoint p2)
	{
		return SendUnconnectedMessage(p1, 0, p1.Length, p2);
	}

	public bool SendUnconnectedMessage(NetDataWriter p1, IPEndPoint p2)
	{
		return SendUnconnectedMessage(p1.Data, 0, p1.Length, p2);
	}

	public bool SendUnconnectedMessage(byte[] p1, int p2, int p3, IPEndPoint p4)
	{
		NetPacket withData = NetPacketPool.GetWithData(PacketProperty.UnconnectedMessage, p1, p2, p3);
		return SendRawAndRecycle(withData, p4) > 0;
	}

	public bool SendBroadcast(NetDataWriter p1, int p2)
	{
		return SendBroadcast(p1.Data, 0, p1.Length, p2);
	}

	public bool SendBroadcast(byte[] p1, int p2)
	{
		return SendBroadcast(p1, 0, p1.Length, p2);
	}

	public bool SendBroadcast(byte[] p1, int p2, int p3, int p4)
	{
		NetPacket netPacket;
		if (_extraPacketLayer != null)
		{
			int headerSize = NetPacket.GetHeaderSize(PacketProperty.Broadcast);
			netPacket = NetPacketPool.GetPacket(headerSize + p3 + _extraPacketLayer.ExtraPacketSizeForLayer);
			netPacket.Property = PacketProperty.Broadcast;
			Buffer.BlockCopy(p1, p2, netPacket.RawData, headerSize, p3);
			int p5 = 0;
			int p6 = p3 + headerSize;
			_extraPacketLayer.ProcessOutBoundPacket(null, ref netPacket.RawData, ref p5, ref p6);
		}
		else
		{
			netPacket = NetPacketPool.GetWithData(PacketProperty.Broadcast, p1, p2, p3);
		}
		bool result = _socket.SendBroadcast(netPacket.RawData, 0, netPacket.Size, p4);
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
			NetEvent p;
			lock (_netEventsQueue)
			{
				p = _netEventsQueue.Dequeue();
			}
			ProcessEvent(p);
		}
	}

	public NetPeer Connect(string p1, int p2, string p3)
	{
		return Connect(p1, p2, NetDataWriter.FromString(p3));
	}

	public NetPeer Connect(string p1, int p2, NetDataWriter p3)
	{
		IPEndPoint p4;
		try
		{
			p4 = NetUtils.MakeEndPoint(p1, p2);
		}
		catch
		{
			CreateEvent(NetEvent.EType.Disconnect, null, null, SocketError.Success, 0, DisconnectReason.UnknownHost);
			return null;
		}
		return Connect(p4, p3);
	}

	public NetPeer Connect(IPEndPoint p1, string p2)
	{
		return Connect(p1, NetDataWriter.FromString(p2));
	}

	public NetPeer Connect(IPEndPoint p1, NetDataWriter p2)
	{
		if (!_socket.IsRunning)
		{
			throw new InvalidOperationException("Client is not running");
		}
		byte p3 = 0;
		lock (_requestsDict)
		{
			if (_requestsDict.ContainsKey(p1))
			{
				return null;
			}
		}
		_peersLock.EnterUpgradeableReadLock();
		if (_peersDict.TryGetValue(p1, out var value))
		{
			ConnectionState connectionState = value.ConnectionState;
			if (connectionState == ConnectionState.Outgoing || connectionState == ConnectionState.Connected)
			{
				_peersLock.ExitUpgradeableReadLock();
				return value;
			}
			p3 = (byte)((value.ConnectionNum + 1) % 4);
			RemovePeer(value);
		}
		value = new NetPeer(this, p1, GetNextPeerId(), p3, p2);
		AddPeer(value);
		_peersLock.ExitUpgradeableReadLock();
		return value;
	}

	public void Stop()
	{
		Stop(p1: true);
	}

	public void Stop(bool p1)
	{
		if (!_socket.IsRunning)
		{
			return;
		}
		for (NetPeer netPeer = _headPeer; netPeer != null; netPeer = netPeer.NextPeer)
		{
			netPeer.Shutdown(null, 0, 0, !p1);
		}
		_socket.Close(p1: false);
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

	public int GetPeersCount(ConnectionState p1)
	{
		int num = 0;
		_peersLock.EnterReadLock();
		for (NetPeer netPeer = _headPeer; netPeer != null; netPeer = netPeer.NextPeer)
		{
			if ((netPeer.ConnectionState & p1) != 0)
			{
				num++;
			}
		}
		_peersLock.ExitReadLock();
		return num;
	}

	public void GetPeersNonAlloc(List<NetPeer> p1, ConnectionState p2)
	{
		p1.Clear();
		_peersLock.EnterReadLock();
		for (NetPeer netPeer = _headPeer; netPeer != null; netPeer = netPeer.NextPeer)
		{
			if ((netPeer.ConnectionState & p2) != 0)
			{
				p1.Add(netPeer);
			}
		}
		_peersLock.ExitReadLock();
	}

	public void DisconnectAll()
	{
		DisconnectAll(null, 0, 0);
	}

	public void DisconnectAll(byte[] p1, int p2, int p3)
	{
		_peersLock.EnterReadLock();
		for (NetPeer netPeer = _headPeer; netPeer != null; netPeer = netPeer.NextPeer)
		{
			DisconnectPeer(netPeer, DisconnectReason.DisconnectPeerCalled, SocketError.Success, p4: false, p1, p2, p3, null);
		}
		_peersLock.ExitReadLock();
	}

	public void DisconnectPeerForce(NetPeer p1)
	{
		DisconnectPeerForce(p1, DisconnectReason.DisconnectPeerCalled, SocketError.Success, null);
	}

	public void DisconnectPeer(NetPeer p1)
	{
		DisconnectPeer(p1, null, 0, 0);
	}

	public void DisconnectPeer(NetPeer p1, byte[] p2)
	{
		DisconnectPeer(p1, p2, 0, p2.Length);
	}

	public void DisconnectPeer(NetPeer p1, NetDataWriter p2)
	{
		DisconnectPeer(p1, p2.Data, 0, p2.Length);
	}

	public void DisconnectPeer(NetPeer p1, byte[] p2, int p3, int p4)
	{
		DisconnectPeer(p1, DisconnectReason.DisconnectPeerCalled, SocketError.Success, p4: false, p2, p3, p4, null);
	}

	public void CreateNtpRequest(IPEndPoint p1)
	{
		_ntpRequests.Add(p1, new NtpRequest(p1));
	}

	public void CreateNtpRequest(string p1, int p2)
	{
		IPEndPoint iPEndPoint = NetUtils.MakeEndPoint(p1, p2);
		_ntpRequests.Add(iPEndPoint, new NtpRequest(iPEndPoint));
	}

	public void CreateNtpRequest(string p1)
	{
		IPEndPoint iPEndPoint = NetUtils.MakeEndPoint(p1, 123);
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
