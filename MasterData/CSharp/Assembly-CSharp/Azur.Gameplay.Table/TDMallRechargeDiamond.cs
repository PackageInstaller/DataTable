using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDMallRechargeDiamond
{
	public int rowOffset;

	public int purchaseSdkID => TDBaseTable<TDMallRechargeDiamondTable, TDMallRechargeDiamond, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString goodsName => Singleton<TableMgr>.Instance.GetLangStr("mall_recharge_diamond", TDBaseTable<TDMallRechargeDiamondTable, TDMallRechargeDiamond, int>.GetInstance().GetVString(rowOffset, 1));

	public int rechargeDiamondNum => TDBaseTable<TDMallRechargeDiamondTable, TDMallRechargeDiamond, int>.GetInstance().GetInt(rowOffset, 2);

	public int firstRechargeBonus => TDBaseTable<TDMallRechargeDiamondTable, TDMallRechargeDiamond, int>.GetInstance().GetInt(rowOffset, 3);

	public int rechargeBonus => TDBaseTable<TDMallRechargeDiamondTable, TDMallRechargeDiamond, int>.GetInstance().GetInt(rowOffset, 4);

	public int order => TDBaseTable<TDMallRechargeDiamondTable, TDMallRechargeDiamond, int>.GetInstance().GetInt(rowOffset, 5);

	public List<string> firstspecialTips => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDMallRechargeDiamondTable, TDMallRechargeDiamond, int>.GetInstance().GetVString(rowOffset, 6));

	public List<string> specialTips => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDMallRechargeDiamondTable, TDMallRechargeDiamond, int>.GetInstance().GetVString(rowOffset, 7));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDMallRechargeDiamondTable, TDMallRechargeDiamond, int>.GetInstance().GetVString(rowOffset, 8));

	public string[] iconSpine => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDMallRechargeDiamondTable, TDMallRechargeDiamond, int>.GetInstance().GetVString(rowOffset, 9));

	public string hoverAudio => TDBaseTable<TDMallRechargeDiamondTable, TDMallRechargeDiamond, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString hoverAudioVStr => TDBaseTable<TDMallRechargeDiamondTable, TDMallRechargeDiamond, int>.GetInstance().GetVString(rowOffset, 10);

	public int rarity => TDBaseTable<TDMallRechargeDiamondTable, TDMallRechargeDiamond, int>.GetInstance().GetInt(rowOffset, 11);

	public List<int> resetTimeStamp => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDMallRechargeDiamondTable, TDMallRechargeDiamond, int>.GetInstance().GetVString(rowOffset, 12));

	public string _note => TDBaseTable<TDMallRechargeDiamondTable, TDMallRechargeDiamond, int>.GetInstance().GetVString(rowOffset, 13).value;

	public VString _noteVStr => TDBaseTable<TDMallRechargeDiamondTable, TDMallRechargeDiamond, int>.GetInstance().GetVString(rowOffset, 13);

	public static bool operator ==(TDMallRechargeDiamond left, TDMallRechargeDiamond right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDMallRechargeDiamond left, TDMallRechargeDiamond right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDMallRechargeDiamond? left, TDMallRechargeDiamond? right)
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

	public static bool operator !=(TDMallRechargeDiamond? left, TDMallRechargeDiamond? right)
	{
		return !(left == right);
	}
}
