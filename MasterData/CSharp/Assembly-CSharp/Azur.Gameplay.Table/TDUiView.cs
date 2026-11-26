using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDUiView
{
	public int rowOffset;

	public int id => TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().GetInt(rowOffset, 0);

	public string viewName => TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString viewNameVStr => TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().GetVString(rowOffset, 1);

	public int panelType => TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().GetInt(rowOffset, 2);

	public int queue => TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().GetInt(rowOffset, 3);

	public int position => TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().GetInt(rowOffset, 4);

	public int flyMsgType => TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().GetInt(rowOffset, 5);

	public int priority => TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().GetInt(rowOffset, 6);

	public int replay => TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().GetInt(rowOffset, 7);

	public string checkshowfun => TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString checkshowfunVStr => TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().GetVString(rowOffset, 8);

	public int queueType => TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().GetInt(rowOffset, 9);

	public int guide => TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().GetInt(rowOffset, 10);

	public List<int> blockIgnore => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().GetVString(rowOffset, 11));

	public static bool operator ==(TDUiView left, TDUiView right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDUiView left, TDUiView right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDUiView? left, TDUiView? right)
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

	public static bool operator !=(TDUiView? left, TDUiView? right)
	{
		return !(left == right);
	}
}
