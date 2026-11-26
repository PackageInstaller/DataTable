using System;

namespace Azur.Core.MMap;

public struct ConfigObject : IEquatable<ConfigObject>
{
	public int pointerOffset;

	public VType type;

	public bool isValid
	{
		get
		{
			if (pointerOffset > 0)
			{
				return type.typeName != VString.Invalid;
			}
			return false;
		}
	}

	public Type runtimeType => type.runtimeType;

	public ConfigObject(int pointerOffset, Type configType)
	{
		this.pointerOffset = pointerOffset;
		type = new VType(configType);
	}

	public ConfigObject(int pointerOffset, VType type)
	{
		this.pointerOffset = pointerOffset;
		this.type = type;
	}

	public bool Equals(ConfigObject other)
	{
		return pointerOffset == other.pointerOffset;
	}

	public TConfig ReadAs<TConfig>() where TConfig : unmanaged, IAzurConfig
	{
		if (!isValid)
		{
			throw new Exception("The ConfigObject is invalid!");
		}
		if (typeof(TConfig) != runtimeType)
		{
			throw new Exception($"Cant read config from {runtimeType} to {typeof(TConfig)}");
		}
		return new TConfig
		{
			pointerOffset = pointerOffset
		};
	}

	public TConfig TryReadAs<TConfig>() where TConfig : unmanaged, IAzurConfig
	{
		TConfig result = default;
		if (isValid && typeof(TConfig) == runtimeType)
		{
			result.pointerOffset = pointerOffset;
		}
		return result;
	}

	public static bool operator ==(ConfigObject a, ConfigObject b)
	{
		if (a.pointerOffset == b.pointerOffset)
		{
			return a.type == b.type;
		}
		return false;
	}

	public static bool operator !=(ConfigObject a, ConfigObject b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigObject? a, ConfigObject? b)
	{
		if (!a.HasValue)
		{
			if (b.HasValue)
			{
				return !b.Value.isValid;
			}
			return true;
		}
		if (!b.HasValue)
		{
			return !a.Value.isValid;
		}
		return a.Value == b.Value;
	}

	public static bool operator !=(ConfigObject? a, ConfigObject? b)
	{
		return !(a == b);
	}
}
