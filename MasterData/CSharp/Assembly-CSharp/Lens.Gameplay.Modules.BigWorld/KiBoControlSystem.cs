using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoControlSystem : ISystem, IClass, IUpdate
{
	private EntityHandle m_entity;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "KiBoControlSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		AliveEntity entity2 = m_entity.GetEntity<AliveEntity>();
		entity2.transform.gameObject.AddComponent<ColliderProbe>().SetColliderProbe(ray: true);
		entity2.SetCharacterMovement(entity2.data.transform.gameObject.AddComponent<Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement>());
		entity2.data.characterControlProperty.characterMovement = entity2.characterMovement;
		entity2.characterMovement.useCharacterCollision = false;
		entity2.characterMovement.entityId = entity2.data.entityId;
		entity2.characterMovement.Reset();
		entity2.characterMovement.OPEN_3C_SMART = false;
		entity2.characterMovement.rootTransform = ((entity2.rootMotionController != null) ? entity2.rootMotionController.transform : entity2.model.transform);
		entity2.characterMovement.colliderFilterCallback = OnColliderFilterCallback;
		entity2.characterMovement.collisionBehaviorCallback = OnCollisionBehaviorCallback;
		entity2.characterMovement.restrictMoveEndBehaviorCallback = OnRestrictMoveEndBehaviorCallback;
		entity2.data.characterControlProperty.characterControlSo = CharacterControlConfigManager.Get(entity2.data.unitConfig.characterControl[0]);
		entity2.characterMovement.slopeLimit = entity2.data.characterControlProperty.slopeLimit;
		entity2.characterMovement.stepOffset = entity2.data.characterControlProperty.stepOffset;
		entity2.characterMovement.perchOffset = entity2.data.characterControlProperty.perchOffset;
		entity2.characterMovement.slideMaxDisplacementWithUnit = entity2.data.characterControlProperty.slideMaxDisplacementWithUnit;
		entity2.characterMovement.slideMaxDisplacementWithWall = entity2.data.characterControlProperty.slideMaxDisplacementWithWall;
		entity2.characterMovement.rigidbody.mass = entity2.data.characterControlProperty.mass * 10f;
		entity2.characterMovement.kiboMoveOpen = true;
		entity2.characterMovement.OnValidate();
		entity2.data.controlProperty.SetMovementDirectionType(EMovementDirectionType.AI);
		entity2.data.characterControlProperty.useRootMotion = false;
		if (Macro.IsKiboRingSimulator)
		{
			entity2.characterMovement.collisionLayers = 1073742976;
			entity2.characterMovement.SetPreventPenetrationMask(1024);
		}
		else if (KiboDuelAPI.HasSimpleTerrain() && Macro.OPEN_KIBO_SIMPLE_TERRAIN)
		{
			if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVP)
			{
				entity2.characterMovement.collisionLayers = 1073742976;
				entity2.characterMovement.SetPreventPenetrationMask(1024);
			}
			else
			{
				entity2.characterMovement.collisionLayers = -1073740671;
			}
		}
		else
		{
			entity2.characterMovement.collisionLayers = -2147478399;
		}
		entity2.data.animator.applyRootMotion = true;
	}

	private RestrictMoveConstraint OnRestrictMoveEndBehaviorCallback(float deltaTime, Vector3 res, ref Vector3 tar)
	{
		if (KiboDuelAPI.HasSimpleTerrain() && KiboDuelAPI.GetSimpleTerrainHeight(tar, out var height) && tar.y < height - 0.1f)
		{
			tar.y = height;
		}
		return RestrictMoveConstraint.None;
	}

	private CollisionBehavior OnCollisionBehaviorCallback(Collider collider)
	{
		CollisionBehavior collisionBehavior = CollisionBehavior.Default;
		if (KiboDuelAPI.HasSimpleTerrain())
		{
			collisionBehavior |= CollisionBehavior.CanNotStepOn;
		}
		if (!Singleton<CollisionManager>.isInstanced)
		{
			return collisionBehavior;
		}
		PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(collider);
		if (entityFromCollider.entityHandle == null)
		{
			return collisionBehavior;
		}
		if (entityFromCollider.entityHandle.entity.data == null)
		{
			return collisionBehavior;
		}
		if (CanNotSlide(entityFromCollider.entityHandle.entity as AliveEntity))
		{
			return collisionBehavior | (CollisionBehavior)0x202;
		}
		return collisionBehavior | (CollisionBehavior)0x102;
	}

	private bool CanNotSlide(AliveEntity entity)
	{
		if (entity.data.entityType == EEntityType.Hero || entity.data.entityType == EEntityType.Mount)
		{
			return true;
		}
		AliveEntity entity2 = m_entity.GetEntity<AliveEntity>();
		if ((entity2.data.entityType == EEntityType.KiBo || entity2.data.entityType == EEntityType.KiBoMonster || entity2.data.entityType == EEntityType.BaseTower || entity2.data.entityType == EEntityType.DefenseTower) && entity2.data.campType != entity.data.campType && entity2.data.moveProperty.IgnoreSlide)
		{
			return true;
		}
		return false;
	}

	private bool OnColliderFilterCallback(Collider collider)
	{
		if (!Singleton<CollisionManager>.isInstanced)
		{
			return false;
		}
		PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(collider);
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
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
		AliveEntity aliveEntity = entityFromCollider.entityHandle.entity as AliveEntity;
		if (aliveEntity?.data == null)
		{
			return false;
		}
		if (entity.data.moveProperty.IgnoreEntityBlock)
		{
			return true;
		}
		AliveData data = aliveEntity.data;
		if (data.entityType == EEntityType.Hero || data.entityType == EEntityType.KiBoNpcEntity || data.entityType == EEntityType.KiBoAiFriend || data.entityType == EEntityType.KiBoRingNpcEntity)
		{
			return true;
		}
		if (data.moveProperty.IgnoreEntityBeBlocker)
		{
			return true;
		}
		if (entity.data.characterControlProperty.IgnoreRootCollider)
		{
			return true;
		}
		if (entity.CheckMask(data.collisionType, ECollisionDefinitionType.Ignore) || aliveEntity.CheckMask(entity.data.collisionType, ECollisionDefinitionType.Ignore))
		{
			return true;
		}
		return false;
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.state.SetBool(entity.state.globalData.OnGround, entity.data.characterControlProperty.IsGrounded());
		entity.data.animator.SetBool(AnimParamHash.OnGround, entity.data.characterControlProperty.IsGrounded());
		entity.state.SetBool(entity.state.globalData.CanMove, entity.data.controlProperty.canMove);
	}

	public void OnLateUpdate()
	{
	}

	public void OnReset()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		Object.DestroyImmediate(entity.data.transform.gameObject.GetComponent<Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement>());
		Object.DestroyImmediate(entity.transform.gameObject.GetComponent<ColliderProbe>());
		m_entity = null;
	}
}
