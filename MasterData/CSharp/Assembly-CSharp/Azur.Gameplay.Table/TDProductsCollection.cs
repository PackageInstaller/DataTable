using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDProductsCollection
{
	public int rowOffset;

	public int id => TDBaseTable<TDProductsCollectionTable, TDProductsCollection, int>.GetInstance().GetInt(rowOffset, 0);

	public string dropShow => TDBaseTable<TDProductsCollectionTable, TDProductsCollection, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString dropShowVStr => TDBaseTable<TDProductsCollectionTable, TDProductsCollection, int>.GetInstance().GetVString(rowOffset, 1);

	public int dropUnlockLevelShow => TDBaseTable<TDProductsCollectionTable, TDProductsCollection, int>.GetInstance().GetInt(rowOffset, 2);

	public int homeDropId => TDBaseTable<TDProductsCollectionTable, TDProductsCollection, int>.GetInstance().GetInt(rowOffset, 3);

	public int dropType => TDBaseTable<TDProductsCollectionTable, TDProductsCollection, int>.GetInstance().GetInt(rowOffset, 4);

	public int rareDropTime => TDBaseTable<TDProductsCollectionTable, TDProductsCollection, int>.GetInstance().GetInt(rowOffset, 5);

	public int satietyScore => TDBaseTable<TDProductsCollectionTable, TDProductsCollection, int>.GetInstance().GetInt(rowOffset, 6);

	public List<int> technologyExp => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDProductsCollectionTable, TDProductsCollection, int>.GetInstance().GetVString(rowOffset, 7));

	public static bool operator ==(TDProductsCollection left, TDProductsCollection right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDProductsCollection left, TDProductsCollection right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDProductsCollection? left, TDProductsCollection? right)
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

	public static bool operator !=(TDProductsCollection? left, TDProductsCollection? right)
	{
		return !(left == right);
	}
}
