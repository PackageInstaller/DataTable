using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDNestcoopLevel
{
	public int rowOffset;

	public int id => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetInt(rowOffset, 0);

	public int enemyID => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetInt(rowOffset, 1);

	public int starTier => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetInt(rowOffset, 2);

	public int difficulty => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetInt(rowOffset, 3);

	public int enemyLv => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetInt(rowOffset, 4);

	public int recommendLv => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetInt(rowOffset, 5);

	public int guarantee => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetInt(rowOffset, 6);

	public int kiboDuelConfig => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetInt(rowOffset, 7);

	public int environmentShow => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetInt(rowOffset, 8);

	public LangString environmentTips => Singleton<TableMgr>.Instance.GetLangStr("nestcoop_level", TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 9));

	public List<int> enemyskill => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 10));

	public List<int> show_skill => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 11));

	public List<int> show_pet_dna => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 12));

	public string[] enemyPic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 13));

	public string[] enemyBackground => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 14));

	public List<int> introKiboEmotion => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 15));

	public List<float> introCameraShift => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 16));

	public int hpPercentage => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetInt(rowOffset, 17);

	public int starLinkPowered => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetInt(rowOffset, 18);

	public int starLinkTimeLimit => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetInt(rowOffset, 19);

	public string starlinkKiboAction => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 20).value;

	public VString starlinkKiboActionVStr => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 20);

	public int starlinkKiboCamera => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetInt(rowOffset, 21);

	public int starlinkKiboEmotion => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetInt(rowOffset, 22);

	public string starlinkSuccesKiboAction => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 23).value;

	public VString starlinkSuccesKiboActionVStr => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 23);

	public string mainReward => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 24).value;

	public VString mainRewardVStr => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 24);

	public string rewardShow => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 25).value;

	public VString rewardShowVStr => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 25);

	public string rewardItem => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 26).value;

	public VString rewardItemVStr => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 26);

	public string challengeReward => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 27).value;

	public VString challengeRewardVStr => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 27);

	public string teamReward => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 28).value;

	public VString teamRewardVStr => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 28);

	public string mvpReward => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 29).value;

	public VString mvpRewardVStr => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 29);

	public string hostReward => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 30).value;

	public VString hostRewardVStr => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 30);

	public List<List<int>> kiboTower => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 31));

	public List<int> task => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 32));

	public int minimumKibo => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetInt(rowOffset, 33);

	public int levelType => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetInt(rowOffset, 34);

	public List<int> kiboList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 35));

	public int kiboLock => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetInt(rowOffset, 36);

	public List<int> kiboLockList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 37));

	public List<int> handList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 38));

	public int trialRole => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetInt(rowOffset, 39);

	public List<int> skillList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 40));

	public int skillNumber => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetInt(rowOffset, 41);

	public List<int> passiveSkillList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 42));

	public int passiveSkillListNumber => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetInt(rowOffset, 43);

	public Dictionary<int, int> cost => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 44));

	public string costTime => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 45).value;

	public VString costTimeVStr => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 45);

	public int time => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetInt(rowOffset, 46);

	public int masterState => TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetInt(rowOffset, 47);

	public List<int> summonType => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 48));

	public List<List<int>> param => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 49));

	public string[] fsm => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().GetVString(rowOffset, 50));

	public static bool operator ==(TDNestcoopLevel left, TDNestcoopLevel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDNestcoopLevel left, TDNestcoopLevel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDNestcoopLevel? left, TDNestcoopLevel? right)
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

	public static bool operator !=(TDNestcoopLevel? left, TDNestcoopLevel? right)
	{
		return !(left == right);
	}
}
