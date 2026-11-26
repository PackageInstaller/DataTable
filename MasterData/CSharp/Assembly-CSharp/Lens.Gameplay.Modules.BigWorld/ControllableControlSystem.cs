using Azur.Gameplay.PlayerModule;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework.Core;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.Modules.BigWorld;

public class ControllableControlSystem : BaseManualUpdateSystem, ITransmit
{
	private CharacterControlConfig m_config;

	private EntityHandle m_entity;

	private float m_inputDirPressTime;

	private float m_forwardAxisSharpness = 25f;

	private float m_speedRate;

	public override string className { get; set; } = "ControllableControlSystem";

	public override bool isUpdateFrameAble { get; }

	public override bool staticBeforeUpdateCondition => false;

	public override bool staticLateUpdateCondition => false;

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		AliveEntity entity2 = m_entity.GetEntity<AliveEntity>();
		entity2.transform.gameObject.AddComponent<ColliderProbe>().SetColliderProbe(ray: true);
		entity2.SetCharacterMovement(entity2.data.transform.gameObject.AddComponent<Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement>());
		entity2.data.characterControlProperty.characterMovement = entity2.characterMovement;
		entity2.characterMovement.useCharacterCollision = false;
		entity2.characterMovement.OPEN_3C_SMART = false;
		entity2.characterMovement.entityId = entity2.data.entityId;
		entity2.characterMovement.Reset();
		entity2.characterMovement.rootTransform = ((entity2.rootMotionController != null) ? entity2.rootMotionController.transform : entity2.model.transform);
		entity2.characterMovement.colliderFilterCallback = OnColliderFilterCallback;
		entity2.characterMovement.collisionBehaviorCallback = OnCollisionBehaviorCallback;
		entity2.characterMovement.restrictMoveStartBehaviorCallback = OnRestrictMoveStartBehaviorCallback;
		entity2.characterMovement.restrictMoveEndBehaviorCallback = OnRestrictMoveEndBehaviorCallback;
		entity2.data.characterControlProperty.characterControlSo = CharacterControlConfigManager.Get(entity2.data.unitConfig.characterControl[0]);
		entity2.characterMovement.slopeLimit = entity2.data.characterControlProperty.slopeLimit;
		entity2.characterMovement.stepOffset = entity2.data.characterControlProperty.stepOffset;
		entity2.characterMovement.perchOffset = entity2.data.characterControlProperty.perchOffset;
		entity2.characterMovement.rigidbody.mass = entity2.data.characterControlProperty.mass;
		entity2.characterMovement.slideMaxDisplacementWithUnit = entity2.data.characterControlProperty.slideMaxDisplacementWithUnit;
		entity2.characterMovement.slideMaxDisplacementWithWall = entity2.data.characterControlProperty.slideMaxDisplacementWithWall;
		entity2.characterMovement.OnValidate();
		entity2.data.controlProperty.SetMovementDirectionType(EMovementDirectionType.Rocker);
		entity2.data.characterControlProperty.useRootMotion = false;
		entity2.characterMovement.collisionLayers = -2147477887;
		entity2.data.animator.applyRootMotion = true;
		InitCharacter();
		m_speedRate = 0f;
		m_inputDirPressTime = 0f;
	}

	private RestrictMoveConstraint OnRestrictMoveStartBehaviorCallback(float deltaTime, Vector3 res, ref Vector3 velocity)
	{
		RestrictMoveConstraint restrictMoveConstraint = RestrictMoveConstraint.None;
		if (!WorldSceneManager.HaveHeightInfoFile())
		{
			return restrictMoveConstraint;
		}
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.data.characterControlProperty.restrictMoveType = CharacterControlProperty.RestrictMoveType.None;
		if (entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air)
		{
			restrictMoveConstraint = AirMoveConstraint(deltaTime, res, ref velocity);
			MoveConstraint(restrictMoveConstraint, ref velocity);
			return restrictMoveConstraint;
		}
		Vector3 vector = res + velocity * deltaTime;
		Vector3 vector2 = -entity.data.characterControlProperty.GetGravityDirection();
		Vector3 normalized = (vector - res).projectedOnPlane(vector2).normalized;
		WorldSceneManager.GetPositionHeight(vector + normalized * entity.characterMovement.radius + vector2 * entity.characterMovement.radius, out var height, out var waterDepth, 100f);
		if (Mathf.Approximately(float.MinValue, height))
		{
			return restrictMoveConstraint;
		}
		restrictMoveConstraint |= WaterMoveConstraint(waterDepth);
		MoveConstraint(restrictMoveConstraint, ref velocity);
		return restrictMoveConstraint;
	}

	private RestrictMoveConstraint OnRestrictMoveEndBehaviorCallback(float deltaTime, Vector3 res, ref Vector3 tar)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.data.characterControlProperty.CheckPositionHeight(m_entity, tar);
		entity.UpdateSwimParameter(tar);
		if (entity.data.characterControlProperty.CanSwimming(tar))
		{
			if (entity.data.controlProperty.CanWaterSurface)
			{
				tar.y = entity.data.characterControlProperty.waterLevel - entity.data.characterControlProperty.underWaterRatio * entity.characterMovement.height;
				return RestrictMoveConstraint.None;
			}
			entity.state.SetPause(pause: true, EFsmPauseSourceType.CancelEntityAvatarChange);
			AzurWorld.playerMgr.DispatchEvent(EPlayerEvent.ECancelEntityAvatarChange);
		}
		return RestrictMoveConstraint.None;
	}

	private RestrictMoveConstraint AirMoveConstraint(float deltaTime, Vector3 res, ref Vector3 velocity)
	{
		Vector3 relativePosition = res + velocity * deltaTime;
		WorldSceneManager.GetPositionHeight(relativePosition, out var height, out var waterDepth, 100f);
		RestrictMoveConstraint restrictMoveConstraint = RestrictMoveConstraint.None;
		if (height > float.MinValue)
		{
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			entity.state.globalData.flyVerticalMin = -1;
			float num = height + waterDepth;
			entity.data.characterControlProperty.SetFlyWaterCheck(check: false);
			float num2 = relativePosition.y - num;
			if ((!entity.data.controlProperty.CanWaterSurface || !entity.state.globalData.canEnterWater) && waterDepth > 0f && num2 < 0.7f)
			{
				entity.data.characterControlProperty.SetFlyWaterCheck(check: true);
				entity.state.globalData.flyVerticalMin = 0;
				if (num2 < 0.5f)
				{
					restrictMoveConstraint |= RestrictMoveConstraint.WaterConstrainYDownAxis;
				}
			}
		}
		return restrictMoveConstraint;
	}

	private RestrictMoveConstraint WaterMoveConstraint(float waterDepth)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (!entity.data.controlProperty.waterAreaRestrictions)
		{
			return RestrictMoveConstraint.None;
		}
		RestrictMoveConstraint restrictMoveConstraint = RestrictMoveConstraint.None;
		float num = entity.data.characterControlProperty.MinSwimmingDepth();
		if (waterDepth >= num)
		{
			if (entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Ground && !entity.data.controlProperty.CanWaterSurface)
			{
				entity.data.characterControlProperty.restrictMoveType = CharacterControlProperty.RestrictMoveType.Water;
				restrictMoveConstraint |= RestrictMoveConstraint.WaterConstrainXZAxis;
			}
		}
		else if (entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.WaterSurface && !entity.data.controlProperty.CanGround)
		{
			entity.data.characterControlProperty.restrictMoveType = CharacterControlProperty.RestrictMoveType.Water;
			restrictMoveConstraint |= RestrictMoveConstraint.WaterConstrainXZAxis;
		}
		return restrictMoveConstraint;
	}

	private void MoveConstraint(RestrictMoveConstraint restrict, ref Vector3 velocity)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if ((restrict & (RestrictMoveConstraint.ConstrainXZAxis | RestrictMoveConstraint.WaterConstrainXZAxis)) > RestrictMoveConstraint.None)
		{
			velocity = velocity.projectedOn(entity.transform.up);
		}
		if ((restrict & RestrictMoveConstraint.ConstrainYDownAxis) > RestrictMoveConstraint.None)
		{
			velocity.y = Mathf.Max(0f, velocity.y);
		}
		if ((restrict & RestrictMoveConstraint.ConstrainYUpAxis) > RestrictMoveConstraint.None)
		{
			velocity.y = Mathf.Min(0f, velocity.y);
		}
		if ((restrict & RestrictMoveConstraint.WaterConstrainYDownAxis) > RestrictMoveConstraint.None && !entity.data.controlProperty.CanWaterSurface)
		{
			velocity.y = Mathf.Max(0f, velocity.y);
		}
	}

	private bool OnColliderFilterCallback(Collider collider)
	{
		if (!Singleton<CollisionManager>.isInstanced)
		{
			return false;
		}
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(collider);
		if (entityFromCollider.entityHandle == null)
		{
			if (!entity.data.moveProperty.IgnoreBarrierBlock)
			{
				if (collider.TryGetComponent<CollisionSoundTag>(out var component))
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
		AliveData data = entity2.data;
		if (data.moveProperty.IgnoreEntityBeBlocker)
		{
			return true;
		}
		if (entity.data.characterControlProperty.IgnoreRootCollider)
		{
			return true;
		}
		if (data.characterControlProperty.IgnoreRootCollider && collider.gameObject.layer == 7)
		{
			return true;
		}
		if (!BattleManager.IsInBattle(m_entity) && collider.gameObject.layer == 31)
		{
			return true;
		}
		if (entity.CheckMask(entityFromCollider.entityHandle.GetEntity<AliveEntity>().data.collisionType, ECollisionDefinitionType.Ignore) || entityFromCollider.entityHandle.GetEntity<AliveEntity>().CheckMask(entity.data.collisionType, ECollisionDefinitionType.Ignore))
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

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (m_entity != null && m_entity.IsValid())
		{
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			switch (type)
			{
			case ETransmitType.TransferStart:
				entity.data.characterControlProperty.EnableMovement(enable: false);
				break;
			case ETransmitType.TransferEnd:
				entity.data.characterControlProperty.EnableMovement(enable: true);
				break;
			}
		}
	}

	public override void OnBeforeUpdate()
	{
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		using (new ProfilerScopeName("ControllableControlSystem::OnUpdate"))
		{
			m_entity.entity.state.HandlePlayerInput();
		}
	}

	public override void OnLateUpdate()
	{
	}

	public override void OnReset()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.state?.SetPause(pause: false, EFsmPauseSourceType.CancelEntityAvatarChange);
		Object.DestroyImmediate(entity.data.transform.gameObject.GetComponent<Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement>());
		Object.DestroyImmediate(entity.model.gameObject.GetComponent<PlayerInput>());
		Object.DestroyImmediate(entity.transform.gameObject.GetComponent<ColliderProbe>());
		m_entity = null;
		base.OnReset();
	}

	public override bool CheckDirty()
	{
		return m_entity != null;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
	}

	private void InitCharacter()
	{
	}
}
