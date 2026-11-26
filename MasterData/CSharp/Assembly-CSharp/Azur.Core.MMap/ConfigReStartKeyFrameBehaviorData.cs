using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigReStartKeyFrameBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 40;

	public Hash128Key fingerprint => new Hash128Key(7115731135887148927uL, 5521977830532869424uL);

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 4);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 36);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 37);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 38);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 39);

	public static bool operator ==(ConfigReStartKeyFrameBehaviorData a, ConfigReStartKeyFrameBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigReStartKeyFrameBehaviorData a, ConfigReStartKeyFrameBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigReStartKeyFrameBehaviorData? a, ConfigReStartKeyFrameBehaviorData? b)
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

	public static bool operator !=(ConfigReStartKeyFrameBehaviorData? a, ConfigReStartKeyFrameBehaviorData? b)
	{
		return !(a == b);
	}
}
