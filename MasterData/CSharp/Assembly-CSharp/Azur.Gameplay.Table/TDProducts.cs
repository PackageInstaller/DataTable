using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDProducts
{
	public int rowOffset;

	public int id => TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString rewardDesc => Singleton<TableMgr>.Instance.GetLangStr("products", TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetVString(rowOffset, 1));

	public string rewardId => TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString rewardIdVStr => TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetVString(rowOffset, 2);

	public int type => TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetInt(rowOffset, 3);

	public List<int> group => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetVString(rowOffset, 4));

	public bool isQuickProduct => TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetBool(rowOffset, 5);

	public int maxLimit => TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetInt(rowOffset, 6);

	public string unlockCondition => TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString unlockConditionVStr => TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetVString(rowOffset, 7);

	public string material => TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString materialVStr => TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetVString(rowOffset, 8);

	public List<int> materialSelect => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetVString(rowOffset, 9));

	public int tabId => TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetInt(rowOffset, 10);

	public Dictionary<int, int> technologyExp => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetVString(rowOffset, 11));

	public int numberLimit => TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetInt(rowOffset, 12);

	public int time => TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetInt(rowOffset, 13);

	public int satietyScore => TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetInt(rowOffset, 14);

	public bool reduceSatietyScoreBefore => TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetBool(rowOffset, 15);

	public bool isNeedPet => TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetBool(rowOffset, 16);

	public int elementTypeId => TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetInt(rowOffset, 17);

	public int wishlistLimit => TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetInt(rowOffset, 18);

	public string unlockCondition_01__tishen => TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetVString(rowOffset, 19).value;

	public VString unlockCondition_01__tishenVStr => TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetVString(rowOffset, 19);

	public static bool operator ==(TDProducts left, TDProducts right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDProducts left, TDProducts right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDProducts? left, TDProducts? right)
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

	public static bool operator !=(TDProducts? left, TDProducts? right)
	{
		return !(left == right);
	}
}
