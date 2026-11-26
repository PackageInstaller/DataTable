using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDMallShopGroup
{
	public int rowOffset;

	public int shopGroupId => TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString shopGroupName => Singleton<TableMgr>.Instance.GetLangStr("mall_shop_group", TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetInstance().GetVString(rowOffset, 1));

	public int point => TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetInstance().GetInt(rowOffset, 2);

	public int order => TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetInstance().GetInt(rowOffset, 3);

	public List<int> shopList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetInstance().GetVString(rowOffset, 4));

	public List<List<int>> unlockCondition => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetInstance().GetVString(rowOffset, 5));

	public bool isMall => TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetInstance().GetBool(rowOffset, 6);

	public int shopType => TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetInstance().GetInt(rowOffset, 7);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetInstance().GetVString(rowOffset, 8));

	public bool showSubTab => TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetInstance().GetBool(rowOffset, 9);

	public string _note => TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString _noteVStr => TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetInstance().GetVString(rowOffset, 10);

	public static bool operator ==(TDMallShopGroup left, TDMallShopGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDMallShopGroup left, TDMallShopGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDMallShopGroup? left, TDMallShopGroup? right)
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

	public static bool operator !=(TDMallShopGroup? left, TDMallShopGroup? right)
	{
		return !(left == right);
	}
}
