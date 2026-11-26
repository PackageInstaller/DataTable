using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoRingNpcControlSystem : ISystem, IClass, ITransmit, IUpdate
{
	private EntityHandle m_entityHandle;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "KiBoRingNpcControlSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entityHandle = entity;
		AliveEntity entity2 = m_entityHandle.GetEntity<AliveEntity>();
		entity2.transform.gameObject.AddComponent<ColliderProbe>().SetColliderProbe(ray: true);
		entity2.SetCharacterMovement(entity2.data.transform.gameObject.AddComponent<Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement>());
		entity2.data.characterControlProperty.characterMovement = entity2.characterMovement;
		entity2.characterMovement.useCharacterCollision = false;
		entity2.characterMovement.entityId = entity2.data.entityId;
		entity2.characterMovement.Reset();
		entity2.characterMovement.OPEN_3C_SMART = true;
		entity2.characterMovement.rootTransform = ((entity2.rootMotionController != null) ? entity2.rootMotionController.transform : entity2.model.transform);
		entity2.characterMovement.colliderFilterCallback = OnColliderFilterCallback;
		entity2.data.characterControlProperty.characterControlSo = CharacterControlConfigManager.Get(entity2.data.unitConfig.characterControl[0]);
		entity2.characterMovement.slopeLimit = entity2.data.characterControlProperty.slopeLimit;
		entity2.characterMovement.stepOffset = entity2.data.characterControlProperty.stepOffset;
		entity2.characterMovement.perchOffset = entity2.data.characterControlProperty.perchOffset;
		entity2.characterMovement.slideMaxDisplacementWithUnit = entity2.data.characterControlProperty.slideMaxDisplacementWithUnit;
		entity2.characterMovement.slideMaxDisplacementWithWall = entity2.data.characterControlProperty.slideMaxDisplacementWithWall;
		entity2.characterMovement.rigidbody.mass = entity2.data.characterControlProperty.mass;
		entity2.characterMovement.OnValidate();
		entity2.data.controlProperty.SetMovementDirectionType(EMovementDirectionType.AI);
		entity2.data.characterControlProperty.useRootMotion = false;
		entity2.characterMovement.collisionLayers = -2147477887;
		entity2.data.animator.applyRootMotion = true;
		entity2.data.moveProperty.SetCantBePushed(_cantBePushed: true);
		entity2.data.moveProperty.SetIgnoreEntityBlock(_ignoreEntityBlock: true);
	}

	private bool OnColliderFilterCallback(Collider collider)
	{
		if (!Singleton<CollisionManager>.isInstanced)
		{
			return false;
		}
		AliveEntity entity = m_entityHandle.GetEntity<AliveEntity>();
		PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(collider);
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
		EntityHandle entityHandle = entityFromCollider.entityHandle;
		if (entityHandle.entity.data == null)
		{
			return false;
		}
		if (entity.data.moveProperty.IgnoreEntityBlock)
		{
			return true;
		}
		AliveData aliveData = entityHandle.entity.data as AliveData;
		if (aliveData != null && aliveData.moveProperty.IgnoreEntityBeBlocker)
		{
			return true;
		}
		if (entity.data.campType == aliveData.campType && aliveData.entityType == EEntityType.Hero)
		{
			return true;
		}
		return false;
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		AliveEntity entity = m_entityHandle.GetEntity<AliveEntity>();
		entity.state.SetBool(entity.state.globalData.OnGround, entity.data.characterControlProperty.IsGrounded());
		entity.data.animator.SetBool(AnimParamHash.OnGround, entity.data.characterControlProperty.IsGrounded());
		entity.state.SetBool(entity.state.globalData.CanMove, entity.data.controlProperty.canMove);
	}

	public void OnLateUpdate()
	{
	}

	public void OnReset()
	{
		AliveEntity entity = m_entityHandle.GetEntity<AliveEntity>();
		Object.DestroyImmediate(entity.data.transform.gameObject.GetComponent<Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement>());
		Object.DestroyImmediate(entity.transform.gameObject.GetComponent<ColliderProbe>());
	}
}
