using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDShopFurnitureRecommend
{
	public int rowOffset;

	public int id => TDBaseTable<TDShopFurnitureRecommendTable, TDShopFurnitureRecommend, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("shop_furniture_recommend", TDBaseTable<TDShopFurnitureRecommendTable, TDShopFurnitureRecommend, int>.GetInstance().GetVString(rowOffset, 1));

	public string startTime => TDBaseTable<TDShopFurnitureRecommendTable, TDShopFurnitureRecommend, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString startTimeVStr => TDBaseTable<TDShopFurnitureRecommendTable, TDShopFurnitureRecommend, int>.GetInstance().GetVString(rowOffset, 2);

	public string endTime => TDBaseTable<TDShopFurnitureRecommendTable, TDShopFurnitureRecommend, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString endTimeVStr => TDBaseTable<TDShopFurnitureRecommendTable, TDShopFurnitureRecommend, int>.GetInstance().GetVString(rowOffset, 3);

	public int showId => TDBaseTable<TDShopFurnitureRecommendTable, TDShopFurnitureRecommend, int>.GetInstance().GetInt(rowOffset, 4);

	public int jumpType => TDBaseTable<TDShopFurnitureRecommendTable, TDShopFurnitureRecommend, int>.GetInstance().GetInt(rowOffset, 5);

	public int param => TDBaseTable<TDShopFurnitureRecommendTable, TDShopFurnitureRecommend, int>.GetInstance().GetInt(rowOffset, 6);

	public string[] pic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDShopFurnitureRecommendTable, TDShopFurnitureRecommend, int>.GetInstance().GetVString(rowOffset, 7));

	public static bool operator ==(TDShopFurnitureRecommend left, TDShopFurnitureRecommend right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDShopFurnitureRecommend left, TDShopFurnitureRecommend right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDShopFurnitureRecommend? left, TDShopFurnitureRecommend? right)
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

	public static bool operator !=(TDShopFurnitureRecommend? left, TDShopFurnitureRecommend? right)
	{
		return !(left == right);
	}
}
