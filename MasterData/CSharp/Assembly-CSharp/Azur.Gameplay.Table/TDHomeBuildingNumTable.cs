using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Table;

public class TDHomeBuildingNumTable : TDBaseTable<TDHomeBuildingNumTable, TDHomeBuildingNum, int>
{
	private Dictionary<int, List<int>> buildingGroupMapping = new Dictionary<int, List<int>>();

	public IReadOnlyDictionary<int, List<int>> BuildingGroupMapping
	{
		get
		{
			if (buildingGroupMapping.Count == 0)
			{
				Init();
			}
			return buildingGroupMapping;
		}
	}

	protected override string tableName => "home_building_num";

	protected override string fingerprint => "150eb059366ce0d5aeb0f83f300409ce";

	protected override void ClearExtend()
	{
	}

	private void Init()
	{
		TDBaseTable<TDHomeBuildingNumTable, TDHomeBuildingNum, int>.GetInstance().EnsureDataParsed();
		foreach (var (_, tDHomeBuildingNum2) in TDBaseTable<TDHomeBuildingNumTable, TDHomeBuildingNum, int>.GetInstance())
		{
			if (!buildingGroupMapping.TryGetValue(tDHomeBuildingNum2.groupId, out var value))
			{
				value = new List<int>();
				buildingGroupMapping.set_Item(tDHomeBuildingNum2.groupId, value);
			}
			value.Add(tDHomeBuildingNum2.id);
		}
		foreach (List<int> value2 in buildingGroupMapping.Values)
		{
			value2.Sort();
		}
	}

	public static int GetCurMaxCanBuildNumByBuildingGroupId(int buildingGroupId)
	{
		if (!TDBaseTable<TDHomeBuildingNumTable, TDHomeBuildingNum, int>.GetInstance().BuildingGroupMapping.TryGetValue(buildingGroupId, out var value) || value == null || value.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (int item in value)
		{
			TDHomeBuildingNum data = TDBaseTable<TDHomeBuildingNumTable, TDHomeBuildingNum, int>.GetData(item, showErrorTips: false);
			if (data.rowOffset != 0)
			{
				if (!IsUnlockConditionGroupComplete(data.unlockCondition))
				{
					break;
				}
				num += data.addNum;
			}
		}
		return num;
	}

	public static int GetCurMaxCanBuildNumByBuildingType(int buildingType)
	{
		int num = 0;
		foreach (KeyValuePair<int, TDHomeBuildingGroup> item in TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetInstance())
		{
			if (item.Value.type == buildingType)
			{
				num += GetCurMaxCanBuildNumByBuildingGroupId(item.Value.groupId);
			}
		}
		return num;
	}

	private static bool IsUnlockConditionGroupComplete(List<List<int>> codGroup)
	{
		if (codGroup == null || codGroup.Count == 0)
		{
			return true;
		}
		return AzurWorld.ConditionMgr.CheckCond(codGroup);
	}

	protected override TDHomeBuildingNum OnGenData(TDHomeBuildingNum data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "unlockCondition", 2 },
			{ "isFirst", 3 },
			{ "addNum", 4 },
			{ "unlockDesc", 5 },
			{ "isShowInHomeLevel", 6 },
			{ "_note", 7 }
		};
	}
}
