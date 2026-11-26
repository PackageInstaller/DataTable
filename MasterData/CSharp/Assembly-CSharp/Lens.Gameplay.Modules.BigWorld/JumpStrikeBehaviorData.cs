using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class JumpStrikeBehaviorData : SkillBehaviorData
{
	public float fallSpeed;

	public float exitHeight;

	public float accelerateTime;

	public string selectedStateName;

	public MyCurve speedCurve;

	public override Type runtimeType => typeof(JumpStrikeBehavior);

	public override bool runOnRemote => true;
}
