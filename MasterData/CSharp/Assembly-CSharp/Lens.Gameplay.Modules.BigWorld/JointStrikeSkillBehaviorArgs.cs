using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class JointStrikeSkillBehaviorArgs : FluentBehaviorArgs
{
	public Vector3 targetPos;

	public float useDirection;

	public float targetColliderRadius;

	public EntityHandle petEntity;

	public EntityHandle monsterEntity;
}
