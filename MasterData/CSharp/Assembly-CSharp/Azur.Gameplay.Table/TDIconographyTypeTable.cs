using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDIconographyTypeTable : TDBaseTable<TDIconographyTypeTable, TDIconographyType, int>
{
	protected override string tableName => "iconography_type";

	protected override string fingerprint => "76be302c9a1673cc1575434cb1de6a7a";

	protected override TDIconographyType OnGenData(TDIconographyType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "rewardtype", 1 },
			{ "rewardpet", 2 },
			{ "abilities", 3 }
		};
	}
}
