using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDDungeonTeamsettlementAction
{
	public int rowOffset;

	public int id => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("dungeon_teamsettlement_action", TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 1));

	public string englishName => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString englishNameVStr => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 2);

	public int isCollect => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetInt(rowOffset, 3);

	public int favor => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetInt(rowOffset, 4);

	public int rarity => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetInt(rowOffset, 5);

	public int groups => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetInt(rowOffset, 6);

	public int cost => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetInt(rowOffset, 7);

	public int position => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetInt(rowOffset, 8);

	public List<int> battleTag => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 9));

	public int element => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetInt(rowOffset, 10);

	public int subElement => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetInt(rowOffset, 11);

	public List<int> kiboId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 12));

	public int unitId => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetInt(rowOffset, 13);

	public string voice => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 14).value;

	public VString voiceVStr => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 14);

	public string uiCharging => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 15).value;

	public VString uiChargingVStr => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 15);

	public int uiChargingParam => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetInt(rowOffset, 16);

	public int attackSkill => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetInt(rowOffset, 17);

	public int levelUpType => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetInt(rowOffset, 18);

	public Dictionary<int, int> skillList => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 19));

	public Dictionary<int, int> aerialSkillList => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 20));

	public List<int> passiveSkillList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 21));

	public List<int> homeSkillList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 22));

	public List<int> backupSkillList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 23));

	public List<List<string>> skillBytesPath => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 24));

	public LangString lifeskillDesc => Singleton<TableMgr>.Instance.GetLangStr("dungeon_teamsettlement_action", TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 25));

	public int weaponType => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetInt(rowOffset, 26);

	public int weaponDefault => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetInt(rowOffset, 27);

	public List<int> skillSystem => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 28));

	public LangString dec => Singleton<TableMgr>.Instance.GetLangStr("dungeon_teamsettlement_action", TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 29));

	public int propertyId => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetInt(rowOffset, 30);

	public int leaveBehaviorId => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetInt(rowOffset, 31);

	public int isUsable => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetInt(rowOffset, 32);

	public List<int> mainElementld => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 33));

	public int collisionType => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetInt(rowOffset, 34);

	public List<float> swimParam => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 35));

	public string nestCoopTeam => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 36).value;

	public VString nestCoopTeamVStr => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 36);

	public string nestCoopTeamAction => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 37).value;

	public VString nestCoopTeamActionVStr => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 37);

	public string partyMain => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 38).value;

	public VString partyMainVStr => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 38);

	public string partyMainAction => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 39).value;

	public VString partyMainActionVStr => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 39);

	public string[] kiboDuelAvatar => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 40));

	public string kiboDuelInfo => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 41).value;

	public VString kiboDuelInfoVStr => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 41);

	public string kiboDuelEnemyInfo => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 42).value;

	public VString kiboDuelEnemyInfoVStr => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 42);

	public string kiboDuelFormation => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 43).value;

	public VString kiboDuelFormationVStr => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 43);

	public string giftLookat => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 44).value;

	public VString giftLookatVStr => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 44);

	public string giftInfo => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 45).value;

	public VString giftInfoVStr => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 45);

	public string giftAction => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 46).value;

	public VString giftActionVStr => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 46);

	public int fishAction => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetInt(rowOffset, 47);

	public List<float> cutStoneParam => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 48));

	public List<float> cutTreeParam => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 49));

	public string playercard_dress => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 50).value;

	public VString playercard_dressVStr => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 50);

	public float enterSkillOffset => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetFloat(rowOffset, 51);

	public string commonAction => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 52).value;

	public VString commonActionVStr => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 52);

	public string mvpAction => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 53).value;

	public VString mvpActionVStr => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 53);

	public string camPre => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 54).value;

	public VString camPreVStr => TDBaseTable<TDDungeonTeamsettlementActionTable, TDDungeonTeamsettlementAction, int>.GetInstance().GetVString(rowOffset, 54);

	public static bool operator ==(TDDungeonTeamsettlementAction left, TDDungeonTeamsettlementAction right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonTeamsettlementAction left, TDDungeonTeamsettlementAction right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonTeamsettlementAction? left, TDDungeonTeamsettlementAction? right)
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

	public static bool operator !=(TDDungeonTeamsettlementAction? left, TDDungeonTeamsettlementAction? right)
	{
		return !(left == right);
	}
}
