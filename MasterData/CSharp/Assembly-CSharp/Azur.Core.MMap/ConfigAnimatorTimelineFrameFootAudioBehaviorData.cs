using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

namespace Azur.Core.MMap;

public struct ConfigAnimatorTimelineFrameFootAudioBehaviorData : IAzurConfig, IConfigAnimatorTimelineBehaviorData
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

	public int bodySize => 52;

	public Hash128Key fingerprint => new Hash128Key(7242829944683337772uL, 18244323626889579690uL);

	public VString audioEventVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string audioEvent => audioEventVS.value;

	public VString audioEvent_3PVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 4);

	public string audioEvent_3P => audioEvent_3PVS.value;

	public VString behaviorTypeVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 8);

	public string behaviorType => behaviorTypeVS.value;

	public ConfigArray<ConfigEffectCondition> effectConditions => AzurConfigReadHelper.ReadArray<ConfigEffectCondition>(_pointerOffset, 12);

	public AnimatorTimelineBehaviorData.EEffectBlendType effectBlendType => (AnimatorTimelineBehaviorData.EEffectBlendType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public int fadeOutDuration => AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int delayEffectFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public int childMotionMask => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public float canStartWeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 40);

	public float canStopWeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 44);

	public bool loop => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 48);

	public bool ignoreDistance => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 49);

	public bool withTimeline => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 50);

	public bool fadeOut => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 51);

	public static bool operator ==(ConfigAnimatorTimelineFrameFootAudioBehaviorData a, ConfigAnimatorTimelineFrameFootAudioBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigAnimatorTimelineFrameFootAudioBehaviorData a, ConfigAnimatorTimelineFrameFootAudioBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigAnimatorTimelineFrameFootAudioBehaviorData? a, ConfigAnimatorTimelineFrameFootAudioBehaviorData? b)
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

	public static bool operator !=(ConfigAnimatorTimelineFrameFootAudioBehaviorData? a, ConfigAnimatorTimelineFrameFootAudioBehaviorData? b)
	{
		return !(a == b);
	}
}
