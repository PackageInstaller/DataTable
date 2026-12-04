using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientProcessStoreRefreshResetReliableSystem : ClientProcessReliableMsgBaseSystem<StoreRefreshTimesResetS2CReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(StoreRefreshTimesResetS2CReliableMsg requestMsg)
	{
		Entity entity = PawnUtil.LocalPlayerEntity(GetWorld());
		if (entity == null)
		{
			return false;
		}
		PlayerStoreComponent component = entity.GetComponent<PlayerStoreComponent>();
		if (component == null)
		{
			return false;
		}
		component.refresh_times = requestMsg.refresh_times;
		component.refresh_addFrame = requestMsg.refresh_addFrame;
		component.remainRoleBdBuyTimes = requestMsg.remainRoleBdBuyTimes;
		component.remainNormalBdBuyTimes = requestMsg.remainNormalBdBuyTimes;
		Signals.Get<BattleStoreRefreshSignal>().Dispatch(arg1: false);
		return true;
	}
}
