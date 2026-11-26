using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldHudTable : TDBaseTable<TDWorldHudTable, TDWorldHud, int>
{
	protected override string tableName => "world_hud";

	protected override string fingerprint => "47b30f967a3faf895324c1f4328dd6da";

	protected override TDWorldHud OnGenData(TDWorldHud data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(13)
		{
			{ "id", 0 },
			{ "hudType", 1 },
			{ "resource", 2 },
			{ "text", 3 },
			{ "imagePath", 4 },
			{ "attachedBone", 5 },
			{ "posOffset", 6 },
			{ "rotOffset", 7 },
			{ "scale", 8 },
			{ "slots", 9 },
			{ "priority", 10 },
			{ "ignoreAlpha", 11 },
			{ "stringParams", 12 }
		};
	}
}
