using System.Collections.Generic;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using cfg.client;
using cfg.common;

namespace CSnap.Core;

[Name("Bot能否购买", 0)]
[Category("行为树/Bot")]
public class BTCT_CanBuyItem : BT_ConditionTask
{
	public BBParameter<int> GoodsIndex;

	public BBParameter<int> GoodsId;

	public BBParameter<int> RealId;

	private uint rootPlayerId;

	protected override bool OnCheck()
	{
		EntityReplicationDataComponent component = Context.OwnerEntity.GetComponent<EntityReplicationDataComponent, Game>();
		rootPlayerId = component.RootPlayerId;
		if (!BotUtility.GetPlayerEntityByRootPlayerId(Context.AttachedEntityWorld, rootPlayerId, out Entity playerEntity))
		{
			return false;
		}
		PlayerStoreComponent component2 = playerEntity.GetComponent<PlayerStoreComponent, Game>();
		if (component2 != null && Context.AttachedEntityWorld.CommandFrameTime - component2.lastBoughtTime < 25f && component2.lastBoughtTime > 0f)
		{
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
		int num = 0;
		int goodsIndex = 0;
		bool flag = true;
		RoleAvatarInfoComponent component3 = Context.OwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		if (component3 != null)
		{
			float aIShopSpBDRate = GameConfigManager.GetIConfigData<AiRoleAttrTableInterface>(Context.AttachedEntityWorld).GetAIShopSpBDRate(component3.AiId);
			flag = RandomUtil.worldRandomFloat(0f, 1f) < aIShopSpBDRate;
		}
		if (flag && CheckSpBD(playerEntity, out goodsIndex, out var realId))
		{
			num = singletonComponent.GetGoodsIdByBD(Context.AttachedEntityWorld, InGameGoodsType.SpBD, realId);
		}
		else if (IsReadToEquip(playerEntity, out goodsIndex, out realId))
		{
			num = singletonComponent.GetGoodsIdByBD(Context.AttachedEntityWorld, InGameGoodsType.NmlBD, realId);
		}
		if (num <= 0)
		{
			return false;
		}
		GameStore gameStore = Context.AttachedEntityWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbGameStore.Get(num);
		int itemNum = BackPackUtils.GetItemNum(Context.AttachedEntityWorld, playerEntity, singletonComponent.CurrencyID);
		int itemPrice = gameStore.ItemPrice;
		if (itemNum >= itemPrice)
		{
			GoodsIndex.value = goodsIndex;
			GoodsId.value = num;
			RealId.value = realId;
		}
		return itemNum >= itemPrice;
	}

	private bool CheckSpBD(Entity playerEntity, out int goodsIndex, out int realId)
	{
		PlayerBDDataComponent component = playerEntity.GetComponent<PlayerBDDataComponent, Game>();
		PlayerStoreComponent component2 = playerEntity.GetComponent<PlayerStoreComponent, Game>();
		bool result = component.RoleBDGrooveList.Count <= 0 || component.RoleBDGrooveList.get_Item(0) == 0;
		goodsIndex = 0;
		if (component2.roleBDGoodsList.Count > 0)
		{
			realId = component2.roleBDGoodsList.get_Item(goodsIndex).actuaId;
		}
		else
		{
			result = false;
			realId = 0;
		}
		return result;
	}

	private bool IsReadToEquip(Entity playerEntity, out int goodsIndex, out int realId)
	{
		realId = 0;
		goodsIndex = 0;
		PlayerBDDataComponent component = playerEntity.GetComponent<PlayerBDDataComponent, Game>();
		if (component.BDGrooveList.Count >= 8)
		{
			return false;
		}
		PlayerStoreComponent component2 = playerEntity.GetComponent<PlayerStoreComponent, Game>();
		bool result = false;
		if (HasPreBD(component, component2, out goodsIndex, out realId))
		{
			return true;
		}
		if (component2.refresh_times > 0)
		{
			SendRefresh(playerEntity);
			return result;
		}
		return GetPreferGoods(component2, out goodsIndex, out realId);
	}

	private bool HasPreBD(PlayerBDDataComponent dataComp, PlayerStoreComponent storeComp, out int goodsIndex, out int realId)
	{
		TbPassiveSkillGroupWeight tbPassiveSkillGroupWeight = Context.AttachedEntityWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkillGroupWeight;
		for (int i = 0; i < storeComp.normalBDGoodsList.Count; i++)
		{
			PassiveSkillGroupWeight passiveSkillGroupWeight = tbPassiveSkillGroupWeight.Get(storeComp.normalBDGoodsList.get_Item(i).actuaId);
			if (passiveSkillGroupWeight == null)
			{
				continue;
			}
			List<int> prerequisiteGroup = passiveSkillGroupWeight.PrerequisiteGroup;
			if (prerequisiteGroup.Count <= 0)
			{
				continue;
			}
			foreach (int item in prerequisiteGroup)
			{
				if (dataComp.BDGrooveList.Contains(item))
				{
					goodsIndex = i;
					realId = storeComp.normalBDGoodsList.get_Item(i).actuaId;
					return true;
				}
			}
		}
		goodsIndex = 0;
		realId = 0;
		return false;
	}

	private void SendRefresh(Entity playerEntity)
	{
		if (BotUtility.GetReliableMsgEntity(Context.AttachedEntityWorld, rootPlayerId, out Entity metaEntity))
		{
			ReplicatedSessionComponent component = metaEntity.GetComponent<ReplicatedSessionComponent, Meta>();
			ReliableMsgBaseComponent component2 = metaEntity.GetComponent<ReliableMsgBaseComponent, Meta>();
			if (ReliableMsgManager.Alloc(ReliableEventIndex<ReqStoreRefreshC2SReliableMsg>.Index) is ReqStoreRefreshC2SReliableMsg reqStoreRefreshC2SReliableMsg)
			{
				reqStoreRefreshC2SReliableMsg.playerId = playerEntity.ID;
				component.ReliableEventDispatcher.EnqueueEvent(reqStoreRefreshC2SReliableMsg, component2);
			}
		}
	}

	private bool GetPreferGoods(PlayerStoreComponent storeComp, out int goodsIndex, out int realId)
	{
		bool flag = false;
		goodsIndex = 0;
		realId = 0;
		int count = storeComp.normalBDGoodsList.Count;
		switch (storeComp.buyGoodsType)
		{
		case PreferGoodsType.Slot1Only:
			flag = true;
			goodsIndex = math.clamp(0, 0, count);
			realId = storeComp.normalBDGoodsList.get_Item(goodsIndex).actuaId;
			break;
		case PreferGoodsType.Slot2Only:
			flag = true;
			goodsIndex = math.clamp(1, 0, count);
			realId = storeComp.normalBDGoodsList.get_Item(goodsIndex).actuaId;
			break;
		case PreferGoodsType.Slot3Only:
			flag = true;
			goodsIndex = math.clamp(2, 0, count);
			realId = storeComp.normalBDGoodsList.get_Item(goodsIndex).actuaId;
			break;
		case PreferGoodsType.Quality:
			flag = GetBestQuality(storeComp, out goodsIndex, out realId);
			break;
		default:
			flag = false;
			break;
		}
		return flag;
	}

	private bool GetBestQuality(PlayerStoreComponent storeComp, out int goodsIndex, out int readId)
	{
		bool result = false;
		goodsIndex = 0;
		readId = 0;
		int num = int.MinValue;
		TbGameStore tbGameStore = Context.AttachedEntityWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbGameStore;
		for (int i = 0; i < storeComp.normalBDGoodsList.Count; i++)
		{
			GameStore gameStore = tbGameStore.Get(storeComp.normalBDGoodsList.get_Item(i).goodsId);
			if (gameStore != null && gameStore.Args > num)
			{
				num = gameStore.Args;
				goodsIndex = i;
				readId = storeComp.normalBDGoodsList.get_Item(i).actuaId;
				result = true;
			}
		}
		return result;
	}

	private bool GetLobbyControl()
	{
		return true;
	}
}
