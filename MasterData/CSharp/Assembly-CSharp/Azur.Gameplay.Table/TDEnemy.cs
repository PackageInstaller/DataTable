using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDEnemy
{
	private const int PET_CATEGORY_CUSTOMIZED = 30;

	public int rowOffset;

	public bool isCanBreak => hpBarWeakness == 1;

	public int id => TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("enemy", TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("enemy", TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetVString(rowOffset, 2));

	public int unitId => TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetInt(rowOffset, 3);

	public int attackSkill => TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetInt(rowOffset, 4);

	public Dictionary<int, int> skillList => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetVString(rowOffset, 5));

	public List<int> passiveSkillList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetVString(rowOffset, 6));

	public List<int> backupSkillList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetVString(rowOffset, 7));

	public List<List<string>> skillBytesPath => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetVString(rowOffset, 8));

	public Dictionary<int, int> changeSkillList => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetVString(rowOffset, 9));

	public int enemyType => TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetInt(rowOffset, 10);

	public List<int> element => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetVString(rowOffset, 11));

	public int hpBarType => TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetInt(rowOffset, 12);

	public List<int> hpIndex => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetVString(rowOffset, 13));

	public int hpBarWeakness => TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetInt(rowOffset, 14);

	public int breakPoint => TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetInt(rowOffset, 15);

	public List<int> kinsAtkPoint => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetVString(rowOffset, 16));

	public float kinsHitTime => TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetFloat(rowOffset, 17);

	public int diminishingReturns => TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetInt(rowOffset, 18);

	public List<float> knisAttackDistance => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetVString(rowOffset, 19));

	public int hpBarName => TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetInt(rowOffset, 20);

	public int bossItemNum => TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetInt(rowOffset, 21);

	public int propertyId => TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetInt(rowOffset, 22);

	public int isUsable => TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetInt(rowOffset, 23);

	public string[] avatarTexture => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetVString(rowOffset, 24));

	public int collisionType => TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetInt(rowOffset, 25);

	public int worldCollisionType => TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetInt(rowOffset, 26);

	public int petId => TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetInt(rowOffset, 27);

	public int petCategory => TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetInt(rowOffset, 28);

	public int catchCameraParam => TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetInt(rowOffset, 29);

	public int worldPropertyId => TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetInt(rowOffset, 30);

	public List<int> moveType => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetVString(rowOffset, 31));

	public int defaultMoveType => TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetInt(rowOffset, 32);

	public string gameplayTag => TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetVString(rowOffset, 33).value;

	public VString gameplayTagVStr => TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetVString(rowOffset, 33);

	public int weaponOverride => TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetInt(rowOffset, 34);

	public int weaponDefault => TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetInt(rowOffset, 35);

	public List<int> alertExpression => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetVString(rowOffset, 36));

	public int catchHp => TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetInt(rowOffset, 37);

	public List<int> switchControlRemoveElements => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().GetVString(rowOffset, 38));

	public Dictionary<int, int> GetSkillList()
	{
		return skillList;
	}

	public List<int> GetHpIndex()
	{
		return hpIndex;
	}

	public bool IsMultipleHp()
	{
		if (GetHpIndex() != null)
		{
			return GetHpIndex().Count > 0;
		}
		return false;
	}

	public Dictionary<int, int> GetChangeSkillListCache()
	{
		return changeSkillList;
	}

	public List<int> GetPassiveSkillList()
	{
		return passiveSkillList;
	}

	public List<int> GetPBackupSkillList()
	{
		return backupSkillList;
	}

	public List<int> GetElement()
	{
		return element;
	}

	public List<List<string>> GetSkillBytesPath()
	{
		return skillBytesPath;
	}

	public List<int> GetMoveType()
	{
		return moveType;
	}

	public List<float> GetKnisAttackDistance()
	{
		return knisAttackDistance;
	}

	public GameplayTag GetConfigGameplayTag()
	{
		return new GameplayTag(gameplayTag);
	}

	public bool CanCatchPet()
	{
		return petId > 0;
	}

	public bool IsCustomizedPet()
	{
		return petCategory == 30;
	}

	public int GetBasePetId()
	{
		if (petId <= 0)
		{
			return 0;
		}
		if (IsCustomizedPet())
		{
			return TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetData(petId).petId;
		}
		return petId;
	}

	public int GetCustomizedPetId()
	{
		if (!IsCustomizedPet())
		{
			return 0;
		}
		return petId;
	}

	public bool TryGetBasePet(out TDPet pet)
	{
		pet = default;
		int basePetId = GetBasePetId();
		if (basePetId <= 0)
		{
			return false;
		}
		pet = TDBaseTable<TDPetTable, TDPet, int>.GetData(basePetId);
		return true;
	}

	public static bool operator ==(TDEnemy left, TDEnemy right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDEnemy left, TDEnemy right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDEnemy? left, TDEnemy? right)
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

	public static bool operator !=(TDEnemy? left, TDEnemy? right)
	{
		return !(left == right);
	}
}
