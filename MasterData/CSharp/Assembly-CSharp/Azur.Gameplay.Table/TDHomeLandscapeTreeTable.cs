using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeLandscapeTreeTable : TDBaseTable<TDHomeLandscapeTreeTable, TDHomeLandscapeTree, int>
{
	protected override string tableName => "home_landscape_tree";

	protected override string fingerprint => "b1f00c242a5f81ba7edab2ef85fa54f6";

	protected override void ClearExtend()
	{
	}

	public static string OnGeLandscapeTreeLvResource(int treeLv)
	{
		if (TDBaseTable<TDHomeLandscapeTreeTable, TDHomeLandscapeTree, int>.GetData(treeLv) == null)
		{
			return null;
		}
		return $"FieldItem/World/pre_home_block_other_tree_{treeLv}.prefab";
	}

	public static int OnGetLandscapeTreeMaxLv()
	{
		ReadAllTableData();
		return TDBaseTable<TDHomeLandscapeTreeTable, TDHomeLandscapeTree, int>.GetInstance().count;
	}

	private static void ReadAllTableData()
	{
	}

	protected override TDHomeLandscapeTree OnGenData(TDHomeLandscapeTree data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "landscapeTreeStage", 1 },
			{ "landscapeName", 2 },
			{ "upNeedschedule", 3 },
			{ "landscapeLayer", 4 },
			{ "otherResource", 5 },
			{ "storyId", 6 }
		};
	}
}
