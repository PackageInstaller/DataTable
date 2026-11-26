using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDMultiteamhubPage
{
	public int rowOffset;

	public int id => TDBaseTable<TDMultiteamhubPageTable, TDMultiteamhubPage, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("multiteamhub_page", TDBaseTable<TDMultiteamhubPageTable, TDMultiteamhubPage, int>.GetInstance().GetVString(rowOffset, 1));

	public int open => TDBaseTable<TDMultiteamhubPageTable, TDMultiteamhubPage, int>.GetInstance().GetInt(rowOffset, 2);

	public int systemUnlockID => TDBaseTable<TDMultiteamhubPageTable, TDMultiteamhubPage, int>.GetInstance().GetInt(rowOffset, 3);

	public List<List<int>> resourceBar => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDMultiteamhubPageTable, TDMultiteamhubPage, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDMultiteamhubPage left, TDMultiteamhubPage right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDMultiteamhubPage left, TDMultiteamhubPage right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDMultiteamhubPage? left, TDMultiteamhubPage? right)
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

	public static bool operator !=(TDMultiteamhubPage? left, TDMultiteamhubPage? right)
	{
		return !(left == right);
	}
}
