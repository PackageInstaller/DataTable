using System.Net;
using System.Net.Sockets;

namespace FlyingWormConsole3.LiteNetLib.Utils;

internal sealed class NtpRequest
{
	private const int ResendTimer = 1000;

	private const int KillTimer = 10000;

	public const int DefaultPort = 123;

	private readonly IPEndPoint _ntpEndPoint;

	private int _resendTime = 1000;

	private int _killTime;

	public bool NeedToKill => _killTime >= 10000;

	public NtpRequest(IPEndPoint _1)
	{
		_ntpEndPoint = _1;
	}

	public bool Send(NetSocket _1, int _1)
	{
		_resendTime += _1;
		_killTime += _1;
		if (_resendTime < 1000)
		{
			return false;
		}
		SocketError _2 = SocketError.Success;
		NtpPacket ntpPacket = new NtpPacket();
		int num = _1.SendTo(ntpPacket.Bytes, 0, ntpPacket.Bytes.Length, _ntpEndPoint, ref _2);
		if (_2 == SocketError.Success)
		{
			return num == ntpPacket.Bytes.Length;
		}
		return false;
	}
}
