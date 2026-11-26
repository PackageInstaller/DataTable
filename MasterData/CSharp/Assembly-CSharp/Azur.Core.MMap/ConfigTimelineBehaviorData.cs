using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigTimelineBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 67;

	public Hash128Key fingerprint => new Hash128Key(15931259834458853619uL, 17062150319681166328uL);

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public VString timelinePathVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 4);

	public string timelinePath => timelinePathVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 8);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public int showUI => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public float defaultDistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 44);

	public float defaultY => AzurConfigReadHelper.ReadSingle(_pointerOffset, 48);

	public float defaultX => AzurConfigReadHelper.ReadSingle(_pointerOffset, 52);

	public float crossFadeTime => AzurConfigReadHelper.ReadSingle(_pointerOffset, 56);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 60);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 61);

	public bool cameraSmooth => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 62);

	public bool followParent => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 63);

	public bool resetWhenEnd => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 64);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 65);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 66);

	public static bool operator ==(ConfigTimelineBehaviorData a, ConfigTimelineBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigTimelineBehaviorData a, ConfigTimelineBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigTimelineBehaviorData? a, ConfigTimelineBehaviorData? b)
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

	public static bool operator !=(ConfigTimelineBehaviorData? a, ConfigTimelineBehaviorData? b)
	{
		return !(a == b);
	}
}
