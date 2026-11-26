using System;

namespace Lens.Gameplay.Modules.BigWorld;

public class SetMoveTypeBehaviorData : SkillBehaviorData
{
	public ControlProperty.EMoveType TargetMoveType;

	public override Type runtimeType => typeof(SetMoveTypeBehavior);

	public override bool runOnRemote => true;
}
