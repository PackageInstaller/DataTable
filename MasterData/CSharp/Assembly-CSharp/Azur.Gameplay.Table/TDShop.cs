using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDShop
{
	public int rowOffset;

	public int shopId => TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString shopName => Singleton<TableMgr>.Instance.GetLangStr("shop", TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetVString(rowOffset, 1));

	public int serverMallType => TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetInt(rowOffset, 2);

	public int groupId => TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetInt(rowOffset, 3);

	public int order => TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetInt(rowOffset, 4);

	public int systemUnLockId => TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetInt(rowOffset, 5);

	public string unlockCondition => TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString unlockConditionVStr => TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetVString(rowOffset, 6);

	public LangString unlockConditionDesc => Singleton<TableMgr>.Instance.GetLangStr("shop", TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetVString(rowOffset, 7));

	public int refreshType => TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetInt(rowOffset, 8);

	public List<int> refreshTypeParam => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetVString(rowOffset, 9));

	public string startTime => TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString startTimeVStr => TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetVString(rowOffset, 10);

	public string endTime => TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetVString(rowOffset, 11).value;

	public VString endTimeVStr => TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetVString(rowOffset, 11);

	public int duration => TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetInt(rowOffset, 12);

	public int timelimit => TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetInt(rowOffset, 13);

	public int launchType => TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetInt(rowOffset, 14);

	public List<int> goodsList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetVString(rowOffset, 15));

	public int randomGoodsList => TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetInt(rowOffset, 16);

	public List<int> goodsListPurchase => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetVString(rowOffset, 17));

	public string param => TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetVString(rowOffset, 18).value;

	public VString paramVStr => TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetVString(rowOffset, 18);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetVString(rowOffset, 19));

	public int commonTabId => TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetInt(rowOffset, 20);

	public List<int> resourceBar => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetVString(rowOffset, 21));

	public string[] modulePath => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetVString(rowOffset, 22));

	public int moduleType => TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetInt(rowOffset, 23);

	public string _note => TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetVString(rowOffset, 24).value;

	public VString _noteVStr => TDBaseTable<TDShopTable, TDShop, int>.GetInstance().GetVString(rowOffset, 24);

	public static bool operator ==(TDShop left, TDShop right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDShop left, TDShop right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDShop? left, TDShop? right)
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

	public static bool operator !=(TDShop? left, TDShop? right)
	{
		return !(left == right);
	}
}
