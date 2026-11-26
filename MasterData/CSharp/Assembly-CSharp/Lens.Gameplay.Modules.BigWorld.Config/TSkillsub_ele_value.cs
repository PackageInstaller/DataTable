using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TSkillsub_ele_value
{
	public int id { get; private set; }

	public int elementId { get; private set; }

	public int skillId { get; private set; }

	public int level { get; private set; }

	public Dictionary<int, int> valueParam { get; private set; }
}
