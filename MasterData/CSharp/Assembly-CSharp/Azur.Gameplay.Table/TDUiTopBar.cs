using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDUiTopBar
{
	public int rowOffset;

	public int id => TDBaseTable<TDUiTopBarTable, TDUiTopBar, int>.GetInstance().GetInt(rowOffset, 0);

	public string viewName => TDBaseTable<TDUiTopBarTable, TDUiTopBar, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString viewNameVStr => TDBaseTable<TDUiTopBarTable, TDUiTopBar, int>.GetInstance().GetVString(rowOffset, 1);

	public bool backButton => TDBaseTable<TDUiTopBarTable, TDUiTopBar, int>.GetInstance().GetBool(rowOffset, 2);

	public List<LangString> backTxt => Singleton<TableMgr>.Instance.GetListLangStr("ui_top_bar", TDBaseTable<TDUiTopBarTable, TDUiTopBar, int>.GetInstance().GetVString(rowOffset, 3));

	public int param => TDBaseTable<TDUiTopBarTable, TDUiTopBar, int>.GetInstance().GetInt(rowOffset, 4);

	public List<List<int>> resourceBar => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDUiTopBarTable, TDUiTopBar, int>.GetInstance().GetVString(rowOffset, 5));

	public bool navigationButton => TDBaseTable<TDUiTopBarTable, TDUiTopBar, int>.GetInstance().GetBool(rowOffset, 6);

	public bool helpButton => TDBaseTable<TDUiTopBarTable, TDUiTopBar, int>.GetInstance().GetBool(rowOffset, 7);

	public int introductionGroupId => TDBaseTable<TDUiTopBarTable, TDUiTopBar, int>.GetInstance().GetInt(rowOffset, 8);

	public int titleBarColorStyle => TDBaseTable<TDUiTopBarTable, TDUiTopBar, int>.GetInstance().GetInt(rowOffset, 9);

	public string icon => TDBaseTable<TDUiTopBarTable, TDUiTopBar, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString iconVStr => TDBaseTable<TDUiTopBarTable, TDUiTopBar, int>.GetInstance().GetVString(rowOffset, 10);

	public static bool operator ==(TDUiTopBar left, TDUiTopBar right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDUiTopBar left, TDUiTopBar right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDUiTopBar? left, TDUiTopBar? right)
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

	public static bool operator !=(TDUiTopBar? left, TDUiTopBar? right)
	{
		return !(left == right);
	}
}
