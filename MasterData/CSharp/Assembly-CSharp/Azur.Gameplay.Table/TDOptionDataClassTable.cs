using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDOptionDataClassTable : TDBaseTable<TDOptionDataClassTable, TDOptionDataClass, int>
{
	protected override string tableName => "optionData_class";

	protected override string fingerprint => "c4144474ff634fc351afd1e023f01e8a";

	protected override void ClearExtend()
	{
	}

	protected override TDOptionDataClass OnGenData(TDOptionDataClass data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "optionclassName", 1 },
			{ "displayFilters", 2 },
			{ "englishDecorate", 3 },
			{ "icon", 4 },
			{ "datastorage", 5 }
		};
	}
}
