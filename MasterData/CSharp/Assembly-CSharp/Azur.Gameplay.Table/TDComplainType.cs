using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDComplainType
{
	public int rowOffset;

	public int id => TDBaseTable<TDComplainTypeTable, TDComplainType, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> reportEntryID => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDComplainTypeTable, TDComplainType, int>.GetInstance().GetVString(rowOffset, 1));

	public bool isShow => TDBaseTable<TDComplainTypeTable, TDComplainType, int>.GetInstance().GetBool(rowOffset, 2);

	public static bool operator ==(TDComplainType left, TDComplainType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDComplainType left, TDComplainType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDComplainType? left, TDComplainType? right)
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

	public static bool operator !=(TDComplainType? left, TDComplainType? right)
	{
		return !(left == right);
	}
}
