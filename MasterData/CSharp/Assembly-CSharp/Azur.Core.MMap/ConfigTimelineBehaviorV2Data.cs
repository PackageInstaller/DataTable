using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigTimelineBehaviorV2Data : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 52;

	public Hash128Key fingerprint => new Hash128Key(14089524216103810138uL, 5618034139897882548uL);

	public VString timelinePathVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string timelinePath => timelinePathVS.value;

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 4);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 8);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public int showUI => AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public float crossFadeTime => AzurConfigReadHelper.ReadSingle(_pointerOffset, 44);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 48);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 49);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 50);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 51);

	public static bool operator ==(ConfigTimelineBehaviorV2Data a, ConfigTimelineBehaviorV2Data b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigTimelineBehaviorV2Data a, ConfigTimelineBehaviorV2Data b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigTimelineBehaviorV2Data? a, ConfigTimelineBehaviorV2Data? b)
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

	public static bool operator !=(ConfigTimelineBehaviorV2Data? a, ConfigTimelineBehaviorV2Data? b)
	{
		return !(a == b);
	}
}
