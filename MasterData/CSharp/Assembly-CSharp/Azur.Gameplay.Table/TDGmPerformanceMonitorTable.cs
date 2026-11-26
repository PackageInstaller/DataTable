using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGmPerformanceMonitorTable : TDBaseTable<TDGmPerformanceMonitorTable, TDGmPerformanceMonitor, int>
{
	protected override string tableName => "gm_performance_monitor";

	protected override string fingerprint => "7dd167a8ce92372dab2d5690fcd92c33";

	protected override TDGmPerformanceMonitor OnGenData(TDGmPerformanceMonitor data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "key", 1 },
			{ "PCUltra", 2 },
			{ "PCHigh", 3 },
			{ "PCMedium", 4 },
			{ "PCLow", 5 },
			{ "MobileHigh", 6 },
			{ "MobileMedium", 7 },
			{ "MobileLow", 8 }
		};
	}
}
