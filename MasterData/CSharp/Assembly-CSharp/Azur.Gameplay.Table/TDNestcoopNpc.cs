using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDNestcoopNpc
{
	public int rowOffset;

	public int id => TDBaseTable<TDNestcoopNpcTable, TDNestcoopNpc, int>.GetInstance().GetInt(rowOffset, 0);

	public int heroID => TDBaseTable<TDNestcoopNpcTable, TDNestcoopNpc, int>.GetInstance().GetInt(rowOffset, 1);

	public string condition => TDBaseTable<TDNestcoopNpcTable, TDNestcoopNpc, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString conditionVStr => TDBaseTable<TDNestcoopNpcTable, TDNestcoopNpc, int>.GetInstance().GetVString(rowOffset, 2);

	public int playercard_dress_id => TDBaseTable<TDNestcoopNpcTable, TDNestcoopNpc, int>.GetInstance().GetInt(rowOffset, 3);

	public Dictionary<int, int> starlinkCardParam => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDNestcoopNpcTable, TDNestcoopNpc, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDNestcoopNpc left, TDNestcoopNpc right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDNestcoopNpc left, TDNestcoopNpc right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDNestcoopNpc? left, TDNestcoopNpc? right)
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

	public static bool operator !=(TDNestcoopNpc? left, TDNestcoopNpc? right)
	{
		return !(left == right);
	}
}
