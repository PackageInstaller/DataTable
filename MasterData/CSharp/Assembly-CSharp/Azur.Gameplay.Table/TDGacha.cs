using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGacha
{
	public int rowOffset;

	public int gachaId => TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance().GetInt(rowOffset, 0);

	public int gachaType => TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString gachaName => Singleton<TableMgr>.Instance.GetLangStr("gacha", TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance().GetVString(rowOffset, 2));

	public string resourcenamekey => TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString resourcenamekeyVStr => TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance().GetVString(rowOffset, 3);

	public int timelimit => TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance().GetInt(rowOffset, 4);

	public string[] tabPic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance().GetVString(rowOffset, 5));

	public string[] bannerPic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance().GetVString(rowOffset, 6));

	public int trialActivity => TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance().GetInt(rowOffset, 7);

	public int gachaLimit => TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance().GetInt(rowOffset, 8);

	public int probList => TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance().GetInt(rowOffset, 9);

	public List<int> guaranteeId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance().GetVString(rowOffset, 10));

	public int onlyTenPull => TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance().GetInt(rowOffset, 11);

	public int tenPullDiscount => TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance().GetInt(rowOffset, 12);

	public List<string> specialRule => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance().GetVString(rowOffset, 13));

	public int stepId => TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance().GetInt(rowOffset, 14);

	public int upReward => TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance().GetInt(rowOffset, 15);

	public int selfChoose => TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance().GetInt(rowOffset, 16);

	public int selfChooseLoop => TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance().GetInt(rowOffset, 17);

	public List<List<int>> selfChooseRewardlist => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance().GetVString(rowOffset, 18));

	public List<List<int>> selfChooseuplist => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance().GetVString(rowOffset, 19));

	public int selfChooseEntry => TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance().GetInt(rowOffset, 20);

	public List<int> paygoodsid => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGachaTable, TDGacha, int>.GetInstance().GetVString(rowOffset, 21));

	public static bool operator ==(TDGacha left, TDGacha right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGacha left, TDGacha right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGacha? left, TDGacha? right)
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

	public static bool operator !=(TDGacha? left, TDGacha? right)
	{
		return !(left == right);
	}
}
