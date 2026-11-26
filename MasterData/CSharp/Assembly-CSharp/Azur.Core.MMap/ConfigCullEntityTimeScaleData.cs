using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigCullEntityTimeScaleData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 75;

	public Hash128Key fingerprint => new Hash128Key(1301527167739556651uL, 6136865039344109461uL);

	public EEntityTypeFilter entityTypeFilter => (EEntityTypeFilter)AzurConfigReadHelper.ReadInt64(_pointerOffset, 0);

	public long entityFilter => AzurConfigReadHelper.ReadInt64(_pointerOffset, 8);

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 16);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 20);

	public ConfigMyCurve animationCurve => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 24)
	};

	public ECampTypeFilter campTypeFilter => (ECampTypeFilter)AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public TimeScalePriority timeScalePriority => (TimeScalePriority)AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 48);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 52);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 56);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 60);

	public float duration => AzurConfigReadHelper.ReadSingle(_pointerOffset, 64);

	public bool ignoreSelfTimeScale => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 68);

	public bool ignoreCameraTimeScale => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 69);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 70);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 71);

	public bool runOnServer => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 72);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 73);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 74);

	public static bool operator ==(ConfigCullEntityTimeScaleData a, ConfigCullEntityTimeScaleData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigCullEntityTimeScaleData a, ConfigCullEntityTimeScaleData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigCullEntityTimeScaleData? a, ConfigCullEntityTimeScaleData? b)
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

	public static bool operator !=(ConfigCullEntityTimeScaleData? a, ConfigCullEntityTimeScaleData? b)
	{
		return !(a == b);
	}
}
