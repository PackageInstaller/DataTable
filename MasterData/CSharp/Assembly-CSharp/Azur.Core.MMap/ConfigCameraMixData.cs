using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigCameraMixData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 78;

	public Hash128Key fingerprint => new Hash128Key(16795354956564830197uL, 13898360192536307009uL);

	public VString cameraVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string camera => cameraVS.value;

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 4);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 8);

	public ConfigArray<ConfigCameraMixTargetData> lookAtTarget => AzurConfigReadHelper.ReadArray<ConfigCameraMixTargetData>(_pointerOffset, 12);

	public ConfigMyCurve exitCurves => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 16)
	};

	public ConfigMyCurve enterCurves => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 20)
	};

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public int enterTime => AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int remainTime => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public int weight => AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 48);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 52);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 56);

	public int exitTime => AzurConfigReadHelper.ReadInt32(_pointerOffset, 60);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 64);

	public bool needExitTime => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 68);

	public bool needExitCurves => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 69);

	public bool needEnterTime => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 70);

	public bool needEnterCurves => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 71);

	public bool needWeight => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 72);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 73);

	public bool needRemainTime => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 74);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 75);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 76);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 77);

	public static bool operator ==(ConfigCameraMixData a, ConfigCameraMixData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigCameraMixData a, ConfigCameraMixData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigCameraMixData? a, ConfigCameraMixData? b)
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

	public static bool operator !=(ConfigCameraMixData? a, ConfigCameraMixData? b)
	{
		return !(a == b);
	}
}
