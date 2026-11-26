using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDRogueSkillTree
{
	public int rowOffset;

	public int id => TDBaseTable<TDRogueSkillTreeTable, TDRogueSkillTree, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("rogue_skill_tree", TDBaseTable<TDRogueSkillTreeTable, TDRogueSkillTree, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString description => Singleton<TableMgr>.Instance.GetLangStr("rogue_skill_tree", TDBaseTable<TDRogueSkillTreeTable, TDRogueSkillTree, int>.GetInstance().GetVString(rowOffset, 2));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDRogueSkillTreeTable, TDRogueSkillTree, int>.GetInstance().GetVString(rowOffset, 3));

	public int locationx => TDBaseTable<TDRogueSkillTreeTable, TDRogueSkillTree, int>.GetInstance().GetInt(rowOffset, 4);

	public int locationy => TDBaseTable<TDRogueSkillTreeTable, TDRogueSkillTree, int>.GetInstance().GetInt(rowOffset, 5);

	public int type => TDBaseTable<TDRogueSkillTreeTable, TDRogueSkillTree, int>.GetInstance().GetInt(rowOffset, 6);

	public List<int> linkid => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRogueSkillTreeTable, TDRogueSkillTree, int>.GetInstance().GetVString(rowOffset, 7));

	public bool isinitial => TDBaseTable<TDRogueSkillTreeTable, TDRogueSkillTree, int>.GetInstance().GetBool(rowOffset, 8);

	public int cost => TDBaseTable<TDRogueSkillTreeTable, TDRogueSkillTree, int>.GetInstance().GetInt(rowOffset, 9);

	public static bool operator ==(TDRogueSkillTree left, TDRogueSkillTree right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRogueSkillTree left, TDRogueSkillTree right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRogueSkillTree? left, TDRogueSkillTree? right)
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

	public static bool operator !=(TDRogueSkillTree? left, TDRogueSkillTree? right)
	{
		return !(left == right);
	}
}
