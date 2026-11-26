using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAccessorySubParameterNumTable : TDBaseTable<TDAccessorySubParameterNumTable, TDAccessorySubParameterNum, int>
{
	protected override string tableName => "accessory_sub_parameter_num";

	protected override string fingerprint => "147bfe30a69a713d160ded16f853adbc";

	protected override TDAccessorySubParameterNum OnGenData(TDAccessorySubParameterNum data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "rarity", 1 }
		};
	}
}
