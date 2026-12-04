using CSnap.Core;

namespace CustomGamePlay;

public class ClientSimulateProcessBDRequestReliableSystem : ClientProcessReliableMsgBaseSystem<SimulateRequestBDReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(SimulateRequestBDReliableMsg requestMsg)
	{
		if (!GetWorld().IsStandalone)
		{
			return false;
		}
		return true;
	}
}
