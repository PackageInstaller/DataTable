using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientProcessStoreSingleRefreshReliableSystem : ClientProcessReliableMsgBaseSystem<StoreSingleRefreshS2CReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(StoreSingleRefreshS2CReliableMsg requestMsg)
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
		GoodsInfo goodsInfo = requestMsg.goodsInfo;
		switch (requestMsg.goodsInfo.goodsType)
		{
		case InGameGoodsType.SpBD:
			if (component.roleBDGoodsList.Count > requestMsg.goodsIndex)
			{
				component.roleBDGoodsList.set_Item(requestMsg.goodsIndex, goodsInfo);
			}
			component.remainRoleBdBuyTimes = requestMsg.remainBdBuyTimes;
			break;
		case InGameGoodsType.NmlBD:
			if (component.normalBDGoodsList.Count > requestMsg.goodsIndex)
			{
				component.normalBDGoodsList.set_Item(requestMsg.goodsIndex, goodsInfo);
			}
			component.remainNormalBdBuyTimes = requestMsg.remainBdBuyTimes;
			break;
		}
		if (requestMsg.isPreorder)
		{
			TryChangePreorderInfo(component, goodsInfo.goodsType, requestMsg.goodsIndex, requestMsg.preorderSlotIdx);
		}
		else
		{
			TryChangePreorderInfo(component, InGameGoodsType.None, 0, 0);
		}
		Signals.Get<BattleStoreRefreshSingleSignal>().Dispatch(requestMsg.goodsIndex, goodsInfo, requestMsg.isPreorder);
		return true;
	}

	private void TryChangePreorderInfo(PlayerStoreComponent playerStoreComp, InGameGoodsType preorderType, int preorderIdx, int preorderSlotIdx)
	{
		if (playerStoreComp.preorderInfo.goodsType != preorderType || playerStoreComp.preorderInfo.goodsIdx != preorderIdx || playerStoreComp.preorderInfo.tarSlotIdx != preorderSlotIdx)
		{
			IngameStorePreorderInfo arg = new IngameStorePreorderInfo
			{
				preorderType = playerStoreComp.preorderInfo.goodsType,
				preorderIdx = playerStoreComp.preorderInfo.goodsIdx,
				preorderSlotIdx = playerStoreComp.preorderInfo.tarSlotIdx
			};
			playerStoreComp.preorderInfo = StoreUtils.GenPurchaseInfo(ePurchaseType.Normal, preorderType, preorderIdx, preorderSlotIdx);
			IngameStorePreorderInfo arg2 = new IngameStorePreorderInfo
			{
				preorderType = playerStoreComp.preorderInfo.goodsType,
				preorderIdx = playerStoreComp.preorderInfo.goodsIdx,
				preorderSlotIdx = playerStoreComp.preorderInfo.tarSlotIdx
			};
			Signals.Get<BattleStorePreorderChangeSignal>().Dispatch(arg, arg2);
		}
	}
}
