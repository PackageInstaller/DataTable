using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDMallShopHostel
{
	public int rowOffset;

	public int id => TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("mall_shop_hostel", TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString tag => Singleton<TableMgr>.Instance.GetLangStr("mall_shop_hostel", TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("mall_shop_hostel", TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetInstance().GetVString(rowOffset, 4));

	public string[] bgpic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetInstance().GetVString(rowOffset, 5));

	public string[] enterbgpic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetInstance().GetVString(rowOffset, 6));

	public int goodsId => TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetInstance().GetInt(rowOffset, 7);

	public int order => TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetInstance().GetInt(rowOffset, 8);

	public int heroId => TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetInstance().GetInt(rowOffset, 9);

	public static bool operator ==(TDMallShopHostel left, TDMallShopHostel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDMallShopHostel left, TDMallShopHostel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDMallShopHostel? left, TDMallShopHostel? right)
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

	public static bool operator !=(TDMallShopHostel? left, TDMallShopHostel? right)
	{
		return !(left == right);
	}
}
