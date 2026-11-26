using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDFishFryTable : TDBaseTable<TDFishFryTable, TDFishFry, int>
{
	protected override string tableName => "fish_fry";

	protected override string fingerprint => "2aa30df71e46a193983d851d52d58b9e";

	protected override TDFishFry OnGenData(TDFishFry data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "fryName", 1 },
			{ "product", 2 },
			{ "time", 3 },
			{ "icon", 4 }
		};
	}
}
