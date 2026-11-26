using Azur.Core.Collection;
using Lengs.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigPreCheckBehaviorV2Data : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 137;

	public Hash128Key fingerprint => new Hash128Key(15693725965134355663uL, 8869937659530697377uL);

	public MyVector3 size => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 0);

	public MyVector3 euler => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 24);

	public MyVector3 offset => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 48);

	public VString bindTransformNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 72);

	public string bindTransformName => bindTransformNameVS.value;

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 76);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<ConfigKeyFrameData_PreCheckBehaviorV2Data> keyFrameDatas => AzurConfigReadHelper.ReadArray<ConfigKeyFrameData_PreCheckBehaviorV2Data>(_pointerOffset, 80);

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 84);

	public EElementInjectType injectType => (EElementInjectType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 88);

	public PreCheckBehaviorV2Data.EInjectDirectlyTargetType injectDirectlyTargetType => (PreCheckBehaviorV2Data.EInjectDirectlyTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 92);

	public PreCheckBehaviorV2Data.ELockType lockType => (PreCheckBehaviorV2Data.ELockType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 96);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 100);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 104);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 108);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 112);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 116);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 120);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 124);

	public float ringAngle => AzurConfigReadHelper.ReadSingle(_pointerOffset, 128);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 132);

	public bool unFollow => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 133);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 134);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 135);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 136);

	public static bool operator ==(ConfigPreCheckBehaviorV2Data a, ConfigPreCheckBehaviorV2Data b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigPreCheckBehaviorV2Data a, ConfigPreCheckBehaviorV2Data b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigPreCheckBehaviorV2Data? a, ConfigPreCheckBehaviorV2Data? b)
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

	public static bool operator !=(ConfigPreCheckBehaviorV2Data? a, ConfigPreCheckBehaviorV2Data? b)
	{
		return !(a == b);
	}
}
