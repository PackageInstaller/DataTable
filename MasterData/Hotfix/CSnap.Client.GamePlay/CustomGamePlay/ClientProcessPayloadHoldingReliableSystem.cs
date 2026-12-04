using CSnap.Core;
using CustomGamePlay.MessageService;

namespace CustomGamePlay;

public class ClientProcessPayloadHoldingReliableSystem : ClientProcessReliableMsgBaseSystem<S2CPayloadHoldingReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(S2CPayloadHoldingReliableMsg msg)
	{
		GetWorld().GetService<IMessageSystem>("MessageService").DoBroadCast(3014u, msg.OldHoldingGroupId, msg.HoldingGroupId, msg.Pos);
		return true;
	}
}
