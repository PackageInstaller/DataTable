using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPlotStartPerformanceTable : TDBaseTable<TDPlotStartPerformanceTable, TDPlotStartPerformance, int>
{
	protected override string tableName => "plot_start_performance";

	protected override string fingerprint => "df33d7550ccb0f97ce83561794c8c06b";

	protected override TDPlotStartPerformance OnGenData(TDPlotStartPerformance data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "volName", 2 },
			{ "chapterNum", 3 },
			{ "chapterName", 4 },
			{ "text", 5 },
			{ "icon", 6 }
		};
	}
}
