using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDHomeResource
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeResourceTable, TDHomeResource, int>.GetInstance().GetInt(rowOffset, 0);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeResourceTable, TDHomeResource, int>.GetInstance().GetVString(rowOffset, 1));

	public List<List<int>> output => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDHomeResourceTable, TDHomeResource, int>.GetInstance().GetVString(rowOffset, 2));

	public List<List<int>> drop => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDHomeResourceTable, TDHomeResource, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDHomeResource left, TDHomeResource right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeResource left, TDHomeResource right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeResource? left, TDHomeResource? right)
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

	public static bool operator !=(TDHomeResource? left, TDHomeResource? right)
	{
		return !(left == right);
	}
}
