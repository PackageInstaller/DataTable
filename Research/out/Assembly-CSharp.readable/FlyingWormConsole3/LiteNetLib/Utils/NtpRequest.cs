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

	public NtpRequest(IPEndPoint p1)
	{
		_ntpEndPoint = p1;
	}

	public bool Send(NetSocket p1, int p2)
	{
		_resendTime += p2;
		_killTime += p2;
		if (_resendTime < 1000)
		{
			return false;
		}
		SocketError p3 = SocketError.Success;
		NtpPacket ntpPacket = new NtpPacket();
		int num = p1.SendTo(ntpPacket.Bytes, 0, ntpPacket.Bytes.Length, _ntpEndPoint, ref p3);
		if (p3 == SocketError.Success)
		{
			return num == ntpPacket.Bytes.Length;
		}
		return false;
	}
}
