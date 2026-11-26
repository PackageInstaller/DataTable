using System;

namespace Lens.Gameplay.Modules.BigWorld;

public class AnimatorOverrideTypeChangeData : SkillBehaviorData
{
	public int overrideTypeId;

	public override Type runtimeType => typeof(AnimatorOverrideTypeChangeBehavior);

	public override bool runOnRemote => true;
}
