using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.Scenario;

public class GrowUpShopData
{
	public const int ClientType_Shop = 1;

	public const int ClientType_Wanted = 2;

	private int activityId;

	private readonly SortedDictionary<int, GrowUpShopTypeData> shopGoods = new SortedDictionary<int, GrowUpShopTypeData>();

	private readonly SortedDictionary<int, GrowUpShopTypeData> wantedGoods = new SortedDictionary<int, GrowUpShopTypeData>();

	private readonly Dictionary<int, GrowUpSubTypeInfo> subTypeInfos = new Dictionary<int, GrowUpSubTypeInfo>();

	private readonly Dictionary<int, GrowUpGoodInfo> allGoodsMap = new Dictionary<int, GrowUpGoodInfo>();

	public int ActivityId => activityId;

	public int CurrencyId => 2;

	public SortedDictionary<int, GrowUpShopTypeData> ShopGoods => shopGoods;

	public SortedDictionary<int, GrowUpShopTypeData> WantedGoods => wantedGoods;

	public void Reset()
	{
		activityId = 0;
		shopGoods.Clear();
		wantedGoods.Clear();
		subTypeInfos.Clear();
		allGoodsMap.Clear();
	}

	public void SyncAllData(SyncGrowupShopData syncData)
	{
		if (syncData == null)
		{
			return;
		}
		Reset();
		activityId = (int)syncData.activityId;
		foreach (GrowUpShopAllGoodData data2 in syncData.datas)
		{
			int type = (int)data2.type;
			foreach (GrowUpShopGoodData data3 in data2.datas)
			{
				AddGood(type, (int)data3.id, (int)data3.startSellDay, (int)data3.state, data3.isSold, (int)data3.cost);
			}
			TDGameEventsCulShoptype data = TDBaseTable<TDGameEventsCulShoptypeTable, TDGameEventsCulShoptype, int>.GetData(type);
			if (data != null && ((data.type == 1) ? shopGoods : wantedGoods).TryGetValue(type, out var value))
			{
				value.maxGoodNum = (int)data2.maxGoodNum;
			}
		}
		foreach (GrowUpShopGoodSubTypeData subTypeData in syncData.subTypeDatas)
		{
			AddSubTypeInfo((int)subTypeData.subType, (int)subTypeData.dayBuyMaxTimes, (int)subTypeData.totalBuyTimes, (int)subTypeData.curDayBuyTimes, (int)subTypeData.curBuyTimes);
		}
		AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.CVShopDataChange);
	}

	public void UpdateGoodState(int goodId, EGrowUpShopGoodState newState, bool isSold)
	{
		GrowUpGoodInfo goodInfo = GetGoodInfo(goodId);
		if (goodInfo != null)
		{
			goodInfo.state = newState;
			goodInfo.isSold = isSold;
		}
	}

	public void AddGood(int type, int id, int startSellDay, int state, bool isSold, int cost)
	{
		TDGameEventsCulShoptype data = TDBaseTable<TDGameEventsCulShoptypeTable, TDGameEventsCulShoptype, int>.GetData(type);
		if (!(data == null))
		{
			SortedDictionary<int, GrowUpShopTypeData> sortedDictionary = ((data.type == 1) ? shopGoods : wantedGoods);
			if (!sortedDictionary.TryGetValue(type, out var value))
			{
				value = new GrowUpShopTypeData
				{
					type = type
				};
				sortedDictionary.set_Item(type, value);
			}
			GrowUpGoodInfo growUpGoodInfo = new GrowUpGoodInfo
			{
				id = id,
				startSellDay = startSellDay,
				state = (EGrowUpShopGoodState)state,
				isSold = isSold,
				cost = cost
			};
			value.goods.Add(growUpGoodInfo);
			allGoodsMap.set_Item(id, growUpGoodInfo);
		}
	}

	public void AddSubTypeInfo(int subType, int dayBuyMaxTimes, int totalBuyMaxTimes, int curDayBuyTimes, int curBuyTimes)
	{
		subTypeInfos.set_Item(subType, new GrowUpSubTypeInfo
		{
			subType = subType,
			dayBuyMaxTimes = dayBuyMaxTimes,
			totalBuyMaxTimes = totalBuyMaxTimes,
			curDayBuyTimes = curDayBuyTimes,
			curBuyTimes = curBuyTimes
		});
	}

	public GrowUpGoodInfo GetGoodInfo(int goodId)
	{
		allGoodsMap.TryGetValue(goodId, out var value);
		return value;
	}

	public GrowUpSubTypeInfo GetSubTypeInfo(int subType)
	{
		subTypeInfos.TryGetValue(subType, out var value);
		return value;
	}

	private void DebugAddAttribute(int addValue)
	{
		RuntimeData runtimeData = AzurWorld.scenarioManager.RuntimeData;
		if (runtimeData.attributeKeys != null && runtimeData.attributeKeys.Length != 0)
		{
			int key = runtimeData.attributeKeys[0];
			runtimeData.attributeValue.TryGetValue(key, out var value);
			runtimeData.attributeValue.set_Item(key, value + addValue);
			AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.CVAttributeChange);
		}
	}
}
