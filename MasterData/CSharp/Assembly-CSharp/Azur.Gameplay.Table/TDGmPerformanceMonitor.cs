using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDGmPerformanceMonitor
{
	public int rowOffset;

	public int id => TDBaseTable<TDGmPerformanceMonitorTable, TDGmPerformanceMonitor, int>.GetInstance().GetInt(rowOffset, 0);

	public string key => TDBaseTable<TDGmPerformanceMonitorTable, TDGmPerformanceMonitor, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString keyVStr => TDBaseTable<TDGmPerformanceMonitorTable, TDGmPerformanceMonitor, int>.GetInstance().GetVString(rowOffset, 1);

	public float pCUltra => TDBaseTable<TDGmPerformanceMonitorTable, TDGmPerformanceMonitor, int>.GetInstance().GetFloat(rowOffset, 2);

	public float pCHigh => TDBaseTable<TDGmPerformanceMonitorTable, TDGmPerformanceMonitor, int>.GetInstance().GetFloat(rowOffset, 3);

	public float pCMedium => TDBaseTable<TDGmPerformanceMonitorTable, TDGmPerformanceMonitor, int>.GetInstance().GetFloat(rowOffset, 4);

	public float pCLow => TDBaseTable<TDGmPerformanceMonitorTable, TDGmPerformanceMonitor, int>.GetInstance().GetFloat(rowOffset, 5);

	public float mobileHigh => TDBaseTable<TDGmPerformanceMonitorTable, TDGmPerformanceMonitor, int>.GetInstance().GetFloat(rowOffset, 6);

	public float mobileMedium => TDBaseTable<TDGmPerformanceMonitorTable, TDGmPerformanceMonitor, int>.GetInstance().GetFloat(rowOffset, 7);

	public float mobileLow => TDBaseTable<TDGmPerformanceMonitorTable, TDGmPerformanceMonitor, int>.GetInstance().GetFloat(rowOffset, 8);

	public static bool operator ==(TDGmPerformanceMonitor left, TDGmPerformanceMonitor right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGmPerformanceMonitor left, TDGmPerformanceMonitor right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGmPerformanceMonitor? left, TDGmPerformanceMonitor? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDGmPerformanceMonitor? left, TDGmPerformanceMonitor? right)
	{
		return !(left == right);
	}
}
