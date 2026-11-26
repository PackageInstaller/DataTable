using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class SkillControlData
{
	public int skillId;

	public int framePerSecond;

	public bool playOnAwake;

	public bool switchByMoveType;

	public List<SkillPlayerData> skillPlayers = new List<SkillPlayerData>();
}
