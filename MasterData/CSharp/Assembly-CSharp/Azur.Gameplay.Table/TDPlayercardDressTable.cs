using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPlayercardDressTable : TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>
{
	protected override string tableName => "playercard_dress";

	protected override string fingerprint => "bc5be71e7b225cc536e7ac3673a150f1";

	protected override TDPlayercardDress OnGenData(TDPlayercardDress data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(24)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "name", 2 },
			{ "defaultComponent", 3 },
			{ "customize", 4 },
			{ "countAvailable", 5 },
			{ "itemName", 6 },
			{ "desc", 7 },
			{ "specialDesc", 8 },
			{ "icon", 9 },
			{ "rarity", 10 },
			{ "maxNum", 11 },
			{ "pic", 12 },
			{ "profilepic", 13 },
			{ "framepic", 14 },
			{ "numRes", 15 },
			{ "txt", 16 },
			{ "show", 17 },
			{ "way", 18 },
			{ "wayDesc", 19 },
			{ "previewPaintingPath", 20 },
			{ "previewStartingAnimation", 21 },
			{ "previewFrameName", 22 },
			{ "previewHideBg", 23 }
		};
	}
}
