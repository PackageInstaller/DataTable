using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class CollisionForceBehaviorData : SkillBehaviorData
{
	public float hitForce;

	public float hitUpwardForce;

	public override Type runtimeType => typeof(CollisionForceBehavior);

	public override bool runOnRemote => false;
}
