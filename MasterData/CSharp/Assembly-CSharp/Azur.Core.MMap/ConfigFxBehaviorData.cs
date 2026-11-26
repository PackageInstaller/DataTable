using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigFxBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 113;

	public Hash128Key fingerprint => new Hash128Key(16470175441720133795uL, 9045027359907700547uL);

	public MyVector3 paramVector3 => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 0);

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 24);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public VString stringParam1VS => AzurConfigReadHelper.ReadVString(_pointerOffset, 28);

	public string stringParam1 => stringParam1VS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 32);

	public ConfigMyCurve animationCurve1 => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 36)
	};

	public ConfigMyCurve animationCurve2 => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 40)
	};

	public EFxBehaviorType fxBehaviorType => (EFxBehaviorType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 48);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 52);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 56);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 60);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 64);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 68);

	public int intParam1 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 72);

	public int chargingIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 76);

	public int chargingCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 80);

	public int intParam5 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 84);

	public int intParam4 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 88);

	public int intParam3 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 92);

	public int intParam2 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 96);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 100);

	public float floatParam1 => AzurConfigReadHelper.ReadSingle(_pointerOffset, 104);

	public bool boolParam1 => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 108);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 109);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 110);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 111);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 112);

	public static bool operator ==(ConfigFxBehaviorData a, ConfigFxBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigFxBehaviorData a, ConfigFxBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigFxBehaviorData? a, ConfigFxBehaviorData? b)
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

	public static bool operator !=(ConfigFxBehaviorData? a, ConfigFxBehaviorData? b)
	{
		return !(a == b);
	}
}
