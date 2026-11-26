using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class SkillAnimation : IEquatable<SkillAnimation>
{
	public int skillId;

	public int subSkillId;

	public string stateName;

	public bool Equals(SkillAnimation other)
	{
		if (skillId == other.skillId && subSkillId == other.subSkillId)
		{
			return stateName == other.stateName;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is SkillAnimation other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(skillId, subSkillId, stateName);
	}
}
