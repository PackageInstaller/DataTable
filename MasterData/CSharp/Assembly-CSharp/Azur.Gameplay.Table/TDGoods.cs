using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGoods
{
	public int rowOffset;

	public int goodsId => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetInt(rowOffset, 0);

	public string item => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString itemVStr => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetVString(rowOffset, 1);

	public LangString goodsName => Singleton<TableMgr>.Instance.GetLangStr("goods", TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("goods", TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetVString(rowOffset, 3));

	public int autoOpen => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetInt(rowOffset, 4);

	public List<List<int>> costId => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetVString(rowOffset, 5));

	public string commonCondition => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString commonConditionVStr => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetVString(rowOffset, 6);

	public List<int> unlockParam => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetVString(rowOffset, 7));

	public List<LangString> unlockDesc => Singleton<TableMgr>.Instance.GetListLangStr("goods", TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetVString(rowOffset, 8));

	public string recommend => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString recommendVStr => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetVString(rowOffset, 9);

	public int specialPrice => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetInt(rowOffset, 10);

	public List<string> specialTips => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetVString(rowOffset, 11));

	public int order => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetInt(rowOffset, 12);

	public int refreshType => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetInt(rowOffset, 13);

	public List<int> refreshTypeParam => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetVString(rowOffset, 14));

	public int monthlyRefreshFirstSkip => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetInt(rowOffset, 15);

	public string startTime => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetVString(rowOffset, 16).value;

	public VString startTimeVStr => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetVString(rowOffset, 16);

	public string endTime => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetVString(rowOffset, 17).value;

	public VString endTimeVStr => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetVString(rowOffset, 17);

	public int duration => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetInt(rowOffset, 18);

	public int timelimit => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetInt(rowOffset, 19);

	public int launchType => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetInt(rowOffset, 20);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetVString(rowOffset, 21));

	public int rarity => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetInt(rowOffset, 22);

	public int goodsNum => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetInt(rowOffset, 23);

	public LangString limitTxt => Singleton<TableMgr>.Instance.GetLangStr("goods", TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetVString(rowOffset, 24));

	public int disappearType => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetInt(rowOffset, 25);

	public string showCondition => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetVString(rowOffset, 26).value;

	public VString showConditionVStr => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetVString(rowOffset, 26);

	public int redDots => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetInt(rowOffset, 27);

	public int shiningflashfx => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetInt(rowOffset, 28);

	public bool isDelete => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetBool(rowOffset, 29);

	public string _note => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetVString(rowOffset, 30).value;

	public VString _noteVStr => TDBaseTable<TDGoodsTable, TDGoods, int>.GetInstance().GetVString(rowOffset, 30);

	public static bool operator ==(TDGoods left, TDGoods right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGoods left, TDGoods right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGoods? left, TDGoods? right)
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

	public static bool operator !=(TDGoods? left, TDGoods? right)
	{
		return !(left == right);
	}
}
