using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSoulessenceGradeTable : TDBaseTable<TDSoulessenceGradeTable, TDSoulessenceGrade, int>
{
	private static Dictionary<int, List<TDSoulessenceGrade>> m_GradeDict = new Dictionary<int, List<TDSoulessenceGrade>>();

	protected override string tableName => "soulessence_grade";

	protected override string fingerprint => "7ee9f79b4cc3dd0c5d5fce9d3921f9b8";

	protected override void ClearExtend()
	{
		m_GradeDict.Clear();
	}

	protected override void CompleteRowAdd(TDSoulessenceGrade tdData)
	{
		if (m_GradeDict.TryGetValue(tdData.soulessenceId, out var value))
		{
			value.Add(tdData);
			return;
		}
		m_GradeDict.Add(tdData.soulessenceId, new List<TDSoulessenceGrade> { tdData });
	}

	public static TDSoulessenceGrade GetExclusiveSkillsByIdAndGrade(int soulessenceId, int grade)
	{
		TDBaseTable<TDSoulessenceGradeTable, TDSoulessenceGrade, int>.GetInstance().EnsureDataParsed();
		if (m_GradeDict.TryGetValue(soulessenceId, out var value) && value != null)
		{
			for (int num = value.Count - 1; num >= 0; num--)
			{
				if (value.get_Item(num).subSkillId == 1 && value.get_Item(num).grade <= grade)
				{
					return value.get_Item(num);
				}
			}
		}
		return default;
	}

	public static List<TDSoulessenceGrade> GetNormalSkillsByIdAndGrade(int soulessenceId, int grade)
	{
		TDBaseTable<TDSoulessenceGradeTable, TDSoulessenceGrade, int>.GetInstance().EnsureDataParsed();
		if (!m_GradeDict.TryGetValue(soulessenceId, out var value) || value == null)
		{
			return new List<TDSoulessenceGrade>(0);
		}
		Dictionary<int, TDSoulessenceGrade> dictionary = new Dictionary<int, TDSoulessenceGrade>();
		Dictionary<int, TDSoulessenceGrade> dictionary2 = new Dictionary<int, TDSoulessenceGrade>();
		for (int i = 0; i < value.Count; i++)
		{
			TDSoulessenceGrade value2 = value.get_Item(i);
			if (value2.subSkillId != 1)
			{
				int subSkillId = value2.subSkillId;
				TDSoulessenceGrade value3;
				if (value2.grade == grade)
				{
					dictionary.set_Item(subSkillId, value2);
				}
				else if (!dictionary.ContainsKey(subSkillId) && (!dictionary2.TryGetValue(subSkillId, out value3) || value2.grade < value3.grade))
				{
					dictionary2.set_Item(subSkillId, value2);
				}
			}
		}
		HashSet<int> hashSet = new HashSet<int>(dictionary.Keys);
		foreach (int key in dictionary2.Keys)
		{
			hashSet.Add(key);
		}
		List<TDSoulessenceGrade> list = new List<TDSoulessenceGrade>(hashSet.Count);
		foreach (int item in hashSet)
		{
			TDSoulessenceGrade value5;
			if (dictionary.TryGetValue(item, out var value4))
			{
				list.Add(value4);
			}
			else if (dictionary2.TryGetValue(item, out value5))
			{
				list.Add(value5);
			}
		}
		return list;
	}

	protected override TDSoulessenceGrade OnGenData(TDSoulessenceGrade data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "soulessenceId", 1 },
			{ "subSkillId", 2 },
			{ "grade", 3 },
			{ "skillId", 4 },
			{ "skillLv", 5 }
		};
	}
}
