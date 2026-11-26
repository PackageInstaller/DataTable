using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigMountSearchBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 64;

	public Hash128Key fingerprint => new Hash128Key(17343112183203190628uL, 8473842180459029294uL);

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 4);

	public ESearchTargetInfoType searchTargetInfoType => (ESearchTargetInfoType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public ESearchTargetType searchTargetType => (ESearchTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public ESearchType searchType => (ESearchType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public int searchRange => AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public int searchLastTime => AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 48);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 52);

	public int searchCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 56);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 60);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 61);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 62);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 63);

	public static bool operator ==(ConfigMountSearchBehaviorData a, ConfigMountSearchBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigMountSearchBehaviorData a, ConfigMountSearchBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigMountSearchBehaviorData? a, ConfigMountSearchBehaviorData? b)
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

	public static bool operator !=(ConfigMountSearchBehaviorData? a, ConfigMountSearchBehaviorData? b)
	{
		return !(a == b);
	}
}
