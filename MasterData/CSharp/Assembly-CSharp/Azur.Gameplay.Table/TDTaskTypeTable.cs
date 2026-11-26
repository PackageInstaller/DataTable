using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTaskTypeTable : TDBaseTable<TDTaskTypeTable, TDTaskType, int>
{
	protected override string tableName => "task_type";

	protected override string fingerprint => "b99364a8a50cadf5d9936b7be84a175e";

	protected override void ClearExtend()
	{
	}

	protected override TDTaskType OnGenData(TDTaskType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(19)
		{
			{ "id", 0 },
			{ "order", 1 },
			{ "name", 2 },
			{ "show", 3 },
			{ "icon", 4 },
			{ "taskIcon", 5 },
			{ "color", 6 },
			{ "detailcolor", 7 },
			{ "unlockCondition", 8 },
			{ "mapIcon", 9 },
			{ "optionalMapIcon", 10 },
			{ "mapIconBg", 11 },
			{ "optionalmapIconBg", 12 },
			{ "pendingmapIcon", 13 },
			{ "pendingmapIconBg", 14 },
			{ "optionalmainCityIcon", 15 },
			{ "interactiveIcon", 16 },
			{ "englishName", 17 },
			{ "taskType", 18 }
		};
	}
}
