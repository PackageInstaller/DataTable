using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class ChargingBehaviorData : SkillBehaviorData
{
	public float increaseSpeed;

	public float decreaseSpeed;

	public float delayTime;

	public float minChargeProcess;

	public override Type runtimeType => typeof(ChargingBehavior);

	public override bool runOnRemote => false;
}
