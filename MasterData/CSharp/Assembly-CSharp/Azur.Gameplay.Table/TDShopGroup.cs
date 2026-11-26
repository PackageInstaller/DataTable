using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDShopGroup
{
	public int rowOffset;

	public int shopGroupId => TDBaseTable<TDShopGroupTable, TDShopGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString shopGroupName => Singleton<TableMgr>.Instance.GetLangStr("shop_group", TDBaseTable<TDShopGroupTable, TDShopGroup, int>.GetInstance().GetVString(rowOffset, 1));

	public int point => TDBaseTable<TDShopGroupTable, TDShopGroup, int>.GetInstance().GetInt(rowOffset, 2);

	public int order => TDBaseTable<TDShopGroupTable, TDShopGroup, int>.GetInstance().GetInt(rowOffset, 3);

	public List<int> shopList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDShopGroupTable, TDShopGroup, int>.GetInstance().GetVString(rowOffset, 4));

	public List<List<int>> unlockCondition => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDShopGroupTable, TDShopGroup, int>.GetInstance().GetVString(rowOffset, 5));

	public bool isMall => TDBaseTable<TDShopGroupTable, TDShopGroup, int>.GetInstance().GetBool(rowOffset, 6);

	public int shopType => TDBaseTable<TDShopGroupTable, TDShopGroup, int>.GetInstance().GetInt(rowOffset, 7);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDShopGroupTable, TDShopGroup, int>.GetInstance().GetVString(rowOffset, 8));

	public string[] npcShopIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDShopGroupTable, TDShopGroup, int>.GetInstance().GetVString(rowOffset, 9));

	public List<float> npcParam => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDShopGroupTable, TDShopGroup, int>.GetInstance().GetVString(rowOffset, 10));

	public string _note => TDBaseTable<TDShopGroupTable, TDShopGroup, int>.GetInstance().GetVString(rowOffset, 11).value;

	public VString _noteVStr => TDBaseTable<TDShopGroupTable, TDShopGroup, int>.GetInstance().GetVString(rowOffset, 11);

	public static bool operator ==(TDShopGroup left, TDShopGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDShopGroup left, TDShopGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDShopGroup? left, TDShopGroup? right)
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

	public static bool operator !=(TDShopGroup? left, TDShopGroup? right)
	{
		return !(left == right);
	}
}
