using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigWeaponAnimationBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 79;

	public Hash128Key fingerprint => new Hash128Key(10366352216781494514uL, 2254827685744605992uL);

	public VString selectedStateNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string selectedStateName => selectedStateNameVS.value;

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 4);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 8);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public int weaponIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public int aniEndFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public int aniStartFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 48);

	public int defaultAniLength => AzurConfigReadHelper.ReadInt32(_pointerOffset, 52);

	public int layerIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 56);

	public int aniLength => AzurConfigReadHelper.ReadInt32(_pointerOffset, 60);

	public int fadeTime => AzurConfigReadHelper.ReadInt32(_pointerOffset, 64);

	public float aniPlaySpeed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 68);

	public bool segmentedAnimation => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 72);

	public bool isPartsAnimation => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 73);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 74);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 75);

	public bool loop => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 76);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 77);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 78);

	public static bool operator ==(ConfigWeaponAnimationBehaviorData a, ConfigWeaponAnimationBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigWeaponAnimationBehaviorData a, ConfigWeaponAnimationBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigWeaponAnimationBehaviorData? a, ConfigWeaponAnimationBehaviorData? b)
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

	public static bool operator !=(ConfigWeaponAnimationBehaviorData? a, ConfigWeaponAnimationBehaviorData? b)
	{
		return !(a == b);
	}
}
