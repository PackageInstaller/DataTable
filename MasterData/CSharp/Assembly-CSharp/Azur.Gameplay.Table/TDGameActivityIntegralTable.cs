using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameActivityIntegralTable : TDBaseTable<TDGameActivityIntegralTable, TDGameActivityIntegral, int>
{
	protected override string tableName => "game_activity_integral";

	protected override string fingerprint => "4d53d618981ba31b95b2bece979a3672";

	protected override TDGameActivityIntegral OnGenData(TDGameActivityIntegral data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "_note", 2 },
			{ "currencyid", 3 },
			{ "daynum", 4 },
			{ "intelgralmax", 5 }
		};
	}
}
