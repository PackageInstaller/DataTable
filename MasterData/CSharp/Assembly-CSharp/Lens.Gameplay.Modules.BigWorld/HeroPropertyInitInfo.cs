using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public struct HeroPropertyInitInfo
{
	public MyVector3 pos;

	public MyQuaternion rot;

	public int configID;

	public int level;

	public int difficulty;

	public ECampType campType;

	public int guid;

	public int playerIndex;

	public int star;

	public int weaponID;

	public Dictionary<int, AttrInfo> attrs;

	public int championRank;

	public float hp;

	public float sp;

	public int playerEntityID;

	public Dictionary<int, int> weaponSkill;

	public List<int> accessorySetSkill;

	public Dictionary<int, int> skillLevels;

	public Dictionary<int, int> skillSlots;

	public List<int> kiBoSkillIds;

	public List<int> kiBoSkillSlots;

	public List<int> kiBoSkillLevels;

	public Dictionary<int, int> popperPartySkillIds;

	public AnimatorConfig animatorConfig;

	public bool isAiControl;

	public int aiId;
}
