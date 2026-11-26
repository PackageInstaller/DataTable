using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class GetSkillLockDirection2Args : BaseTransmitArgs
{
	public SkillLockStatus status;

	public bool isAlertTarget;

	public EntityHandle lockTarget;

	public Vector3 lockPosition = Vector3.zero;

	public Vector3 lockTargetPosition = Vector3.zero;

	public Vector3 lockTargetForward = Vector3.zero;

	public Vector2 skillLockDirection = Vector2.zero;

	public override void OnReset()
	{
		base.OnReset();
		status = SkillLockStatus.None;
		isAlertTarget = false;
		lockTarget = null;
		lockPosition = Vector3.zero;
		lockTargetPosition = Vector3.zero;
		lockTargetForward = Vector3.zero;
		skillLockDirection = Vector2.zero;
	}
}
