using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigCameraShakeBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 193;

	public Hash128Key fingerprint => new Hash128Key(5793312493744278078uL, 12803499823612683758uL);

	public MyVector3 rotAmpParam => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 0);

	public MyVector3 rotFreParam => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 24);

	public MyVector3 offset => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 48);

	public MyVector3 posFreParam => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 72);

	public MyVector3 posAmpParam => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 96);

	public MyFloat amplitude => AzurConfigReadHelper.Read<MyFloat>(_pointerOffset, 120);

	public MyFloat frequency => AzurConfigReadHelper.Read<MyFloat>(_pointerOffset, 128);

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 136);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<ConfigCameraCustomShakeFrameData> frameDatas => AzurConfigReadHelper.ReadArray<ConfigCameraCustomShakeFrameData>(_pointerOffset, 140);

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 144);

	public CameraShakeType shakeType => (CameraShakeType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 148);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 152);

	public int duration => AzurConfigReadHelper.ReadInt32(_pointerOffset, 156);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 160);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 164);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 168);

	public int fadeOut => AzurConfigReadHelper.ReadInt32(_pointerOffset, 172);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 176);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 180);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 184);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 188);

	public bool flag => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 189);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 190);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 191);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 192);

	public static bool operator ==(ConfigCameraShakeBehaviorData a, ConfigCameraShakeBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigCameraShakeBehaviorData a, ConfigCameraShakeBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigCameraShakeBehaviorData? a, ConfigCameraShakeBehaviorData? b)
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

	public static bool operator !=(ConfigCameraShakeBehaviorData? a, ConfigCameraShakeBehaviorData? b)
	{
		return !(a == b);
	}
}
