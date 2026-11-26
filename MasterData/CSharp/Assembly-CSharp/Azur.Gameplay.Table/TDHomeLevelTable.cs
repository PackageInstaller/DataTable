using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;

namespace Azur.Gameplay.Table;

public class TDHomeLevelTable : TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>
{
	private struct BuildingNumEntry
	{
		public int ConfigId;

		public int GroupId;

		public int RequiredLevel;

		public int AddNum;

		public bool IsShowInHomeLevel;
	}

	private const int HomeLevelCondType = 15017;

	private static int _maxLevel = -1;

	private bool _buildingGroupLimitCacheInitialized;

	private Dictionary<int, Dictionary<int, int>> _levelGroupMaxCount;

	private Dictionary<int, List<HomeLevelBuildingGroupInfo>> _levelChangedGroups;

	public static int MaxLevel
	{
		get
		{
			if (_maxLevel == -1)
			{
				foreach (KeyValuePair<int, TDHomeLevel> item in TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetInstance())
				{
					_maxLevel = Math.Max(_maxLevel, item.Value.id);
				}
			}
			return _maxLevel;
		}
	}

	protected override string tableName => "home_level";

	protected override string fingerprint => "05b763ca12306c8203742f8e9b4477c5";

	public static IReadOnlyList<HomeLevelBuildingGroupInfo> GetBuildingGroupChangesAtLevel(int level)
	{
		TDHomeLevelTable instance = TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetInstance();
		instance.EnsureBuildingGroupLimitCache();
		if (instance._levelChangedGroups.TryGetValue(level, out var value))
		{
			return value;
		}
		return Array.Empty<HomeLevelBuildingGroupInfo>();
	}

	public static IReadOnlyList<HomeLevelBuildingGroupInfo> GetBuildingGroupChangesBetweenLevels(int oldLevel, int newLevel)
	{
		int num = Math.Min(oldLevel, newLevel);
		int num2 = Math.Max(oldLevel, newLevel);
		if (num == num2)
		{
			return Array.Empty<HomeLevelBuildingGroupInfo>();
		}
		if (num == num2 - 1)
		{
			return GetBuildingGroupChangesAtLevel(num2);
		}
		TDHomeLevelTable instance = TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetInstance();
		instance.EnsureBuildingGroupLimitCache();
		HashSet<int> hashSet = AzurCollectionPool<HashSet<int>, int>.Get();
		try
		{
			for (int i = num + 1; i <= num2; i++)
			{
				if (!instance._levelChangedGroups.TryGetValue(i, out var value))
				{
					continue;
				}
				for (int j = 0; j < value.Count; j++)
				{
					HomeLevelBuildingGroupInfo homeLevelBuildingGroupInfo = value.get_Item(j);
					if (homeLevelBuildingGroupInfo.IsShowInHomeLevel)
					{
						hashSet.Add(homeLevelBuildingGroupInfo.BuildGroupId);
					}
				}
			}
			if (hashSet.Count == 0)
			{
				return Array.Empty<HomeLevelBuildingGroupInfo>();
			}
			List<HomeLevelBuildingGroupInfo> list = new List<HomeLevelBuildingGroupInfo>(hashSet.Count);
			foreach (int item in hashSet)
			{
				int num3 = int.MaxValue;
				for (int k = num; k <= num2; k++)
				{
					int buildingGroupMaxCount = GetBuildingGroupMaxCount(k, item);
					if (buildingGroupMaxCount < num3)
					{
						num3 = buildingGroupMaxCount;
					}
				}
				if (TryGetLastShowMaxCount(instance, item, num, num2, out var showMax))
				{
					int num4 = showMax - num3;
					if (num4 != 0)
					{
						list.Add(new HomeLevelBuildingGroupInfo
						{
							BuildGroupId = item,
							MaxCount = showMax,
							AddNum = num4,
							IsShowInHomeLevel = true
						});
					}
				}
			}
			if (list.Count == 0)
			{
				return Array.Empty<HomeLevelBuildingGroupInfo>();
			}
			list.Sort(CompareBuildingGroupInfoByGroupId);
			return list;
		}
		finally
		{
			AzurCollectionPool<HashSet<int>, int>.Release(hashSet);
		}
	}

