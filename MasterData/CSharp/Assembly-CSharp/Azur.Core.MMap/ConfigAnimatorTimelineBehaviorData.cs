using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

namespace Azur.Core.MMap;

public struct ConfigAnimatorTimelineBehaviorData : IAzurConfig, IConfigAnimatorTimelineBehaviorData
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

	public int bodySize => 36;

	public Hash128Key fingerprint => new Hash128Key(13272073927172820797uL, 6832700722554683196uL);

	public VString behaviorTypeVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string behaviorType => behaviorTypeVS.value;

	public ConfigArray<ConfigEffectCondition> effectConditions => AzurConfigReadHelper.ReadArray<ConfigEffectCondition>(_pointerOffset, 4);

	public AnimatorTimelineBehaviorData.EEffectBlendType effectBlendType => (AnimatorTimelineBehaviorData.EEffectBlendType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public int delayEffectFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public int childMotionMask => AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public float canStartWeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 28);

	public float canStopWeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 32);

	public static bool operator ==(ConfigAnimatorTimelineBehaviorData a, ConfigAnimatorTimelineBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigAnimatorTimelineBehaviorData a, ConfigAnimatorTimelineBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigAnimatorTimelineBehaviorData? a, ConfigAnimatorTimelineBehaviorData? b)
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

	public static bool operator !=(ConfigAnimatorTimelineBehaviorData? a, ConfigAnimatorTimelineBehaviorData? b)
	{
		return !(a == b);
	}
}
