using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCulSkillTree
{
	public int rowOffset;

	public int skillnode => TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetInstance().GetInt(rowOffset, 0);

	public int preNode => TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetInstance().GetInt(rowOffset, 1);

	public int systemId => TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetInstance().GetInt(rowOffset, 2);

	public int isInitial => TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetInstance().GetInt(rowOffset, 3);

	public int attribute => TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetInstance().GetInt(rowOffset, 4);

	public int needValue => TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetInstance().GetInt(rowOffset, 5);

	public int pos => TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetInstance().GetInt(rowOffset, 6);

	public string unlockcondition => TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString unlockconditionVStr => TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetInstance().GetVString(rowOffset, 7);

	public LangString unlockconditiondesc => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_skill_tree", TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetInstance().GetVString(rowOffset, 8));

	public string condition => TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString conditionVStr => TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetInstance().GetVString(rowOffset, 9);

	public int style => TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetInstance().GetInt(rowOffset, 10);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetInstance().GetVString(rowOffset, 11));

	public LangString skillName => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_skill_tree", TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetInstance().GetVString(rowOffset, 12));

	public LangString skillDesc => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_skill_tree", TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetInstance().GetVString(rowOffset, 13));

	public int buffid => TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetInstance().GetInt(rowOffset, 14);

	public List<int> herointerimid => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetInstance().GetVString(rowOffset, 15));

	public List<int> petinterimid => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetInstance().GetVString(rowOffset, 16));

	public static bool operator ==(TDGameEventsCulSkillTree left, TDGameEventsCulSkillTree right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulSkillTree left, TDGameEventsCulSkillTree right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulSkillTree? left, TDGameEventsCulSkillTree? right)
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

	public static bool operator !=(TDGameEventsCulSkillTree? left, TDGameEventsCulSkillTree? right)
	{
		return !(left == right);
	}
}
