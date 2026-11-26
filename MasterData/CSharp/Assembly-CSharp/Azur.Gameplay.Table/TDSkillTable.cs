using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSkillTable : TDBaseTable<TDSkillTable, TDSkill, int>
{
	private Dictionary<int, List<int>> m_childDic = new Dictionary<int, List<int>>();

	protected override string tableName => "skill";

	protected override string fingerprint => "802a20f1ed15216fe87d4c6259f04ba8";

	public static List<int> GetChildSkillList(int skillId)
	{
		TDBaseTable<TDSkillTable, TDSkill, int>.GetInstance().EnsureDataParsed();
		TDBaseTable<TDSkillTable, TDSkill, int>.GetInstance().m_childDic.TryGetValue(skillId, out var value);
		return value;
	}

	protected override void ClearExtend()
	{
		m_childDic.Clear();
	}

	protected override void CompleteRowAdd(TDSkill tdData)
	{
		int id = tdData.id;
		int parentSkill = tdData.parentSkill;
		if (parentSkill != 0 && id != parentSkill)
		{
			if (!m_childDic.TryGetValue(parentSkill, out var value))
			{
				value = new List<int>();
				m_childDic.Add(parentSkill, value);
			}
			value.Add(id);
		}
	}

	protected override TDSkill OnGenData(TDSkill data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "id", 0 },
			{ "skillType", 1 },
			{ "skillDisplayType", 2 },
			{ "name", 3 },
			{ "icon", 4 },
			{ "battleSkillIcon", 5 },
			{ "skillElement", 6 },
			{ "parentSkill", 7 },
			{ "skillShowResponse", 8 },
			{ "skillModuleTag", 9 }
		};
	}
}
