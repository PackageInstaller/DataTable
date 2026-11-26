using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDProductsMultiQuality
{
	public int rowOffset;

	public int id => TDBaseTable<TDProductsMultiQualityTable, TDProductsMultiQuality, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("products_multi_quality", TDBaseTable<TDProductsMultiQualityTable, TDProductsMultiQuality, int>.GetInstance().GetVString(rowOffset, 1));

	public List<List<int>> calculateNeedMaterial => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDProductsMultiQualityTable, TDProductsMultiQuality, int>.GetInstance().GetVString(rowOffset, 2));

	public List<List<int>> uncalculateNeedMaterial => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDProductsMultiQualityTable, TDProductsMultiQuality, int>.GetInstance().GetVString(rowOffset, 3));

	public List<List<int>> productId => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDProductsMultiQualityTable, TDProductsMultiQuality, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDProductsMultiQuality left, TDProductsMultiQuality right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDProductsMultiQuality left, TDProductsMultiQuality right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDProductsMultiQuality? left, TDProductsMultiQuality? right)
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

	public static bool operator !=(TDProductsMultiQuality? left, TDProductsMultiQuality? right)
	{
		return !(left == right);
	}
}
