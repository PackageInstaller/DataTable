using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TSummoned
{
	public int id { get; private set; }

	public LangString name { get; private set; }

	public LangString desc { get; private set; }

	public int unitId { get; private set; }

	public int attackSkill { get; private set; }

	public Dictionary<int, int> skillList { get; private set; }

	public List<int> passiveSkillList { get; private set; }

	public List<int> backupSkillList { get; private set; }

	public List<long> skillBytesPath { get; private set; }

	public int isInstance { get; private set; }

	public int morale { get; private set; }

	public int baseAttributeId { get; private set; }

	public int behaviorFormation { get; private set; }

	public int behavior { get; private set; }

	public float attackRange { get; private set; }

	public float counterAttackRange { get; private set; }

	public int formationWidth { get; private set; }

	public int battleWidth { get; private set; }

	public int formationTraceRange { get; private set; }

	public List<int> formationId { get; private set; }

	public List<int> formationGap { get; private set; }

	public int isStopPlayer { get; private set; }

	public List<MyFloat> chaos { get; private set; }

	public int strategyPreference { get; private set; }
}
