using System.Net;

namespace FlyingWormConsole3.LiteNetLib;

public class EventBasedNatPunchListener : INatPunchListener
{
	public delegate void OnNatIntroductionRequest(IPEndPoint _1, IPEndPoint _1, string _1);

	public delegate void OnNatIntroductionSuccess(IPEndPoint _1, NatAddressType _1, string _1);

	public event OnNatIntroductionRequest NatIntroductionRequest;

	public event OnNatIntroductionSuccess NatIntroductionSuccess;

	void INatPunchListener.OnNatIntroductionRequest(IPEndPoint _1, IPEndPoint _1, string _1)
	{
		if (NatIntroductionRequest != null)
		{
			NatIntroductionRequest(_1, _1, _1);
		}
	}

	void INatPunchListener.OnNatIntroductionSuccess(IPEndPoint _1, NatAddressType _1, string _1)
	{
		if (NatIntroductionSuccess != null)
		{
			NatIntroductionSuccess(_1, _1, _1);
		}
	}
}
