using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDMallGoods
{
	public int rowOffset;

	public int goodsId => TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetInt(rowOffset, 0);

	public string item => TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString itemVStr => TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetVString(rowOffset, 1);

	public LangString goodsName => Singleton<TableMgr>.Instance.GetLangStr("mall_goods", TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("mall_goods", TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetVString(rowOffset, 3));

	public int autoOpen => TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetInt(rowOffset, 4);

	public List<List<int>> costId => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetVString(rowOffset, 5));

	public string commonCondition => TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString commonConditionVStr => TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetVString(rowOffset, 6);

	public List<int> unlockParam => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetVString(rowOffset, 7));

	public List<LangString> unlockDesc => Singleton<TableMgr>.Instance.GetListLangStr("mall_goods", TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetVString(rowOffset, 8));

	public int specialPrice => TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetInt(rowOffset, 9);

	public List<string> specialTips => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetVString(rowOffset, 10));

	public int order => TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetInt(rowOffset, 11);

	public int refreshType => TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetInt(rowOffset, 12);

	public List<int> refreshTypeParam => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetVString(rowOffset, 13));

	public int timelimit => TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetInt(rowOffset, 14);

	public int giftType => TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetInt(rowOffset, 15);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetVString(rowOffset, 16));

	public int rarity => TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetInt(rowOffset, 17);

	public int goodsNum => TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetInt(rowOffset, 18);

	public LangString limitTxt => Singleton<TableMgr>.Instance.GetLangStr("mall_goods", TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetVString(rowOffset, 19));

	public int disappearType => TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetInt(rowOffset, 20);

	public string showCondition => TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetVString(rowOffset, 21).value;

	public VString showConditionVStr => TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetVString(rowOffset, 21);

	public int redDots => TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetInt(rowOffset, 22);

	public int shiningflashfx => TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetInt(rowOffset, 23);

	public string _note => TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetVString(rowOffset, 24).value;

	public VString _noteVStr => TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetInstance().GetVString(rowOffset, 24);

	public static bool operator ==(TDMallGoods left, TDMallGoods right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDMallGoods left, TDMallGoods right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDMallGoods? left, TDMallGoods? right)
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

	public static bool operator !=(TDMallGoods? left, TDMallGoods? right)
	{
		return !(left == right);
	}
}
