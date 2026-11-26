using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDungeonEntrustTypeTable : TDBaseTable<TDDungeonEntrustTypeTable, TDDungeonEntrustType, int>
{
	protected override string tableName => "dungeon_entrust_type";

	protected override string fingerprint => "1f4b2e799a600ff46fccefd0870a5186";

	protected override void ClearExtend()
	{
	}

	public static bool CheckShowStarReward(int cfgId)
	{
		TDDungeonEntrustType data = TDBaseTable<TDDungeonEntrustTypeTable, TDDungeonEntrustType, int>.GetData(cfgId);
		if (data == null)
		{
			return false;
		}
		return data.ifShowStarReward != 0;
	}

	protected override TDDungeonEntrustType OnGenData(TDDungeonEntrustType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "taskId", 2 },
			{ "ifShow", 3 },
			{ "ifShowStarReward", 4 },
			{ "iftimelimit", 5 },
			{ "systemUnLockId", 6 },
			{ "resourceBar", 7 }
		};
	}
}
