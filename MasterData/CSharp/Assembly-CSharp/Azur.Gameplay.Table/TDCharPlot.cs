using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDCharPlot
{
	public int rowOffset;

	public int id => TDBaseTable<TDCharPlotTable, TDCharPlot, int>.GetInstance().GetInt(rowOffset, 0);

	public int heroId => TDBaseTable<TDCharPlotTable, TDCharPlot, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("char_plot", TDBaseTable<TDCharPlotTable, TDCharPlot, int>.GetInstance().GetVString(rowOffset, 2));

	public int order => TDBaseTable<TDCharPlotTable, TDCharPlot, int>.GetInstance().GetInt(rowOffset, 3);

	public int exId => TDBaseTable<TDCharPlotTable, TDCharPlot, int>.GetInstance().GetInt(rowOffset, 4);

	public string englishNum => TDBaseTable<TDCharPlotTable, TDCharPlot, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString englishNumVStr => TDBaseTable<TDCharPlotTable, TDCharPlot, int>.GetInstance().GetVString(rowOffset, 5);

	public LangString title => Singleton<TableMgr>.Instance.GetLangStr("char_plot", TDBaseTable<TDCharPlotTable, TDCharPlot, int>.GetInstance().GetVString(rowOffset, 6));

	public LangString text => Singleton<TableMgr>.Instance.GetLangStr("char_plot", TDBaseTable<TDCharPlotTable, TDCharPlot, int>.GetInstance().GetVString(rowOffset, 7));

	public string[] pic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDCharPlotTable, TDCharPlot, int>.GetInstance().GetVString(rowOffset, 8));

	public int taskId => TDBaseTable<TDCharPlotTable, TDCharPlot, int>.GetInstance().GetInt(rowOffset, 9);

	public string unlockCondition => TDBaseTable<TDCharPlotTable, TDCharPlot, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString unlockConditionVStr => TDBaseTable<TDCharPlotTable, TDCharPlot, int>.GetInstance().GetVString(rowOffset, 10);

	public List<LangString> unlockConditionText => Singleton<TableMgr>.Instance.GetListLangStr("char_plot", TDBaseTable<TDCharPlotTable, TDCharPlot, int>.GetInstance().GetVString(rowOffset, 11));

	public static bool operator ==(TDCharPlot left, TDCharPlot right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCharPlot left, TDCharPlot right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCharPlot? left, TDCharPlot? right)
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

	public static bool operator !=(TDCharPlot? left, TDCharPlot? right)
	{
		return !(left == right);
	}
}
