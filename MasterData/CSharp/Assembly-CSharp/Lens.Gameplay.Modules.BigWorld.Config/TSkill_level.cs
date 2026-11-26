using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TSkill_level
{
	public int id { get; private set; }

	public int skillId { get; private set; }

	public int level { get; private set; }

	public int canUp { get; private set; }

	public int gold { get; private set; }

	public List<List<int>> item { get; private set; }

	public int heroLevel { get; private set; }

	public int subSkillId { get; private set; }

	public int coolDown { get; private set; }

	public int spCost { get; private set; }

	public LangString skillDescribe { get; private set; }

	public List<LangString> name { get; private set; }

	public List<LangString> value { get; private set; }
}
