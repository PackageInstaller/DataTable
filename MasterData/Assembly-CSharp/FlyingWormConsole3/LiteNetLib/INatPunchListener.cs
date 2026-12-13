using System.Net;

namespace FlyingWormConsole3.LiteNetLib;

public interface INatPunchListener
{
	void OnNatIntroductionRequest(IPEndPoint _1, IPEndPoint _1, string _1);

	void OnNatIntroductionSuccess(IPEndPoint _1, NatAddressType _1, string _1);
}
