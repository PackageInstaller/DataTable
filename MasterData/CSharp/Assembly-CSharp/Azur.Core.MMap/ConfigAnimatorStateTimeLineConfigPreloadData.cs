using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigAnimatorStateTimeLineConfigPreloadData : IAzurConfig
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

	public Hash128Key fingerprint => new Hash128Key(7656000784214212205uL, 15524879609709744181uL);

	public ConfigArray<ConfigTimelinePath> timelinePaths => AzurConfigReadHelper.ReadArray<ConfigTimelinePath>(_pointerOffset, 0);

	public ConfigArray<ConfigAnimatorTimelineAudioGroupInfo> entityAudioGroups => AzurConfigReadHelper.ReadArray<ConfigAnimatorTimelineAudioGroupInfo>(_pointerOffset, 4);

	public ConfigArray<ConfigAnimatorTimelineAudioGroupInfo> configAudioGroups => AzurConfigReadHelper.ReadArray<ConfigAnimatorTimelineAudioGroupInfo>(_pointerOffset, 8);

	public ConfigResourceMap resourceMap => new ConfigResourceMap
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 12)
	};

	public static bool operator ==(ConfigAnimatorStateTimeLineConfigPreloadData a, ConfigAnimatorStateTimeLineConfigPreloadData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigAnimatorStateTimeLineConfigPreloadData a, ConfigAnimatorStateTimeLineConfigPreloadData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigAnimatorStateTimeLineConfigPreloadData? a, ConfigAnimatorStateTimeLineConfigPreloadData? b)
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

	public static bool operator !=(ConfigAnimatorStateTimeLineConfigPreloadData? a, ConfigAnimatorStateTimeLineConfigPreloadData? b)
	{
		return !(a == b);
	}
}
