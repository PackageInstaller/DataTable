using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDBossFirstChestDropTable : TDBaseTable<TDBossFirstChestDropTable, TDBossFirstChestDrop, int>
{
	protected override string tableName => "boss_first_chest_drop";

	protected override string fingerprint => "aab694804175ed5b3aacdd829f7abd80";

	public static TDBossFirstChestDrop GetDataByWorldFilter(int cityId, int bossWorldMapId)
	{
		if (cityId <= 0 || bossWorldMapId <= 0)
		{
			return default;
		}
		TDBaseTable<TDBossFirstChestDropTable, TDBossFirstChestDrop, int>.GetInstance().EnsureDataParsed();
		foreach (KeyValuePair<int, TDBossFirstChestDrop> item in TDBaseTable<TDBossFirstChestDropTable, TDBossFirstChestDrop, int>.GetInstance())
		{
			TDBossFirstChestDrop value = item.Value;
			if (IsMatchWorldFilter(value.worldFilter, cityId, bossWorldMapId))
			{
				return value;
			}
		}
		return default;
	}

	private static bool IsMatchWorldFilter(List<int> worldFilter, int cityId, int bossWorldMapId)
	{
		if (worldFilter != null && worldFilter.Count >= 2 && worldFilter.get_Item(0) == cityId)
		{
			return worldFilter.get_Item(1) == bossWorldMapId;
		}
		return false;
	}

	protected override TDBossFirstChestDrop OnGenData(TDBossFirstChestDrop data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "drop", 1 },
			{ "rewardDisplay", 2 },
			{ "WorldFilter", 3 },
			{ "spawnerid", 4 }
		};
	}
}
