using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigEventBridgeBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 93;

	public Hash128Key fingerprint => new Hash128Key(7901554460019763058uL, 5841829038303496998uL);

	public VString emojiNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string emojiName => emojiNameVS.value;

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 4);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 8);

	public EventBridgeBehaviorData.EContinuousAttackType type => (EventBridgeBehaviorData.EContinuousAttackType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public ESkillEventType bridge => (ESkillEventType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public EventBridgeBehaviorData.ESkillInterruptBehavior interruptBehavior => (EventBridgeBehaviorData.ESkillInterruptBehavior)AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public ESkillSlotType skillSlot => (ESkillSlotType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int skillId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public int skillIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public int frameIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 48);

	public int runFactor => AzurConfigReadHelper.ReadInt32(_pointerOffset, 52);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 56);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 60);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 64);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 68);

	public int holdAttackFrames => AzurConfigReadHelper.ReadInt32(_pointerOffset, 72);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 76);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 77);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 78);

	public bool allowAttack => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 79);

	public bool baseOnInput => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 80);

	public bool enableHoldAttack => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 81);

	public bool allowCountermeasuresSkill => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 82);

	public bool allowJointStrikeSkill => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 83);

	public bool allowHomeSkill => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 84);

	public bool allowDodge => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 85);

	public bool allowJump => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 86);

	public bool allowMove => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 87);

	public bool allowSkill3 => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 88);

	public bool allowSkill2 => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 89);

	public bool allowSkill1 => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 90);

	public bool inputToIndex => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 91);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 92);

	public static bool operator ==(ConfigEventBridgeBehaviorData a, ConfigEventBridgeBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigEventBridgeBehaviorData a, ConfigEventBridgeBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigEventBridgeBehaviorData? a, ConfigEventBridgeBehaviorData? b)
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

	public static bool operator !=(ConfigEventBridgeBehaviorData? a, ConfigEventBridgeBehaviorData? b)
	{
		return !(a == b);
	}
}
