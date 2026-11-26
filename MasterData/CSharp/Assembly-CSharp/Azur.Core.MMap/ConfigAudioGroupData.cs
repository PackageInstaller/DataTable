using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigAudioGroupData : IAzurConfig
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

	public int bodySize => 8;

	public Hash128Key fingerprint => new Hash128Key(14092886061803643581uL, 16668658655977638995uL);

	public ConfigArray<VString> GroupData => AzurConfigReadHelper.ReadArray<VString>(_pointerOffset, 0);

	public ConfigArray<ConfigAudioGroupName> groupDatas => AzurConfigReadHelper.ReadArray<ConfigAudioGroupName>(_pointerOffset, 4);

	public static bool operator ==(ConfigAudioGroupData a, ConfigAudioGroupData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigAudioGroupData a, ConfigAudioGroupData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigAudioGroupData? a, ConfigAudioGroupData? b)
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

	public static bool operator !=(ConfigAudioGroupData? a, ConfigAudioGroupData? b)
	{
		return !(a == b);
	}
}
