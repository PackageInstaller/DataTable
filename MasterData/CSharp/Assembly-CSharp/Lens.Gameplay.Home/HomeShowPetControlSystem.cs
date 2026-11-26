using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeShowPetControlSystem : ISystem, IClass
{
	private EntityHandle m_entityHandle;

	public string className { get; set; } = "HomeShowPetControlSystem";

	public bool isUpdateFrameAble { get; } = true;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entityHandle = entity;
		HomeShowPetEntity entity2 = m_entityHandle.GetEntity<HomeShowPetEntity>();
		m_entityHandle.entity.transform.gameObject.AddComponent<ColliderProbe>().SetColliderProbe(ray: true);
		entity2.SetCharacterMovement(entity2.data.transform.gameObject.AddComponent<CharacterMovement>());
		entity2.data.characterControlProperty.characterMovement = entity2.characterMovement;
		entity2.characterMovement.useCharacterCollision = false;
		entity2.characterMovement.entityId = entity2.data.entityId;
		entity2.characterMovement.Reset();
		entity2.characterMovement.rootTransform = ((entity2.rootMotionController != null) ? entity2.rootMotionController.transform : entity2.model.transform);
		entity2.data.characterControlProperty.characterControlSo = CharacterControlConfigManager.Get(entity2.data.unitConfig.characterControl[0]);
		entity2.characterMovement.slopeLimit = 90f;
		entity2.characterMovement.stepOffset = entity2.data.characterControlProperty.stepOffset;
		entity2.characterMovement.perchOffset = entity2.data.characterControlProperty.perchOffset;
		entity2.characterMovement.slideMaxDisplacementWithUnit = entity2.data.characterControlProperty.slideMaxDisplacementWithUnit;
		entity2.characterMovement.slideMaxDisplacementWithWall = entity2.data.characterControlProperty.slideMaxDisplacementWithWall;
		entity2.characterMovement.rigidbody.mass = entity2.data.characterControlProperty.mass;
		entity2.characterMovement.OnValidate();
		entity2.data.controlProperty.SetMovementDirectionType(EMovementDirectionType.AI);
		entity2.characterMovement.colliderFilterCallback = OnColliderFilterCallback;
		entity2.characterMovement.collisionBehaviorCallback = OnCollisionBehaviorCallback;
		entity2.data.characterControlProperty.useRootMotion = false;
		entity2.characterMovement.collisionLayers = -2145380735;
		entity2.data.animator.applyRootMotion = true;
	}

	private bool OnColliderFilterCallback(Collider collider)
	{
		if (!Singleton<CollisionManager>.isInstanced)
		{
			return false;
		}
		PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(collider);
		HomeShowPetEntity entity = m_entityHandle.GetEntity<HomeShowPetEntity>();
		if (entityFromCollider.entityHandle == null)
		{
			if (!entity.data.moveProperty.IgnoreBarrierBlock)
			{
				CollisionSoundTag component = WorldSceneManager.GetSoundTagComponent(collider);
				if (component == null)
				{
					collider.TryGetComponent<CollisionSoundTag>(out component);
				}
				if ((bool)component)
				{
					return entity.CheckMask((int)component.colliderType, ECollisionDefinitionType.Ignore);
				}
				return false;
			}
			return true;
		}
		AliveEntity entity2 = entityFromCollider.entityHandle.GetEntity<AliveEntity>();
		if (entity2.data == null)
		{
			return false;
		}
		if (entity.data.moveProperty.IgnoreEntityBlock)
		{
			return true;
		}
		if (entity2.data.moveProperty.IgnoreEntityBeBlocker)
		{
			return true;
		}
		if (entity.data.characterControlProperty.IgnoreRootCollider)
		{
			return true;
		}
		if (entity.CheckMask(entity2.data.collisionType, ECollisionDefinitionType.Ignore) || entity2.CheckMask(entity.data.collisionType, ECollisionDefinitionType.Ignore))
		{
			return true;
		}
		return false;
	}

	private CollisionBehavior OnCollisionBehaviorCallback(Collider collider)
	{
		if (!Singleton<CollisionManager>.isInstanced)
		{
			return CollisionBehavior.Default;
		}
		PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(collider);
		if (entityFromCollider.entityHandle?.entity == null)
		{
			return CollisionBehavior.Default;
		}
		if (entityFromCollider.entityHandle.entity.data == null)
		{
			return CollisionBehavior.Default;
		}
		if (!EntityUtility.CheckBlacklistCollisionBehavior(entityFromCollider.entityHandle))
		{
			return CollisionBehavior.Default;
		}
		return (CollisionBehavior)34;
	}

	public void OnReset()
	{
		HomeShowPetEntity entity = m_entityHandle.GetEntity<HomeShowPetEntity>();
		Object.DestroyImmediate(entity.data.transform.gameObject.GetComponent<CharacterMovement>());
		Object.DestroyImmediate(entity.transform.gameObject.GetComponent<ColliderProbe>());
	}
}
