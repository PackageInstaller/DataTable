using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigChargingBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 56;

	public Hash128Key fingerprint => new Hash128Key(10094115727563601995uL, 3761870394290813878uL);

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 4);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public float increaseSpeed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 36);

	public float delayTime => AzurConfigReadHelper.ReadSingle(_pointerOffset, 40);

	public float decreaseSpeed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 44);

	public float minChargeProcess => AzurConfigReadHelper.ReadSingle(_pointerOffset, 48);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 52);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 53);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 54);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 55);

	public static bool operator ==(ConfigChargingBehaviorData a, ConfigChargingBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigChargingBehaviorData a, ConfigChargingBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigChargingBehaviorData? a, ConfigChargingBehaviorData? b)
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

	public static bool operator !=(ConfigChargingBehaviorData? a, ConfigChargingBehaviorData? b)
	{
		return !(a == b);
	}
}
