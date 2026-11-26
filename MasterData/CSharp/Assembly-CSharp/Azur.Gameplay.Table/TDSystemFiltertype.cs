using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDSystemFiltertype
{
	public int rowOffset;

	public int id => TDBaseTable<TDSystemFiltertypeTable, TDSystemFiltertype, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString filterTypeName => Singleton<TableMgr>.Instance.GetLangStr("system_filtertype", TDBaseTable<TDSystemFiltertypeTable, TDSystemFiltertype, int>.GetInstance().GetVString(rowOffset, 1));

	public string filterTable => TDBaseTable<TDSystemFiltertypeTable, TDSystemFiltertype, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString filterTableVStr => TDBaseTable<TDSystemFiltertypeTable, TDSystemFiltertype, int>.GetInstance().GetVString(rowOffset, 2);

	public string filterKey => TDBaseTable<TDSystemFiltertypeTable, TDSystemFiltertype, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString filterKeyVStr => TDBaseTable<TDSystemFiltertypeTable, TDSystemFiltertype, int>.GetInstance().GetVString(rowOffset, 3);

	public string filterName => TDBaseTable<TDSystemFiltertypeTable, TDSystemFiltertype, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString filterNameVStr => TDBaseTable<TDSystemFiltertypeTable, TDSystemFiltertype, int>.GetInstance().GetVString(rowOffset, 4);

	public List<int> filterContent => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDSystemFiltertypeTable, TDSystemFiltertype, int>.GetInstance().GetVString(rowOffset, 5));

	public string iconDisplay => TDBaseTable<TDSystemFiltertypeTable, TDSystemFiltertype, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString iconDisplayVStr => TDBaseTable<TDSystemFiltertypeTable, TDSystemFiltertype, int>.GetInstance().GetVString(rowOffset, 6);

	public int maskType => TDBaseTable<TDSystemFiltertypeTable, TDSystemFiltertype, int>.GetInstance().GetInt(rowOffset, 7);

	public static bool operator ==(TDSystemFiltertype left, TDSystemFiltertype right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSystemFiltertype left, TDSystemFiltertype right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSystemFiltertype? left, TDSystemFiltertype? right)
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

	public static bool operator !=(TDSystemFiltertype? left, TDSystemFiltertype? right)
	{
		return !(left == right);
	}
}
