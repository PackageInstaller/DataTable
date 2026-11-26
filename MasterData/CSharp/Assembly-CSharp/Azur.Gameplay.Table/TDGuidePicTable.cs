using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGuidePicTable : TDBaseTable<TDGuidePicTable, TDGuidePic, int>
{
	protected override string tableName => "guide_pic";

	protected override string fingerprint => "2f6efac3c31b74712445de1451e928d2";

	protected override TDGuidePic OnGenData(TDGuidePic data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "title", 2 },
			{ "icon", 3 },
			{ "phoneIcon", 4 },
			{ "gameConsoleIcon", 5 },
			{ "video", 6 },
			{ "desc", 7 },
			{ "phoneDesc", 8 },
			{ "gameDesc", 9 }
		};
	}
}
