using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDMobileVersionAdaptationTable : TDBaseTable<TDMobileVersionAdaptationTable, TDMobileVersionAdaptation, int>
{
	protected override string tableName => "mobile_version_adaptation";

	protected override string fingerprint => "7c1c21d21a9e9e30ba6f9d62d478a351";

	protected override TDMobileVersionAdaptation OnGenData(TDMobileVersionAdaptation data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "DeviceName", 1 },
			{ "Range", 2 },
			{ "Rangex", 3 }
		};
	}
}
