using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI.Home;

public class HomeBuildSatiety : IStoreData<WorldMapHomeBuild>, IStoreData<HomeBuildPetCanteen>
{
	public uint guid;

	public uint buildId;

	public uint foodValue;

	public List<CommonItem> foodItems = new List<CommonItem>();

	public Dictionary<uint, uint> foodExtraValues = new Dictionary<uint, uint>();

	private TDHomeBuilding homeBuildingCfg;

	public List<ulong> Pets { get; private set; } = new List<ulong>();

	public void Populate(WorldMapHomeBuild sBuild)
	{
		guid = sBuild.guid;
		buildId = sBuild.buildId;
		homeBuildingCfg = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)buildId);
		if (homeBuildingCfg == null)
		{
			MJLog.LogError("TDHomeBuilding is null buildId = {0}, buildGuid = {1}", buildId, guid);
		}
		Pets.Clear();
		if (sBuild.petCanteen != null)
		{
			Populate(sBuild.petCanteen);
		}
	}

	public void Populate(HomeBuildPetCanteen data)
	{
		foodItems.Clear();
		foodExtraValues.Clear();
		foreach (Protocal.Cs.CommonItem food in data.foods)
		{
			CommonItem commonItem = new CommonItem();
			commonItem.Populate(food);
			foodItems.Add(commonItem);
		}
		if (data.foodExtraIds != null && data.foodExtraValues != null && data.foodExtraIds.Length == data.foodExtraValues.Length)
		{
			for (int i = 0; i < data.foodExtraIds.Length; i++)
			{
				uint key = data.foodExtraIds[i];
				foodExtraValues.set_Item(key, data.foodExtraValues[i]);
			}
		}
		for (int j = 0; j < data.pets.Count; j++)
		{
			Pets.Add(data.pets.get_Item(j).petGuid);
		}
		foodValue = data.foodValue;
	}

	public void GetSatietyScoreInfo(ref long cur, ref long max)
	{
		if (!(homeBuildingCfg == null))
		{
			int basicCountByHomeLevel = DataUtil.GetBasicCountByHomeLevel(EHomeLevelPropertyType.TableFoodMax);
			max = homeBuildingCfg.trough + basicCountByHomeLevel;
			if (foodItems.Count != 0)
			{
				cur = foodValue;
				cur = Math.Min(cur, max);
			}
		}
	}

	public int GetSatietyScoreInfoMax()
	{
		if (homeBuildingCfg == null)
		{
			return 0;
		}
		return homeBuildingCfg.trough;
	}

	public int GetMaxFoodCanUseNum(int itemId, int addPercent)
	{
		TDFood data = TDBaseTable<TDFoodTable, TDFood, int>.GetData(itemId);
		if (data == null)
		{
			return 0;
		}
		int itemNumByItemId = AzurWorld.BagMgr.getItemNumByItemId(itemId);
		if (itemNumByItemId <= 0)
		{
			return 0;
		}
		long num = data.satietyScore;
		if (addPercent > 0)
		{
			num += Math.Max(1L, num * addPercent / 10000);
		}
		if (num <= 0)
		{
			return 0;
		}
		long cur = 0L;
		long max = 0L;
		GetSatietyScoreInfo(ref cur, ref max);
		long num2 = Math.Max(0L, max - cur) / num;
		return (int)Mathf.Min(itemNumByItemId, num2);
	}

	public int GetMaxFoodCanRemoveNum(int itemId)
	{
		if (TDBaseTable<TDFoodTable, TDFood, int>.GetData(itemId) == null)
		{
			return 0;
		}
		if (foodItems == null || foodItems.Count == 0)
		{
			return 0;
		}
		foreach (CommonItem foodItem in foodItems)
		{
			if (foodItem.itemId == (uint)itemId)
			{
				return (int)foodItem.itemNum;
			}
		}
		return 0;
	}

	public EHomeBuildGroupType GetBuildGroupType()
	{
		return (EHomeBuildGroupType)homeBuildingCfg.groupId;
	}
}
