using Azur.Core.Collection;
using Azur.GlobalDefine;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigEffectBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 205;

	public Hash128Key fingerprint => new Hash128Key(3874211113019863200uL, 7137536177466241316uL);

	public MyVector3 raycastLaunchEuler => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 0);

	public MyVector3 noTargetOffset => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 24);

	public MyVector3 effectScale => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 48);

	public MyVector3 raycastLaunchOffset => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 72);

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 96);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public VString recordPositionIndexVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 100);

	public string recordPositionIndex => recordPositionIndexVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 104);

	public ConfigElementEffect effect => new ConfigElementEffect
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 108)
	};

	public EEffectBindTarget effectBindTarget => (EEffectBindTarget)AzurConfigReadHelper.ReadInt32(_pointerOffset, 112);

	public ELayerBit raycastLayerMask => (ELayerBit)AzurConfigReadHelper.ReadInt32(_pointerOffset, 116);

	public EffectBehaviorData.EPositionType positionType => (EffectBehaviorData.EPositionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 120);

	public EffectType effectType => (EffectType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 124);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 128);

	public int preloadCnt => AzurConfigReadHelper.ReadInt32(_pointerOffset, 132);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 136);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 140);

	public int effectStartFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 144);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 148);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 152);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 156);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 160);

	public float raycastMinDistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 164);

	public float raycastMaxDistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 168);

	public float onGroundMinHeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 172);

	public float playSpeedRatio => AzurConfigReadHelper.ReadSingle(_pointerOffset, 176);

	public float onGroundMaxHeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 180);

	public float verticalAngleDownLimit => AzurConfigReadHelper.ReadSingle(_pointerOffset, 184);

	public float verticalAngleUpLimit => AzurConfigReadHelper.ReadSingle(_pointerOffset, 188);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 192);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 193);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 194);

	public bool exitEffect => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 195);

	public bool verticalFollowTarget => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 196);

	public bool ignoreEntityFade => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 197);

	public bool setTarget => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 198);

	public bool useBindBone => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 199);

	public bool onGround => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 200);

	public bool autoUpdate => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 201);

	public bool timelineEffect => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 202);

	public bool useRaycast => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 203);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 204);

	public static bool operator ==(ConfigEffectBehaviorData a, ConfigEffectBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigEffectBehaviorData a, ConfigEffectBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigEffectBehaviorData? a, ConfigEffectBehaviorData? b)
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

	public static bool operator !=(ConfigEffectBehaviorData? a, ConfigEffectBehaviorData? b)
	{
		return !(a == b);
	}
}
