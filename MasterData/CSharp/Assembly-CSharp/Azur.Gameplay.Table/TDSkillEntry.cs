using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDSkillEntry
{
	public int rowOffset;

	public int id => TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetInstance().GetInt(rowOffset, 0);

	public int skillEntryId => TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetInstance().GetInt(rowOffset, 1);

	public int skillId => TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetInstance().GetInt(rowOffset, 2);

	public int subSkillId => TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetInstance().GetInt(rowOffset, 3);

	public int skillLv => TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetInstance().GetInt(rowOffset, 4);

	public List<List<int>> mainAttr => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetInstance().GetVString(rowOffset, 5));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetInstance().GetVString(rowOffset, 6));

	public int skillType => TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetInstance().GetInt(rowOffset, 7);

	public LangString skillName => Singleton<TableMgr>.Instance.GetLangStr("skill_entry", TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetInstance().GetVString(rowOffset, 8));

	public LangString skillCommonDesc => Singleton<TableMgr>.Instance.GetLangStr("skill_entry", TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetInstance().GetVString(rowOffset, 9));

	public LangString skillDesc => Singleton<TableMgr>.Instance.GetLangStr("skill_entry", TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetInstance().GetVString(rowOffset, 10));

	public List<LangString> skillParam => Singleton<TableMgr>.Instance.GetListLangStr("skill_entry", TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetInstance().GetVString(rowOffset, 11));

	public static bool operator ==(TDSkillEntry left, TDSkillEntry right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSkillEntry left, TDSkillEntry right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSkillEntry? left, TDSkillEntry? right)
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

	public static bool operator !=(TDSkillEntry? left, TDSkillEntry? right)
	{
		return !(left == right);
	}
}
