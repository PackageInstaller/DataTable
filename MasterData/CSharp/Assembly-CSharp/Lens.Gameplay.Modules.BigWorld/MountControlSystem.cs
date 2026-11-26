using Azur.Gameplay.PlayerModule;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework.Core;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.Modules.BigWorld;

public class MountControlSystem : BaseManualUpdateSystem, ITransmit
{
	private EntityHandle m_entity;

	private float m_inputDirPressTime;

	private float m_forwardAxisSharpness = 25f;

	private float m_speedRate;

	public override string className { get; set; } = "MountControlSystem";

	public override bool isUpdateFrameAble { get; }

	public override bool staticBeforeUpdateCondition => false;

	public override bool staticLateUpdateCondition => false;

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		MountEntity entity2 = entity.GetEntity<MountEntity>();
		entity2.transform.gameObject.AddComponent<ColliderProbe>().SetColliderProbe(ray: true);
		entity2.SetCharacterMovement(entity2.data.transform.gameObject.AddComponent<Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement>());
		entity2.data.characterControlProperty.characterMovement = entity2.characterMovement;
		entity2.characterMovement.useCharacterCollision = false;
		entity2.characterMovement.entityId = entity2.data.entityId;
		entity2.characterMovement.OPEN_3C_SMART = false;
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
		entity2.characterMovement.slideMaxDisplacementWithUnit = entity2.data.characterControlProperty.slideMaxDisplacementWithUnit;
		entity2.characterMovement.slideMaxDisplacementWithWall = entity2.data.characterControlProperty.slideMaxDisplacementWithWall;
		entity2.characterMovement.rigidbody.mass = entity2.data.characterControlProperty.mass;
		entity2.characterMovement.impartPlatformMovement = entity2.data.characterControlProperty.impartPlatformMovement;
		entity2.characterMovement.impartPlatformRotation = entity2.data.characterControlProperty.impartPlatformRotation;
		entity2.characterMovement.impartPlatformVelocity = entity2.data.characterControlProperty.impartPlatformVelocity;
		entity2.characterMovement.OnValidate();
		entity2.data.characterControlProperty.useRootMotion = false;
		entity2.characterMovement.collisionLayers = -2145380735;
		entity2.data.animator.applyRootMotion = true;
		InitControlConfig();
		m_speedRate = 0f;
		m_inputDirPressTime = 0f;
		entity2.handler.refreshPlayerMoveAxis.Add(OnRefreshMovementDirection);
	}

	private void OnRefreshMovementDirection(Vector3 playerMoveAxis, Vector2 moveAxis)
	{
		if (m_entity != null)
		{
			MountEntity entity = m_entity.GetEntity<MountEntity>();
			entity.state.globalData.movementDirection = playerMoveAxis;
			entity.state.globalData.movementInput = moveAxis;
		}
	}

	private RestrictMoveConstraint OnRestrictMoveStartBehaviorCallback(float deltaTime, Vector3 res, ref Vector3 velocity)
	{
		RestrictMoveConstraint restrictMoveConstraint = RestrictMoveConstraint.None;
		if (!WorldSceneManager.HaveHeightInfoFile())
		{
			return restrictMoveConstraint;
		}
		if (m_entity == null)
		{
			return restrictMoveConstraint;
		}
		MountEntity entity = m_entity.GetEntity<MountEntity>();
		entity.data.characterControlProperty.restrictMoveType = CharacterControlProperty.RestrictMoveType.None;
		if (MountUtil.IsMoveTypeInAir(entity.data.controlProperty.currentMoveType))
		{
			restrictMoveConstraint = LimitHeight(deltaTime, res, ref velocity);
			restrictMoveConstraint |= AirMoveConstraint(deltaTime, res, ref velocity);
			MoveConstraint(restrictMoveConstraint, ref velocity);
			return restrictMoveConstraint;
		}
		Vector3 vector = res + velocity * deltaTime;
		Vector3 vector2 = -entity.data.characterControlProperty.GetGravityDirection();
		Vector3 normalized = (vector - res).projectedOnPlane(vector2).normalized;
		WorldSceneManager.GetPositionHeight(vector + normalized * entity.characterMovement.radius + vector2 * m_entity.GetEntity<MountEntity>().characterMovement.radius, out var height, out var waterDepth);
		if (Mathf.Approximately(float.MinValue, height))
		{
			return restrictMoveConstraint;
		}
		restrictMoveConstraint |= MountMoveConstraint(waterDepth);
		MoveConstraint(restrictMoveConstraint, ref velocity);
		return restrictMoveConstraint;
	}

	private RestrictMoveConstraint OnRestrictMoveEndBehaviorCallback(float deltaTime, Vector3 res, ref Vector3 tar)
	{
		RestrictMoveConstraint restrictMoveConstraint = RestrictMoveConstraint.None;
		if (m_entity == null)
		{
			return restrictMoveConstraint;
		}
		MountEntity entity = m_entity.GetEntity<MountEntity>();
		entity.data.characterControlProperty.CheckPositionHeight(m_entity, tar);
		entity.UpdateSwimParameter(tar);
		float groundLevel = entity.data.characterControlProperty.groundLevel;
		restrictMoveConstraint |= BattleMoveConstraint(groundLevel, res, ref tar);
		GetOffMount(res);
		bool flag = entity.state.globalData.flyVerticalDir == -1 && entity.data.controlProperty.CanWaterSurface;
		if (MountUtil.IsMoveTypeInAir(entity.data.controlProperty.currentMoveType) && !flag && entity.data.characterControlProperty.IsInWater())
		{
			if (entity.data.characterControlProperty.flyForbid)
			{
				tar.y = entity.data.characterControlProperty.waterLevel - 0.01f;
			}
			else
			{
				tar.y = entity.data.characterControlProperty.waterLevel;
			}
			return restrictMoveConstraint;
		}
		if (entity.data.controlProperty.CanWaterSurface && entity.data.characterControlProperty.CanSwimming(tar))
		{
			float num = entity.data.characterControlProperty.waterLevel - entity.data.characterControlProperty.underWaterRatio * entity.characterMovement.height;
			if (entity.state.GetCurrentStateType() == EFsmStateType.RideOnW)
			{
				tar.y = MyMath.Lerp(tar.y, num, entity.data.deltaTime);
			}
			else
			{
				tar.y = num;
			}
		}
		return restrictMoveConstraint;
	}

	private void GetOffMount(Vector3 res)
	{
		if (CheckOutMount(res))
		{
			MountEntity entity = m_entity.GetEntity<MountEntity>();
			EntityHandle rider = entity.data.rider;
			entity.data.characterControlProperty.C2LGetOffMount();
			if (rider != null && rider.IsValid())
			{
				AliveEntity entity2 = rider.GetEntity<AliveEntity>();
				Vector3 position = entity2.transform.position;
				float y = entity.data.characterControlProperty.waterLevel - entity2.data.characterControlProperty.underWaterRatio * entity2.characterMovement.height;
				position.y = y;
				entity2.SetPosition(position);
				MediaPackUtility.MediaPackPlay(BattleConfigManager.Data.petSwitchEnterEffectNameInBattle, rider, BattleConfigManager.Data.petFlashEffectDuration, EEffectBindType.Local, "HitPoint", Vector3.zero, EEffectBindTarget.Self, isUseWorldEffectScale: true);
			}
		}
	}

	private bool CheckOutMount(Vector3 res)
	{
		MountEntity entity = m_entity.GetEntity<MountEntity>();
		if (entity.state.GetCurrentStateType() == EFsmStateType.RideOnW || entity.data.controlProperty.currentMoveType != ControlProperty.EMoveType.Ground)
		{
			return false;
		}
		bool flag = !entity.data.controlProperty.CanWaterSurface;
		bool flag2 = entity.data.characterControlProperty.PreCheckSwimming() && entity.data.characterControlProperty.CanSwimming(res);
		return flag & flag2;
	}

	private RestrictMoveConstraint AirMoveConstraint(float deltaTime, Vector3 res, ref Vector3 velocity)
	{
		RestrictMoveConstraint restrictMoveConstraint = RestrictMoveConstraint.None;
		Vector3 relativePosition = res + velocity * deltaTime;
		WorldSceneManager.GetPositionHeight(relativePosition, out var height, out var waterDepth, 100f);
		if (height > float.MinValue)
		{
			if (m_entity == null)
			{
				return restrictMoveConstraint;
			}
			MountEntity entity = m_entity.GetEntity<MountEntity>();
			entity.state.globalData.flyVerticalMin = -1;
			float num = height + waterDepth;
			entity.data.characterControlProperty.SetFlyWaterCheck(check: false);
			float num2 = relativePosition.y - num;
			if ((!entity.data.controlProperty.CanWaterSurface || !entity.state.globalData.canEnterWater) && waterDepth > 0f)
			{
				if (num2 < 0.5f)
				{
					entity.data.characterControlProperty.SetFlyWaterCheck(check: true);
					entity.state.globalData.flyVerticalMin = 0;
				}
				if (num2 < -0.01f)
				{
					restrictMoveConstraint |= RestrictMoveConstraint.WaterConstrainYDownAxis;
					entity.characterMovement.constrainToGround = false;
				}
			}
			if (Mathf.Approximately(waterDepth, float.MinValue) && relativePosition.y <= height + 0.5f)
			{
				entity.state.globalData.flyVerticalMin = 0;
			}
		}
		return restrictMoveConstraint;
	}

	private RestrictMoveConstraint LimitHeight(float deltaTime, Vector3 res, ref Vector3 velocity)
	{
		RestrictMoveConstraint restrictMoveConstraint = RestrictMoveConstraint.None;
		Vector3 vector = res + velocity * deltaTime;
		vector.y++;
		float altitudeLimit = WorldSceneManager.GetAltitudeLimit(res);
		altitudeLimit = ((altitudeLimit <= float.MinValue) ? 3000f : altitudeLimit);
		if (vector.y >= altitudeLimit)
		{
			m_entity.GetEntity<MountEntity>().data.controlProperty.currentAltitudeLimit = altitudeLimit;
			restrictMoveConstraint |= RestrictMoveConstraint.FlyCorrectionYAxis;
		}
		return restrictMoveConstraint;
	}

	private RestrictMoveConstraint MountMoveConstraint(float waterDepth)
	{
		RestrictMoveConstraint restrictMoveConstraint = RestrictMoveConstraint.None;
		if (m_entity == null)
		{
			return restrictMoveConstraint;
		}
		MountEntity entity = m_entity.GetEntity<MountEntity>();
		float num = entity.data.characterControlProperty.MinSwimmingDepth();
		if (entity.data.controlProperty.CanWaterSurface && !entity.data.controlProperty.CanGround && waterDepth <= num)
		{
			entity.data.characterControlProperty.restrictMoveType = CharacterControlProperty.RestrictMoveType.Water;
			restrictMoveConstraint |= RestrictMoveConstraint.WaterConstrainXZAxis;
		}
		return restrictMoveConstraint;
	}

	private RestrictMoveConstraint BattleMoveConstraint(float height, Vector3 res, ref Vector3 tar)
	{
		RestrictMoveConstraint result = RestrictMoveConstraint.None;
		if (m_entity == null)
		{
			return result;
		}
		if (BattleManager.IsInBattle(m_entity))
		{
			if (Jump())
			{
				return result;
			}
			MountEntity entity = m_entity.GetEntity<MountEntity>();
			if (entity.data.entityType != EEntityType.Mount && entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Ground)
			{
				AliveEntity entity2 = m_entity.GetEntity<AliveEntity>();
				if (entity2 != null)
				{
					tar = entity2.characterMovement.NavmeshCast(_validate: true, res, tar, out var _);
				}
			}
		}
		return result;
	}

	private void MoveConstraint(RestrictMoveConstraint restrict, ref Vector3 velocity)
	{
		if (m_entity != null)
		{
			MountEntity entity = m_entity.GetEntity<MountEntity>();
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
			if ((restrict & RestrictMoveConstraint.FlyCorrectionYAxis) > RestrictMoveConstraint.None)
			{
				MyFloat val = MyMath.Min(0, entity.data.controlProperty.currentAltitudeLimit - entity.transform.position.y);
				velocity.y = MyMath.Min(val, velocity.y);
			}
		}
	}

	private bool Jump()
	{
		MountEntity entity = m_entity.GetEntity<MountEntity>();
		if (entity.state.currentFsmStateType != EFsmStateType.CurveJump && entity.state.currentFsmStateType != EFsmStateType.CurveDoubleJump && entity.state.currentFsmStateType != EFsmStateType.CurveFastJump)
		{
			return entity.state.currentFsmStateType == EFsmStateType.CurveStandJump;
		}
		return true;
	}

	private bool OnColliderFilterCallback(Collider collider)
	{
		if (!Singleton<CollisionManager>.isInstanced)
		{
			return false;
		}
		if (m_entity == null)
		{
			return false;
		}
		MountEntity entity = m_entity.GetEntity<MountEntity>();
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
		AliveEntity entity2 = entityFromCollider.entityHandle.GetEntity<AliveEntity>();
		if (entity2?.data == null)
		{
			return false;
		}
		if (entity.data.moveProperty.IgnoreEntityBlock)
		{
			return true;
		}
		AliveData data = entity2.data;
		if (data != null && data.moveProperty.IgnoreEntityBeBlocker)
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
		if (collider.gameObject.layer == 31)
		{
			bool flag = entity2.CheckMask(m_entity.GetEntity<MountEntity>().data.collisionType, ECollisionDefinitionType.CanPush);
			if (entity.data.moveProperty.cantBePushedCounter || entity2.data.moveProperty.cantPushCounter || !flag)
			{
				return true;
			}
		}
		if (entity2 is KiBoVersusBaseEntity)
		{
			return false;
		}
		if (entity.CheckMask(data.collisionType, ECollisionDefinitionType.Ignore) || entity2.CheckMask(entity.data.collisionType, ECollisionDefinitionType.Ignore))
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
			CollisionBehavior collisionBehavior = CollisionBehavior.Default;
			if (m_entity.entity.data.entityType == EEntityType.Mount)
			{
				return collisionBehavior;
			}
			CollisionSoundTag component = WorldSceneManager.GetSoundTagComponent(collider);
			if (component == null)
			{
				collider.TryGetComponent<CollisionSoundTag>(out component);
			}
			if ((bool)component)
			{
				if ((component.collisionForceBehavior & ECollisionForceBehavior.NotWalkable) > ECollisionForceBehavior.NoForceBehavior)
				{
					collisionBehavior |= CollisionBehavior.NotWalkable;
				}
				if ((component.collisionForceBehavior & ECollisionForceBehavior.CanNotStepOn) > ECollisionForceBehavior.NoForceBehavior)
				{
					collisionBehavior |= CollisionBehavior.CanNotStepOn;
				}
			}
			return collisionBehavior;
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

	public override void OnBeforeUpdate()
	{
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		using (new ProfilerScopeName("MountControlSystem::OnUpdate"))
		{
			m_entity?.GetEntity<MountEntity>()?.state.HandlePlayerInput();
		}
	}

	public override void OnLateUpdate()
	{
	}

	public override void OnReset()
	{
		MountEntity entity = m_entity.GetEntity<MountEntity>();
		entity.handler.refreshPlayerMoveAxis.Remove(OnRefreshMovementDirection);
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

	private void InitControlConfig()
	{
		MountEntity entity = m_entity.GetEntity<MountEntity>();
		if (entity.data.mountControlConfig != null)
		{
			entity.data.characterControlProperty.mountSprintVelocityCurve = entity.data.mountControlConfig.groundMoveParam.sprintVelocityCurve;
			entity.data.characterControlProperty.mountFlySprintVelocityCurve = entity.data.mountControlConfig.airMoveParam.sprintVelocityCurve;
			entity.data.characterControlProperty.mountHookFlySprintVelocityCurve = entity.data.mountControlConfig.hookAirMoveParam.sprintVelocityCurve;
			entity.data.characterControlProperty.mountRotateVelocityCurve = entity.data.mountControlConfig.groundMoveParam.rotateVelocityCurve;
			entity.data.characterControlProperty.mountFlyRotateVelocityCurve = entity.data.mountControlConfig.airMoveParam.rotateVelocityCurve;
			entity.data.characterControlProperty.mountSprintTransientTime = entity.data.mountControlConfig.sprintTransientTime;
		}
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.TransferStart:
			m_entity.entity.Pause();
			m_entity.GetEntity<MountEntity>().data.characterControlProperty.EnableMovement(enable: false);
			if (m_entity.GetEntity<MountEntity>().data.rider != null)
			{
				m_entity.GetEntity<MountEntity>().data.rider.GetEntity<HeroEntity>().data.characterControlProperty.EnableMovement(enable: false);
			}
			MountTransferStart();
			break;
		case ETransmitType.TransferEnd:
		{
			m_entity.entity.Resume();
			m_entity.GetEntity<MountEntity>().data.characterControlProperty.EnableMovement(enable: true);
			EntityHandle rider = m_entity.GetEntity<MountEntity>().data.rider;
			if (rider != null && rider.IsValid())
			{
				rider.GetEntity<HeroEntity>().data.characterControlProperty.EnableMovement(enable: true);
			}
			break;
		}
		}
	}

	private void MountTransferStart()
	{
		MountEntity entity = m_entity.GetEntity<MountEntity>();
		switch (entity.data.controlProperty.currentMoveType)
		{
		case ControlProperty.EMoveType.Ground:
			entity.data.animator.Play("Idle_Mount");
			entity.state.ChangeState(EFsmStateType.Idle);
			break;
		case ControlProperty.EMoveType.Air:
			entity.data.animator.Play("FlyIdle");
			entity.state.ChangeState(EFsmStateType.FlyIdle);
			break;
		case ControlProperty.EMoveType.WaterSurface:
			if (entity.data.controlProperty.CanGround)
			{
				entity.data.animator.Play("Idle_Mount");
				entity.state.ChangeState(EFsmStateType.Idle);
			}
			else if (entity.data.controlProperty.CanAir)
			{
				entity.data.animator.Play("FlyIdle");
				entity.state.ChangeState(EFsmStateType.FlyIdle);
			}
			break;
		}
	}
}
