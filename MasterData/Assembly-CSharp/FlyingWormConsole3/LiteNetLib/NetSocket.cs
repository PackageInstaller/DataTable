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

	public NetSocket(NetManager p1)
	{
		_listener = p1;
	}

	private bool IsActive()
	{
		return IsRunning;
	}

	private bool ProcessError(SocketException p1, EndPoint p2)
	{
		switch (p1.SocketErrorCode)
		{
		case SocketError.Interrupted:
		case SocketError.NotSocket:
			return true;
		default:
			NetDebug.WriteError("[R]Error code: {0} - {1}", (int)p1.SocketErrorCode, p1.ToString());
			_listener.OnMessageReceived(null, p1.SocketErrorCode, (IPEndPoint)p2);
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

	private bool ManualReceive(Socket p1, EndPoint p2)
	{
		try
		{
			int num = p1.Available;
			if (num == 0)
			{
				return false;
			}
			while (num > 0)
			{
				NetPacket packet = _listener.NetPacketPool.GetPacket(NetConstants.MaxPacketSize);
				packet.Size = p1.ReceiveFrom(packet.RawData, 0, NetConstants.MaxPacketSize, SocketFlags.None, ref p2);
				_listener.OnMessageReceived(packet, SocketError.Success, (IPEndPoint)p2);
				num -= packet.Size;
			}
		}
		catch (SocketException p3)
		{
			return ProcessError(p3, p2);
		}
		catch (ObjectDisposedException)
		{
			return true;
		}
		return false;
	}

	private void ReceiveLogic(object p1)
	{
		Socket socket = (Socket)p1;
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
			catch (SocketException p2)
			{
				if (ProcessError(p2, remoteEP))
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

	public bool Bind(IPAddress p1, IPAddress p2, int p3, bool p4, IPv6Mode p5, bool p6)
	{
		if (IsActive())
		{
			return false;
		}
		bool flag = p5 == IPv6Mode.DualMode && IPv6Support;
		_udpSocketv4 = new Socket(flag ? AddressFamily.InterNetworkV6 : AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
		if (!BindSocket(_udpSocketv4, new IPEndPoint(flag ? p2 : p1, p3), p4, p5))
		{
			return false;
		}
		LocalPort = ((IPEndPoint)_udpSocketv4.LocalEndPoint).Port;
		if (flag)
		{
			_udpSocketv6 = _udpSocketv4;
		}
		IsRunning = true;
		if (!p6)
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
		if (!IPv6Support || p5 != IPv6Mode.SeparateSocket)
		{
			return true;
		}
		_udpSocketv6 = new Socket(AddressFamily.InterNetworkV6, SocketType.Dgram, ProtocolType.Udp);
		if (BindSocket(_udpSocketv6, new IPEndPoint(p2, LocalPort), p4, p5))
		{
			if (p6)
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

	private bool BindSocket(Socket p1, IPEndPoint p2, bool p3, IPv6Mode p4)
	{
		p1.ReceiveTimeout = 500;
		p1.SendTimeout = 500;
		p1.ReceiveBufferSize = 1048576;
		p1.SendBufferSize = 1048576;
		try
		{
			p1.IOControl(-1744830452, new byte[1], null);
		}
		catch
		{
		}
		try
		{
			p1.ExclusiveAddressUse = !p3;
			p1.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, p3);
		}
		catch
		{
		}
		if (p1.AddressFamily == AddressFamily.InterNetwork)
		{
			Ttl = 255;
			try
			{
				p1.DontFragment = true;
			}
			catch (SocketException ex)
			{
				NetDebug.WriteError("[B]DontFragment error: {0}", ex.SocketErrorCode);
			}
			try
			{
				p1.EnableBroadcast = true;
			}
			catch (SocketException ex2)
			{
				NetDebug.WriteError("[B]Broadcast error: {0}", ex2.SocketErrorCode);
			}
		}
		else if (p4 == IPv6Mode.DualMode)
		{
			try
			{
				p1.SetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.IPv6Only, optionValue: false);
			}
			catch (Exception ex3)
			{
				NetDebug.WriteError("[B]Bind exception (dualmode setting): {0}", ex3.ToString());
			}
		}
		try
		{
			p1.Bind(p2);
			_ = p1.AddressFamily;
			_ = 23;
		}
		catch (SocketException ex4)
		{
			switch (ex4.SocketErrorCode)
			{
			case SocketError.AddressAlreadyInUse:
				if (p1.AddressFamily == AddressFamily.InterNetworkV6 && p4 != IPv6Mode.DualMode)
				{
					try
					{
						p1.SetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.IPv6Only, optionValue: true);
						p1.Bind(p2);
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

	public bool SendBroadcast(byte[] p1, int p2, int p3, int p4)
	{
		if (!IsActive())
		{
			return false;
		}
		bool flag = false;
		bool flag2 = false;
		try
		{
			flag = _udpSocketv4.SendTo(p1, p2, p3, SocketFlags.None, new IPEndPoint(IPAddress.Broadcast, p4)) > 0;
			if (_udpSocketv6 != null)
			{
				flag2 = _udpSocketv6.SendTo(p1, p2, p3, SocketFlags.None, new IPEndPoint(MulticastAddressV6, p4)) > 0;
			}
		}
		catch (Exception ex)
		{
			NetDebug.WriteError("[S][MCAST]" + ex);
			return flag;
		}
		return flag | flag2;
	}

	public int SendTo(byte[] p1, int p2, int p3, IPEndPoint p4, ref SocketError p5)
	{
		if (!IsActive())
		{
			return 0;
		}
		try
		{
			Socket socket = _udpSocketv4;
			if (p4.AddressFamily == AddressFamily.InterNetworkV6 && IPv6Support)
			{
				socket = _udpSocketv6;
			}
			return socket.SendTo(p1, p2, p3, SocketFlags.None, p4);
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
			p5 = ex.SocketErrorCode;
			return -1;
		}
		catch (Exception ex2)
		{
			NetDebug.WriteError("[S]" + ex2);
			return -1;
		}
	}

	public void Close(bool p1)
	{
		if (!p1)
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
