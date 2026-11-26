using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.DebugActions;

public class ColliderPreviewAction : BattleDebugAction
{
	public ColliderPreviewAction()
	{
		Group = "Preview";
		SaveKey = "BattleDebug_ColliderPreview";
		DisplayName = "显示技能碰撞检测";
		ShortCut = KeyCode.F3;
		OnActiveUpdate = Update;
		OnActiveChanged = SetActive;
	}

	private void SetActive(bool active)
	{
		Macro.displayCollisionCheckBox = active;
	}

	private void Update(float dt)
	{
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			Entity entity = allEntity.entity;
			if (!(entity is AliveEntity aliveEntity))
			{
				continue;
			}
			BaseData.CollisionProperty collisionProperty = aliveEntity.data.collisionProperty;
			if (!aliveEntity.IsValid() || collisionProperty == null || collisionProperty.colliders == null)
			{
				continue;
			}
			foreach (BaseData.CollisionProperty.Collider collider in collisionProperty.colliders)
			{
				MyVector3 myVector = (entity.data.transform.position + entity.data.transform.rotation * collider.center).ToVector3();
				Quaternion rotation = aliveEntity.data.transform.rotation;
				if (collider.colliderType == EColliderType.Circle)
				{
					VisualizeDebugManager.DrawSphere(myVector, collider.radius, 24, Color.green);
				}
				else if (collider.colliderType == EColliderType.Rectangle)
				{
					VisualizeDebugManager.DrawBox(myVector, rotation, new Vector3(collider.size.x, collider.height, collider.size.y), Color.green);
				}
				else if (collider.colliderType == EColliderType.Capsule)
				{
					VisualizeDebugManager.DrawCapsule(myVector, collider.height / 2f, collider.radius, rotation, Color.green);
				}
			}
		}
	}
}
