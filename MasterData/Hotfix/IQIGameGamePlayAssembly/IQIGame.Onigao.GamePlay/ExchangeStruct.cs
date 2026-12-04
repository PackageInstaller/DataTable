using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public struct ExchangeStruct
{
	public int exchangeId { get; set; }

	public int haveExchangCount { get; set; }

	public int exchangeIndex { get; set; }

	public CfgExchange cfg => TableCenter.exchange.Get(exchangeId);

	public ExchangeStruct(int id, int count, int index)
	{
		exchangeId = id;
		haveExchangCount = count;
		exchangeIndex = index;
	}

	public IReadOnlyList<int> GetCost()
	{
		return cfg.CostItems.get_Item(exchangeIndex - 1);
	}

	public IReadOnlyList<int> GetReward()
	{
		return cfg.GetItems.get_Item(exchangeIndex - 1);
	}

	public bool CanExchangeAndShowNotice()
	{
		if (GetCost().Count > 1)
		{
			int num = GetCost().get_Item(0);
			int num2 = GetCost().get_Item(1);
			if (Singleton<ItemModule>.Instance.GetNum(num) < num2)
			{
				CfgItem cfgItem = TableCenter.item.Get(num);
				NoticeModule.ShowNoticeNoCall(20010, cfgItem.Name);
				return false;
			}
		}
		if (haveExchangCount <= 0)
		{
			NoticeModule.ShowNotice(20117).Forget();
			return false;
		}
		return true;
	}
}
