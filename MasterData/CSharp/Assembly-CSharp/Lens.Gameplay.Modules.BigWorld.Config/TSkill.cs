using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TSkill
{
	public int id { get; private set; }

	public int skillType { get; private set; }

	public int skillDisplayType { get; private set; }

	public LangString name { get; private set; }

	public int level { get; private set; }

	public List<int> skillElement { get; private set; }

	public int skillShowResponse { get; private set; }
}
