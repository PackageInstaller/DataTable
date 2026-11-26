using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCulShop
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsCulShopTable, TDGameEventsCulShop, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_shop", TDBaseTable<TDGameEventsCulShopTable, TDGameEventsCulShop, int>.GetInstance().GetVString(rowOffset, 1));

	public List<LangString> desc => Singleton<TableMgr>.Instance.GetListLangStr("game_events_cul_shop", TDBaseTable<TDGameEventsCulShopTable, TDGameEventsCulShop, int>.GetInstance().GetVString(rowOffset, 2));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsCulShopTable, TDGameEventsCulShop, int>.GetInstance().GetVString(rowOffset, 3));

	public string[] typeicon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsCulShopTable, TDGameEventsCulShop, int>.GetInstance().GetVString(rowOffset, 4));

	public int systemId => TDBaseTable<TDGameEventsCulShopTable, TDGameEventsCulShop, int>.GetInstance().GetInt(rowOffset, 5);

	public List<int> staringId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulShopTable, TDGameEventsCulShop, int>.GetInstance().GetVString(rowOffset, 6));

	public int type => TDBaseTable<TDGameEventsCulShopTable, TDGameEventsCulShop, int>.GetInstance().GetInt(rowOffset, 7);

	public int order => TDBaseTable<TDGameEventsCulShopTable, TDGameEventsCulShop, int>.GetInstance().GetInt(rowOffset, 8);

	public int goodstype => TDBaseTable<TDGameEventsCulShopTable, TDGameEventsCulShop, int>.GetInstance().GetInt(rowOffset, 9);

	public int cost => TDBaseTable<TDGameEventsCulShopTable, TDGameEventsCulShop, int>.GetInstance().GetInt(rowOffset, 10);

	public Dictionary<int, int> debt => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDGameEventsCulShopTable, TDGameEventsCulShop, int>.GetInstance().GetVString(rowOffset, 11));

	public int latesttime => TDBaseTable<TDGameEventsCulShopTable, TDGameEventsCulShop, int>.GetInstance().GetInt(rowOffset, 12);

	public int duration => TDBaseTable<TDGameEventsCulShopTable, TDGameEventsCulShop, int>.GetInstance().GetInt(rowOffset, 13);

	public static bool operator ==(TDGameEventsCulShop left, TDGameEventsCulShop right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulShop left, TDGameEventsCulShop right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulShop? left, TDGameEventsCulShop? right)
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

	public static bool operator !=(TDGameEventsCulShop? left, TDGameEventsCulShop? right)
	{
		return !(left == right);
	}
}
