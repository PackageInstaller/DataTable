using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDSystemSorttype
{
	public int rowOffset;

	public int id => TDBaseTable<TDSystemSorttypeTable, TDSystemSorttype, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString sortTypeName => Singleton<TableMgr>.Instance.GetLangStr("system_sorttype", TDBaseTable<TDSystemSorttypeTable, TDSystemSorttype, int>.GetInstance().GetVString(rowOffset, 1));

	public List<int> sortPara => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDSystemSorttypeTable, TDSystemSorttype, int>.GetInstance().GetVString(rowOffset, 2));

	public int isAscending => TDBaseTable<TDSystemSorttypeTable, TDSystemSorttype, int>.GetInstance().GetInt(rowOffset, 3);

	public string[] optionIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDSystemSorttypeTable, TDSystemSorttype, int>.GetInstance().GetVString(rowOffset, 4));

	public int maskType => TDBaseTable<TDSystemSorttypeTable, TDSystemSorttype, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDSystemSorttype left, TDSystemSorttype right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSystemSorttype left, TDSystemSorttype right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSystemSorttype? left, TDSystemSorttype? right)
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

	public static bool operator !=(TDSystemSorttype? left, TDSystemSorttype? right)
	{
		return !(left == right);
	}
}
