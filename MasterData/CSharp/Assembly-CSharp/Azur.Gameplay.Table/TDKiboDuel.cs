using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDKiboDuel
{
	public int rowOffset;

	public int id => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetInt(rowOffset, 0);

	public int dungeonId => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetInt(rowOffset, 1);

	public int duelMode => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetInt(rowOffset, 2);

	public bool duelModeShow => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetBool(rowOffset, 3);

	public int type => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetInt(rowOffset, 4);

	public int worldSpawnerId => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetInt(rowOffset, 5);

	public string[] npcIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 6));

	public string aniName => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString aniNameVStr => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 7);

	public string npcInfo => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString npcInfoVStr => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 8);

	public LangString levelName => Singleton<TableMgr>.Instance.GetLangStr("kibo_duel", TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 9));

	public LangString levelTalk => Singleton<TableMgr>.Instance.GetLangStr("kibo_duel", TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 10));

	public int areaType => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetInt(rowOffset, 11);

	public LangString areaRankLevel => Singleton<TableMgr>.Instance.GetLangStr("kibo_duel", TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 12));

	public string[] areaIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 13));

	public int areaLevel => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetInt(rowOffset, 14);

	public int recommendLevel => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetInt(rowOffset, 15);

	public int soulLinkLevel => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetInt(rowOffset, 16);

	public bool isAuto => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetBool(rowOffset, 17);

	public List<int> autoCondition => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 18));

	public bool isRechallenge => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetBool(rowOffset, 19);

	public float potentialValue => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetFloat(rowOffset, 20);

	public string firstLoot => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 21).value;

	public VString firstLootVStr => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 21);

	public string commonReward => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 22).value;

	public VString commonRewardVStr => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 22);

	public string challenge => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 23).value;

	public VString challengeVStr => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 23);

	public List<int> challengeReward => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 24));

	public string challengeRewardShow => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 25).value;

	public VString challengeRewardShowVStr => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 25);

	public List<int> task => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 26));

	public int kiboNumber => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetInt(rowOffset, 27);

	public List<string> npcSummonAction => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 28));

	public List<int> enemy => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 29));

	public int minimumKibo => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetInt(rowOffset, 30);

	public int levelType => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetInt(rowOffset, 31);

	public List<int> kiboList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 32));

	public int kiboLock => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetInt(rowOffset, 33);

	public List<int> kiboLockList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 34));

	public List<int> handList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 35));

	public int trialRole => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetInt(rowOffset, 36);

	public List<int> skillList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 37));

	public int skillNumber => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetInt(rowOffset, 38);

	public List<int> passiveSkillList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 39));

	public int passiveSkillListNumber => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetInt(rowOffset, 40);

	public string[] skillBytesPath => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 41));

	public string cost => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 42).value;

	public VString costVStr => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 42);

	public string costTime => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 43).value;

	public VString costTimeVStr => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 43);

	public Dictionary<int, int> buffTime => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 44));

	public int time => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetInt(rowOffset, 45);

	public int masterState => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetInt(rowOffset, 46);

	public List<int> summonType => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 47));

	public string[] behaviortree => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 48));

	public List<List<int>> param => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 49));

	public float playerCost => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetFloat(rowOffset, 50);

	public float npcCost => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetFloat(rowOffset, 51);

	public List<int> summoningArea => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 52));

	public string[] fsm => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 53));

	public string[] guideFsmPath => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetVString(rowOffset, 54));

	public int defaultTime => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetInt(rowOffset, 55);

	public int timePassAvailable => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetInt(rowOffset, 56);

	public int mapId => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetInt(rowOffset, 57);

	public int blueprintId => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetInt(rowOffset, 58);

	public bool recommendshow => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetBool(rowOffset, 59);

	public bool enableRelaxCam => TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().GetBool(rowOffset, 60);

	public List<List<int>> GetParam()
	{
		for (int i = 0; i < param.Count; i++)
		{
			param.get_Item(i).set_Item(4, (param.get_Item(i).get_Item(4) > 0) ? param.get_Item(i).get_Item(4) : recommendLevel);
		}
		return param;
	}

	public List<int> GetSkillList()
	{
		return skillList;
	}

	public List<List<float>> GetCostTime()
	{
		return Singleton<TableMgr>.Instance.GetListListFloat(costTimeVStr);
	}

	public Dictionary<int, float> GetCost()
	{
		return Singleton<TableMgr>.Instance.GetIntFloatDict(costVStr);
	}

	public List<int> GetSummonType()
	{
		return summonType;
	}

	public static bool operator ==(TDKiboDuel left, TDKiboDuel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDKiboDuel left, TDKiboDuel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDKiboDuel? left, TDKiboDuel? right)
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

	public static bool operator !=(TDKiboDuel? left, TDKiboDuel? right)
	{
		return !(left == right);
	}
}
