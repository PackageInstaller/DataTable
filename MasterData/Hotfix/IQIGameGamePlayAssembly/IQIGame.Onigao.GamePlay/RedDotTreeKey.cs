using System;

namespace IQIGame.Onigao.GamePlay;

public struct RedDotTreeKey : IComparable<RedDotTreeKey>, IEquatable<RedDotTreeKey>
{
	public int id;

	public long dynamicId;

	public RedDotTreeKey(int id)
	{
		this.id = id;
		dynamicId = 0L;
	}

	public RedDotTreeKey(int id, long dynamicId)
	{
		this.id = id;
		this.dynamicId = dynamicId;
	}

	public int CompareTo(RedDotTreeKey other)
	{
		int num = id.CompareTo(other.id);
		if (num != 0)
		{
			return num;
		}
		return dynamicId.CompareTo(other.dynamicId);
	}

	public override bool Equals(object obj)
	{
		if (obj is RedDotTreeKey redDotTreeKey && id == redDotTreeKey.id)
		{
			return dynamicId == redDotTreeKey.dynamicId;
		}
		return false;
	}

	public bool Equals(RedDotTreeKey other)
	{
		if (id == other.id)
		{
			return dynamicId == other.dynamicId;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(id, dynamicId);
	}

	public override string ToString()
	{
		return $"RedDotTreeKey(Id: {id}, DynamicId: {dynamicId})";
	}

	public static bool operator ==(RedDotTreeKey left, RedDotTreeKey right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(RedDotTreeKey left, RedDotTreeKey right)
	{
		return !(left == right);
	}
}
