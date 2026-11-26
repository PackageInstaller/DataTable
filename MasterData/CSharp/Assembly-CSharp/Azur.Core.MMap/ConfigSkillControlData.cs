using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigSkillControlData : IAzurConfig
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

	public int bodySize => 14;

	public Hash128Key fingerprint => new Hash128Key(7612425963172911225uL, 11892601518743700826uL);

	public ConfigArray<ConfigSkillPlayerData> skillPlayers => AzurConfigReadHelper.ReadArray<ConfigSkillPlayerData>(_pointerOffset, 0);

	public int skillId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 4);

	public int framePerSecond => AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public bool playOnAwake => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 12);

	public bool switchByMoveType => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 13);

	public static bool operator ==(ConfigSkillControlData a, ConfigSkillControlData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigSkillControlData a, ConfigSkillControlData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigSkillControlData? a, ConfigSkillControlData? b)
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

	public static bool operator !=(ConfigSkillControlData? a, ConfigSkillControlData? b)
	{
		return !(a == b);
	}
}
