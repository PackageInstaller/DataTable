using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDMallShop
{
	public int rowOffset;

	public int shopId => TDBaseTable<TDMallShopTable, TDMallShop, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString shopName => Singleton<TableMgr>.Instance.GetLangStr("mall_shop", TDBaseTable<TDMallShopTable, TDMallShop, int>.GetInstance().GetVString(rowOffset, 1));

	public int serverMallType => TDBaseTable<TDMallShopTable, TDMallShop, int>.GetInstance().GetInt(rowOffset, 2);

	public int systemUnLockId => TDBaseTable<TDMallShopTable, TDMallShop, int>.GetInstance().GetInt(rowOffset, 3);

	public int gmBlockType => TDBaseTable<TDMallShopTable, TDMallShop, int>.GetInstance().GetInt(rowOffset, 4);

	public int groupId => TDBaseTable<TDMallShopTable, TDMallShop, int>.GetInstance().GetInt(rowOffset, 5);

	public int order => TDBaseTable<TDMallShopTable, TDMallShop, int>.GetInstance().GetInt(rowOffset, 6);

	public List<List<int>> unlockCondition => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDMallShopTable, TDMallShop, int>.GetInstance().GetVString(rowOffset, 7));

	public int refreshType => TDBaseTable<TDMallShopTable, TDMallShop, int>.GetInstance().GetInt(rowOffset, 8);

	public List<int> refreshTypeParam => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDMallShopTable, TDMallShop, int>.GetInstance().GetVString(rowOffset, 9));

	public int timelimit => TDBaseTable<TDMallShopTable, TDMallShop, int>.GetInstance().GetInt(rowOffset, 10);

	public List<int> goodsList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDMallShopTable, TDMallShop, int>.GetInstance().GetVString(rowOffset, 11));

	public List<int> goodsListPurchase => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDMallShopTable, TDMallShop, int>.GetInstance().GetVString(rowOffset, 12));

	public string param => TDBaseTable<TDMallShopTable, TDMallShop, int>.GetInstance().GetVString(rowOffset, 13).value;

	public VString paramVStr => TDBaseTable<TDMallShopTable, TDMallShop, int>.GetInstance().GetVString(rowOffset, 13);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDMallShopTable, TDMallShop, int>.GetInstance().GetVString(rowOffset, 14));

	public List<int> resourceBar => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDMallShopTable, TDMallShop, int>.GetInstance().GetVString(rowOffset, 15));

	public string[] modulePath => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDMallShopTable, TDMallShop, int>.GetInstance().GetVString(rowOffset, 16));

	public int moduleType => TDBaseTable<TDMallShopTable, TDMallShop, int>.GetInstance().GetInt(rowOffset, 17);

	public int tabShowCtrl => TDBaseTable<TDMallShopTable, TDMallShop, int>.GetInstance().GetInt(rowOffset, 18);

	public int fashionType => TDBaseTable<TDMallShopTable, TDMallShop, int>.GetInstance().GetInt(rowOffset, 19);

	public string _note => TDBaseTable<TDMallShopTable, TDMallShop, int>.GetInstance().GetVString(rowOffset, 20).value;

	public VString _noteVStr => TDBaseTable<TDMallShopTable, TDMallShop, int>.GetInstance().GetVString(rowOffset, 20);

	public static bool operator ==(TDMallShop left, TDMallShop right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDMallShop left, TDMallShop right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDMallShop? left, TDMallShop? right)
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

	public static bool operator !=(TDMallShop? left, TDMallShop? right)
	{
		return !(left == right);
	}
}
