using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public struct HomeExchangeOrderData
{
	public enum OrderState
	{
		None,
		Unfinished,
		Finished,
		GetReward
	}

	public uint guid;

	public int orderId;

	public TDHomeExchangeOrder config;

	public OrderState orderState
	{
		get
		{
			List<RewardData> conditionList = GetConditionList();
			BagManager bagMgr = AzurWorld.BagMgr;
			bool flag = true;
			foreach (RewardData item in conditionList)
			{
				if (bagMgr.getItemNumByItemId(item.itemId) < item.itemNum)
				{
					flag = false;
					break;
				}
			}
			AzurCollectionPool<List<RewardData>, RewardData>.Release(conditionList);
			if (flag)
			{
				return OrderState.Finished;
			}
			return OrderState.Unfinished;
		}
	}

	public void Populate(OrderBase sData)
	{
		if (sData != null)
		{
			guid = sData.guid;
			orderId = (int)sData.orderId;
			config = TDBaseTable<TDHomeExchangeOrderTable, TDHomeExchangeOrder, int>.GetData(orderId);
		}
	}

	public List<RewardData> GetRewardList(bool includeReputation = true)
	{
		List<RewardData> rewardDataList = RewardUtil.GetRewardDataList(config.orderReward);
		if (includeReputation)
		{
			RewardData firstRewardData = RewardUtil.GetFirstRewardData(config.orderReputation);
			rewardDataList.Add(firstRewardData);
		}
		return rewardDataList;
	}

	public RewardData GetReputationInfo()
	{
		return RewardUtil.GetFirstRewardData(config.orderReputation);
	}

	public List<RewardData> GetConditionList()
	{
		return RewardUtil.GetRewardDataList(config.orderNeedMaterials);
	}
}
