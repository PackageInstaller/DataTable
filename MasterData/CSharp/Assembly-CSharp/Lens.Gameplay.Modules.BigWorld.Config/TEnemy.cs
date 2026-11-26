using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TEnemy
{
	public int id { get; private set; }

	public LangString name { get; private set; }

	public LangString desc { get; private set; }

	public int unitId { get; private set; }

	public int attackSkill { get; private set; }

	public Dictionary<int, int> skillList { get; private set; }

	public List<int> passiveSkillList { get; private set; }

	public List<int> backupSkillList { get; private set; }

	public List<string> skillBytesPath { get; private set; }

	public int isBossHpBar { get; private set; }

	public int bossItemNum { get; private set; }

	public int propertyId { get; private set; }

	public int enemyType { get; private set; }

	public int hpBarName { get; private set; }

	public int hpBarWeakness { get; private set; }

	public int collisionType { get; private set; }

	public int petId { get; private set; }

	public int catchCameraParam { get; private set; }

	public List<int> element { get; private set; }
}
