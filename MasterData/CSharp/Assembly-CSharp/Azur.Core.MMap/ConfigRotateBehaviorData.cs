using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigRotateBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 87;

	public Hash128Key fingerprint => new Hash128Key(17653282930957806459uL, 4665367035557750426uL);

	public VString aimTransformVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string aimTransform => aimTransformVS.value;

	public VString recordPositionIndexVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 4);

	public string recordPositionIndex => recordPositionIndexVS.value;

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 8);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 12);

	public ConfigMyCurve curve => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 16)
	};

	public RotateBehaviorData.RotateType rotateType => (RotateBehaviorData.RotateType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public RotateBehaviorData.TargetType targetType => (RotateBehaviorData.TargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public int acceleratorFrameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 48);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 52);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 56);

	public float maxRotateAngle => AzurConfigReadHelper.ReadSingle(_pointerOffset, 60);

	public float minDisThreshold => AzurConfigReadHelper.ReadSingle(_pointerOffset, 64);

	public float offsetAngle => AzurConfigReadHelper.ReadSingle(_pointerOffset, 68);

	public float maxRotateSpeed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 72);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 76);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 77);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 78);

	public bool checkOnce => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 79);

	public bool leftAim => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 80);

	public bool enableIK => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 81);

	public bool ignoreLookAt => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 82);

	public bool checkMinDisThreshold => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 83);

	public bool recordFacing => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 84);

	public bool rightAim => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 85);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 86);

	public static bool operator ==(ConfigRotateBehaviorData a, ConfigRotateBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigRotateBehaviorData a, ConfigRotateBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigRotateBehaviorData? a, ConfigRotateBehaviorData? b)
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

	public static bool operator !=(ConfigRotateBehaviorData? a, ConfigRotateBehaviorData? b)
	{
		return !(a == b);
	}
}
