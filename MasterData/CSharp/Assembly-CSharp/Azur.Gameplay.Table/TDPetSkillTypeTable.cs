using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetSkillTypeTable : TDBaseTable<TDPetSkillTypeTable, TDPetSkillType, int>
{
	protected override string tableName => "pet_skill_type";

	protected override string fingerprint => "c58417efb5a743f2d8e53e1caedcd0fd";

	protected override TDPetSkillType OnGenData(TDPetSkillType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "icon", 2 }
		};
	}
}
