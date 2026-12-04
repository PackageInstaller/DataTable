using System;

namespace CustomGamePlay;

public struct FAISenseSourceId : IEquatable<FAISenseSourceId>, IComparable<FAISenseSourceId>
{
	public const int InvalidSourceId = 0;

	public static FAISenseSourceId InvalidSource;

	public const uint InvalidEntityId = 0u;

	public uint EntityId;

	public bool IsValid()
	{
		return this != InvalidSource;
	}

	public FAISenseSourceId(uint sourceEntityId = 0u)
	{
		EntityId = sourceEntityId;
	}

	public void SetInvalid()
	{
		EntityId = 0u;
	}

	public bool Equals(FAISenseSourceId other)
	{
		return EntityId == other.EntityId;
	}

	public static bool operator ==(FAISenseSourceId self, FAISenseSourceId other)
	{
		return self.Equals(other);
	}

	public static bool operator !=(FAISenseSourceId self, FAISenseSourceId other)
	{
		return !(self == other);
	}

	public static bool operator ==(FAISenseSourceId self, int otherEntityId)
	{
		return self.EntityId == otherEntityId;
	}

	public static bool operator !=(FAISenseSourceId self, int otherEntityId)
	{
		return !(self == otherEntityId);
	}

	public override bool Equals(object obj)
	{
		if (obj is FAISenseSourceId other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (int)EntityId;
	}

	public int CompareTo(FAISenseSourceId other)
	{
		return EntityId.CompareTo(other.EntityId);
	}
}
