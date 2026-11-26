using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDSkill
{
	public int rowOffset;

	public int id => TDBaseTable<TDSkillTable, TDSkill, int>.GetInstance().GetInt(rowOffset, 0);

	public int skillType => TDBaseTable<TDSkillTable, TDSkill, int>.GetInstance().GetInt(rowOffset, 1);

	public int skillDisplayType => TDBaseTable<TDSkillTable, TDSkill, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("skill", TDBaseTable<TDSkillTable, TDSkill, int>.GetInstance().GetVString(rowOffset, 3));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDSkillTable, TDSkill, int>.GetInstance().GetVString(rowOffset, 4));

	public string[] battleSkillIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDSkillTable, TDSkill, int>.GetInstance().GetVString(rowOffset, 5));

	public List<int> skillElement => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDSkillTable, TDSkill, int>.GetInstance().GetVString(rowOffset, 6));

	public int parentSkill => TDBaseTable<TDSkillTable, TDSkill, int>.GetInstance().GetInt(rowOffset, 7);

	public int skillShowResponse => TDBaseTable<TDSkillTable, TDSkill, int>.GetInstance().GetInt(rowOffset, 8);

	public int skillModuleTag => TDBaseTable<TDSkillTable, TDSkill, int>.GetInstance().GetInt(rowOffset, 9);

	public List<int> GetSkillElement()
	{
		return skillElement;
	}

	public static bool operator ==(TDSkill left, TDSkill right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSkill left, TDSkill right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSkill? left, TDSkill? right)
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

	public static bool operator !=(TDSkill? left, TDSkill? right)
	{
		return !(left == right);
	}
}
