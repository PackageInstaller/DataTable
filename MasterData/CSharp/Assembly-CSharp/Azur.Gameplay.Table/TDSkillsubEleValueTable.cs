using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSkillsubEleValueTable : TDBaseTable<TDSkillsubEleValueTable, TDSkillsubEleValue, int>
{
	public struct ESkillsubValueKey
	{
		public int id;

		public int elementID;

		public int skillId;

		public int level;
	}

	private Dictionary<(int, int, int), int> m_Key2IDMap = new Dictionary<(int, int, int), int>();

	protected override string tableName => "skillsub_ele_value";

	protected override string fingerprint => "d99293dbabc1574e509071c1e65bde76";

	public static TDSkillsubEleValue GetSkillsubEleValue(int elementId, int skillId, int lv)
	{
		TDBaseTable<TDSkillsubEleValueTable, TDSkillsubEleValue, int>.GetInstance().EnsureDataParsed();
		if (TDBaseTable<TDSkillsubEleValueTable, TDSkillsubEleValue, int>.GetInstance().m_Key2IDMap.TryGetValue((elementId, skillId, lv), out var value))
		{
			return TDBaseTable<TDSkillsubEleValueTable, TDSkillsubEleValue, int>.GetData(value);
		}
		return default;
	}

	protected override void ClearExtend()
	{
	}

	protected override void CompleteRowAdd(TDSkillsubEleValue tdData)
	{
		CreateMap(tdData.id, tdData.elementId, tdData.skillId, tdData.level);
	}

	private void CreateMap(int id, int elementId, int skillId, int level)
	{
		(int, int, int) key = (elementId, skillId, level);
		m_Key2IDMap.ContainsKey(key);
		m_Key2IDMap.set_Item(key, id);
	}

	protected override TDSkillsubEleValue OnGenData(TDSkillsubEleValue data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "elementId", 1 },
			{ "skillId", 2 },
			{ "level", 3 },
			{ "valueParam", 4 },
			{ "overrideDuration", 5 }
		};
	}
}
