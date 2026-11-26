using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

namespace Azur.Core.MMap;

public struct ConfigAnimatorTimelineSoundBehaviorData : IAzurConfig, IConfigAnimatorTimelineBehaviorData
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

	public int bodySize => 74;

	public Hash128Key fingerprint => new Hash128Key(9776012350082768069uL, 10369278897467622949uL);

	public VString audioEventNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string audioEventName => audioEventNameVS.value;

	public VString audioEventName_3PVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 4);

	public string audioEventName_3P => audioEventName_3PVS.value;

	public VString behaviorTypeVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 8);

	public string behaviorType => behaviorTypeVS.value;

	public ConfigArray<ConfigAnimatorTimelineCountAudioEntry> countAudioEntries => AzurConfigReadHelper.ReadArray<ConfigAnimatorTimelineCountAudioEntry>(_pointerOffset, 12);

	public ConfigArray<ConfigEffectCondition> effectConditions => AzurConfigReadHelper.ReadArray<ConfigEffectCondition>(_pointerOffset, 16);

	public AnimatorTimelineSoundBehaviorData.EAudioCDMode cdMode => (AnimatorTimelineSoundBehaviorData.EAudioCDMode)AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public AnimatorTimelineBehaviorData.EEffectBlendType effectBlendType => (AnimatorTimelineBehaviorData.EEffectBlendType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public int fadeOutDuration => AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int delayEffectFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public int cdAddOffsetTime => AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public int cdDevOffsetTime => AzurConfigReadHelper.ReadInt32(_pointerOffset, 48);

	public int cdTime => AzurConfigReadHelper.ReadInt32(_pointerOffset, 52);

	public int childMotionMask => AzurConfigReadHelper.ReadInt32(_pointerOffset, 56);

	public float canStartWeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 60);

	public float canStopWeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 64);

	public bool useGroupCountCondition => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 68);

	public bool fadeOut => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 69);

	public bool loop => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 70);

	public bool cdGlobal => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 71);

	public bool cdOpen => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 72);

	public bool withTimeline => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 73);

	public static bool operator ==(ConfigAnimatorTimelineSoundBehaviorData a, ConfigAnimatorTimelineSoundBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigAnimatorTimelineSoundBehaviorData a, ConfigAnimatorTimelineSoundBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigAnimatorTimelineSoundBehaviorData? a, ConfigAnimatorTimelineSoundBehaviorData? b)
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

	public static bool operator !=(ConfigAnimatorTimelineSoundBehaviorData? a, ConfigAnimatorTimelineSoundBehaviorData? b)
	{
		return !(a == b);
	}
}
