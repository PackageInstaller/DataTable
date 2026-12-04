using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class BuyExchangeData
{
	public BuyExchangeConstant.BuyExchangeType buyExchangeType { get; set; }

	public int targetID { get; set; }

	public static BuyExchangeData Create(BuyExchangeConstant.BuyExchangeType exchangeType, int itemID)
	{
		return new BuyExchangeData
		{
			buyExchangeType = exchangeType,
			targetID = itemID
		};
	}

	public bool IsReachStoragelimit(int buyCount)
	{
		if (TryGetAddEnergy(out var rewardID, out var rewardNum))
		{
			int num = Singleton<ItemModule>.Instance.GetNum(rewardID);
			CfgItem cfgItem = TableCenter.item.Get(rewardID);
			int num2 = rewardNum * buyCount;
			return num + num2 > cfgItem.MaxNum;
		}
		return false;
	}

	public bool TryGetAddEnergy(out int rewardID, out int rewardNum)
	{
		rewardID = 0;
		rewardNum = 0;
		if (buyExchangeType == BuyExchangeConstant.BuyExchangeType.ByExchange)
		{
			IReadOnlyList<int> reward = Singleton<ExchangeModule>.Instance.GetExchangeInfo(targetID).GetReward();
			rewardID = reward.get_Item(0);
			rewardNum = reward.get_Item(1);
			return true;
		}
		if (buyExchangeType == BuyExchangeConstant.BuyExchangeType.UseItem)
		{
			CfgItem cfgItem = TableCenter.item.Get(targetID);
			CfgSystemEffect cfgSystemEffect = TableCenter.systemEffect.Get(cfgItem.ItemEffectID);
			if (cfgSystemEffect.Params.Count > 1)
			{
				rewardID = cfgSystemEffect.Params.get_Item(0);
				rewardNum = cfgSystemEffect.Params.get_Item(1);
				return true;
			}
		}
		return false;
	}
}
