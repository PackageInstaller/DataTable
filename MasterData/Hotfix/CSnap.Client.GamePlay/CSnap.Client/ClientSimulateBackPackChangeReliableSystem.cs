using CSnap.Core;
using CustomGamePlay;

namespace CSnap.Client;

public class ClientSimulateBackPackChangeReliableSystem : ClientProcessReliableMsgBaseSystem<SendChangeBackPackInfoReliable>
{
	protected override bool ProcessSingleReliableMsg(SendChangeBackPackInfoReliable requestMsg)
	{
		base.ProcessSingleReliableMsg(requestMsg);
		BackPackUtils.ChangeBackPackItemToEntity(GetWorld(), requestMsg.TargetEntityId, requestMsg.BackPackItemType, requestMsg.ItemId, requestMsg.ChangeNum, requestMsg.EnterBackPackWay);
		return true;
	}
}
