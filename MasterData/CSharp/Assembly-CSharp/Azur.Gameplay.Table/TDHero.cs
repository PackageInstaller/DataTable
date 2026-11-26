using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHero
{
	public int rowOffset;

	public int id => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("hero", TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 1));

	public string englishName => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString englishNameVStr => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 2);

	public int isCollect => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetInt(rowOffset, 3);

	public int favor => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetInt(rowOffset, 4);

	public int rarity => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetInt(rowOffset, 5);

	public int groups => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetInt(rowOffset, 6);

	public int cost => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetInt(rowOffset, 7);

	public int position => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetInt(rowOffset, 8);

	public List<int> battleTag => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 9));

	public int element => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetInt(rowOffset, 10);

	public int subElement => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetInt(rowOffset, 11);

	public List<int> kiboId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 12));

	public int unitId => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetInt(rowOffset, 13);

	public string voice => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 14).value;

	public VString voiceVStr => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 14);

	public int bodyType => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetInt(rowOffset, 15);

	public string uiCharging => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 16).value;

	public VString uiChargingVStr => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 16);

	public int uiChargingParam => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetInt(rowOffset, 17);

	public int attackSkill => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetInt(rowOffset, 18);

	public int levelUpType => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetInt(rowOffset, 19);

	public Dictionary<int, int> skillList => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 20));

	public Dictionary<int, int> aerialSkillList => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 21));

	public List<int> passiveSkillList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 22));

	public List<int> homeSkillList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 23));

	public List<int> backupSkillList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 24));

	public List<List<string>> skillBytesPath => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 25));

	public LangString lifeskillDesc => Singleton<TableMgr>.Instance.GetLangStr("hero", TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 26));

	public int weaponType => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetInt(rowOffset, 27);

	public int weaponDefault => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetInt(rowOffset, 28);

	public List<int> skillSystem => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 29));

	public LangString dec => Singleton<TableMgr>.Instance.GetLangStr("hero", TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 30));

	public int propertyId => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetInt(rowOffset, 31);

	public int leaveBehaviorId => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetInt(rowOffset, 32);

	public int isUsable => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetInt(rowOffset, 33);

	public List<int> mainElementld => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 34));

	public int collisionType => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetInt(rowOffset, 35);

	public List<float> swimParam => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 36));

	public string nestCoopTeam => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 37).value;

	public VString nestCoopTeamVStr => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 37);

	public string nestCoopTeamAction => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 38).value;

	public VString nestCoopTeamActionVStr => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 38);

	public string partyMain => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 39).value;

	public VString partyMainVStr => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 39);

	public string partyMainAction => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 40).value;

	public VString partyMainActionVStr => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 40);

	public string[] kiboDuelAvatar => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 41));

	public string kiboDuelInfo => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 42).value;

	public VString kiboDuelInfoVStr => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 42);

	public string kiboDuelEnemyInfo => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 43).value;

	public VString kiboDuelEnemyInfoVStr => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 43);

	public string kiboDuelFormation => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 44).value;

	public VString kiboDuelFormationVStr => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 44);

	public string giftLookat => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 45).value;

	public VString giftLookatVStr => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 45);

	public string giftInfo => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 46).value;

	public VString giftInfoVStr => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 46);

	public string giftAction => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 47).value;

	public VString giftActionVStr => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 47);

	public int fishAction => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetInt(rowOffset, 48);

	public List<float> cutStoneParam => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 49));

	public List<float> cutTreeParam => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 50));

	public string playercard_dress => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 51).value;

	public VString playercard_dressVStr => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 51);

	public float enterSkillOffset => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetFloat(rowOffset, 52);

	public string[] heroPixelIdle => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 53));

	public string[] heroPixelWalk => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 54));

	public string nestcoopSuccessAction => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 55).value;

	public VString nestcoopSuccessActionVStr => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 55);

	public List<List<int>> gradeUpItem => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 56));

	public int gradeTemplate => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetInt(rowOffset, 57);

	public int gradeTemplateSub => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetInt(rowOffset, 58);

	public List<int> recommend_soulessence1 => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 59));

	public List<int> recommend_soulessence2 => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 60));

	public int handbookheroScale => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetInt(rowOffset, 61);

	public string handbookheroPositionOffset => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 62).value;

	public VString handbookheroPositionOffsetVStr => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 62);

	public string handbookheroRotation => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 63).value;

	public VString handbookheroRotationVStr => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 63);

	public float skillMaintainDistance => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetFloat(rowOffset, 64);

	public int exitSkillInterruptFrame => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetInt(rowOffset, 65);

	public List<float> setTroopPicParam => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 66));

	public List<List<int>> formationPetsell => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 67));

	public string englishNamewithBreak => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 68).value;

	public VString englishNamewithBreakVStr => TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().GetVString(rowOffset, 68);

	public List<int> GetMainElementld()
	{
		return mainElementld;
	}

	public List<float> GetSwimParam()
	{
		return swimParam;
	}

	public List<float> GetCutStoneParam()
	{
		return cutStoneParam;
	}

	public List<float> GetCutTreeParam()
	{
		return cutTreeParam;
	}

	public List<int> GetBattleTag()
	{
		return battleTag;
	}

	public static bool operator ==(TDHero left, TDHero right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHero left, TDHero right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHero? left, TDHero? right)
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

	public static bool operator !=(TDHero? left, TDHero? right)
	{
		return !(left == right);
	}
}
