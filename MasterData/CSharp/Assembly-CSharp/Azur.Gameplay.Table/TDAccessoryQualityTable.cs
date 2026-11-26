using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAccessoryQualityTable : TDBaseTable<TDAccessoryQualityTable, TDAccessoryQuality, int>
{
	protected override string tableName => "accessory_quality";

	protected override string fingerprint => "f45830cfff45cbcb31e6fcdf1d0ed8da";

	protected override TDAccessoryQuality OnGenData(TDAccessoryQuality data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "value", 2 }
		};
	}
}
