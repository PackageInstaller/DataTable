using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWardrobeEyeMatTable : TDBaseTable<TDWardrobeEyeMatTable, TDWardrobeEyeMat, int>
{
	protected override string tableName => "wardrobe_eye_mat";

	protected override string fingerprint => "2e8b48b98ca263012eebd1d35f0c2cc2";

	protected override TDWardrobeEyeMat OnGenData(TDWardrobeEyeMat data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "baseMapCfg", 1 },
			{ "denierCfg", 2 },
			{ "eyeMin", 3 },
			{ "eyeMax", 4 },
			{ "color5", 5 }
		};
	}
}
