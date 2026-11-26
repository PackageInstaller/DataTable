using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.BattleSimulator;

[Serializable]
public class TeamPetData : TeamEntityData
{
	public int templateId;

	public List<int> skillList;

	public List<int> smallSkill;

	public List<int> fpSkill;

	public List<int> rpSkill;

	public List<int> mountPropertySkill;
}
