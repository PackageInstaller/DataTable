using System;

namespace IQIGame.Onigao.GamePlay;

public struct EquipFilter : IEquatable<EquipFilter>
{
	public int locationType;

	public int quality;

	public int wearState;

	public int locationMask;

	public int qualityMask;

	public static readonly EquipFilter Default = new EquipFilter(0, 0, 0);

	public EquipFilter(int locationType, int quality, int wearState)
	{
		this = default;
		Sync(locationType, quality, wearState);
	}

	public EquipFilter Sync(int locationType, int quality, int wearState)
	{
		this.locationType = locationType;
		this.quality = quality;
		this.wearState = wearState;
		locationMask = 0;
		qualityMask = 0;
		return this;
	}

	public EquipFilter Sync(EquipFilter other)
	{
		locationType = other.locationType;
		quality = other.quality;
		wearState = other.wearState;
		locationMask = other.locationMask;
		qualityMask = other.qualityMask;
		return this;
	}

	public EquipFilter Sync(UIEquipLocationType locationType, int quality, int wearState)
	{
		return Sync((int)locationType, quality, wearState);
	}

	public bool IsLocationSelected(int value)
	{
		return (GetEffectiveLocationMask() & GetMask(value)) != 0;
	}

	public bool IsQualitySelected(int value)
	{
		return (GetEffectiveQualityMask() & GetMask(value)) != 0;
	}

	public void SetLocationSelected(int value, bool isSelected)
	{
		locationMask = GetEffectiveLocationMask();
		locationType = 0;
		SetMaskValue(ref locationMask, value, isSelected);
	}

	public void SetQualitySelected(int value, bool isSelected)
	{
		qualityMask = GetEffectiveQualityMask();
		quality = 0;
		SetMaskValue(ref qualityMask, value, isSelected);
	}

	public bool IsLocationMatched(int value)
	{
		int effectiveLocationMask = GetEffectiveLocationMask();
		if (effectiveLocationMask != 0)
		{
			return (effectiveLocationMask & GetMask(value)) != 0;
		}
		return true;
	}

	public bool IsQualityMatched(int value)
	{
		int effectiveQualityMask = GetEffectiveQualityMask();
		if (effectiveQualityMask != 0)
		{
			return (effectiveQualityMask & GetMask(value)) != 0;
		}
		return true;
	}

	private int GetEffectiveLocationMask()
	{
		if (locationMask == 0)
		{
			return GetMask(locationType);
		}
		return locationMask;
	}

	private int GetEffectiveQualityMask()
	{
		if (qualityMask == 0)
		{
			return GetMask(quality);
		}
		return qualityMask;
	}

	private static int GetMask(int value)
	{
		if (value <= 0)
		{
			return 0;
		}
		return 1 << value;
	}

	private static void SetMaskValue(ref int mask, int value, bool isSelected)
	{
		int mask2 = GetMask(value);
		if (isSelected)
		{
			mask |= mask2;
		}
		else
		{
			mask &= ~mask2;
		}
	}

	public override bool Equals(object obj)
	{
		if (obj is EquipFilter other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(GetEffectiveLocationMask(), GetEffectiveQualityMask(), wearState);
	}

	public bool Equals(EquipFilter other)
	{
		if (GetEffectiveLocationMask() == other.GetEffectiveLocationMask() && GetEffectiveQualityMask() == other.GetEffectiveQualityMask())
		{
			return wearState == other.wearState;
		}
		return false;
	}

	public static bool operator ==(EquipFilter lhs, EquipFilter rhs)
	{
		return lhs.Equals(rhs);
	}

	public static bool operator !=(EquipFilter lhs, EquipFilter rhs)
	{
		return !(lhs == rhs);
	}
}
