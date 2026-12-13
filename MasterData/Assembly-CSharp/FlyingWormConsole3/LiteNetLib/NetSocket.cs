using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace FlyingWormConsole3.LiteNetLib;

internal sealed class NetSocket
{
	public const int ReceivePollingTime = 500000;

	private Socket _udpSocketv4;

	private Socket _udpSocketv6;

	private Thread _threadv4;

	private Thread _threadv6;

	private IPEndPoint _bufferEndPointv4;

	private IPEndPoint _bufferEndPointv6;

	private readonly NetManager _listener;

	private const int SioUdpConnreset = -1744830452;

	private static readonly IPAddress MulticastAddressV6;

	internal static readonly bool IPv6Support;

	public volatile bool IsRunning;

	public int LocalPort { get; private set; }

	public short Ttl
	{
		get
		{
			if (_udpSocketv4.AddressFamily == AddressFamily.InterNetworkV6)
			{
				return (short)_udpSocketv4.GetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.HopLimit);
			}
			return _udpSocketv4.Ttl;
		}
		set
		{
			if (_udpSocketv4.AddressFamily == AddressFamily.InterNetworkV6)
			{
				_udpSocketv4.SetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.HopLimit, value);
			}
			else
			{
				_udpSocketv4.Ttl = value;
			}
		}
	}

	static NetSocket()
	{
		MulticastAddressV6 = IPAddress.Parse("ff02::1");
		IPv6Support = Socket.OSSupportsIPv6;
	}

	public NetSocket(NetManager _1)
	{
		_listener = _1;
	}

	private bool IsActive()
	{
		return IsRunning;
	}

	private bool ProcessError(SocketException _1, EndPoint _1)
	{
		switch (_1.SocketErrorCode)
		{
		case SocketError.Interrupted:
		case SocketError.NotSocket:
			return true;
		default:
			NetDebug.WriteError("[R]Error code: {0} - {1}", (int)_1.SocketErrorCode, _1.ToString());
			_listener.OnMessageReceived(null, _1.SocketErrorCode, (IPEndPoint)_1);
			break;
		case SocketError.MessageSize:
		case SocketError.ConnectionReset:
		case SocketError.TimedOut:
			break;
		}
		return false;
	}

	public void ManualReceive()
	{
		ManualReceive(_udpSocketv4, _bufferEndPointv4);
		if (_udpSocketv6 != null && _udpSocketv6 != _udpSocketv4)
		{
			ManualReceive(_udpSocketv6, _bufferEndPointv6);
		}
	}

	private bool ManualReceive(Socket _1, EndPoint _1)
	{
		try
		{
			int num = _1.Available;
			if (num == 0)
			{
				return false;
			}
			while (num > 0)
			{
				NetPacket packet = _listener.NetPacketPool.GetPacket(NetConstants.MaxPacketSize);
				packet.Size = _1.ReceiveFrom(packet.RawData, 0, NetConstants.MaxPacketSize, SocketFlags.None, ref _1);
				_listener.OnMessageReceived(packet, SocketError.Success, (IPEndPoint)_1);
				num -= packet.Size;
			}
		}
		catch (SocketException ex)
		{
			return ProcessError(ex, _1);
		}
		catch (ObjectDisposedException)
		{
			return true;
		}
		return false;
	}

	private void ReceiveLogic(object _1)
	{
		Socket socket = (Socket)_1;
		EndPoint remoteEP = new IPEndPoint((socket.AddressFamily == AddressFamily.InterNetwork) ? IPAddress.Any : IPAddress.IPv6Any, 0);
		while (IsActive())
		{
			NetPacket packet;
			try
			{
				if (socket.Available == 0 && !socket.Poll(500000, SelectMode.SelectRead))
				{
					continue;
				}
				packet = _listener.NetPacketPool.GetPacket(NetConstants.MaxPacketSize);
				packet.Size = socket.ReceiveFrom(packet.RawData, 0, NetConstants.MaxPacketSize, SocketFlags.None, ref remoteEP);
				goto IL_0083;
			}
			catch (SocketException ex)
			{
				if (ProcessError(ex, remoteEP))
				{
					break;
				}
			}
			catch (ObjectDisposedException)
			{
				break;
			}
			continue;
			IL_0083:
			_listener.OnMessageReceived(packet, SocketError.Success, (IPEndPoint)remoteEP);
		}
	}

	public bool Bind(IPAddress _1, IPAddress _1, int _1, bool _1, IPv6Mode _1, bool _1)
	{
		if (IsActive())
		{
			return false;
		}
		bool flag = _1 == IPv6Mode.DualMode && IPv6Support;
		_udpSocketv4 = new Socket(flag ? AddressFamily.InterNetworkV6 : AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
		if (!BindSocket(_udpSocketv4, new IPEndPoint(flag ? _1 : _1, _1), _1, _1))
		{
			return false;
		}
		LocalPort = ((IPEndPoint)_udpSocketv4.LocalEndPoint).Port;
		if (flag)
		{
			_udpSocketv6 = _udpSocketv4;
		}
		IsRunning = true;
		if (!_1)
		{
			_threadv4 = new Thread(ReceiveLogic)
			{
				Name = "SocketThreadv4(" + LocalPort + ")",
				IsBackground = true
			};
			_threadv4.Start(_udpSocketv4);
		}
		else
		{
			_bufferEndPointv4 = new IPEndPoint(IPAddress.Any, 0);
		}
		if (!IPv6Support || _1 != IPv6Mode.SeparateSocket)
		{
			return true;
		}
		_udpSocketv6 = new Socket(AddressFamily.InterNetworkV6, SocketType.Dgram, ProtocolType.Udp);
		if (BindSocket(_udpSocketv6, new IPEndPoint(_1, LocalPort), _1, _1))
		{
			if (_1)
			{
				_bufferEndPointv6 = new IPEndPoint(IPAddress.IPv6Any, 0);
			}
			else
			{
				_threadv6 = new Thread(ReceiveLogic)
				{
					Name = "SocketThreadv6(" + LocalPort + ")",
					IsBackground = true
				};
				_threadv6.Start(_udpSocketv6);
			}
		}
		return true;
	}

	private bool BindSocket(Socket _1, IPEndPoint _1, bool _1, IPv6Mode _1)
	{
		_1.ReceiveTimeout = 500;
		_1.SendTimeout = 500;
		_1.ReceiveBufferSize = 1048576;
		_1.SendBufferSize = 1048576;
		try
		{
			_1.IOControl(-1744830452, new byte[1], null);
		}
		catch
		{
		}
		try
		{
			_1.ExclusiveAddressUse = !_1;
			_1.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, _1);
		}
		catch
		{
		}
		if (_1.AddressFamily == AddressFamily.InterNetwork)
		{
			Ttl = 255;
			try
			{
				_1.DontFragment = true;
			}
			catch (SocketException ex)
			{
				NetDebug.WriteError("[B]DontFragment error: {0}", ex.SocketErrorCode);
			}
			try
			{
				_1.EnableBroadcast = true;
			}
			catch (SocketException ex2)
			{
				NetDebug.WriteError("[B]Broadcast error: {0}", ex2.SocketErrorCode);
			}
		}
		else if (_1 == IPv6Mode.DualMode)
		{
			try
			{
				_1.SetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.IPv6Only, optionValue: false);
			}
			catch (Exception ex3)
			{
				NetDebug.WriteError("[B]Bind exception (dualmode setting): {0}", ex3.ToString());
			}
		}
		try
		{
			_1.Bind(_1);
			_ = _1.AddressFamily;
			_ = 23;
		}
		catch (SocketException ex4)
		{
			switch (ex4.SocketErrorCode)
			{
			case SocketError.AddressAlreadyInUse:
				if (_1.AddressFamily == AddressFamily.InterNetworkV6 && _1 != IPv6Mode.DualMode)
				{
					try
					{
						_1.SetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.IPv6Only, optionValue: true);
						_1.Bind(_1);
					}
					catch (SocketException ex5)
					{
						NetDebug.WriteError("[B]Bind exception: {0}, errorCode: {1}", ex5.ToString(), ex5.SocketErrorCode);
						return false;
					}
					return true;
				}
				break;
			case SocketError.AddressFamilyNotSupported:
				return true;
			}
			NetDebug.WriteError("[B]Bind exception: {0}, errorCode: {1}", ex4.ToString(), ex4.SocketErrorCode);
			return false;
		}
		return true;
	}

	public bool SendBroadcast(byte[] _1, int _1, int _1, int _1)
	{
		if (!IsActive())
		{
			return false;
		}
		bool flag = false;
		bool flag2 = false;
		try
		{
			flag = _udpSocketv4.SendTo(_1, _1, _1, SocketFlags.None, new IPEndPoint(IPAddress.Broadcast, _1)) > 0;
			if (_udpSocketv6 != null)
			{
				flag2 = _udpSocketv6.SendTo(_1, _1, _1, SocketFlags.None, new IPEndPoint(MulticastAddressV6, _1)) > 0;
			}
		}
		catch (Exception ex)
		{
			NetDebug.WriteError("[S][MCAST]" + ex);
			return flag;
		}
		return flag | flag2;
	}

	public int SendTo(byte[] _1, int _1, int _1, IPEndPoint _1, ref SocketError _1)
	{
		if (!IsActive())
		{
			return 0;
		}
		try
		{
			Socket socket = _udpSocketv4;
			if (_1.AddressFamily == AddressFamily.InterNetworkV6 && IPv6Support)
			{
				socket = _udpSocketv6;
			}
			return socket.SendTo(_1, _1, _1, SocketFlags.None, _1);
		}
		catch (SocketException ex)
		{
			switch (ex.SocketErrorCode)
			{
			case SocketError.Interrupted:
			case SocketError.NoBufferSpaceAvailable:
				return 0;
			default:
				NetDebug.WriteError("[S]" + ex);
				break;
			case SocketError.MessageSize:
				break;
			}
			_1 = ex.SocketErrorCode;
			return -1;
		}
		catch (Exception ex2)
		{
			NetDebug.WriteError("[S]" + ex2);
			return -1;
		}
	}

	public void Close(bool _1)
	{
		if (!_1)
		{
			IsRunning = false;
		}
		if (_udpSocketv4 == _udpSocketv6)
		{
			_udpSocketv6 = null;
		}
		if (_udpSocketv4 != null)
		{
			_udpSocketv4.Close();
		}
		if (_udpSocketv6 != null)
		{
			_udpSocketv6.Close();
		}
		_udpSocketv4 = null;
		_udpSocketv6 = null;
		if (_threadv4 != null && _threadv4 != Thread.CurrentThread)
		{
			_threadv4.Join();
		}
		if (_threadv6 != null && _threadv6 != Thread.CurrentThread)
		{
			_threadv6.Join();
		}
		_threadv4 = null;
		_threadv6 = null;
	}
}
