using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Lens.Gameplay.Home;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public class HomeCollectBuildData
{
	public int BuildId { get; private set; }

	public uint BuildGuid { get; private set; }

	public int HomeCollectionId { get; private set; }

	public int StartTime { get; private set; }

	public ulong PetGuid { get; private set; }

	public int GroupId { get; private set; }

	public int BuildLevel { get; private set; }

	public List<HomeWorldCollectItem> CollectItemList { get; private set; }

	public int ExpLevel { get; private set; }

	public bool IsWorking { get; private set; }

	public int RevenueTime { get; private set; }

	public uint PlanId { get; private set; }

	public ulong LastChangePlanTime { get; private set; }

	public void Populate(WorldMapHomeBuild buildData)
	{
		if (buildData == null)
		{
			return;
		}
		CollectBuildData collectBuildData = buildData.collectBuildData;
		if (collectBuildData != null)
		{
			BuildGuid = buildData.guid;
			BuildId = (int)buildData.buildId;
			int homeCollectionId = HomeCollectionId;
			HomeCollectionId = BuildId;
			StartTime = (int)collectBuildData.startTime;
			IsWorking = StartTime > 0;
			PetGuid = collectBuildData.petGuid;
			PlanId = collectBuildData.productChooseId;
			LastChangePlanTime = collectBuildData.chooseTime;
			ExpLevel = ComputeCollectRewardExp(collectBuildData.items);
			if (CollectItemList == null)
			{
				List<HomeWorldCollectItem> list = (CollectItemList = new List<HomeWorldCollectItem>(collectBuildData.items.Count));
			}
			DataUtil.PopulateStoreDataList(CollectItemList, collectBuildData.items);
			if (homeCollectionId != HomeCollectionId)
			{
				BuildLevel = 1;
			}
		}
	}

	public bool CanReceiveReward()
	{
		if (CollectItemList == null)
		{
			return false;
		}
		foreach (HomeWorldCollectItem collectItem in CollectItemList)
		{
			if (collectItem.ItemNum > 0)
			{
				return true;
			}
		}
		return false;
	}

	public void OnSetBuildId(int buildId)
	{
		BuildId = buildId;
	}

	private bool IsCollectionBuildingIsWorking()
	{
		if (StartTime <= 0)
		{
			return false;
		}
		double nowServer = TimeUtility.NowServer;
		return (double)(StartTime + RevenueTime) > nowServer;
	}

	public double GetRemainWorkingTime()
	{
		double nowServer = TimeUtility.NowServer;
		double num = (double)(StartTime + RevenueTime) - nowServer;
		return (num < 0.0) ? 0.0 : num;
	}

	private int ComputeCollectRewardExp(List<CollectItem> items, bool removeHomeExp = true)
	{
		if (items == null || items.Count == 0)
		{
			return 0;
		}
		uint num = 0u;
		for (int num2 = items.Count - 1; num2 >= 0; num2--)
		{
			CollectItem collectItem = items.get_Item(num2);
			uint itemNum = collectItem.itemNum;
			uint itemType = collectItem.itemType;
			uint itemId = collectItem.itemId;
			if (HomeUtil.IsHomeLevelExp(itemType, itemId))
			{
				items.RemoveAt(num2);
				num += itemNum;
			}
		}
		return (int)num;
	}

	public int GetCollectRewardExp()
	{
		return ExpLevel;
	}

	public int GetSwitchProductRemainCD(int cdSeconds)
	{
		if (LastChangePlanTime == 0L || cdSeconds <= 0)
		{
			return 0;
		}
		long num = (long)TimeUtility.NowServer - (long)LastChangePlanTime;
		if (num >= cdSeconds)
		{
			return 0;
		}
		return (int)(cdSeconds - num);
	}

	public void MarkSwitchDirty()
	{
		LastChangePlanTime = (ulong)TimeUtility.NowServer;
	}
}
