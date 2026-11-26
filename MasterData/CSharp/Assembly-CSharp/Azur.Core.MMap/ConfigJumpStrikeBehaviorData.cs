using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigJumpStrikeBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 60;

	public Hash128Key fingerprint => new Hash128Key(3293818527226143469uL, 230738594219451160uL);

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public VString selectedStateNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 4);

	public string selectedStateName => selectedStateNameVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 8);

	public ConfigMyCurve speedCurve => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 12)
	};

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public float fallSpeed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 44);

	public float accelerateTime => AzurConfigReadHelper.ReadSingle(_pointerOffset, 48);

	public float exitHeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 52);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 56);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 57);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 58);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 59);

	public static bool operator ==(ConfigJumpStrikeBehaviorData a, ConfigJumpStrikeBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigJumpStrikeBehaviorData a, ConfigJumpStrikeBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigJumpStrikeBehaviorData? a, ConfigJumpStrikeBehaviorData? b)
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

	public static bool operator !=(ConfigJumpStrikeBehaviorData? a, ConfigJumpStrikeBehaviorData? b)
	{
		return !(a == b);
	}
}
