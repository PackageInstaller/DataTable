using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDSkillLevel
{
	public int rowOffset;

	public string id => TDBaseTable<TDSkillLevelTable, TDSkillLevel, VString>.GetInstance().GetVString(rowOffset, 0).value;

	public VString idVStr => TDBaseTable<TDSkillLevelTable, TDSkillLevel, VString>.GetInstance().GetVString(rowOffset, 0);

	public int skillId => TDBaseTable<TDSkillLevelTable, TDSkillLevel, VString>.GetInstance().GetInt(rowOffset, 1);

	public int level => TDBaseTable<TDSkillLevelTable, TDSkillLevel, VString>.GetInstance().GetInt(rowOffset, 2);

	public int canUp => TDBaseTable<TDSkillLevelTable, TDSkillLevel, VString>.GetInstance().GetInt(rowOffset, 3);

	public int gold => TDBaseTable<TDSkillLevelTable, TDSkillLevel, VString>.GetInstance().GetInt(rowOffset, 4);

	public List<List<int>> item => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDSkillLevelTable, TDSkillLevel, VString>.GetInstance().GetVString(rowOffset, 5));

	public int heroLevel => TDBaseTable<TDSkillLevelTable, TDSkillLevel, VString>.GetInstance().GetInt(rowOffset, 6);

	public int heroRank => TDBaseTable<TDSkillLevelTable, TDSkillLevel, VString>.GetInstance().GetInt(rowOffset, 7);

	public int subSkillId => TDBaseTable<TDSkillLevelTable, TDSkillLevel, VString>.GetInstance().GetInt(rowOffset, 8);

	public string skillName => TDBaseTable<TDSkillLevelTable, TDSkillLevel, VString>.GetInstance().GetVString(rowOffset, 9).value;

	public VString skillNameVStr => TDBaseTable<TDSkillLevelTable, TDSkillLevel, VString>.GetInstance().GetVString(rowOffset, 9);

	public int coolDown => TDBaseTable<TDSkillLevelTable, TDSkillLevel, VString>.GetInstance().GetInt(rowOffset, 10);

	public int spCost => TDBaseTable<TDSkillLevelTable, TDSkillLevel, VString>.GetInstance().GetInt(rowOffset, 11);

	public LangString skillDescribe => Singleton<TableMgr>.Instance.GetLangStr("skill_level", TDBaseTable<TDSkillLevelTable, TDSkillLevel, VString>.GetInstance().GetVString(rowOffset, 12));

	public LangString skillDescribeDetail => Singleton<TableMgr>.Instance.GetLangStr("skill_level", TDBaseTable<TDSkillLevelTable, TDSkillLevel, VString>.GetInstance().GetVString(rowOffset, 13));

	public List<LangString> name => Singleton<TableMgr>.Instance.GetListLangStr("skill_level", TDBaseTable<TDSkillLevelTable, TDSkillLevel, VString>.GetInstance().GetVString(rowOffset, 14));

	public int skillPowerName => TDBaseTable<TDSkillLevelTable, TDSkillLevel, VString>.GetInstance().GetInt(rowOffset, 15);

	public int skillPower => TDBaseTable<TDSkillLevelTable, TDSkillLevel, VString>.GetInstance().GetInt(rowOffset, 16);

	public List<string> value => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDSkillLevelTable, TDSkillLevel, VString>.GetInstance().GetVString(rowOffset, 17));

	public LangString skillSpecialDesc => Singleton<TableMgr>.Instance.GetLangStr("skill_level", TDBaseTable<TDSkillLevelTable, TDSkillLevel, VString>.GetInstance().GetVString(rowOffset, 18));

	public static bool operator ==(TDSkillLevel left, TDSkillLevel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSkillLevel left, TDSkillLevel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSkillLevel? left, TDSkillLevel? right)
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

	public static bool operator !=(TDSkillLevel? left, TDSkillLevel? right)
	{
		return !(left == right);
	}
}
