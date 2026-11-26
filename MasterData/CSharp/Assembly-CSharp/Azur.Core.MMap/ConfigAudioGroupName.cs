using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigAudioGroupName : IAzurConfig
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

	public Hash128Key fingerprint => new Hash128Key(18210630094592849370uL, 11107674145463237986uL);

	public VString groupNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string groupName => groupNameVS.value;

	public VString thirdGroupNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 4);

	public string thirdGroupName => thirdGroupNameVS.value;

	public static bool operator ==(ConfigAudioGroupName a, ConfigAudioGroupName b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigAudioGroupName a, ConfigAudioGroupName b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigAudioGroupName? a, ConfigAudioGroupName? b)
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

	public static bool operator !=(ConfigAudioGroupName? a, ConfigAudioGroupName? b)
	{
		return !(a == b);
	}
}
