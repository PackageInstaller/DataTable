using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TSkillsub_attrup
{
	public int id { get; private set; }

	public Dictionary<int, float> attributeList { get; private set; }
}
