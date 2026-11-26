using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDNpcGroupAciton
{
	public int rowOffset;

	public int id => TDBaseTable<TDNpcGroupAcitonTable, TDNpcGroupAciton, int>.GetInstance().GetInt(rowOffset, 0);

	public int performType => TDBaseTable<TDNpcGroupAcitonTable, TDNpcGroupAciton, int>.GetInstance().GetInt(rowOffset, 1);

	public List<float> npcList => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDNpcGroupAcitonTable, TDNpcGroupAciton, int>.GetInstance().GetVString(rowOffset, 2));

	public string paramList => TDBaseTable<TDNpcGroupAcitonTable, TDNpcGroupAciton, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString paramListVStr => TDBaseTable<TDNpcGroupAcitonTable, TDNpcGroupAciton, int>.GetInstance().GetVString(rowOffset, 3);

	public static bool operator ==(TDNpcGroupAciton left, TDNpcGroupAciton right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDNpcGroupAciton left, TDNpcGroupAciton right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDNpcGroupAciton? left, TDNpcGroupAciton? right)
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

	public static bool operator !=(TDNpcGroupAciton? left, TDNpcGroupAciton? right)
	{
		return !(left == right);
	}
}
