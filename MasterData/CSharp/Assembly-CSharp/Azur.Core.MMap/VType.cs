using System;

namespace Azur.Core.MMap;

public struct VType : IEquatable<VType>
{
	public VString typeName { get; private set; }

	public Type runtimeType => VTypeManager.Instance.GetType(this);

	public VType(Type configType)
	{
		typeName = VTypeManager.Instance.ToVType(configType).typeName;
	}

	public VType(VString typeName)
	{
		this.typeName = typeName;
	}

	public bool Equals(VType other)
	{
		return typeName.Equals(other.typeName);
	}

	public override int GetHashCode()
	{
		return typeName.GetHashCode();
	}

	public static bool operator ==(VType a, VType b)
	{
		return a.typeName == b.typeName;
	}

	public static bool operator !=(VType a, VType b)
	{
		return !(a == b);
	}

	public static bool operator ==(VType? a, VType? b)
	{
		if (!a.HasValue)
		{
			if (b.HasValue)
			{
				return !b.Value.typeName.isValid;
			}
			return true;
		}
		if (!b.HasValue)
		{
			return !a.Value.typeName.isValid;
		}
		return a.Value.typeName == b.Value.typeName;
	}

	public static bool operator !=(VType? a, VType? b)
	{
		return !(a == b);
	}
}
