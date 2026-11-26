using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWardrobeRecommendColorsTable : TDBaseTable<TDWardrobeRecommendColorsTable, TDWardrobeRecommendColors, int>
{
	protected override string tableName => "wardrobe_recommend_colors";

	protected override string fingerprint => "0160d986703d17ec04bd03aad700f750";

	protected override TDWardrobeRecommendColors OnGenData(TDWardrobeRecommendColors data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "Id", 0 },
			{ "color", 1 }
		};
	}
}
