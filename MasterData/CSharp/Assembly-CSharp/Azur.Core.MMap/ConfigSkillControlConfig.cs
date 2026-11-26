using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigSkillControlConfig : IAzurConfig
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

	public int bodySize => 16;

	public Hash128Key fingerprint => new Hash128Key(6590883418417868921uL, 9121928790077669674uL);

	public ConfigArray<ConfigResourceMap> skillResourceMaps => AzurConfigReadHelper.ReadArray<ConfigResourceMap>(_pointerOffset, 0);

	public ConfigResourceMap skillResourceMap => new ConfigResourceMap
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 4)
	};

	public ConfigSkillControlData skillControlData => new ConfigSkillControlData
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 8)
	};

	public int unitId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public static bool operator ==(ConfigSkillControlConfig a, ConfigSkillControlConfig b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigSkillControlConfig a, ConfigSkillControlConfig b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigSkillControlConfig? a, ConfigSkillControlConfig? b)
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

	public static bool operator !=(ConfigSkillControlConfig? a, ConfigSkillControlConfig? b)
	{
		return !(a == b);
	}
}
