using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDOptionDataTotalMobileTable : TDBaseTable<TDOptionDataTotalMobileTable, TDOptionDataTotalMobile, int>
{
	protected override string tableName => "optionData_total_mobile";

	protected override string fingerprint => "7d150c6c4d9984f4a876051e3e27a389";

	protected override TDOptionDataTotalMobile OnGenData(TDOptionDataTotalMobile data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "level2", 1 },
			{ "level3", 2 },
			{ "level4", 3 },
			{ "level5", 4 }
		};
	}
}
