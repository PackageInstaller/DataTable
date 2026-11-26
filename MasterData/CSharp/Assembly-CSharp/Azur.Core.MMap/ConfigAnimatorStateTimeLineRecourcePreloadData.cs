using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigAnimatorStateTimeLineRecourcePreloadData : IAzurConfig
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

	public Hash128Key fingerprint => new Hash128Key(15353593496670097552uL, 16793881660246670810uL);

	public ConfigResourceMap resource => new ConfigResourceMap
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 0)
	};

	public static bool operator ==(ConfigAnimatorStateTimeLineRecourcePreloadData a, ConfigAnimatorStateTimeLineRecourcePreloadData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigAnimatorStateTimeLineRecourcePreloadData a, ConfigAnimatorStateTimeLineRecourcePreloadData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigAnimatorStateTimeLineRecourcePreloadData? a, ConfigAnimatorStateTimeLineRecourcePreloadData? b)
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

	public static bool operator !=(ConfigAnimatorStateTimeLineRecourcePreloadData? a, ConfigAnimatorStateTimeLineRecourcePreloadData? b)
	{
		return !(a == b);
	}
}
