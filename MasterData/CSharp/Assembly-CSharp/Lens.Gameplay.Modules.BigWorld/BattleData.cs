using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class BattleData
{
	public int configID;

	public string mapDataPath;

	public int worldId;

	public int battleZoneId;

	public MyVector3 playerBirthPosition;

	public MyQuaternion playerBirthRotation;

	public List<BattleSlotData> battleSlotData;

	public List<BattleItemData> battleItemData;

	public List<ResourceMap> resourceMap;

	public BattleAreaData battleAreaData;

	public int maximumAttackToken;

	public int maximumMeleeSkillToken;

	public int maximumNonMeleeSkillToken;

	public int maximumTotalSkillToken;
}
