using System.Net;

namespace FlyingWormConsole3.LiteNetLib;

public interface INatPunchListener
{
	void OnNatIntroductionRequest(IPEndPoint p1, IPEndPoint p2, string p3);

	void OnNatIntroductionSuccess(IPEndPoint p1, NatAddressType p2, string p3);
}
