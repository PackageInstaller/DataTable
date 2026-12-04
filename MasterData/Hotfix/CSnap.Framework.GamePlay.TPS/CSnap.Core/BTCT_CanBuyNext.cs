using CustomGamePlay;
using Entitas;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("Bot能否进行下一次购买", 0)]
[Category("行为树/Bot")]
public class BTCT_CanBuyNext : BT_ConditionTask
{
	private uint rootPlayerId;

	protected override bool OnCheck()
	{
		World attachedEntityWorld = Context.AttachedEntityWorld;
		if (!Context.AttachedEntityWorld.GetSingletonComponent<GlobalStoreComponent>().isInit)
		{
			return false;
		}
		EntityReplicationDataComponent component = Context.OwnerEntity.GetComponent<EntityReplicationDataComponent, Game>();
		rootPlayerId = component.RootPlayerId;
		if (!BotUtility.GetPlayerEntityByRootPlayerId(Context.AttachedEntityWorld, rootPlayerId, out Entity playerEntity))
		{
			return false;
		}
		PlayerStoreComponent component2 = playerEntity.GetComponent<PlayerStoreComponent, Game>();
		if (component2.remainRoleBdBuyTimes <= 0 && component2.remainNormalBdBuyTimes <= 0)
		{
			return false;
		}
		if (StoreUtils.HasValidPreOrderShop(attachedEntityWorld, playerEntity))
		{
			return false;
		}
		if (StoreUtils.IsPerfectEquip(attachedEntityWorld, playerEntity))
		{
			return false;
		}
		return true;
	}
}
