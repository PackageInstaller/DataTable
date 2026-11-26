using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class DodgeBehaviorData : SkillBehaviorData
{
	public int dodgeHitRecoverTime;

	public override Type runtimeType => typeof(DodgeBehavior);

	public override bool runOnRemote => false;
}
