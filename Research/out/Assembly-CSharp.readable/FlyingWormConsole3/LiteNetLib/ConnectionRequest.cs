using System.Net;
using System.Threading;
using FlyingWormConsole3.LiteNetLib.Utils;

namespace FlyingWormConsole3.LiteNetLib;

public class ConnectionRequest
{
	private readonly NetManager _listener;

	private int _used;

	public readonly NetDataReader Data;

	internal long ConnectionTime;

	internal byte ConnectionNumber;

	public readonly IPEndPoint RemoteEndPoint;

	internal ConnectionRequestResult Result { get; private set; }

	private bool TryActivate()
	{
		return Interlocked.CompareExchange(ref _used, 1, 0) == 0;
	}

	internal void UpdateRequest(NetConnectRequestPacket p1)
	{
		if (p1.ConnectionTime >= ConnectionTime)
		{
			ConnectionTime = p1.ConnectionTime;
			ConnectionNumber = p1.ConnectionNumber;
		}
	}

	internal ConnectionRequest(long p1, byte p2, NetDataReader p3, IPEndPoint p4, NetManager p5)
	{
		ConnectionTime = p1;
		ConnectionNumber = p2;
		RemoteEndPoint = p4;
		Data = p3;
		_listener = p5;
	}

	public NetPeer AcceptIfKey(string p1)
	{
		if (!TryActivate())
		{
			return null;
		}
		try
		{
			if (Data.GetString() == p1)
			{
				Result = ConnectionRequestResult.Accept;
			}
		}
		catch
		{
			NetDebug.WriteError("[AC] Invalid incoming data");
		}
		if (Result == ConnectionRequestResult.Accept)
		{
			return _listener.OnConnectionSolved(this, null, 0, 0);
		}
		Result = ConnectionRequestResult.Reject;
		_listener.OnConnectionSolved(this, null, 0, 0);
		return null;
	}

	public NetPeer Accept()
	{
		if (!TryActivate())
		{
			return null;
		}
		Result = ConnectionRequestResult.Accept;
		return _listener.OnConnectionSolved(this, null, 0, 0);
	}

	public void Reject(byte[] p1, int p2, int p3, bool p4)
	{
		if (TryActivate())
		{
			Result = (p4 ? ConnectionRequestResult.RejectForce : ConnectionRequestResult.Reject);
			_listener.OnConnectionSolved(this, p1, p2, p3);
		}
	}

	public void Reject(byte[] p1, int p2, int p3)
	{
		Reject(p1, p2, p3, p4: false);
	}

	public void RejectForce(byte[] p1, int p2, int p3)
	{
		Reject(p1, p2, p3, p4: true);
	}

	public void RejectForce()
	{
		Reject(null, 0, 0, p4: true);
	}

	public void RejectForce(byte[] p1)
	{
		Reject(p1, 0, p1.Length, p4: true);
	}

	public void RejectForce(NetDataWriter p1)
	{
		Reject(p1.Data, 0, p1.Length, p4: true);
	}

	public void Reject()
	{
		Reject(null, 0, 0, p4: false);
	}

	public void Reject(byte[] p1)
	{
		Reject(p1, 0, p1.Length, p4: false);
	}

	public void Reject(NetDataWriter p1)
	{
		Reject(p1.Data, 0, p1.Length, p4: false);
	}
}
