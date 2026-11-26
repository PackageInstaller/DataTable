using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class JumpBehaviorData : SkillBehaviorData
{
	public float initVelocity;

	public float overrideGravity;

	public bool canMove;

	public bool canRotate;

	public float coefficient;

	public override Type runtimeType => typeof(JumpBehavior);

	public override bool runOnRemote => false;
}
