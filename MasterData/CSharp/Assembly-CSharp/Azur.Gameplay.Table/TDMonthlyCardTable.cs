using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDMonthlyCardTable : TDBaseTable<TDMonthlyCardTable, TDMonthlyCard, int>
{
	protected override string tableName => "monthly_card";

	protected override string fingerprint => "5d993c61f9d99308ddd3914191cc68bc";

	protected override TDMonthlyCard OnGenData(TDMonthlyCard data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(11)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "charge", 2 },
			{ "purchaseSdkID", 3 },
			{ "reward", 4 },
			{ "buff", 5 },
			{ "dailyReward", 6 },
			{ "day", 7 },
			{ "remindMail", 8 },
			{ "expireMail", 9 },
			{ "maxDay", 10 }
		};
	}
}
