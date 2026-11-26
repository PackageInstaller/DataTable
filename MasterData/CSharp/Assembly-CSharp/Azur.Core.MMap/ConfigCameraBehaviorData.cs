using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigCameraBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 58;

	public Hash128Key fingerprint => new Hash128Key(4676030642400073203uL, 14807489184287686121uL);

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 4);

	public ConfigArray<ConfigCameraBehaviorChangeData> cameraBehaviorChangeDatas => AzurConfigReadHelper.ReadArray<ConfigCameraBehaviorChangeData>(_pointerOffset, 8);

	public ConfigArray<int> interruptSkillTimelineFrames => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 12);

	public ECameraBehaviorType cameraBehaviorType => (ECameraBehaviorType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public SkillTimelineData.ESkillTimelineTag interruptSkillTimelineTags => (SkillTimelineData.ESkillTimelineTag)AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 48);

	public bool ignoreLookAt => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 52);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 53);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 54);

	public bool interruptSkillTimeline => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 55);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 56);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 57);

	public static bool operator ==(ConfigCameraBehaviorData a, ConfigCameraBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigCameraBehaviorData a, ConfigCameraBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigCameraBehaviorData? a, ConfigCameraBehaviorData? b)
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

	public static bool operator !=(ConfigCameraBehaviorData? a, ConfigCameraBehaviorData? b)
	{
		return !(a == b);
	}
}
