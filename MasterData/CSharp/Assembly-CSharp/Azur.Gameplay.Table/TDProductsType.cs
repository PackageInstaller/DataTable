using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDProductsType
{
	public int rowOffset;

	public int id => TDBaseTable<TDProductsTypeTable, TDProductsType, int>.GetInstance().GetInt(rowOffset, 0);

	public string name => TDBaseTable<TDProductsTypeTable, TDProductsType, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString nameVStr => TDBaseTable<TDProductsTypeTable, TDProductsType, int>.GetInstance().GetVString(rowOffset, 1);

	public List<List<int>> listNum => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDProductsTypeTable, TDProductsType, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDProductsType left, TDProductsType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDProductsType left, TDProductsType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDProductsType? left, TDProductsType? right)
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

	public static bool operator !=(TDProductsType? left, TDProductsType? right)
	{
		return !(left == right);
	}
}
