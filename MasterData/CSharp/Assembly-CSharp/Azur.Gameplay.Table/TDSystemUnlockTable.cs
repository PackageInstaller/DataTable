using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSystemUnlockTable : TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>
{
	protected override string tableName => "system_unlock";

	protected override string fingerprint => "ff5a7855d57d57288b3a8e21bbceaa35";

	protected override void ClearExtend()
	{
	}

	protected override TDSystemUnlock OnGenData(TDSystemUnlock data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(20)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "unlockCondi", 2 },
			{ "homeUnlock", 3 },
			{ "lockTips", 4 },
			{ "gmCloseTips", 5 },
			{ "unlockTips", 6 },
			{ "buttonShow", 7 },
			{ "icon", 8 },
			{ "mainUIEnterIcon", 9 },
			{ "specialMainUIEnterIcon", 10 },
			{ "specialIconAppearCondi", 11 },
			{ "specialIconDisappearCondi", 12 },
			{ "targetParam", 13 },
			{ "dungeon", 14 },
			{ "resourceBar", 15 },
			{ "upOneLevel", 16 },
			{ "param", 17 },
			{ "filterConfig", 18 },
			{ "reviewModeCondi_tishen", 19 }
		};
	}
}
