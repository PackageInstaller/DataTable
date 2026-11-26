using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.Modules.BigWorld;

public class CharacterControlSystem : BaseManualUpdateSystem, ITransmit
{
	private CharacterControlSO m_config;

	private EntityHandle m_entity;

	private float m_inputDirPressTime;

	private float m_forwardAxisSharpness = 25f;

	private float m_readyTime;

	private Vector2 m_inputDecayVector2;

	private Vector3 m_lastMovementDirection;

	private Vector3 m_CacheTurnDir;

	private HeroData m_heroData;

	private const float InputActiveThresholdSqr = 0.0001f;

	private const float FloatActiveThreshold = 0.001f;

	private bool colliderFilter;

	public override bool staticBeforeUpdateCondition => false;

	public override bool staticLateUpdateCondition => false;

	public override string className { get; set; } = "CharacterControlSystem";

	public override bool isUpdateFrameAble { get; }

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		AliveEntity entity2 = m_entity.GetEntity<AliveEntity>();
		if (entity2 != null)
		{
			entity2.SetCharacterMovement(entity2.data.transform.gameObject.AddComponent<Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement>());
			entity2.data.characterControlProperty.characterMovement = entity2.characterMovement;
			entity2.characterMovement.useCharacterCollision = false;
			entity2.characterMovement.entityId = entity2.data.entityId;
			entity2.characterMovement.Reset();
			entity2.characterMovement.OPEN_3C_SMART = false;
			entity2.characterMovement.startPenetratingCorrect = true;
			entity2.characterMovement.rootTransform = entity2.rootMotionController.transform;
			entity2.characterMovement.Collided += OnCollided;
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
			entity2.characterMovement.maxDepenetrationIterations = 3;
			entity2.characterMovement.OnValidate();
			entity2.data.characterControlProperty.useRootMotion = true;
			CharacterLayerInitialize();
			entity2.characterMovement.physicsVolumeCollisionLayers = LayerMask.GetMask("Water");
			entity2.characterMovement.openPhysicsVolumeCollisionCheck = true;
			entity2.data.controlProperty.SetMovementDirectionType(EMovementDirectionType.Rocker);
			m_inputDirPressTime = 0f;
			entity2.handler.refreshPlayerMoveAxis.Add(OnRefreshMovementDirection);
			m_heroData = entity2.data as HeroData;
			MarkDirty();
		}
	}

	private void CharacterLayerInitialize()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return;
		}
		if (Macro.IsKiboRingSimulator)
		{
			entity.characterMovement.collisionLayers = 1073742976;
			entity.characterMovement.SetPreventPenetrationMask(1024);
		}
		else if (KiboDuelAPI.HasSimpleTerrain() && Macro.OPEN_KIBO_SIMPLE_TERRAIN)
		{
			if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVP)
			{
				entity.characterMovement.collisionLayers = 1073742976;
				entity.characterMovement.SetPreventPenetrationMask(1024);
			}
			else
			{
				entity.characterMovement.collisionLayers = -1073740671;
			}
		}
		else
		{
			entity.characterMovement.collisionLayers = -2145380735;
		}
	}

	private void OnCollided(ref CollisionResult collisionResult)
	{
	}

	private RestrictMoveConstraint OnRestrictMoveStartBehaviorCallback(float deltaTime, Vector3 res, ref Vector3 velocity)
	{
		RestrictMoveConstraint result = RestrictMoveConstraint.None;
		if (!WorldSceneManager.HaveHeightInfoFile())
		{
			return result;
		}
		Vector3 vector = res + velocity * deltaTime;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return result;
		}
		float a = res.y + entity.characterMovement.radius;
		vector.y = Mathf.Max(a, vector.y);
		Vector3 planeNormal = -entity.data.characterControlProperty.GetGravityDirection();
		Vector3 normalized = (vector - res).projectedOnPlane(planeNormal).normalized;
		float positionHeightIgnoreWaterDepth = WorldSceneManager.GetPositionHeightIgnoreWaterDepth(res + normalized * entity.characterMovement.radius);
		float positionHeightIgnoreWaterDepth2 = WorldSceneManager.GetPositionHeightIgnoreWaterDepth(vector);
		result = CharRestrictMoveConstraint(positionHeightIgnoreWaterDepth, positionHeightIgnoreWaterDepth2, res);
		if ((result & RestrictMoveConstraint.ConstrainXZAxis) > RestrictMoveConstraint.None)
		{
			velocity = velocity.projectedOn(entity.transform.up);
		}
		return result;
	}

	private RestrictMoveConstraint OnRestrictMoveEndBehaviorCallback(float deltaTime, Vector3 res, ref Vector3 tar)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return RestrictMoveConstraint.None;
		}
		colliderFilter = entity.characterMovement.GetCollisionCount() > 1;
		entity.data.characterControlProperty.CheckPositionHeight(m_entity, tar);
		entity.UpdateSwimParameter(tar);
		float waterLevel = entity.data.characterControlProperty.waterLevel;
		float num = waterLevel - entity.data.characterControlProperty.underWaterRatio * entity.characterMovement.height;
		if (waterLevel > 0f && (entity.data.characterControlProperty.CanSwimming(tar) || tar.y < num))
		{
			tar.y = num;
		}
		return RestrictMoveConstraint.None;
	}

	private RestrictMoveConstraint CharRestrictMoveConstraint(float preTarHeight, float tarHeight, Vector3 res)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return RestrictMoveConstraint.None;
		}
		if (preTarHeight > float.MinValue && tarHeight > float.MinValue)
		{
			if (entity.state.Jump() || entity.state.IsSwimming())
			{
				return RestrictMoveConstraint.None;
			}
			if (BattleManager.IsInBattle(m_entity) || entity.state.currentFsmStateType == EFsmStateType.Skill)
			{
				EFsmStateType currentFsmStateType = entity.state.currentFsmStateType;
				float num = ((currentFsmStateType == EFsmStateType.Skill || currentFsmStateType == EFsmStateType.JointStrikeSkill) ? 3f : 1.5f);
				float num2 = (entity.data.characterControlProperty.IsGrounded() ? res.y : WorldSceneManager.GetPositionHeightIgnoreWaterDepth(res));
				if (num2 - preTarHeight >= num || num2 - tarHeight >= num)
				{
					return RestrictMoveConstraint.ConstrainXZAxis;
				}
			}
			return RestrictMoveConstraint.None;
		}
		CharacterMovementRecord.DebugPosition("CharRestrictMoveConstraint:射线未检测到碰撞", entity.transform.GetRawTransform(), new Vector3(preTarHeight, 0f, tarHeight));
		return RestrictMoveConstraint.ConstrainXZAxis;
	}

	private bool OnColliderFilterCallback(Collider collider)
	{
		if (!Singleton<CollisionManager>.isInstanced)
		{
			return false;
		}
		PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(collider);
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return false;
		}
		if (entityFromCollider.entityHandle == null)
		{
			if (!entity.data.moveProperty.IgnoreBarrierBlock)
			{
				colliderFilter = true;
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
		if (entity2 == null)
		{
			return false;
		}
		entity.characterMovement.BeforeFilterCollided?.Invoke(entityFromCollider.entityHandle);
		if (entity.data.moveProperty.IgnoreEntityBlock || (colliderFilter && collider.gameObject.layer == 31))
		{
			return true;
		}
		if (entity2.data.moveProperty.IgnoreEntityBeBlocker)
		{
			return true;
		}
		if (entity2.data.characterControlProperty.IgnoreRootCollider && collider.gameObject.layer == 7)
		{
			return true;
		}
		if (TryInKiBoDuelColliderFilter(entity2, out var result))
		{
			return result;
		}
		if (entity.CheckMask(entity2.data.collisionType, ECollisionDefinitionType.Ignore) || entity2.CheckMask(entity.data.collisionType, ECollisionDefinitionType.Ignore))
		{
			return true;
		}
		return false;
	}

	private bool TryInKiBoDuelColliderFilter(AliveEntity entity, out bool result)
	{
		result = true;
		if (KiboDuelAPI.IsInKiBoDuel())
		{
			if (entity.data.entityType == EEntityType.BaseTower || entity.data.entityType == EEntityType.DefenseTower)
			{
				result = false;
			}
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
		if (entityFromCollider.entityHandle == null)
		{
			return CollisionBehavior.Default;
		}
		if (entityFromCollider.entityHandle.entity?.data == null)
		{
			return CollisionBehavior.Default;
		}
		if (IsInAerialAttackSkill() && entityFromCollider.entityHandle.entity.data.entityType == EEntityType.NPC)
		{
			return CollisionBehavior.Default;
		}
		if (m_entity.GetEntity<AliveEntity>().data.moveProperty.IgnoreSlide)
		{
			if (entityFromCollider.entityHandle.entity.data.entityType == EEntityType.BreakableItem)
			{
				return (CollisionBehavior)514;
			}
			return CollisionBehavior.CanNotSlide;
		}
		if (!EntityUtility.CheckBlacklistCollisionBehavior(entityFromCollider.entityHandle))
		{
			return CollisionBehavior.Default;
		}
		return CollisionBehavior.NotWalkable;
	}

	public bool IsInAerialAttackSkill()
	{
		if (m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillSlot == 301)
		{
			return true;
		}
		return false;
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.SwitchHeroStart:
			if (!(args is SwitchHeroStartArgs switchHeroStartArgs))
			{
				break;
			}
			if (!switchHeroStartArgs.isEnter)
			{
				AliveEntity entity = m_entity.GetEntity<AliveEntity>();
				if (entity != null)
				{
					entity.state.globalData.movementInput = Vector2.zero;
				}
			}
			MarkDirty();
			break;
		case ETransmitType.TransferStart:
		{
			AliveEntity entity3 = m_entity.GetEntity<AliveEntity>();
			if (entity3 != null)
			{
				SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
				entity3.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
				skillStopTransmitArgs.Free();
				entity3.Pause();
				entity3.data.characterControlProperty.EnableMovement(enable: false);
				MarkDirty();
				if (entity3.state.currentFsmStateType == EFsmStateType.CutStone)
				{
					entity3.data.animator.Play("Idle");
					entity3.state.ChangeState(EFsmStateType.Idle);
				}
			}
			break;
		}
		case ETransmitType.TransferEnd:
		{
			AliveEntity entity2 = m_entity.GetEntity<AliveEntity>();
			if (entity2 != null)
			{
				entity2.Resume();
				entity2.data.characterControlProperty.EnableMovement(enable: true);
				if (entity2.isAlive && entity2.data.isMainControl && entity2.state.GetCurrentStateType() != EFsmStateType.Ride)
				{
					entity2.data.animator.Play("Idle");
					entity2.state.ForceChangeState(EFsmStateType.Idle);
				}
				MarkDirty();
			}
			break;
		}
		case ETransmitType.Turn:
			if (args is CommonArgs commonArgs)
			{
				DoTurn(commonArgs.GetValue<Vector3>("TargetDirection"));
				MarkDirty();
			}
			break;
		}
	}

	private void DoTurn(Vector3 targetDir)
	{
		if (targetDir == Vector3.zero)
		{
			return;
		}
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity.state.currentFsmStateType == EFsmStateType.Turn)
		{
			m_CacheTurnDir = targetDir;
			return;
		}
		m_CacheTurnDir = Vector3.zero;
		Vector3 vector = Vector3.ClampMagnitude(targetDir, 1f);
		Vector3 forward = entity.data.transform.forward;
		Vector3 vector2 = Vector3.Cross(forward, vector);
		float num = Vector3.Angle(forward.toXZ(), vector.toXZ());
		entity.state.globalData.moveDirection = ((vector2.y < 0f) ? (0f - num) : num);
		if (Mathf.Abs(num) >= 30f)
		{
			entity.state.ChangeState(EFsmStateType.Turn);
		}
	}

	public override void OnBeforeUpdate()
	{
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return;
		}
		EntityHandle player = entity.GetPlayer();
		PlayerEntity playerEntity = player?.GetEntity<PlayerEntity>();
		if (playerEntity != null && playerEntity.data.replaying)
		{
			entity.state.globalData.movementInput = playerEntity.data.playerMoveAxis;
		}
		else if (entity.data.isMainControl && (m_heroData == null || !m_heroData.IsAIControl) && m_entity.entity.data.entityType != EEntityType.KiBoAiFriend)
		{
			if (player == null)
			{
				return;
			}
			if (EntityManager.ControllingEntity == null || EntityManager.ControllingEntity != m_entity)
			{
				entity.state.globalData.movementInput = Vector2.zero;
			}
			else if (playerEntity != null)
			{
				entity.state.globalData.movementInput = playerEntity.data.playerMoveAxis;
			}
		}
		if (!entity.data.controlProperty.background)
		{
			entity.state.HandlePlayerInput();
			DoTurn(m_CacheTurnDir);
		}
	}

	public override void OnLateUpdate()
	{
	}

	public override void OnReset()
	{
		AliveEntity aliveEntity = m_entity?.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			aliveEntity.handler.refreshPlayerMoveAxis.Remove(OnRefreshMovementDirection);
			Object.DestroyImmediate(aliveEntity.data.transform.gameObject.GetComponent<Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement>());
			Object.DestroyImmediate(aliveEntity.model.gameObject.GetComponent<PlayerInput>());
		}
		m_heroData = null;
		m_entity = null;
		ClearDirty();
		base.OnReset();
	}

	public override bool CheckDirty()
	{
		AliveEntity aliveEntity = m_entity?.GetEntity<AliveEntity>();
		return HasRuntimeActiveState(aliveEntity);
	}

	public override void OnManualUpdate(float deltaTime)
	{
		AliveEntity aliveEntity = m_entity?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			ClearDirty();
			return;
		}
		OnUpdateDeltaTime(deltaTime);
		IsNeedUpdate = HasRuntimeActiveState(aliveEntity);
	}

	public void MarkDirty()
	{
		IsNeedUpdate = true;
	}

	private void ClearDirty()
	{
		IsNeedUpdate = false;
	}

	private bool HasRuntimeActiveState(AliveEntity aliveEntity)
	{
		if (aliveEntity == null || aliveEntity.data.controlProperty.background)
		{
			return false;
		}
		if (m_CacheTurnDir != Vector3.zero)
		{
			return true;
		}
		if (NeedSyncMainControlInput(aliveEntity))
		{
			return true;
		}
		if (HasActiveMovementInput(aliveEntity))
		{
			return true;
		}
		if (HasActiveNavigation(aliveEntity))
		{
			return true;
		}
		if (HasActiveFsmState(aliveEntity))
		{
			return true;
		}
		return HasUnsettledControlBlend(aliveEntity);
	}

	private bool NeedSyncMainControlInput(AliveEntity aliveEntity)
	{
		if (!aliveEntity.data.isMainControl || (m_heroData != null && m_heroData.IsAIControl) || m_entity.entity.data.entityType == EEntityType.KiBoAiFriend)
		{
			return false;
		}
		PlayerEntity playerEntity = aliveEntity.GetPlayer()?.GetEntity<PlayerEntity>();
		if (playerEntity == null)
		{
			return false;
		}
		if (EntityManager.ControllingEntity == null || EntityManager.ControllingEntity != m_entity)
		{
			return aliveEntity.state.globalData.movementInput != Vector2.zero;
		}
		return ((Vector2)playerEntity.data.playerMoveAxis - aliveEntity.state.globalData.movementInput).sqrMagnitude > 0.0001f;
	}

	private bool HasActiveMovementInput(AliveEntity aliveEntity)
	{
		if (!(aliveEntity.state.globalData.movementInput.sqrMagnitude > 0.0001f) && !(aliveEntity.state.globalData.movementDirection.sqrMagnitude > 0.0001f))
		{
			return aliveEntity.data.characterControlProperty.GetMovementDirection().sqrMagnitude > 0.0001f;
		}
		return true;
	}

	private bool HasActiveNavigation(AliveEntity aliveEntity)
	{
		if (aliveEntity.data.controlProperty.movementDirectionType != EMovementDirectionType.NavAgent)
		{
			return false;
		}
		AIControlSystem system = aliveEntity.GetSystem<AIControlSystem>();
		if (system != null && system.IsTypedRouteActive)
		{
			return true;
		}
		NavMeshAgent navmeshAgent = aliveEntity.data.characterControlProperty.navmeshAgent;
		if (navmeshAgent != null && navmeshAgent.InPathing)
		{
			return true;
		}
		return aliveEntity.data.characterControlProperty.navigator?.IsRunning() ?? false;
	}

	private bool HasActiveFsmState(AliveEntity aliveEntity)
	{
		Fsm state = aliveEntity.state;
		if (state.Jump() || state.IsSwimming() || state.IsMountMoving())
		{
			return true;
		}
		EFsmStateType currentFsmStateType = state.currentFsmStateType;
		return currentFsmStateType == EFsmStateType.Run || currentFsmStateType == EFsmStateType.FastRun || currentFsmStateType == EFsmStateType.Turn || currentFsmStateType == EFsmStateType.Entry || currentFsmStateType == EFsmStateType.JumpLoop || currentFsmStateType == EFsmStateType.Fall || currentFsmStateType == EFsmStateType.FallHigh || currentFsmStateType == EFsmStateType.RunWater || currentFsmStateType == EFsmStateType.IdleWater || currentFsmStateType == EFsmStateType.JumpLoopW || currentFsmStateType == EFsmStateType.FallW || currentFsmStateType == EFsmStateType.RunAir || currentFsmStateType == EFsmStateType.IdleAir || currentFsmStateType == EFsmStateType.Fly || currentFsmStateType == EFsmStateType.FlySprint || currentFsmStateType == EFsmStateType.Skill || currentFsmStateType == EFsmStateType.KnockUp || currentFsmStateType == EFsmStateType.Idle;
	}

	private bool HasUnsettledControlBlend(AliveEntity aliveEntity)
	{
		FsmGlobalData globalData = aliveEntity.state.globalData;
		if (Mathf.Abs(globalData.speedRate) > 0.001f || Mathf.Abs(globalData.fastRunSpeedRate) > 0.001f || Mathf.Abs(globalData.inputDirEaseX) > 0.001f || Mathf.Abs(globalData.inputDirEaseY) > 0.001f || Mathf.Abs(globalData.rotationAngle) > 0.001f)
		{
			return true;
		}
		return Mathf.Abs(globalData.slopAngleEase - globalData.slopAngle) > 0.001f;
	}

	private void OnRefreshMovementDirection(Vector3 playerMoveAxis, Vector2 moveAxis)
	{
		AliveEntity aliveEntity = m_entity?.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			aliveEntity.state.globalData.movementDirection = playerMoveAxis;
			aliveEntity.state.globalData.movementInput = moveAxis;
			MarkDirty();
		}
	}
}
