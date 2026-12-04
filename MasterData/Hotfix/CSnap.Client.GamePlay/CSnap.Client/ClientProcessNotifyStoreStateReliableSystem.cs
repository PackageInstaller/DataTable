using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientProcessNotifyStoreStateReliableSystem : ClientProcessReliableMsgBaseSystem<NotifyStoreStateS2CReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(NotifyStoreStateS2CReliableMsg requestMsg)
	{
		Entity entity = GetWorld().GetEntity(requestMsg.playerId);
		if (entity == null)
		{
			return false;
		}
		PlayerStoreComponent component = entity.GetComponent<PlayerStoreComponent>();
		if (component == null)
		{
			return false;
		}
		component.isStoreOpen = requestMsg.isOpen;
		Signals.Get<ShoppingStateSignal>().Dispatch(entity.ID);
		return true;
	}
}
