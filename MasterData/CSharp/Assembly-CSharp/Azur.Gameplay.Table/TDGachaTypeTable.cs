using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGachaTypeTable : TDBaseTable<TDGachaTypeTable, TDGachaType, int>
{
	protected override string tableName => "gacha_type";

	protected override string fingerprint => "8e9905ad4251129dda1105e14732e8b5";

	protected override TDGachaType OnGenData(TDGachaType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "costItem", 2 },
			{ "order", 3 },
			{ "mark", 4 },
			{ "resourceBar", 5 },
			{ "showtime", 6 }
		};
	}
}
