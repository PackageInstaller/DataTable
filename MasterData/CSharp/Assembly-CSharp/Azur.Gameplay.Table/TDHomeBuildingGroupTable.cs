using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeBuildingGroupTable : TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>
{
	protected override string tableName => "home_building_group";

	protected override string fingerprint => "28ae081c58ed6eff584f7948be357515";

	protected override void ClearExtend()
	{
	}

	protected override TDHomeBuildingGroup OnGenData(TDHomeBuildingGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(14)
		{
			{ "groupId", 0 },
			{ "type", 1 },
			{ "icon", 2 },
			{ "unlockCondi", 3 },
			{ "name", 4 },
			{ "isUpgradable", 5 },
			{ "seriesId", 6 },
			{ "isStorable", 7 },
			{ "interactPriority", 8 },
			{ "startButtonWord", 9 },
			{ "produceTypeTitle", 10 },
			{ "interactIconInterface", 11 },
			{ "interactIconQuickClaim", 12 },
			{ "homeBuffType", 13 }
		};
	}
}
