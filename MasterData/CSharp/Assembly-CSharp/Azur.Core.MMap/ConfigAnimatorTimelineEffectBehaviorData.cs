using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigAnimatorTimelineEffectBehaviorData : IAzurConfig, IConfigAnimatorTimelineBehaviorData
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

	public int bodySize => 150;

	public Hash128Key fingerprint => new Hash128Key(16441149597365541576uL, 11197546748096811134uL);

	public Vector3 scale => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 0);

	public Vector3 euler => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 12);

	public Vector3 offset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 24);

	public VString audioPackNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 36);

	public string audioPackName => audioPackNameVS.value;

	public VString behaviorTypeVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 40);

	public string behaviorType => behaviorTypeVS.value;

	public VString targetBoneNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 44);

	public string targetBoneName => targetBoneNameVS.value;

	public VString paramNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 48);

	public string paramName => paramNameVS.value;

	public VString mediaPackNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 52);

	public string mediaPackName => mediaPackNameVS.value;

	public VString pathVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 56);

	public string path => pathVS.value;

	public VString bindPointVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 60);

	public string bindPoint => bindPointVS.value;

	public ConfigArray<ConfigEffectCondition> effectConditions => AzurConfigReadHelper.ReadArray<ConfigEffectCondition>(_pointerOffset, 64);

	public EEffectBindTarget effectBindTarget => (EEffectBindTarget)AzurConfigReadHelper.ReadInt32(_pointerOffset, 68);

	public AnimatorTimelineBehaviorData.EEffectBlendType effectBlendType => (AnimatorTimelineBehaviorData.EEffectBlendType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 72);

	public EEffectRotateType rotateType => (EEffectRotateType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 76);

	public EffectType effectType => (EffectType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 80);

	public int duration => AzurConfigReadHelper.ReadInt32(_pointerOffset, 84);

	public int effectScaleType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 88);

	public int effectStartFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 92);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 96);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 100);

	public int childMotionMask => AzurConfigReadHelper.ReadInt32(_pointerOffset, 104);

	public int effectBindType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 108);

	public int delayEffectFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 112);

	public int layer => AzurConfigReadHelper.ReadInt32(_pointerOffset, 116);

	public float canStartWeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 120);

	public float canStopWeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 124);

	public float paramMinValue => AzurConfigReadHelper.ReadSingle(_pointerOffset, 128);

	public float paramMaxValue => AzurConfigReadHelper.ReadSingle(_pointerOffset, 132);

	public bool freeOnStatePreExit => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 136);

	public bool setTarget => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 137);

	public bool timelineEffect => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 138);

	public bool isLoop => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 139);

	public bool baseOnParam => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 140);

	public bool manualUpdate => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 141);

	public bool autoUpdate => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 142);

	public bool ownDeadRemove => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 143);

	public bool isScaleByModelScale => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 144);

	public bool freezeRotZ => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 145);

	public bool freezeRotY => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 146);

	public bool freezeRotX => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 147);

	public bool useBone => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 148);

	public bool exitEffect => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 149);

	public static bool operator ==(ConfigAnimatorTimelineEffectBehaviorData a, ConfigAnimatorTimelineEffectBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigAnimatorTimelineEffectBehaviorData a, ConfigAnimatorTimelineEffectBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigAnimatorTimelineEffectBehaviorData? a, ConfigAnimatorTimelineEffectBehaviorData? b)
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

	public static bool operator !=(ConfigAnimatorTimelineEffectBehaviorData? a, ConfigAnimatorTimelineEffectBehaviorData? b)
	{
		return !(a == b);
	}
}
