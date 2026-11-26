using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigActionModifyCustomVariable : IAzurConfig
{
	private int _pointerOffset;

	public int pointerOffset
	{
		get
		{
			return _pointerOffset;
		}
		set
		{
			_pointerOffset = value;
		}
	}

	public bool isValidConfig => _pointerOffset > 0;

	public int bodySize => 4;

	public Hash128Key fingerprint => new Hash128Key(426077005967285501uL, 4559585825763873683uL);

	public ConfigArray<ConfigCustomVariable_ActionModifyCustomVariable> customVariables => AzurConfigReadHelper.ReadArray<ConfigCustomVariable_ActionModifyCustomVariable>(_pointerOffset, 0);

	public static bool operator ==(ConfigActionModifyCustomVariable a, ConfigActionModifyCustomVariable b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigActionModifyCustomVariable a, ConfigActionModifyCustomVariable b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigActionModifyCustomVariable? a, ConfigActionModifyCustomVariable? b)
	{
		if (!a.HasValue)
		{
			if (b.HasValue)
			{
				return b.Value._pointerOffset == 0;
			}
			return true;
		}
		if (!b.HasValue)
		{
			return a.Value._pointerOffset == 0;
		}
		return a.Value._pointerOffset == b.Value._pointerOffset;
	}

	public static bool operator !=(ConfigActionModifyCustomVariable? a, ConfigActionModifyCustomVariable? b)
	{
		return !(a == b);
	}
}
