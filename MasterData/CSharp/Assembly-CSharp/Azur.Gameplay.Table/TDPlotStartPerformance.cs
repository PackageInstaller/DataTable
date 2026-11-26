using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPlotStartPerformance
{
	public int rowOffset;

	public int id => TDBaseTable<TDPlotStartPerformanceTable, TDPlotStartPerformance, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDPlotStartPerformanceTable, TDPlotStartPerformance, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString volName => Singleton<TableMgr>.Instance.GetLangStr("plot_start_performance", TDBaseTable<TDPlotStartPerformanceTable, TDPlotStartPerformance, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString chapterNum => Singleton<TableMgr>.Instance.GetLangStr("plot_start_performance", TDBaseTable<TDPlotStartPerformanceTable, TDPlotStartPerformance, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString chapterName => Singleton<TableMgr>.Instance.GetLangStr("plot_start_performance", TDBaseTable<TDPlotStartPerformanceTable, TDPlotStartPerformance, int>.GetInstance().GetVString(rowOffset, 4));

	public LangString text => Singleton<TableMgr>.Instance.GetLangStr("plot_start_performance", TDBaseTable<TDPlotStartPerformanceTable, TDPlotStartPerformance, int>.GetInstance().GetVString(rowOffset, 5));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPlotStartPerformanceTable, TDPlotStartPerformance, int>.GetInstance().GetVString(rowOffset, 6));

	public static bool operator ==(TDPlotStartPerformance left, TDPlotStartPerformance right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPlotStartPerformance left, TDPlotStartPerformance right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPlotStartPerformance? left, TDPlotStartPerformance? right)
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

	public static bool operator !=(TDPlotStartPerformance? left, TDPlotStartPerformance? right)
	{
		return !(left == right);
	}
}
