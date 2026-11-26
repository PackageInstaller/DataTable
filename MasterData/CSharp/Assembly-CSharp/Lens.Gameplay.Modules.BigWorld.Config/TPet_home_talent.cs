using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TPet_home_talent
{
	public int id { get; private set; }

	public int sizeType { get; private set; }

	public List<List<int>> talentGroupId { get; private set; }

	public List<List<int>> croplandTalentRadius { get; private set; }

	public Dictionary<int, int> homeSkillList { get; private set; }

	public Dictionary<int, int> homeNormalSkillList { get; private set; }
}