	public static int GetBuildingGroupMaxCount(int level, int buildGroupId)
	{
		TDHomeLevelTable instance = TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetInstance();
		instance.EnsureBuildingGroupLimitCache();
		if (instance._levelGroupMaxCount.TryGetValue(level, out var value) && value.TryGetValue(buildGroupId, out var value2))
		{
			return value2;
		}
		return 0;
	}

	protected override void ClearExtend()
	{
		_buildingGroupLimitCacheInitialized = false;
		_maxLevel = -1;
		_levelGroupMaxCount?.Clear();
		_levelChangedGroups?.Clear();
	}

	private void EnsureBuildingGroupLimitCache()
	{
		if (!_buildingGroupLimitCacheInitialized)
		{
			InitBuildingGroupLimitCache();
		}
	}

	private static int BuildingGroupToSortPriority(int buildGroupId)
	{
		if (buildGroupId == 2016 || buildGroupId == 2033)
		{
			return 0;
		}
		return 999;
	}

	private static int CompareBuildingGroupInfoByGroupId(HomeLevelBuildingGroupInfo x, HomeLevelBuildingGroupInfo y)
	{
		int num = BuildingGroupToSortPriority(x.BuildGroupId);
		int num2 = BuildingGroupToSortPriority(y.BuildGroupId);
		if (num2 == num)
		{
			return x.BuildGroupId.CompareTo(y.BuildGroupId);
		}
		return num.CompareTo(num2);
	}

	private static bool TryGetLastShowMaxCount(TDHomeLevelTable instance, int buildGroupId, int fromLevel, int toLevel, out int showMax)
	{
		showMax = 0;
		for (int num = toLevel; num > fromLevel; num--)
		{
			if (instance._levelChangedGroups.TryGetValue(num, out var value))
			{
				for (int i = 0; i < value.Count; i++)
				{
					HomeLevelBuildingGroupInfo homeLevelBuildingGroupInfo = value.get_Item(i);
					if (homeLevelBuildingGroupInfo.BuildGroupId == buildGroupId && homeLevelBuildingGroupInfo.IsShowInHomeLevel)
					{
						showMax = homeLevelBuildingGroupInfo.MaxCount;
						return true;
					}
				}
			}
		}
		return false;
	}

	private static bool TryGetRequiredHomeLevel(List<List<int>> unlockCondition, out int requiredLevel)
	{
		requiredLevel = 0;
		if (unlockCondition == null || unlockCondition.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < unlockCondition.Count; i++)
		{
			List<int> list = unlockCondition.get_Item(i);
			if (list != null && list.Count > 1 && list.get_Item(0) == 15017)
			{
				requiredLevel = list.get_Item(1);
				return true;
			}
		}
		return false;
	}

