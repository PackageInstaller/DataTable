using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHeroBattleInfo
{
	public int rowOffset;

	public int id => TDBaseTable<TDHeroBattleInfoTable, TDHeroBattleInfo, int>.GetInstance().GetInt(rowOffset, 0);

	public int attackSkill => TDBaseTable<TDHeroBattleInfoTable, TDHeroBattleInfo, int>.GetInstance().GetInt(rowOffset, 1);

	public Dictionary<int, int> skillList => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDHeroBattleInfoTable, TDHeroBattleInfo, int>.GetInstance().GetVString(rowOffset, 2));

	public Dictionary<int, int> aerialSkillList => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDHeroBattleInfoTable, TDHeroBattleInfo, int>.GetInstance().GetVString(rowOffset, 3));

	public int _LimitEvade => TDBaseTable<TDHeroBattleInfoTable, TDHeroBattleInfo, int>.GetInstance().GetInt(rowOffset, 4);

	public List<int> passiveSkillList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHeroBattleInfoTable, TDHeroBattleInfo, int>.GetInstance().GetVString(rowOffset, 5));

	public List<int> homeSkillList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHeroBattleInfoTable, TDHeroBattleInfo, int>.GetInstance().GetVString(rowOffset, 6));

	public List<int> backupSkillList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHeroBattleInfoTable, TDHeroBattleInfo, int>.GetInstance().GetVString(rowOffset, 7));

	public List<List<string>> skillBytesPath => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDHeroBattleInfoTable, TDHeroBattleInfo, int>.GetInstance().GetVString(rowOffset, 8));

	public LangString lifeskillDesc => Singleton<TableMgr>.Instance.GetLangStr("hero_battle_info", TDBaseTable<TDHeroBattleInfoTable, TDHeroBattleInfo, int>.GetInstance().GetVString(rowOffset, 9));

	public int weaponType => TDBaseTable<TDHeroBattleInfoTable, TDHeroBattleInfo, int>.GetInstance().GetInt(rowOffset, 10);

	public int weaponDefault => TDBaseTable<TDHeroBattleInfoTable, TDHeroBattleInfo, int>.GetInstance().GetInt(rowOffset, 11);

	public List<int> skillSystem => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHeroBattleInfoTable, TDHeroBattleInfo, int>.GetInstance().GetVString(rowOffset, 12));

	public Dictionary<int, int> GetSkillList()
	{
		return skillList;
	}

	public Dictionary<int, int> GetAerialSkillList()
	{
		return aerialSkillList;
	}

	public List<int> GetPassiveSkillList()
	{
		return passiveSkillList;
	}

	public List<int> GetBackupSkillList()
	{
		return backupSkillList;
	}

	public List<int> GetHomeSkillList()
	{
		return homeSkillList;
	}

	public List<int> GetSkillSystem()
	{
		return skillSystem;
	}

	public static bool operator ==(TDHeroBattleInfo left, TDHeroBattleInfo right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHeroBattleInfo left, TDHeroBattleInfo right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHeroBattleInfo? left, TDHeroBattleInfo? right)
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

	public static bool operator !=(TDHeroBattleInfo? left, TDHeroBattleInfo? right)
	{
		return !(left == right);
	}
}
