using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class ClientTauntBasedTargetProcessReliableSystem : ClientProcessReliableMsgBaseSystem<TauntBasedTargetNotifyReliable>
{
	protected override bool ProcessSingleReliableMsg(TauntBasedTargetNotifyReliable msg)
	{
		Entity entity = GetWorld().GetEntity(msg.OwnerEntityId);
		if (entity != null)
		{
			HateTargetComponent component = entity.GetComponent<HateTargetComponent, Game>();
			if (component != null && component.HateTargetID != msg.TargetEntityId)
			{
				component.HateTargetID = msg.TargetEntityId;
				entity.ModifyComponent<HateTargetComponent, Game>(1);
			}
		}
		return true;
	}
}
