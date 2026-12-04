using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientProcessStoreBatchRefreshReliableSystem : ClientProcessReliableMsgBaseSystem<StoreBatchRefreshS2CReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(StoreBatchRefreshS2CReliableMsg requestMsg)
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
		component.roleBDGoodsList.Clear();
		component.normalBDGoodsList.Clear();
		component.otherGoodsList.Clear();
		component.roleBDGoodsList.AddRange(requestMsg.roleBDGoodsList);
		component.normalBDGoodsList.AddRange(requestMsg.normalBDGoodsList);
		component.remainRoleBdBuyTimes = requestMsg.remainRoleBdBuyTimes;
		component.remainNormalBdBuyTimes = requestMsg.remainNormalBdBuyTimes;
		bool arg = component.curRefreshTimes != requestMsg.curRefreshTimes;
		component.curRefreshTimes = requestMsg.curRefreshTimes;
		component.refresh_times = requestMsg.refresh_times;
		component.refresh_addFrame = requestMsg.refresh_addFrame;
		if (component.preorderInfo.goodsType != requestMsg.preorderType || component.preorderInfo.goodsIdx != requestMsg.preorderIdx || component.preorderInfo.tarSlotIdx != requestMsg.preorderSlotIdx)
		{
			IngameStorePreorderInfo arg2 = new IngameStorePreorderInfo
			{
				preorderType = component.preorderInfo.goodsType,
				preorderIdx = component.preorderInfo.goodsIdx,
				preorderSlotIdx = component.preorderInfo.tarSlotIdx
			};
			component.preorderInfo = StoreUtils.GenPurchaseInfo(ePurchaseType.Normal, requestMsg.preorderType, requestMsg.preorderIdx, requestMsg.preorderSlotIdx);
			IngameStorePreorderInfo arg3 = new IngameStorePreorderInfo
			{
				preorderType = component.preorderInfo.goodsType,
				preorderIdx = component.preorderInfo.goodsIdx,
				preorderSlotIdx = component.preorderInfo.tarSlotIdx
			};
			Signals.Get<BattleStorePreorderChangeSignal>().Dispatch(arg2, arg3);
		}
		Signals.Get<BattleStoreRefreshSignal>().Dispatch(arg);
		return true;
	}
}
