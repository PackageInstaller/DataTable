using CSnap.Core;
using CustomGamePlay;
using Entitas;
using cfg.client;

namespace CSnap.Client;

public class ClientSimulateStorePurchaseReliableSystem : ClientProcessReliableMsgBaseSystem<ReqStorePurchaseC2SReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(ReqStorePurchaseC2SReliableMsg requestMsg)
	{
		base.ProcessSingleReliableMsg(requestMsg);
		Entity entity = GetWorld().GetEntity(requestMsg.playerId);
		GlobalStoreComponent singletonComponent = GetWorld().GetSingletonComponent<GlobalStoreComponent>();
		PlayerStoreComponent component = entity.GetComponent<PlayerStoreComponent, Game>();
		GameStore gameStore = GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbGameStore.Get(requestMsg.goodsId);
		IngameStorePreorderInfo oldValue = new IngameStorePreorderInfo
		{
			preorderType = component.preorderInfo.goodsType,
			preorderIdx = component.preorderInfo.goodsIdx,
			preorderSlotIdx = component.preorderInfo.tarSlotIdx
		};
		PlayerBDDataComponent component2 = entity.GetComponent<PlayerBDDataComponent, Game>();
		if (component2.OnRep_RoleBDGrooveList.OldValue == null)
		{
			component2.OnRep_RoleBDGrooveList.OldValue = GenericPool<VersionList<int>>.Get();
		}
		component2.OnRep_RoleBDGrooveList.OldValue.Clear();
		component2.OnRep_RoleBDGrooveList.OldValue.AddRange(component2.RoleBDGrooveList);
		if (component2.OnRep_BDGrooveList.OldValue == null)
		{
			component2.OnRep_BDGrooveList.OldValue = GenericPool<VersionList<int>>.Get();
		}
		component2.OnRep_BDGrooveList.OldValue.Clear();
		component2.OnRep_BDGrooveList.OldValue.AddRange(component2.BDGrooveList);
		if (StoreUtils.PurchaseGoods(GetWorld(), requestMsg.playerId, requestMsg.goodsIndex, requestMsg.goodsId, requestMsg.realId, requestMsg.slotIndex, requestMsg.purchaseType))
		{
			GameStore gameStore2 = GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbGameStore.Get(requestMsg.goodsId);
			if (gameStore2 == null)
			{
				return false;
			}
			if ((ushort)gameStore2.ItemType == 1)
			{
				component2.OnRep_RoleBDGrooveList.NewValue = GenericPool<VersionList<int>>.Get();
				component2.OnRep_RoleBDGrooveList.NewValue.AddRange(component2.RoleBDGrooveList);
				component2.OnRep_RoleBDGrooveList.TriggerOnRepModifyListener();
			}
			else
			{
				component2.OnRep_BDGrooveList.NewValue = GenericPool<VersionList<int>>.Get();
				component2.OnRep_BDGrooveList.NewValue.AddRange(component2.BDGrooveList);
				component2.OnRep_BDGrooveList.TriggerOnRepModifyListener();
			}
			switch (singletonComponent.AutoRefreshType)
			{
			case eStoreScope.Def:
			{
				InGameGoodsType goodsType = (InGameGoodsType)gameStore.ItemType;
				StoreUtils.NotifyStoreChangeClient(GetWorld(), entity, component, goodsType, requestMsg.goodsIndex);
				break;
			}
			default:
				StoreUtils.NotifyStoreChangeClient(GetWorld(), entity, component);
				break;
			}
			StoreUtils.ChangeStoreExpToEntity(GetWorld(), entity, component, gameStore.Exp);
			TryChangePreorderInfo(oldValue, component);
		}
		else
		{
			TryChangePreorderInfo(oldValue, component);
		}
		return true;
	}

	private void TryChangePreorderInfo(IngameStorePreorderInfo oldValue, PlayerStoreComponent playerStoreComp)
	{
		if (playerStoreComp.preorderInfo.goodsType != oldValue.preorderType || playerStoreComp.preorderInfo.goodsIdx != oldValue.preorderIdx || playerStoreComp.preorderInfo.tarSlotIdx != oldValue.preorderSlotIdx)
		{
			IngameStorePreorderInfo arg = new IngameStorePreorderInfo
			{
				preorderType = playerStoreComp.preorderInfo.goodsType,
				preorderIdx = playerStoreComp.preorderInfo.goodsIdx,
				preorderSlotIdx = playerStoreComp.preorderInfo.tarSlotIdx
			};
			Signals.Get<BattleStorePreorderChangeSignal>().Dispatch(oldValue, arg);
		}
	}
}
