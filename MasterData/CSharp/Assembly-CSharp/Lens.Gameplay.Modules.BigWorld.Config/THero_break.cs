using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class THero_break
{
	public int id { get; private set; }

	public int breakLimit { get; private set; }

	public List<List<int>> breakItemCost { get; private set; }

	public Dictionary<int, int> breakSkillList { get; private set; }

	public List<List<int>> breakItemReward1 { get; private set; }

	public List<List<int>> breakItemReward2 { get; private set; }
}
