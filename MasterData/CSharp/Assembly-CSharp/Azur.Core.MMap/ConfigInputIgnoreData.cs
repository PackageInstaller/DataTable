using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigInputIgnoreData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 54;

	public Hash128Key fingerprint => new Hash128Key(5684707763639675103uL, 5720301061159804098uL);

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 4);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public bool ignoreAll => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 36);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 37);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 38);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 39);

	public bool enableWhenTimeline => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 40);

	public bool ignoreSwitchHero => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 41);

	public bool ignoreLookAt => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 42);

	public bool ignoreJointStrikeSkill => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 43);

	public bool ignorePetCatch => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 44);

	public bool ignorePetSkill => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 45);

	public bool ignoreUltimateSkill => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 46);

	public bool ignoreSkill => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 47);

	public bool ignoreEvade => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 48);

	public bool ignoreAttack => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 49);

	public bool ignoreJump => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 50);

	public bool ignoreMove => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 51);

	public bool ignoreCountermeasures => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 52);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 53);

	public static bool operator ==(ConfigInputIgnoreData a, ConfigInputIgnoreData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigInputIgnoreData a, ConfigInputIgnoreData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigInputIgnoreData? a, ConfigInputIgnoreData? b)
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

	public static bool operator !=(ConfigInputIgnoreData? a, ConfigInputIgnoreData? b)
	{
		return !(a == b);
	}
}
