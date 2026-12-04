using System;

namespace IQIGame.Onigao.GamePlay;

public struct PetSort : IEquatable<PetSort>
{
	public int sortType;

	public bool isDesc;

	public static readonly PetSort Default = new PetSort(0, isDesc: true);

	public PetSort(int sortType, bool isDesc)
	{
		this = default;
		Sync(sortType, isDesc);
	}

	public PetSort Sync(int sortType, bool isDesc)
	{
		this.sortType = sortType;
		this.isDesc = isDesc;
		return this;
	}

	public PetSort Sync(PetSort other)
	{
		return Sync(other.sortType, other.isDesc);
	}

	public override bool Equals(object obj)
	{
		if (obj is PetSort other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(sortType, isDesc);
	}

	public bool Equals(PetSort other)
	{
		if (sortType == other.sortType)
		{
			return isDesc == other.isDesc;
		}
		return false;
	}

	public static bool operator ==(PetSort lhs, PetSort rhs)
	{
		return lhs.Equals(rhs);
	}

	public static bool operator !=(PetSort lhs, PetSort rhs)
	{
		return !(lhs == rhs);
	}
}
