using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class PreloadSummonInfo : IEquatable<PreloadSummonInfo>
{
	public int unitId;

	public int summonType;

	public bool Equals(PreloadSummonInfo other)
	{
		if (unitId == other.unitId)
		{
			return summonType == other.summonType;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is PreloadSummonInfo other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(unitId, summonType);
	}
}
