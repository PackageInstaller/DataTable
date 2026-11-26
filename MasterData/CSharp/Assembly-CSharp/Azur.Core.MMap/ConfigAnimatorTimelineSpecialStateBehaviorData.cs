using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

namespace Azur.Core.MMap;

public struct ConfigAnimatorTimelineSpecialStateBehaviorData : IAzurConfig, IConfigAnimatorTimelineBehaviorData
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

	public int bodySize => 51;

	public Hash128Key fingerprint => new Hash128Key(17694061834206447529uL, 8958089601421163801uL);

	public VString effectNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string effectName => effectNameVS.value;

	public VString skinMeshNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 4);

	public string skinMeshName => skinMeshNameVS.value;

	public VString behaviorTypeVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 8);

	public string behaviorType => behaviorTypeVS.value;

	public ConfigArray<ConfigEffectCondition> effectConditions => AzurConfigReadHelper.ReadArray<ConfigEffectCondition>(_pointerOffset, 12);

	public AnimatorTimelineBehaviorData.EEffectBlendType effectBlendType => (AnimatorTimelineBehaviorData.EEffectBlendType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public int delayEffectFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public int childMotionMask => AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public float canStopWeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 36);

	public float canStartWeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 40);

	public bool isLoop => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 44);

	public bool operateSkinMesh => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 45);

	public bool active => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 46);

	public bool operateEffect => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 47);

	public bool hideModel => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 48);

	public bool skinMeshActive => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 49);

	public bool ignoreCollision => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 50);

	public static bool operator ==(ConfigAnimatorTimelineSpecialStateBehaviorData a, ConfigAnimatorTimelineSpecialStateBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigAnimatorTimelineSpecialStateBehaviorData a, ConfigAnimatorTimelineSpecialStateBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigAnimatorTimelineSpecialStateBehaviorData? a, ConfigAnimatorTimelineSpecialStateBehaviorData? b)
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

	public static bool operator !=(ConfigAnimatorTimelineSpecialStateBehaviorData? a, ConfigAnimatorTimelineSpecialStateBehaviorData? b)
	{
		return !(a == b);
	}
}
