using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientProcessStoreLevelRefreshReliableSystem : ClientProcessReliableMsgBaseSystem<StoreLevelRefreshS2CReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(StoreLevelRefreshS2CReliableMsg requestMsg)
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
		component.curExp = requestMsg.curExp;
		component.curLevel = requestMsg.curLv;
		Signals.Get<BattleStoreLevelRefreshSignal>().Dispatch(requestMsg.oldExp, requestMsg.curExp, requestMsg.curLv);
		return true;
	}
}
