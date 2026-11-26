using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDLibrarySeries
{
	public int rowOffset;

	public int id => TDBaseTable<TDLibrarySeriesTable, TDLibrarySeries, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("library_series", TDBaseTable<TDLibrarySeriesTable, TDLibrarySeries, int>.GetInstance().GetVString(rowOffset, 1));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDLibrarySeriesTable, TDLibrarySeries, int>.GetInstance().GetVString(rowOffset, 2));

	public List<int> category => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDLibrarySeriesTable, TDLibrarySeries, int>.GetInstance().GetVString(rowOffset, 3));

	public int bg => TDBaseTable<TDLibrarySeriesTable, TDLibrarySeries, int>.GetInstance().GetInt(rowOffset, 4);

	public LangString intro => Singleton<TableMgr>.Instance.GetLangStr("library_series", TDBaseTable<TDLibrarySeriesTable, TDLibrarySeries, int>.GetInstance().GetVString(rowOffset, 5));

	public List<int> subId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDLibrarySeriesTable, TDLibrarySeries, int>.GetInstance().GetVString(rowOffset, 6));

	public static bool operator ==(TDLibrarySeries left, TDLibrarySeries right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDLibrarySeries left, TDLibrarySeries right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDLibrarySeries? left, TDLibrarySeries? right)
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

	public static bool operator !=(TDLibrarySeries? left, TDLibrarySeries? right)
	{
		return !(left == right);
	}
}
