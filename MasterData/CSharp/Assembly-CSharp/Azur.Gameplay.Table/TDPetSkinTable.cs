using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetSkinTable : TDBaseTable<TDPetSkinTable, TDPetSkin, int>
{
	protected override string tableName => "pet_skin";

	protected override string fingerprint => "de339f33f0ad162efef684f32aeb4885";

	protected override TDPetSkin OnGenData(TDPetSkin data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(17)
		{
			{ "id", 0 },
			{ "kiboId", 1 },
			{ "isNormal", 2 },
			{ "unitSuffix", 3 },
			{ "animatorSuffix", 4 },
			{ "name", 5 },
			{ "desc", 6 },
			{ "icon", 7 },
			{ "itemDesc", 8 },
			{ "rarity", 9 },
			{ "tag", 10 },
			{ "skinTabPic", 11 },
			{ "skinGetBg", 12 },
			{ "skinBuyWay", 13 },
			{ "unitPositionGet", 14 },
			{ "unitRotationGet", 15 },
			{ "unitScale", 16 }
		};
	}
}
