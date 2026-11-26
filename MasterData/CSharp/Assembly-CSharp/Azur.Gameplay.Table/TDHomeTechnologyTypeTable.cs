using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeTechnologyTypeTable : TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>
{
	protected override string tableName => "home_technology_type";

	protected override string fingerprint => "aaeefdb878412705bd962babb07125db";

	protected override TDHomeTechnologyType OnGenData(TDHomeTechnologyType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(16)
		{
			{ "categroy", 0 },
			{ "technologyName", 1 },
			{ "english", 2 },
			{ "expUpperLimit", 3 },
			{ "expEfficiency", 4 },
			{ "technologyCurrencyId", 5 },
			{ "technologyCurrencyPageIcon", 6 },
			{ "technologyIcon", 7 },
			{ "typeBg", 8 },
			{ "nameBgColor", 9 },
			{ "lvBgColor", 10 },
			{ "iconBg", 11 },
			{ "lineColor", 12 },
			{ "tabBgColor", 13 },
			{ "studySuccessBg", 14 },
			{ "technologyExpBarIcon", 15 }
		};
	}
}
