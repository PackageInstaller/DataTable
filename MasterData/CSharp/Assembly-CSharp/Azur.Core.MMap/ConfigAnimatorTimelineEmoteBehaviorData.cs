using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

namespace Azur.Core.MMap;

public struct ConfigAnimatorTimelineEmoteBehaviorData : IAzurConfig, IConfigAnimatorTimelineBehaviorData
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

	public int bodySize => 55;

	public Hash128Key fingerprint => new Hash128Key(3678843159931580063uL, 14376071965802023247uL);

	public VString behaviorTypeVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string behaviorType => behaviorTypeVS.value;

	public ConfigArray<ConfigMountFoodToFaceConfig> mountFoodToFaceConfigs => AzurConfigReadHelper.ReadArray<ConfigMountFoodToFaceConfig>(_pointerOffset, 4);

	public ConfigArray<ConfigEffectCondition> effectConditions => AzurConfigReadHelper.ReadArray<ConfigEffectCondition>(_pointerOffset, 8);

	public AnimatorTimelineBehaviorData.EEffectBlendType effectBlendType => (AnimatorTimelineBehaviorData.EEffectBlendType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public EmoteIndexType moteIndexType => (EmoteIndexType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public EmoteIndexType eyeEmote => (EmoteIndexType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public EmoteIndexType mouthEmote => (EmoteIndexType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public int delayEffectFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int childMotionMask => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public float canStartWeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 44);

	public float canStopWeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 48);

	public bool resetToNormal => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 52);

	public bool separateConfig => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 53);

	public bool mountFoodToFaceConfigsEnabled => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 54);

	public static bool operator ==(ConfigAnimatorTimelineEmoteBehaviorData a, ConfigAnimatorTimelineEmoteBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigAnimatorTimelineEmoteBehaviorData a, ConfigAnimatorTimelineEmoteBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigAnimatorTimelineEmoteBehaviorData? a, ConfigAnimatorTimelineEmoteBehaviorData? b)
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

	public static bool operator !=(ConfigAnimatorTimelineEmoteBehaviorData? a, ConfigAnimatorTimelineEmoteBehaviorData? b)
	{
		return !(a == b);
	}
}
