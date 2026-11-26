using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDChargeSatietyTable : TDBaseTable<TDChargeSatietyTable, TDChargeSatiety, int>
{
	protected override string tableName => "charge_satiety";

	protected override string fingerprint => "df1e5501da2f9d20b20fb8eade8ab4f8";

	protected override TDChargeSatiety OnGenData(TDChargeSatiety data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "interval", 1 },
			{ "amplitude", 2 },
			{ "worldBuffId", 3 }
		};
	}
}
