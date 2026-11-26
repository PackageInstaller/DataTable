using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetSkillTable : TDBaseTable<TDPetSkillTable, TDPetSkill, int>
{
	public static Dictionary<int, Dictionary<int, TDPetSkill>> cacheDict = new Dictionary<int, Dictionary<int, TDPetSkill>>();

	protected override string tableName => "pet_skill";

	protected override string fingerprint => "8af27e7141601a7dbdcdd83afe9faf68";

	public static Dictionary<int, TDPetSkill> GetPetLevels(int configId)
	{
		if (cacheDict.Count == 0)
		{
			foreach (KeyValuePair<int, TDPetSkill> item in TDBaseTable<TDPetSkillTable, TDPetSkill, int>.GetInstance())
			{
				TDPetSkill value = item.Value;
				int petId = value.petId;
				int skillLevel = value.skillLevel;
				if (!cacheDict.ContainsKey(petId))
				{
					cacheDict.set_Item(petId, new Dictionary<int, TDPetSkill>());
				}
				cacheDict.get_Item(petId).set_Item(skillLevel, value);
			}
		}
		cacheDict.TryGetValue(configId, out var value2);
		return value2;
	}

	protected override void ClearExtend()
	{
		base.ClearExtend();
		cacheDict.Clear();
	}

	protected override TDPetSkill OnGenData(TDPetSkill data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "petId", 1 },
			{ "petLevel", 2 },
			{ "skillLevel", 3 },
			{ "skillAdd", 4 },
			{ "skillReduce", 5 }
		};
	}
}
