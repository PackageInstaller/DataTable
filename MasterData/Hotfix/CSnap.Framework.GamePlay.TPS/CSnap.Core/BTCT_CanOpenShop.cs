using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("Bot是否打开商店", 0)]
[Category("行为树/Bot")]
public class BTCT_CanOpenShop : BT_ConditionTask
{
	public BBParameter<bool> HasBuyAllBDSlot;

	public BBParameter<string> OpenFailReason;

	private uint rootPlayerId;

	protected override bool OnCheck()
	{
		bool flag = DoCheck();
		if (BotUtility.GetPlayerEntityByRootPlayerId(Context.AttachedEntityWorld, rootPlayerId, out Entity playerEntity))
		{
			PlayerStoreComponent component = playerEntity.GetComponent<PlayerStoreComponent, Game>();
			if (component.isStoreOpen != flag)
			{
				component.isStoreOpen = flag;
				BrocastOpenShopState(playerEntity.ID, flag);
			}
		}
		return flag;
	}

	private void BrocastOpenShopState(uint playerId, bool isOpen)
	{
		if (ReliableMsgManager.Alloc(ReliableEventIndex<NotifyStoreStateS2CReliableMsg>.Index) is NotifyStoreStateS2CReliableMsg notifyStoreStateS2CReliableMsg)
		{
			notifyStoreStateS2CReliableMsg.playerId = playerId;
			notifyStoreStateS2CReliableMsg.isOpen = isOpen;
			ReliableEventUtil.ServerSendReliableEvent(Context.AttachedEntityWorld, notifyStoreStateS2CReliableMsg);
		}
	}

	protected bool DoCheck()
	{
		World attachedEntityWorld = Context.AttachedEntityWorld;
		OpenFailReason.value = "Illegal";
		EntityReplicationDataComponent component = Context.OwnerEntity.GetComponent<EntityReplicationDataComponent, Game>();
		rootPlayerId = component.RootPlayerId;
		if (!BotUtility.GetPlayerEntityByRootPlayerId(Context.AttachedEntityWorld, rootPlayerId, out Entity playerEntity))
		{
			return false;
		}
		PlayerStoreComponent component2 = playerEntity.GetComponent<PlayerStoreComponent, Game>();
		if (component2.remainNormalBdBuyTimes <= 0 && component2.remainRoleBdBuyTimes <= 0)
		{
			return false;
		}
		if (!HasBuyAllBDSlot.value)
		{
			HasBuyAllBDSlot.value = CheckHasFillAllSlot(playerEntity);
		}
		PlayerStoreComponent component3 = playerEntity.GetComponent<PlayerStoreComponent, Game>();
		if (component3 != null && Context.AttachedEntityWorld.CommandFrameTime - component3.lastBoughtTime < 1f && component3.lastBoughtTime > 0f)
		{
			OpenFailReason.value = "CD";
			return false;
		}
		if (!BotUtility.IsHostCompletely(Context.AttachedEntityWorld, rootPlayerId))
		{
			return false;
		}
		GlobalStoreComponent singletonComponent = Context.AttachedEntityWorld.GetSingletonComponent<GlobalStoreComponent>();
		if (!singletonComponent.isInit)
		{
			return false;
		}
		if (!singletonComponent.AllowPurchase)
		{
			return false;
		}
		if (StoreUtils.HasValidPreOrderShop(attachedEntityWorld, playerEntity))
		{
			OpenFailReason.value = "PreOrder";
			return false;
		}
		int itemNum = BackPackUtils.GetItemNum(Context.AttachedEntityWorld, playerEntity, singletonComponent.CurrencyID);
		if (component2.refresh_times <= 0 && (component2.curLevel < 6 || itemNum <= 1000 || itemNum <= singletonComponent.RefreshCost))
		{
			OpenFailReason.value = "NoFresh";
			return false;
		}
		if (StoreUtils.IsPerfectEquip(attachedEntityWorld, playerEntity))
		{
			OpenFailReason.value = "PerfectEquip";
			return false;
		}
		OpenFailReason.value = "None";
		return true;
	}

	private bool GetLobbyControl()
	{
		return true;
	}

	private bool CheckHasFillAllSlot(Entity playerEntity)
	{
		PlayerBDDataComponent component = playerEntity.GetComponent<PlayerBDDataComponent, Game>();
		if (component.RoleBDGrooveList.Count <= 0 || component.RoleBDGrooveList.get_Item(0) == 0)
		{
			return false;
		}
		if (component.BDGrooveList.Count < 8)
		{
			return false;
		}
		foreach (int bDGroove in component.BDGrooveList)
		{
			if (bDGroove <= 0)
			{
				return false;
			}
		}
		return true;
	}
}
