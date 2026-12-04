using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using cfg.common;

namespace CSnap.Core;

[Name("Bot商店替换购买", 0)]
[Category("行为树/Bot")]
public class BTAT_BuyGoods : BT_ActionTask
{
	public BBParameter<int> GoodsIndex;

	public BBParameter<int> GoodsId;

	public BBParameter<int> RealId;

	public BBParameter<int> Slot;

	public BBParameter<float> ColdShopTime;

	private uint rootPlayerId;

	protected override void OnExecute()
	{
		base.OnExecute();
		EntityReplicationDataComponent component = Context.OwnerEntity.GetComponent<EntityReplicationDataComponent, Game>();
		rootPlayerId = component.RootPlayerId;
		if (!BotUtility.GetPlayerEntityByRootPlayerId(Context.AttachedEntityWorld, rootPlayerId, out Entity playerEntity))
		{
			EndAction(success: false);
			return;
		}
		if (TryBuyGoods(playerEntity))
		{
			AiRoleAttrTableInterface iConfigData = GameConfigManager.GetIConfigData<AiRoleAttrTableInterface>(Context.AttachedEntityWorld);
			RoleAvatarInfoComponent component2 = Context.OwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>();
			ColdShopTime.value = RandomUtil.worldRandomFloat(iConfigData.GetAIColdShopTimeMin(component2.AiId), iConfigData.GetAIColdShopTimeMax(component2.AiId));
			EndAction(success: true);
		}
		EndAction(success: false);
	}

	protected bool PickShopGoods(Entity playerEntity)
	{
		World attachedEntityWorld = Context.AttachedEntityWorld;
		attachedEntityWorld.GetSingletonComponent<GlobalStoreComponent>();
		int goodsId = 0;
		int goodsIndex = 0;
		int realId = 0;
		TbPassiveSkillGroup tbPassiveSkillGroup = attachedEntityWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkillGroup;
		PlayerBDDataComponent component = playerEntity.GetComponent<PlayerBDDataComponent, Game>();
		PlayerStoreComponent component2 = playerEntity.GetComponent<PlayerStoreComponent, Game>();
		int key = 0;
		if (component.RoleBDGrooveList.Count > 0)
		{
			key = component.RoleBDGrooveList.get_Item(0);
		}
		bool flag = false;
		PassiveSkillGroup passiveSkillGroup = tbPassiveSkillGroup.Get(key);
		if (component2.remainRoleBdBuyTimes > 0 && passiveSkillGroup != null && passiveSkillGroup.GradeLevel < 5)
		{
			if (StoreUtils.FilterBDGoods(attachedEntityWorld, playerEntity, isSp: true, filterRecommend: true, filterPre: false, 5, out goodsIndex, out realId, out goodsId))
			{
				flag = true;
			}
			else if (StoreUtils.FilterBDGoods(attachedEntityWorld, playerEntity, isSp: true, filterRecommend: false, filterPre: false, 5, out goodsIndex, out realId, out goodsId))
			{
				flag = true;
			}
		}
		else
		{
			if (component2.remainNormalBdBuyTimes <= 0)
			{
				return false;
			}
			if (!StoreUtils.FilterBDGoods(attachedEntityWorld, playerEntity, isSp: false, filterRecommend: true, filterPre: true, 5, out goodsIndex, out realId, out goodsId) && !StoreUtils.FilterBDGoods(attachedEntityWorld, playerEntity, isSp: false, filterRecommend: true, filterPre: true, 4, out goodsIndex, out realId, out goodsId) && !StoreUtils.FilterBDGoods(attachedEntityWorld, playerEntity, isSp: false, filterRecommend: true, filterPre: false, 5, out goodsIndex, out realId, out goodsId) && !StoreUtils.FilterBDGoods(attachedEntityWorld, playerEntity, isSp: false, filterRecommend: true, filterPre: false, 4, out goodsIndex, out realId, out goodsId) && !StoreUtils.FilterBDGoods(attachedEntityWorld, playerEntity, isSp: false, filterRecommend: false, filterPre: true, 5, out goodsIndex, out realId, out goodsId) && !StoreUtils.FilterBDGoods(attachedEntityWorld, playerEntity, isSp: false, filterRecommend: false, filterPre: true, 4, out goodsIndex, out realId, out goodsId))
			{
			}
		}
		if (goodsId <= 0)
		{
			return false;
		}
		int num = 0;
		int num2 = 5;
		if (!flag)
		{
			TbPassiveSkillGroup tbPassiveSkillGroup2 = attachedEntityWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkillGroup;
			for (int i = 0; i < component.BDGrooveList.Count; i++)
			{
				int key2 = component.BDGrooveList.get_Item(i);
				PassiveSkillGroup passiveSkillGroup2 = tbPassiveSkillGroup2.Get(key2);
				if (passiveSkillGroup2 == null)
				{
					num = i;
					break;
				}
				if (passiveSkillGroup2.GradeLevel < num2)
				{
					num2 = passiveSkillGroup2.GradeLevel;
					num = i;
				}
			}
		}
		if (BotUtility.BotPurchaseGoods(attachedEntityWorld, playerEntity, rootPlayerId, goodsIndex, goodsId, realId, num))
		{
			GoodsIndex.value = goodsIndex;
			GoodsId.value = goodsId;
			RealId.value = realId;
			Slot.value = num;
			return true;
		}
		return false;
	}

	private bool TryBuyGoods(Entity playerEntity)
	{
		if (PickShopGoods(playerEntity))
		{
			return true;
		}
		World attachedEntityWorld = Context.AttachedEntityWorld;
		GlobalStoreComponent singletonComponent = attachedEntityWorld.GetSingletonComponent<GlobalStoreComponent>();
		PlayerStoreComponent component = playerEntity.GetComponent<PlayerStoreComponent, Game>();
		if ((component.refresh_times > 0 || (component.curLevel >= 6 && BackPackUtils.GetItemNum(attachedEntityWorld, playerEntity, singletonComponent.CurrencyID) > 1000)) && BotUtility.BotPurchaseRefresh(attachedEntityWorld, playerEntity, rootPlayerId))
		{
			return true;
		}
		return false;
	}
}
