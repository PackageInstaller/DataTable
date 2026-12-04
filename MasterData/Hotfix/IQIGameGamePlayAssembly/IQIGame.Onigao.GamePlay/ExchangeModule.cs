using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class ExchangeModule : Singleton<ExchangeModule>
{
	public List<int> recycleMaterials = new List<int>();

	private ExchangeModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		GameDataCenter.PlayerData.exchangeRecords = playerPOD.exchangeRecords;
	}

	public void NotifyExchangeRecords(Dictionary<int, int> exchangeRecords)
	{
		GameDataCenter.PlayerData.exchangeRecords = exchangeRecords;
		MsgDispatcher.Broadcast(MsgEventType.UpdateExChangeEvent);
	}

	public ExchangeStruct GetExchangeInfo(int cfgExchangeCid)
	{
		int value = 0;
		GameDataCenter.PlayerData.exchangeRecords.TryGetValue(cfgExchangeCid, out value);
		CfgExchange cfgExchange = TableCenter.exchange.Get(cfgExchangeCid);
		int num = cfgExchange.Limit - value;
		if (num < 0)
		{
			num = 0;
		}
		int num2 = value + 1;
		if (cfgExchange.Limit > 0 && num2 > cfgExchange.Limit)
		{
			num2 = cfgExchange.Limit;
		}
		else
		{
			int num3 = 0;
			for (int i = 0; i < cfgExchange.CostItems.Count; i++)
			{
				if (cfgExchange.CostItems.get_Item(i).Count > 0)
				{
					num3++;
				}
			}
			if (num2 > num3)
			{
				num2 = num3;
			}
		}
		return new ExchangeStruct(cfgExchangeCid, num, num2);
	}

	public bool EneryIsReachStoragelimit(int addValue)
	{
		int num = Singleton<ItemModule>.Instance.GetNum(4);
		CfgItem cfgItem = TableCenter.item.Get(4);
		return num + addValue > cfgItem.MaxNum;
	}

	public bool CheckRecyclelMaterial()
	{
		recycleMaterials.Clear();
		List<HeroData> list = ListPool<HeroData>.Get();
		Singleton<HeroModule>.Instance.GetOwnHeros(HeroClassType.None, list);
		for (int i = 0; i < list.Count; i++)
		{
			HeroData heroData = list.get_Item(i);
			if (heroData.IsMaxStar)
			{
				int star = heroData.star - 1;
				int num = TableCenter.heroStar.GetCfg(heroData.cid, star).Cost.get_Item(0);
				if (Singleton<ItemModule>.Instance.GetNum(num) > 0 && !recycleMaterials.Contains(num))
				{
					recycleMaterials.Add(num);
				}
			}
		}
		ListPool<HeroData>.Put(list);
		return recycleMaterials.Count > 0;
	}

	public void ClearModule()
	{
		recycleMaterials.Clear();
	}
}
