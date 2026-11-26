using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGuideConditionTypeTable : TDBaseTable<TDGuideConditionTypeTable, TDGuideConditionType, int>
{
	protected override string tableName => "guide_condition_type";

	protected override string fingerprint => "214fe28294c5d937ff43e3d60812e93c";

	protected override TDGuideConditionType OnGenData(TDGuideConditionType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "isMoment", 1 }
		};
	}
}
