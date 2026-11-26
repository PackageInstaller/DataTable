using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Table;

public class TDPreloadStatePriorityTable : TDBaseTable<TDPreloadStatePriorityTable, TDPreloadStatePriority, int>
{
	protected override string tableName => "preload_state_priority";

	protected override string fingerprint => "0ca3a08ae91aab9174a4082971e56de2";

	public static void SetLodStateNames(List<string> lod0States, List<string> lod1States, List<string> lod2States, List<string> lod3States, List<string> lod4States, StateModeTypeMask modeTypeMask)
	{
		if (modeTypeMask == StateModeTypeMask.None)
		{
			return;
		}
		for (int i = 1; i < 38; i++)
		{
			if (((ulong)modeTypeMask & (ulong)(1L << i)) != 0)
			{
				TDPreloadStatePriority data = TDBaseTable<TDPreloadStatePriorityTable, TDPreloadStatePriority, int>.GetData(i);
				lod0States.AddRange(data.lod0States);
				lod1States.AddRange(data.lod1States);
				lod2States.AddRange(data.lod2States);
				lod3States.AddRange(data.lod3States);
				lod4States.AddRange(data.lod4States);
			}
		}
	}

	public static List<string> GetModeStateNames(StateModeTypeMask modeTypeMask)
	{
		if (modeTypeMask == StateModeTypeMask.None)
		{
			return null;
		}
		List<string> list = new List<string>();
		for (int i = 1; i < 38; i++)
		{
			if (((ulong)modeTypeMask & (ulong)(1L << i)) != 0)
			{
				TDPreloadStatePriority data = TDBaseTable<TDPreloadStatePriorityTable, TDPreloadStatePriority, int>.GetData(i);
				list.AddRange(data.lod0States);
				list.AddRange(data.lod1States);
				list.AddRange(data.lod2States);
				list.AddRange(data.lod3States);
				list.AddRange(data.lod4States);
			}
		}
		return list;
	}

	protected override TDPreloadStatePriority OnGenData(TDPreloadStatePriority data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "lod0States", 1 },
			{ "lod1States", 2 },
			{ "lod2States", 3 },
			{ "lod3States", 4 },
			{ "lod4States", 5 }
		};
	}
}
