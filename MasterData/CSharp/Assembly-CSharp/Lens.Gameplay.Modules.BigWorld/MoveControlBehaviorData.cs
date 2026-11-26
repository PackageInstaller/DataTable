using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class MoveControlBehaviorData : SkillBehaviorData
{
	public bool useNewMoveControl;

	public bool muteApplyRootMotion;

	public bool canMove;

	public bool canRotate;

	public bool forwardMove;

	public ToggleableValue<bool> autoMove;

	public ToggleableValue<MoveControlBehavior.TranslationMethod> translationMethod;

	public ToggleableValue<float> moveSpeed;

	public ToggleableValue<float> moveSpeedSharpness;

	public ToggleableValue<float> rotationAngleSpeed;

	public override Type runtimeType => typeof(MoveControlBehavior);

	public override bool runOnRemote => true;
}
