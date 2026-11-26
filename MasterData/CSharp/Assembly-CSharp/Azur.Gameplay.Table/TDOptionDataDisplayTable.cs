using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDOptionDataDisplayTable : TDBaseTable<TDOptionDataDisplayTable, TDOptionDataDisplay, int>
{
	protected override string tableName => "optionData_display";

	protected override string fingerprint => "33f3c57d192ca761b14e3f4d37118897";

	protected override void ClearExtend()
	{
	}

	protected override TDOptionDataDisplay OnGenData(TDOptionDataDisplay data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "horizontalPixels", 1 },
			{ "verticalPixels", 2 },
			{ "displayType", 3 }
		};
	}
}
