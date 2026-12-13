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

	internal void UpdateRequest(NetConnectRequestPacket _1)
	{
		if (_1.ConnectionTime >= ConnectionTime)
		{
			ConnectionTime = _1.ConnectionTime;
			ConnectionNumber = _1.ConnectionNumber;
		}
	}

	internal ConnectionRequest(long _1, byte _1, NetDataReader _1, IPEndPoint _1, NetManager _1)
	{
		ConnectionTime = _1;
		ConnectionNumber = _1;
		RemoteEndPoint = _1;
		Data = _1;
		_listener = _1;
	}

	public NetPeer AcceptIfKey(string _1)
	{
		if (!TryActivate())
		{
			return null;
		}
		try
		{
			if (Data.GetString() == _1)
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

	public void Reject(byte[] _1, int _1, int _1, bool _1)
	{
		if (TryActivate())
		{
			Result = (_1 ? ConnectionRequestResult.RejectForce : ConnectionRequestResult.Reject);
			_listener.OnConnectionSolved(this, _1, _1, _1);
		}
	}

	public void Reject(byte[] _1, int _1, int _1)
	{
		Reject(_1, _1, _1, _1: false);
	}

	public void RejectForce(byte[] _1, int _1, int _1)
	{
		Reject(_1, _1, _1, _1: true);
	}

	public void RejectForce()
	{
		Reject(null, 0, 0, _1: true);
	}

	public void RejectForce(byte[] _1)
	{
		Reject(_1, 0, _1.Length, _1: true);
	}

	public void RejectForce(NetDataWriter _1)
	{
		Reject(_1.Data, 0, _1.Length, _1: true);
	}

	public void Reject()
	{
		Reject(null, 0, 0, _1: false);
	}

	public void Reject(byte[] _1)
	{
		Reject(_1, 0, _1.Length, _1: false);
	}

	public void Reject(NetDataWriter _1)
	{
		Reject(_1.Data, 0, _1.Length, _1: false);
	}
}
