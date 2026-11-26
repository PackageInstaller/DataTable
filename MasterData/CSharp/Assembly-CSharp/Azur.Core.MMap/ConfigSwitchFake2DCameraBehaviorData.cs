using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigSwitchFake2DCameraBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 84;

	public Hash128Key fingerprint => new Hash128Key(18184805210210736299uL, 7857077440625691901uL);

	public MyVector3 offset => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 0);

	public VString cameraVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 24);

	public string camera => cameraVS.value;

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 28);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 32);

	public ConfigAnimationCurve blendCurve => new ConfigAnimationCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 36)
	};

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public int blendTime => AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 48);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 52);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 56);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 60);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 64);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 68);

	public float fov => AzurConfigReadHelper.ReadSingle(_pointerOffset, 72);

	public float distance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 76);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 80);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 81);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 82);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 83);

	public static bool operator ==(ConfigSwitchFake2DCameraBehaviorData a, ConfigSwitchFake2DCameraBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigSwitchFake2DCameraBehaviorData a, ConfigSwitchFake2DCameraBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigSwitchFake2DCameraBehaviorData? a, ConfigSwitchFake2DCameraBehaviorData? b)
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

	public static bool operator !=(ConfigSwitchFake2DCameraBehaviorData? a, ConfigSwitchFake2DCameraBehaviorData? b)
	{
		return !(a == b);
	}
}
