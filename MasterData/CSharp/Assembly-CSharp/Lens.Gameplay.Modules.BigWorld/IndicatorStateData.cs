using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class IndicatorStateData : SkillBehaviorData
{
	public enum IndicatorState
	{
		None,
		ForwardShaking,
		Attacking
	}

	public IndicatorState indicatorState;

	public override Type runtimeType => typeof(IndicatorStateBehavior);

	public override bool runOnRemote => true;
}
