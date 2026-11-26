using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.Config.Base;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class THero : ITable
{
	public int id { get; private set; }

	public LangString name { get; private set; }

	public int rarity { get; private set; }

	public int nations { get; private set; }

	public int cost { get; private set; }

	public int position { get; private set; }

	public int unitId { get; private set; }

	public string voice { get; private set; }

	public int attackSkill { get; private set; }

	public int levelUpType { get; private set; }

	public Dictionary<int, int> skillList { get; private set; }

	public Dictionary<int, int> aerialSkillList { get; private set; }

	public List<int> passiveSkillList { get; private set; }

	public List<int> backupSkillList { get; private set; }

	public List<int> homeSkillList { get; private set; }

	public List<string> skillBytesPath { get; private set; }

	public LangString lifeskillDesc { get; private set; }

	public int weaponType { get; private set; }

	public int weaponDefault { get; private set; }

	public List<int> skillSystem { get; private set; }

	public LangString dec { get; private set; }

	public int propertyId { get; private set; }

	public int leaveBehaviorId { get; private set; }

	public int isUsable { get; private set; }

	public List<int> mainElementld { get; private set; }

	public int collisionType { get; private set; }

	public List<float> swimParam { get; private set; }

	public int element { get; private set; }
}
