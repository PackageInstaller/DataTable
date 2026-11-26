using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigSpecialCameraBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 80;

	public Hash128Key fingerprint => new Hash128Key(4153142526541811197uL, 10011194333026260054uL);

	public VString cameraVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string camera => cameraVS.value;

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 4);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 8);

	public ConfigMyCurve blendCurve => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 12)
	};

	public ConfigMyCurve lookAtBlendCurve => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 16)
	};

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public int lookAtBlendFrameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public int blendTime => AzurConfigReadHelper.ReadInt32(_pointerOffset, 48);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 52);

	public float cameraVerticalValue => AzurConfigReadHelper.ReadSingle(_pointerOffset, 56);

	public float cameraDistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 60);

	public float cameraFOV => AzurConfigReadHelper.ReadSingle(_pointerOffset, 64);

	public float offsetRatio => AzurConfigReadHelper.ReadSingle(_pointerOffset, 68);

	public float weight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 72);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 76);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 77);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 78);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 79);

	public static bool operator ==(ConfigSpecialCameraBehaviorData a, ConfigSpecialCameraBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigSpecialCameraBehaviorData a, ConfigSpecialCameraBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigSpecialCameraBehaviorData? a, ConfigSpecialCameraBehaviorData? b)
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

	public static bool operator !=(ConfigSpecialCameraBehaviorData? a, ConfigSpecialCameraBehaviorData? b)
	{
		return !(a == b);
	}
}
