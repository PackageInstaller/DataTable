using System;
using UnityEngine.Serialization;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class EventBridgeBehaviorData : SkillBehaviorData
{
	public enum EContinuousAttackType
	{
		Wait,
		Immediately
	}

	public enum ESkillInterruptBehavior
	{
		None,
		CastSkill,
		CastSkillBySlot
	}

	public bool allowAttack;

	public bool allowSkill1;

	public bool allowSkill2;

	public bool allowSkill3;

	public bool allowMove;

	public bool allowJump;

	public bool allowDodge;

	[FormerlySerializedAs("allowLife")]
	public bool allowHomeSkill;

	public bool allowJointStrikeSkill;

	public bool allowCountermeasuresSkill = true;

	public ESkillEventType bridge;

	public EContinuousAttackType type;

	public int skillId;

	public int skillIndex;

	public int frameIndex;

	public int runFactor;

	public bool enableHoldAttack;

	public int holdAttackFrames;

	public bool baseOnInput;

	public bool inputToIndex;

	public ESkillInterruptBehavior interruptBehavior;

	public ESkillSlotType skillSlot;

	public string emojiName;

	public override Type runtimeType => typeof(EventBridgeBehavior);

	public override bool runOnRemote => false;
}
