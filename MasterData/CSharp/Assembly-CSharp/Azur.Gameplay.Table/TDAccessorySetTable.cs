using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAccessorySetTable : TDBaseTable<TDAccessorySetTable, TDAccessorySet, int>
{
	private static HashSet<int> s_suitSkillIdSet;

	protected override string tableName => "accessory_set";

	protected override string fingerprint => "811c849a522b113e92a3dbbef927b29b";

	private static void EnsureSuitSkillIdSet()
	{
		if (s_suitSkillIdSet != null)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, TDAccessorySet> item in TDBaseTable<TDAccessorySetTable, TDAccessorySet, int>.GetInstance())
		{
			List<List<int>> skill = item.Value.skill;
			if (skill == null)
			{
				continue;
			}
			foreach (List<int> item2 in skill)
			{
				if (item2 != null && item2.Count >= 2)
				{
					int num = item2.get_Item(1);
					if (num > 0)
					{
						hashSet.Add(num);
					}
				}
			}
		}
		s_suitSkillIdSet = hashSet;
	}

	public static bool IsSuitSkillId(int skillId)
	{
		if (skillId <= 0)
		{
			return false;
		}
		EnsureSuitSkillIdSet();
		if (s_suitSkillIdSet != null)
		{
			return s_suitSkillIdSet.Contains(skillId);
		}
		return false;
	}

	protected override TDAccessorySet OnGenData(TDAccessorySet data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "skill", 1 },
			{ "name", 2 }
		};
	}
}
