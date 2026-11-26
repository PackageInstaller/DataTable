using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

namespace Azur.Core.MMap;

public struct ConfigAnimatorTimelineCountAudioEntry : IAzurConfig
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

	public int bodySize => 24;

	public Hash128Key fingerprint => new Hash128Key(895047128526734859uL, 13828550313643992715uL);

	public VString audioEventNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string audioEventName => audioEventNameVS.value;

	public VString audioEventName_3PVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 4);

	public string audioEventName_3P => audioEventName_3PVS.value;

	public AnimatorTimelineBehaviorData.EEffectCompareType compareType => (AnimatorTimelineBehaviorData.EEffectCompareType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public int compareValue => AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public int compareRangeX => AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public int compareRangeY => AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public static bool operator ==(ConfigAnimatorTimelineCountAudioEntry a, ConfigAnimatorTimelineCountAudioEntry b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigAnimatorTimelineCountAudioEntry a, ConfigAnimatorTimelineCountAudioEntry b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigAnimatorTimelineCountAudioEntry? a, ConfigAnimatorTimelineCountAudioEntry? b)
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

	public static bool operator !=(ConfigAnimatorTimelineCountAudioEntry? a, ConfigAnimatorTimelineCountAudioEntry? b)
	{
		return !(a == b);
	}
}
