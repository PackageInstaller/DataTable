using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientSimulateStoreCancelPreorderReliableSystem : ClientProcessReliableMsgBaseSystem<ReqStoreCancelPreorderC2SReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(ReqStoreCancelPreorderC2SReliableMsg requestMsg)
	{
		base.ProcessSingleReliableMsg(requestMsg);
		Entity entity = PawnUtil.LocalPlayerEntity(GetWorld());
		if (entity == null)
		{
			return false;
		}
		OnReqCancelPreorder(entity.ID, requestMsg.isRole, requestMsg.paramB, requestMsg.paramA);
		return true;
	}

	private bool OnReqCancelPreorder(uint playerEntityId, bool isRole, int index, int bdId)
	{
		if (index < 0)
		{
			return false;
		}
		Entity entity = GetWorld().GetEntity(playerEntityId);
		if (entity == null)
		{
			return false;
		}
		PlayerStoreComponent component = entity.GetComponent<PlayerStoreComponent, Game>();
		if (component == null)
		{
			return false;
		}
		GlobalStoreComponent singletonComponent = GetWorld().GetSingletonComponent<GlobalStoreComponent>();
		InGameGoodsType inGameGoodsType = (isRole ? InGameGoodsType.SpBD : InGameGoodsType.NmlBD);
		GoodsInfo goodsInfo;
		if (isRole)
		{
			if (index >= component.roleBDGoodsList.Count)
			{
				return false;
			}
			goodsInfo = component.roleBDGoodsList.get_Item(index);
		}
		else
		{
			if (index >= component.normalBDGoodsList.Count)
			{
				return false;
			}
			goodsInfo = component.normalBDGoodsList.get_Item(index);
		}
		if (component.preorderInfo.goodsType != inGameGoodsType || component.preorderInfo.goodsIdx != index)
		{
			component.preorderInfo = StoreUtils.GenPurchaseInfo();
			if (singletonComponent.PreorderPlayerMap.ContainsKey(playerEntityId))
			{
				singletonComponent.PreorderPlayerMap.set_Item(playerEntityId, 0);
			}
		}
		component.preorderInfo = StoreUtils.GenPurchaseInfo();
		if (singletonComponent.PreorderPlayerMap.ContainsKey(playerEntityId))
		{
			singletonComponent.PreorderPlayerMap.set_Item(playerEntityId, 0);
		}
		StoreUtils.NotifyStoreChangeClient(GetWorld(), entity, component, goodsInfo, index);
		return true;
	}
}
