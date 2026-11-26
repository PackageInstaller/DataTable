using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDShopPtMaingoods
{
	public int rowOffset;

	public int showId => TDBaseTable<TDShopPtMaingoodsTable, TDShopPtMaingoods, int>.GetInstance().GetInt(rowOffset, 0);

	public int shopGroupId => TDBaseTable<TDShopPtMaingoodsTable, TDShopPtMaingoods, int>.GetInstance().GetInt(rowOffset, 1);

	public int goodsId => TDBaseTable<TDShopPtMaingoodsTable, TDShopPtMaingoods, int>.GetInstance().GetInt(rowOffset, 2);

	public int shopId => TDBaseTable<TDShopPtMaingoodsTable, TDShopPtMaingoods, int>.GetInstance().GetInt(rowOffset, 3);

	public string mainGoodspic => TDBaseTable<TDShopPtMaingoodsTable, TDShopPtMaingoods, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString mainGoodspicVStr => TDBaseTable<TDShopPtMaingoodsTable, TDShopPtMaingoods, int>.GetInstance().GetVString(rowOffset, 4);

	public int mainGoodstype => TDBaseTable<TDShopPtMaingoodsTable, TDShopPtMaingoods, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDShopPtMaingoods left, TDShopPtMaingoods right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDShopPtMaingoods left, TDShopPtMaingoods right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDShopPtMaingoods? left, TDShopPtMaingoods? right)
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

	public static bool operator !=(TDShopPtMaingoods? left, TDShopPtMaingoods? right)
	{
		return !(left == right);
	}
}
