using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigReboundConfig : IAzurConfig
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

	public int bodySize => 25;

	public Hash128Key fingerprint => new Hash128Key(3199661931238086291uL, 4011303924267909979uL);

	public ConfigArray<UObjectId> injectToTargetElements => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 0);

	public ConfigArray<UObjectId> injectToSelfElements => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 4);

	public int skillId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public int subSkillIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public int whitelistTrackGroups => AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public int priority => AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public bool enableTrackGroupWhitelist => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 24);

	public static bool operator ==(ConfigReboundConfig a, ConfigReboundConfig b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigReboundConfig a, ConfigReboundConfig b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigReboundConfig? a, ConfigReboundConfig? b)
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

	public static bool operator !=(ConfigReboundConfig? a, ConfigReboundConfig? b)
	{
		return !(a == b);
	}
}
