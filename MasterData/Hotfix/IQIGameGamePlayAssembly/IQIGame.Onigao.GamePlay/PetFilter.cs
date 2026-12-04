using System;

namespace IQIGame.Onigao.GamePlay;

public struct PetFilter : IEquatable<PetFilter>
{
	public int orgTypeMask;

	public int wearState;

	public int lockState;

	public int affix1AttrMask;

	public int affix2AttrMask;

	public int affix3AttrMask;

	public static readonly PetFilter Default = new PetFilter(0, 0, 0);

	public PetFilter(int orgTypeMask, int wearState, int lockState)
	{
		this = default;
		Sync(orgTypeMask, wearState, lockState, 0, 0, 0);
	}

	public PetFilter Sync(int orgTypeMask, int wearState, int lockState)
	{
		this.orgTypeMask = orgTypeMask;
		this.wearState = wearState;
		this.lockState = lockState;
		return this;
	}

	public PetFilter Sync(int orgTypeMask, int wearState, int lockState, int affix1AttrMask, int affix2AttrMask, int affix3AttrMask)
	{
		Sync(orgTypeMask, wearState, lockState);
		this.affix1AttrMask = affix1AttrMask;
		this.affix2AttrMask = affix2AttrMask;
		this.affix3AttrMask = affix3AttrMask;
		return this;
	}

	public PetFilter Sync(PetFilter other)
	{
		return Sync(other.orgTypeMask, other.wearState, other.lockState, other.affix1AttrMask, other.affix2AttrMask, other.affix3AttrMask);
	}

	public override bool Equals(object obj)
	{
		if (obj is PetFilter other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(orgTypeMask, wearState, lockState, affix1AttrMask, affix2AttrMask, affix3AttrMask);
	}

	public bool Equals(PetFilter other)
	{
		if (orgTypeMask == other.orgTypeMask && wearState == other.wearState && lockState == other.lockState && affix1AttrMask == other.affix1AttrMask && affix2AttrMask == other.affix2AttrMask)
		{
			return affix3AttrMask == other.affix3AttrMask;
		}
		return false;
	}

	public static bool operator ==(PetFilter lhs, PetFilter rhs)
	{
		return lhs.Equals(rhs);
	}

	public static bool operator !=(PetFilter lhs, PetFilter rhs)
	{
		return !(lhs == rhs);
	}
}
