using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Gameplay.Home;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public class WorldCollectBuildData : IStoreData<CollectBuildData>
{
	public int BuildId { get; private set; }

	public int Guid { get; private set; }

	public int CollectionWorldId { get; private set; }

	public int BuildCollectionId { get; private set; }

	public int StartTime { get; private set; }

	public ulong PetGuid { get; private set; }

	public int WorldMapId { get; private set; }

	public int GroupId { get; private set; }

	public int BuildLevel { get; private set; }

	public List<HomeWorldCollectItem> CollectItemList { get; private set; }

	public bool IsWorking => IsCollectionBuildingIsWorking();

	public int RevenueTime { get; private set; }

	public void Populate(CollectBuildData data)
	{
		if (data == null)
		{
			return;
		}
		int collectionWorldId = CollectionWorldId;
		Guid = (int)data.guid;
		CollectionWorldId = (int)data.guid;
		int buildCollectionId = BuildCollectionId;
		BuildCollectionId = (int)data.buildId;
		StartTime = (int)data.startTime;
		PetGuid = data.petGuid;
		if (CollectItemList == null)
		{
			List<HomeWorldCollectItem> list = (CollectItemList = new List<HomeWorldCollectItem>(data.items.Count));
		}
		DataUtil.PopulateStoreDataList(CollectItemList, data.items);
		if (collectionWorldId != CollectionWorldId)
		{
			TDHomeCollectionWorld data2 = TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetData(CollectionWorldId);
			if (data2 != null)
			{
				WorldMapId = data2.worldMapObjectUnfixed;
				GroupId = data2.groupId;
			}
		}
		if (buildCollectionId != BuildCollectionId)
		{
			TDHomeBuildingCollection data3 = TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetData(BuildCollectionId);
			if (data3 != null)
			{
				BuildLevel = data3.level;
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
			if (!HomeUtil.IsHomeLevelExp((uint)collectItem.ItemType, (uint)collectItem.ItemId) && collectItem.ItemNum > 0)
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
}
