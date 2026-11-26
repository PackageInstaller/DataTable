using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

namespace Azur.Core.MMap;

public struct ConfigAnimatorTimelineEntityGroupCountBehaviorData : IAzurConfig, IConfigAnimatorTimelineBehaviorData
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

	public int bodySize => 44;

	public Hash128Key fingerprint => new Hash128Key(3268692739958456064uL, 9967593383937820035uL);

	public VString entityAudioGroupIdVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string entityAudioGroupId => entityAudioGroupIdVS.value;

	public VString behaviorTypeVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 4);

	public string behaviorType => behaviorTypeVS.value;

	public ConfigArray<ConfigEffectCondition> effectConditions => AzurConfigReadHelper.ReadArray<ConfigEffectCondition>(_pointerOffset, 8);

	public AnimatorTimelineCountGroupScope groupScope => (AnimatorTimelineCountGroupScope)AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public AnimatorTimelineBehaviorData.EEffectBlendType effectBlendType => (AnimatorTimelineBehaviorData.EEffectBlendType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public int delayEffectFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int childMotionMask => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public float canStartWeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 36);

	public float canStopWeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 40);

	public static bool operator ==(ConfigAnimatorTimelineEntityGroupCountBehaviorData a, ConfigAnimatorTimelineEntityGroupCountBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigAnimatorTimelineEntityGroupCountBehaviorData a, ConfigAnimatorTimelineEntityGroupCountBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigAnimatorTimelineEntityGroupCountBehaviorData? a, ConfigAnimatorTimelineEntityGroupCountBehaviorData? b)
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

	public static bool operator !=(ConfigAnimatorTimelineEntityGroupCountBehaviorData? a, ConfigAnimatorTimelineEntityGroupCountBehaviorData? b)
	{
		return !(a == b);
	}
}
