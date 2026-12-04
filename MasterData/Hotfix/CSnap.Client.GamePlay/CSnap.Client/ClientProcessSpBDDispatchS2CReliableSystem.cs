using CSnap.Core;
using CustomGamePlay;

namespace CSnap.Client;

public class ClientProcessSpBDDispatchS2CReliableSystem : ClientProcessReliableMsgBaseSystem<SpBDDispatchS2CReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(SpBDDispatchS2CReliableMsg requestMsg)
	{
		if (GetWorld().GetEntity(requestMsg.playerEntityId) == null)
		{
			return false;
		}
		Signals.Get<GetSpBDTriggerSingal>().Dispatch(requestMsg.spBDTimes);
		return true;
	}
}
