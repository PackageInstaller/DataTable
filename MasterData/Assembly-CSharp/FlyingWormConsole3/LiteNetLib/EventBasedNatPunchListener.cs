using System.Net;

namespace FlyingWormConsole3.LiteNetLib;

public class EventBasedNatPunchListener : INatPunchListener
{
	public delegate void OnNatIntroductionRequest(IPEndPoint p1, IPEndPoint p2, string p3);

	public delegate void OnNatIntroductionSuccess(IPEndPoint p1, NatAddressType p2, string p3);

	public event OnNatIntroductionRequest NatIntroductionRequest;

	public event OnNatIntroductionSuccess NatIntroductionSuccess;

	void INatPunchListener.OnNatIntroductionRequest(IPEndPoint p1, IPEndPoint p2, string p3)
	{
		if (NatIntroductionRequest != null)
		{
			NatIntroductionRequest(p1, p2, p3);
		}
	}

	void INatPunchListener.OnNatIntroductionSuccess(IPEndPoint p1, NatAddressType p2, string p3)
	{
		if (NatIntroductionSuccess != null)
		{
			NatIntroductionSuccess(p1, p2, p3);
		}
	}
}
