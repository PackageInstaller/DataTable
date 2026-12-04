using System;

namespace IQIGame.Onigao.GamePlay;

public readonly struct ServiceUnitIdIndex : IEquatable<ServiceUnitIdIndex>
{
	public int serviceId { get; }

	public int unitIndex { get; }

	public ServiceUnitIdIndex(int key1, int key2)
	{
		serviceId = key1;
		unitIndex = key2;
	}

	public long ToLong()
	{
		return (long)(((ulong)(uint)serviceId << 32) | (uint)unitIndex);
	}

	public static ServiceUnitIdIndex FromLong(long value)
	{
		int key = (int)(value >> 32);
		int key2 = (int)(value & 0xFFFFFFFFu);
		return new ServiceUnitIdIndex(key, key2);
	}

	public override bool Equals(object obj)
	{
		if (obj is ServiceUnitIdIndex other)
		{
			return Equals(other);
		}
		return false;
	}

	public bool Equals(ServiceUnitIdIndex other)
	{
		if (serviceId == other.serviceId)
		{
			return unitIndex == other.unitIndex;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(serviceId, unitIndex);
	}

	public static bool operator ==(ServiceUnitIdIndex left, ServiceUnitIdIndex right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ServiceUnitIdIndex left, ServiceUnitIdIndex right)
	{
		return !(left == right);
	}
}
