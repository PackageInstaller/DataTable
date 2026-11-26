using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldCollectingTypeTable : TDBaseTable<TDWorldCollectingTypeTable, TDWorldCollectingType, int>
{
	protected override string tableName => "world_collecting_type";

	protected override string fingerprint => "152488912f4015c140c2360df11ba711";

	protected override TDWorldCollectingType OnGenData(TDWorldCollectingType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "icon", 2 },
			{ "show", 3 }
		};
	}
}
