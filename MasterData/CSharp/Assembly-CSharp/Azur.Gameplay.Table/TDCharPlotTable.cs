using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCharPlotTable : TDBaseTable<TDCharPlotTable, TDCharPlot, int>
{
	protected override string tableName => "char_plot";

	protected override string fingerprint => "94c6d24383498a9fac5bbb77fd04bb18";

	protected override TDCharPlot OnGenData(TDCharPlot data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(12)
		{
			{ "id", 0 },
			{ "heroId", 1 },
			{ "name", 2 },
			{ "order", 3 },
			{ "exId", 4 },
			{ "englishNum", 5 },
			{ "title", 6 },
			{ "text", 7 },
			{ "pic", 8 },
			{ "taskId", 9 },
			{ "unlockCondition", 10 },
			{ "unlockConditionText", 11 }
		};
	}
}
