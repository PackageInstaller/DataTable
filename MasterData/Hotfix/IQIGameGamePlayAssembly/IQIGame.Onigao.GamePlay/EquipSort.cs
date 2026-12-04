using System;

namespace IQIGame.Onigao.GamePlay;

public struct EquipSort : IEquatable<EquipSort>
{
	public int sortType;

	public bool isDesc;

	public static readonly EquipSort Default = new EquipSort(0, isDesc: true);

	public EquipSort(int sortType, bool isDesc)
	{
		this = default;
		Sync(sortType, isDesc);
	}

	public EquipSort Sync(int sortType, bool isDesc)
	{
		this.sortType = sortType;
		this.isDesc = isDesc;
		return this;
	}

	public EquipSort Sync(EquipSort other)
	{
		return Sync(other.sortType, other.isDesc);
	}

	public EquipSort Sync(UIEquipSortType sortType, bool isDesc)
	{
		return Sync((int)sortType, isDesc);
	}

	public override bool Equals(object obj)
	{
		if (obj is EquipSort other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(sortType, isDesc);
	}

	public bool Equals(EquipSort other)
	{
		if (sortType == other.sortType)
		{
			return isDesc == other.isDesc;
		}
		return false;
	}

	public static bool operator ==(EquipSort lhs, EquipSort rhs)
	{
		return lhs.Equals(rhs);
	}

	public static bool operator !=(EquipSort lhs, EquipSort rhs)
	{
		return !(lhs == rhs);
	}
}
