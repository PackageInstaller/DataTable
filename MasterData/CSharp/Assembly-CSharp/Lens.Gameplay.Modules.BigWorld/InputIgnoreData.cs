using System;

namespace Lens.Gameplay.Modules.BigWorld;

public class InputIgnoreData : SkillBehaviorData
{
	public bool ignoreAll;

	public bool ignoreMove;

	public bool ignoreJump;

	public bool ignoreAttack;

	public bool ignoreEvade;

	public bool ignoreSkill;

	public bool ignoreUltimateSkill;

	public bool ignorePetSkill;

	public bool ignorePetCatch;

	public bool ignoreJointStrikeSkill;

	public bool ignoreLookAt;

	public bool ignoreSwitchHero;

	public bool ignoreCountermeasures;

	public bool enableWhenTimeline;

	public override Type runtimeType => typeof(InputIgnoreBehavior);

	public override bool runOnRemote => false;
}
