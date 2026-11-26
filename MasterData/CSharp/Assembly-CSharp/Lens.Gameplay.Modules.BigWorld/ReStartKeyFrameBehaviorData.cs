using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class ReStartKeyFrameBehaviorData : SkillBehaviorData
{
	public override Type runtimeType => typeof(ReStartKeyFrameBehavior);

	public override bool runOnRemote => false;
}
