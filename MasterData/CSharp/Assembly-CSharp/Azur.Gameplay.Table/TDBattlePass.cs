using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDBattlePass
{
	public int rowOffset;

	public int id => TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString commonName => Singleton<TableMgr>.Instance.GetLangStr("battle_pass", TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString advancedName => Singleton<TableMgr>.Instance.GetLangStr("battle_pass", TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetVString(rowOffset, 2));

	public string advancedRewardShow => TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString advancedRewardShowVStr => TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetVString(rowOffset, 3);

	public LangString luxuryName => Singleton<TableMgr>.Instance.GetLangStr("battle_pass", TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetVString(rowOffset, 4));

	public LangString luxuryDesc => Singleton<TableMgr>.Instance.GetLangStr("battle_pass", TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetVString(rowOffset, 5));

	public string advancedReward => TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString advancedRewardVStr => TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetVString(rowOffset, 6);

	public string luxuryReward => TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString luxuryRewardVStr => TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetVString(rowOffset, 7);

	public string importantReward => TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString importantRewardVStr => TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetVString(rowOffset, 8);

	public int luxuryLevelReward => TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetInt(rowOffset, 9);

	public string startTime => TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString startTimeVStr => TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetVString(rowOffset, 10);

	public string endTime => TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetVString(rowOffset, 11).value;

	public VString endTimeVStr => TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetVString(rowOffset, 11);

	public int rewardId => TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetInt(rowOffset, 12);

	public int taskIdDay => TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetInt(rowOffset, 13);

	public int taskIdWeek => TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetInt(rowOffset, 14);

	public int taskIdForever => TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetInt(rowOffset, 15);

	public int resourceId => TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetInt(rowOffset, 16);

	public int shorttermTip => TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetInt(rowOffset, 17);

	public List<List<string>> video => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetVString(rowOffset, 18));

	public int advancedSdkId => TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetInt(rowOffset, 19);

	public int luxurySdkId => TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetInt(rowOffset, 20);

	public int upgradeSdkId => TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetInt(rowOffset, 21);

	public LangString upgradeName => Singleton<TableMgr>.Instance.GetLangStr("battle_pass", TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetVString(rowOffset, 22));

	public int emailID => TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance().GetInt(rowOffset, 23);

	public static bool operator ==(TDBattlePass left, TDBattlePass right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDBattlePass left, TDBattlePass right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDBattlePass? left, TDBattlePass? right)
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

	public static bool operator !=(TDBattlePass? left, TDBattlePass? right)
	{
		return !(left == right);
	}
}
