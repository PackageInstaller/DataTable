using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigChangeTargetAnimationStateBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 48;

	public Hash128Key fingerprint => new Hash128Key(14127510321741407365uL, 10734511883431677743uL);

	public VString stateNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string stateName => stateNameVS.value;

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 4);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 8);

	public ChangeTargetAnimationStateBehaviorData.EChangeTarget changeTargetType => (ChangeTargetAnimationStateBehaviorData.EChangeTarget)AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 44);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 45);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 46);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 47);

	public static bool operator ==(ConfigChangeTargetAnimationStateBehaviorData a, ConfigChangeTargetAnimationStateBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigChangeTargetAnimationStateBehaviorData a, ConfigChangeTargetAnimationStateBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigChangeTargetAnimationStateBehaviorData? a, ConfigChangeTargetAnimationStateBehaviorData? b)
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

	public static bool operator !=(ConfigChangeTargetAnimationStateBehaviorData? a, ConfigChangeTargetAnimationStateBehaviorData? b)
	{
		return !(a == b);
	}
}