	private void InitBuildingGroupLimitCache()
	{
		EnsureDataParsed();
		int maxLevel = MaxLevel;
		int capacity = TDBaseTable<TDHomeBuildingNumTable, TDHomeBuildingNum, int>.GetInstance().BuildingGroupMapping.Count;
		_levelGroupMaxCount = new Dictionary<int, Dictionary<int, int>>(maxLevel);
		_levelChangedGroups = new Dictionary<int, List<HomeLevelBuildingGroupInfo>>(maxLevel);
		Dictionary<int, List<BuildingNumEntry>> dictionary = AzurCollectionPool<Dictionary<int, List<BuildingNumEntry>>, KeyValuePair<int, List<BuildingNumEntry>>>.Get();
		try
		{
			foreach (KeyValuePair<int, List<int>> item in TDBaseTable<TDHomeBuildingNumTable, TDHomeBuildingNum, int>.GetInstance().BuildingGroupMapping)
			{
				int key = item.Key;
				List<int> value = item.Value;
				for (int i = 0; i < value.Count; i++)
				{
					TDHomeBuildingNum data = TDBaseTable<TDHomeBuildingNumTable, TDHomeBuildingNum, int>.GetData(value.get_Item(i), showErrorTips: false);
					if (data.rowOffset != 0 && TryGetRequiredHomeLevel(data.unlockCondition, out var requiredLevel))
					{
						if (!dictionary.TryGetValue(key, out var value2))
						{
							value2 = AzurCollectionPool<List<BuildingNumEntry>, BuildingNumEntry>.Get();
							dictionary.set_Item(key, value2);
						}
						value2.Add(new BuildingNumEntry
						{
							ConfigId = value.get_Item(i),
							GroupId = key,
							RequiredLevel = requiredLevel,
							AddNum = data.addNum,
							IsShowInHomeLevel = data.isShowInHomeLevel
						});
					}
				}
			}
			int[] array = new int[maxLevel + 1];
			int[] array2 = new int[maxLevel + 1];
			bool[] array3 = new bool[maxLevel + 1];
			bool[] array4 = new bool[maxLevel + 1];
			foreach (KeyValuePair<int, List<BuildingNumEntry>> item2 in dictionary)
			{
				int key2 = item2.Key;
				List<BuildingNumEntry> value3 = item2.Value;
				Array.Clear(array, 0, array.Length);
				Array.Clear(array2, 0, array2.Length);
				Array.Clear(array3, 0, array3.Length);
				Array.Clear(array4, 0, array4.Length);
				for (int j = 0; j < value3.Count; j++)
				{
					BuildingNumEntry buildingNumEntry = value3.get_Item(j);
					int requiredLevel2 = buildingNumEntry.RequiredLevel;
					if (requiredLevel2 >= 1 && requiredLevel2 <= maxLevel)
					{
						array[requiredLevel2] += buildingNumEntry.AddNum;
						array2[requiredLevel2] += buildingNumEntry.AddNum;
						array4[requiredLevel2] = true;
						array3[requiredLevel2] = buildingNumEntry.IsShowInHomeLevel;
					}
				}
				int num = 0;
				for (int k = 1; k <= maxLevel; k++)
				{
					num += array[k];
					if (num > 0)
					{
						if (!_levelGroupMaxCount.TryGetValue(k, out var value4))
						{
							value4 = new Dictionary<int, int>(capacity);
							_levelGroupMaxCount.set_Item(k, value4);
						}
						value4.set_Item(key2, num);
					}
					if (array4[k])
					{
						if (!_levelChangedGroups.TryGetValue(k, out var value5))
						{
							value5 = new List<HomeLevelBuildingGroupInfo>(8);
							_levelChangedGroups.set_Item(k, value5);
						}
						value5.Add(new HomeLevelBuildingGroupInfo
						{
							BuildGroupId = key2,
							MaxCount = num,
							AddNum = array2[k],
							IsShowInHomeLevel = array3[k]
						});
					}
				}
			}
		}
		finally
		{
			foreach (KeyValuePair<int, List<BuildingNumEntry>> item3 in dictionary)
			{
				AzurCollectionPool<List<BuildingNumEntry>, BuildingNumEntry>.Release(item3.Value);
			}
			AzurCollectionPool<Dictionary<int, List<BuildingNumEntry>>, KeyValuePair<int, List<BuildingNumEntry>>>.Release(dictionary);
		}
		foreach (KeyValuePair<int, List<HomeLevelBuildingGroupInfo>> levelChangedGroup in _levelChangedGroups)
		{
			levelChangedGroup.Value.Sort(CompareBuildingGroupInfoByGroupId);
		}
		_buildingGroupLimitCacheInitialized = true;
	}

	protected override TDHomeLevel OnGenData(TDHomeLevel data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(12)
		{
			{ "id", 0 },
			{ "exp", 1 },
			{ "dropId", 2 },
			{ "level_reward", 3 },
			{ "worker_max", 4 },
			{ "dispatch_worker_max", 5 },
			{ "pasture_woker_max", 6 },
			{ "table_food_max", 7 },
			{ "home_task_id", 8 },
			{ "level_icon", 9 },
			{ "level_color", 10 },
			{ "unlockCropUpgrade", 11 }
		};
	}
}
