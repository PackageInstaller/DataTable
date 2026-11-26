using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TSoldier
{
	public int id { get; private set; }

	public LangString name { get; private set; }

	public int rank { get; private set; }

	public int nation { get; private set; }

	public int unitNum { get; private set; }

	public int levelLimit { get; private set; }

	public int preId { get; private set; }

	public int unlockTaskId { get; private set; }

	public List<List<int>> unlockItem { get; private set; }

	public List<List<int>> enlistItem { get; private set; }

	public int type { get; private set; }

	public int position { get; private set; }

	public int positionPriority { get; private set; }

	public List<int> troopFeatures { get; private set; }

	public int baseExp { get; private set; }

	public int stamina { get; private set; }

	public List<List<int>> staminaRecover { get; private set; }

	public int modelZoom { get; private set; }

	public int unitId { get; private set; }

	public int attackSkill { get; private set; }

	public Dictionary<int, int> skillList { get; private set; }

	public List<int> passiveSkillList { get; private set; }

	public List<int> backupSkillList { get; private set; }

	public List<string> skillBytesPath { get; private set; }

	public int propertyId { get; private set; }
}
