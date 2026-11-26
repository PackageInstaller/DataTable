using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

namespace Azur.Core.MMap;

public struct ConfigAnimatorTimelineBindModelBehaviorData : IAzurConfig, IConfigAnimatorTimelineBehaviorData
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

	public int bodySize => 59;

	public Hash128Key fingerprint => new Hash128Key(6405529558160336316uL, 17682204519975879688uL);

	public VString behaviorTypeVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string behaviorType => behaviorTypeVS.value;

	public VString bindTargetVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 4);

	public string bindTarget => bindTargetVS.value;

	public VString targetPathVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 8);

	public string targetPath => targetPathVS.value;

	public ConfigArray<ConfigEffectCondition> effectConditions => AzurConfigReadHelper.ReadArray<ConfigEffectCondition>(_pointerOffset, 12);

	public AnimatorTimelineBehaviorData.EEffectBlendType effectBlendType => (AnimatorTimelineBehaviorData.EEffectBlendType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public int weaponIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public int animationStartFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public int childMotionMask => AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int delayEffectFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public int weaponId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public float canStartWeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 48);

	public float canStopWeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 52);

	public bool useHeroWeaponSkin => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 56);

	public bool isLoop => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 57);

	public bool manualBindModel => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 58);

	public static bool operator ==(ConfigAnimatorTimelineBindModelBehaviorData a, ConfigAnimatorTimelineBindModelBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigAnimatorTimelineBindModelBehaviorData a, ConfigAnimatorTimelineBindModelBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigAnimatorTimelineBindModelBehaviorData? a, ConfigAnimatorTimelineBindModelBehaviorData? b)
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

	public static bool operator !=(ConfigAnimatorTimelineBindModelBehaviorData? a, ConfigAnimatorTimelineBindModelBehaviorData? b)
	{
		return !(a == b);
	}
}
