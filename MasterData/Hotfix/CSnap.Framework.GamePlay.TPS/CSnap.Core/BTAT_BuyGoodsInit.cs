using CSnap.Math;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using cfg.client;

namespace CSnap.Core;

[Name("Bot商店初始购买", 0)]
[Category("行为树/Bot")]
public class BTAT_BuyGoodsInit : BT_ActionTask
{
	public BBParameter<int> GoodsIndex;

	public BBParameter<int> GoodsId;

	public BBParameter<int> RealId;

	public BBParameter<int> Slot;

	public BBParameter<float> ColdShopTime;

	private uint rootPlayerId;

	protected bool TryBuyGoods()
	{
		World attachedEntityWorld = Context.AttachedEntityWorld;
		GlobalStoreComponent singletonComponent = attachedEntityWorld.GetSingletonComponent<GlobalStoreComponent>();
		if (!BotUtility.GetPlayerEntityByRootPlayerId(attachedEntityWorld, rootPlayerId, out Entity playerEntity))
		{
			return false;
		}
		int goodsId = 0;
		int goodsIndex = 0;
		PlayerBDDataComponent component = playerEntity.GetComponent<PlayerBDDataComponent, Game>();
		bool num = component.RoleBDGrooveList.Count <= 0 || component.RoleBDGrooveList.get_Item(0) == 0;
		bool flag = component.BDGrooveList.Count <= 0 || component.BDGrooveList.get_Item(0) == 0;
		RoleAvatarInfoComponent component2 = Context.OwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		AiRoleAttrTableInterface iConfigData = GameConfigManager.GetIConfigData<AiRoleAttrTableInterface>(attachedEntityWorld);
		if (num & flag)
		{
			float aIShopSpBDRate = iConfigData.GetAIShopSpBDRate(component2.AiId);
			RandomUtil.worldRandomFloat(0f, 1f);
		}
		PlayerStoreComponent component3 = playerEntity.GetComponent<PlayerStoreComponent, Game>();
		if (component3.remainRoleBdBuyTimes > 0 && CheckSpBD(playerEntity, out goodsIndex, out var realId, out goodsId))
		{
			goodsId = singletonComponent.GetGoodsIdByBD(attachedEntityWorld, InGameGoodsType.SpBD, realId);
		}
		else
		{
			if (component3.remainNormalBdBuyTimes <= 0)
			{
				return false;
			}
			if (RandomUtil.worldRandomFloat(0f, 1f) < iConfigData.GetAIBlindShopBDRate(component2.AiId))
			{
				if (GetPreferGoods(component3, out goodsIndex, out realId))
				{
					goodsId = singletonComponent.GetGoodsIdByBD(Context.AttachedEntityWorld, InGameGoodsType.NmlBD, realId);
				}
			}
			else if (!IsReadToEquip(Context.AttachedEntityWorld, playerEntity, out goodsIndex, out realId, out goodsId))
			{
				if (component3.refresh_times > 0 || (component3.curLevel >= 6 && BackPackUtils.GetItemNum(attachedEntityWorld, playerEntity, singletonComponent.CurrencyID) > 1000))
				{
					if (BotUtility.BotPurchaseRefresh(attachedEntityWorld, playerEntity, rootPlayerId))
					{
						return true;
					}
				}
				else if (GetPreferGoods(component3, out goodsIndex, out realId))
				{
					goodsId = singletonComponent.GetGoodsIdByBD(Context.AttachedEntityWorld, InGameGoodsType.NmlBD, realId);
				}
			}
		}
		if (goodsId <= 0)
		{
			return false;
		}
		if (BotUtility.BotPurchaseGoods(attachedEntityWorld, playerEntity, rootPlayerId, goodsIndex, goodsId, realId))
		{
			GoodsIndex.value = goodsIndex;
			GoodsId.value = goodsId;
			RealId.value = realId;
			Slot.value = 0;
			return true;
		}
		return false;
	}

	protected override void OnExecute()
	{
		base.OnExecute();
		EntityReplicationDataComponent component = Context.OwnerEntity.GetComponent<EntityReplicationDataComponent, Game>();
		rootPlayerId = component.RootPlayerId;
		if (TryBuyGoods())
		{
			AiRoleAttrTableInterface iConfigData = GameConfigManager.GetIConfigData<AiRoleAttrTableInterface>(Context.AttachedEntityWorld);
			RoleAvatarInfoComponent component2 = Context.OwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>();
			ColdShopTime.value = RandomUtil.worldRandomFloat(iConfigData.GetAIColdShopTimeMin(component2.AiId), iConfigData.GetAIColdShopTimeMax(component2.AiId));
			EndAction(success: true);
		}
		else
		{
			EndAction(success: false);
		}
	}

	private bool CheckSpBD(Entity playerEntity, out int goodsIndex, out int realId, out int goodsId)
	{
		PlayerBDDataComponent component = playerEntity.GetComponent<PlayerBDDataComponent, Game>();
		PlayerStoreComponent component2 = playerEntity.GetComponent<PlayerStoreComponent, Game>();
		bool flag = component.RoleBDGrooveList.Count <= 0 || component.RoleBDGrooveList.get_Item(0) == 0;
		goodsIndex = 0;
		goodsId = 0;
		realId = 0;
		if (!flag)
		{
			return false;
		}
		VersionList<GoodsInfo> roleBDGoodsList = component2.roleBDGoodsList;
		if (roleBDGoodsList.Count > 0)
		{
			goodsIndex = -1;
			for (int i = 0; i < roleBDGoodsList.Count; i++)
			{
				if (roleBDGoodsList.get_Item(i).weight > 0)
				{
					goodsIndex = i;
					realId = roleBDGoodsList.get_Item(i).actuaId;
					return true;
				}
			}
			if (goodsIndex < 0)
			{
				goodsIndex = 0;
			}
			realId = component2.roleBDGoodsList.get_Item(goodsIndex).actuaId;
		}
		else
		{
			flag = false;
			realId = 0;
		}
		return flag;
	}

	private bool IsReadToEquip(World world, Entity playerEntity, out int goodsIndex, out int realId, out int goodsId)
	{
		realId = 0;
		goodsIndex = 0;
		goodsId = 0;
		if (playerEntity.GetComponent<PlayerBDDataComponent, Game>().BDGrooveList.Count >= 8)
		{
			return false;
		}
		playerEntity.GetComponent<PlayerStoreComponent, Game>();
		if (StoreUtils.FilterBDGoods(world, playerEntity, isSp: false, filterRecommend: true, filterPre: true, -1, out goodsIndex, out realId, out goodsId))
		{
			return true;
		}
		if (StoreUtils.FilterBDGoods(world, playerEntity, isSp: false, filterRecommend: true, filterPre: false, -1, out goodsIndex, out realId, out goodsId))
		{
			return true;
		}
		if (StoreUtils.FilterBDGoods(world, playerEntity, isSp: false, filterRecommend: false, filterPre: true, -1, out goodsIndex, out realId, out goodsId))
		{
			return true;
		}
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
