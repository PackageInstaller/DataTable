using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("Bot商店购买", 0)]
[Category("行为树/Bot")]
public class BTAT_BuyItem : BT_ActionTask
{
	public BBParameter<int> GoodsIndex;

	public BBParameter<int> GoodsId;

	public BBParameter<int> RealId;

	protected override void OnExecute()
	{
		uint rootPlayerId = Context.OwnerEntity.GetComponent<EntityReplicationDataComponent, Game>().RootPlayerId;
		if (!BotUtility.GetPlayerEntityByRootPlayerId(Context.AttachedEntityWorld, rootPlayerId, out Entity playerEntity))
		{
			EndAction(success: false);
			return;
		}
		uint iD = playerEntity.ID;
		if (BotUtility.GetReliableMsgEntity(Context.AttachedEntityWorld, rootPlayerId, out Entity metaEntity))
		{
			ReplicatedSessionComponent component = metaEntity.GetComponent<ReplicatedSessionComponent, Meta>();
			ReliableMsgBaseComponent component2 = metaEntity.GetComponent<ReliableMsgBaseComponent, Meta>();
			if (ReliableMsgManager.Alloc(ReliableEventIndex<ReqStorePurchaseC2SReliableMsg>.Index) is ReqStorePurchaseC2SReliableMsg reqStorePurchaseC2SReliableMsg)
			{
				reqStorePurchaseC2SReliableMsg.playerId = iD;
				reqStorePurchaseC2SReliableMsg.goodsIndex = GoodsIndex.value;
				reqStorePurchaseC2SReliableMsg.goodsId = GoodsId.value;
				reqStorePurchaseC2SReliableMsg.realId = RealId.value;
				component.ReliableEventDispatcher.EnqueueEvent(reqStorePurchaseC2SReliableMsg, component2);
			}
			PlayerStoreComponent component3 = playerEntity.GetComponent<PlayerStoreComponent, Game>();
			if (component3 != null)
			{
				component3.lastBoughtTime = Context.AttachedEntityWorld.CommandFrameTime;
			}
			EndAction(success: true);
		}
		else
		{
			EndAction(success: false);
		}
	}
}
