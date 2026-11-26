using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

namespace Azur.Core.MMap;

public struct ConfigRuntimeAnimatorTimelineData : IAzurConfig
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

	public int bodySize => 20;

	public Hash128Key fingerprint => new Hash128Key(18220121442835917046uL, 5758466538472705680uL);

	public VString audioGroupIdVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string audioGroupId => audioGroupIdVS.value;

	public ConfigArray<UObjectId> behaviorDataList => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 4);

	public AnimatorTimelineAudioGroupScope audioGroupScope => (AnimatorTimelineAudioGroupScope)AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public int overrideId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public static bool operator ==(ConfigRuntimeAnimatorTimelineData a, ConfigRuntimeAnimatorTimelineData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigRuntimeAnimatorTimelineData a, ConfigRuntimeAnimatorTimelineData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigRuntimeAnimatorTimelineData? a, ConfigRuntimeAnimatorTimelineData? b)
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

	public static bool operator !=(ConfigRuntimeAnimatorTimelineData? a, ConfigRuntimeAnimatorTimelineData? b)
	{
		return !(a == b);
	}
}
