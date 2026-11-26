using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDDetails
{
	public int rowOffset;

	public int id => TDBaseTable<TDDetailsTable, TDDetails, int>.GetInstance().GetInt(rowOffset, 0);

	public int page => TDBaseTable<TDDetailsTable, TDDetails, int>.GetInstance().GetInt(rowOffset, 1);

	public List<int> tab => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDetailsTable, TDDetails, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDDetails left, TDDetails right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDetails left, TDDetails right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDetails? left, TDDetails? right)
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

	public static bool operator !=(TDDetails? left, TDDetails? right)
	{
		return !(left == right);
	}
}
