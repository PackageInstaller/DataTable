using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework.Core;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.Modules.BigWorld;

public class MonsterControlSystem : BaseManualUpdateSystem, ITransmit
{
	private CharacterControlConfig m_config;

	private EntityHandle m_entity;

	private float m_inputDirPressTime;

	private float m_forwardAxisSharpness = 25f;

	private float m_speedRate;

	private int m_OnGroudHashCode;

	private const string OnGroudStr = "OnGround";

	private int ResetBornPosEffId;

	private float m_legitimacyCheckintervalTime = 3f;

	private float m_legitimacyCheckDistance = 0.5f;

	private float m_legitimacyCheckTime;

	private Vector3 m_legitimacyCheckPosition = Vector3.zero;

	private Action<List<Vector3>> onPathFinded;

	private Action onPathFindFail;

	private bool m_rebornPos;

	private float m_reborntime;

	public override string className { get; set; } = "MonsterControlSystem";

	public override bool isUpdateFrameAble { get; }

	public override bool staticLateUpdateCondition => true;

	public override bool staticBeforeUpdateCondition => false;

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_OnGroudHashCode = "OnGround".GetHashCode();
		m_entity = entity;
		MonsterEntity entity2 = entity.GetEntity<MonsterEntity>();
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
		entity2.characterMovement.restrictMoveStartBehaviorCallback = OnRestrictMoveStartBehaviorCallback;
		entity2.characterMovement.restrictMoveEndBehaviorCallback = OnRestrictMoveEndBehaviorCallback;
		entity2.characterMovement.restrictNPCMoveEndBehaviorCallback = OnRestrictNPCMoveEndBehaviorCallback;
		entity2.data.characterControlProperty.characterControlSo = CharacterControlConfigManager.Get(entity2.data.unitConfig.characterControl[0]);
		entity2.characterMovement.slopeLimit = entity2.data.characterControlProperty.slopeLimit;
		entity2.characterMovement.stepOffset = entity2.data.characterControlProperty.stepOffset;
		entity2.characterMovement.perchOffset = entity2.data.characterControlProperty.perchOffset;
		entity2.characterMovement.rigidbody.mass = entity2.data.characterControlProperty.mass;
		entity2.characterMovement.slideMaxDisplacementWithUnit = entity2.data.characterControlProperty.slideMaxDisplacementWithUnit;
		entity2.characterMovement.slideMaxDisplacementWithWall = entity2.data.characterControlProperty.slideMaxDisplacementWithWall;
		entity2.characterMovement.minMoveDistance = 0.001f;
		entity2.characterMovement.maxDepenetrationIterations = 2;
		entity2.characterMovement.OnValidate();
		entity2.data.controlProperty.SetMovementDirectionType(EMovementDirectionType.AI);
		entity2.data.characterControlProperty.useRootMotion = false;
		entity2.characterMovement.collisionLayers = -2147477887;
		entity2.data.animator.applyRootMotion = true;
		entity2.data.animator.stateNotify.Add(OnAnimateChange);
		m_speedRate = 0f;
		m_inputDirPressTime = 0f;
		onPathFinded = OnPathFindSuc;
		onPathFindFail = OnPathFindFail;
		m_rebornPos = false;
		m_reborntime = TimeManager.globalTime;
	}

	private RestrictMoveConstraint OnRestrictMoveStartBehaviorCallback(float deltaTime, Vector3 res, ref Vector3 velocity)
	{
		RestrictMoveConstraint restrictMoveConstraint = RestrictMoveConstraint.None;
		m_rebornPos = false;
		MonsterEntity entity = m_entity.GetEntity<MonsterEntity>();
		Vector3 vector = res + velocity * deltaTime;
		Vector3 vector2 = -entity.data.characterControlProperty.GetGravityDirection();
		Vector3 normalized = (vector - res).projectedOnPlane(vector2).normalized;
		WorldSceneManager.GetPositionHeight(vector + normalized * entity.characterMovement.radius + vector2 * entity.characterMovement.radius, out var height, out var waterDepth, 100f);
		if (Mathf.Approximately(float.MinValue, height))
		{
			return restrictMoveConstraint;
		}
		if (entity.data.controlProperty.currentMoveType != ControlProperty.EMoveType.Air)
		{
			restrictMoveConstraint |= WaterMoveConstraint(waterDepth);
		}
		MoveConstraint(restrictMoveConstraint, ref velocity);
		return restrictMoveConstraint;
	}

	private RestrictMoveConstraint OnRestrictMoveEndBehaviorCallback(float deltaTime, Vector3 res, ref Vector3 tar)
	{
		MonsterEntity entity = m_entity.GetEntity<MonsterEntity>();
		entity.data.characterControlProperty.CheckPositionHeight(m_entity, tar);
		entity.UpdateSwimParameter(tar);
		bool flag = entity.data.controlProperty.currentMoveType != ControlProperty.EMoveType.Air;
		tar = entity.characterMovement.NavmeshCast(flag, res, tar, out var _);
		if (flag)
		{
			RebornPosCheck(ref tar);
		}
		return RestrictMoveConstraint.None;
	}

	private void RebornPosCheck(ref Vector3 tar)
	{
		MonsterEntity entity = m_entity.GetEntity<MonsterEntity>();
		if (entity.data.controlProperty.CanWaterSurface)
		{
			if (entity.data.characterControlProperty.CanSwimming(tar))
			{
				tar.y = entity.data.characterControlProperty.waterLevel - entity.data.characterControlProperty.underWaterRatio * entity.characterMovement.height;
			}
		}
		else if (entity.data.characterControlProperty.CanSwimming(entity.transform.position) && !entity.data.summonProperty.IsSummon())
		{
			m_rebornPos = true;
		}
		if (Mathf.Approximately(float.MinValue, entity.data.characterControlProperty.groundLevel))
		{
			m_rebornPos = true;
		}
		else
		{
			m_reborntime = TimeManager.globalTime;
			m_rebornPos = false;
		}
		if (m_rebornPos && TimeManager.globalTime - m_reborntime > 0.5f)
		{
			if (!entity.data.characterControlProperty.IsOnGround())
			{
				MoveToBornPos();
			}
			tar = entity.transform.position;
			m_rebornPos = false;
			m_reborntime = TimeManager.globalTime;
		}
	}

	private RestrictMoveConstraint OnRestrictNPCMoveEndBehaviorCallback(float deltaTime, Vector3 res, ref Vector3 tar)
	{
		RestrictMoveConstraint result = RestrictMoveConstraint.None;
		MonsterEntity entity = m_entity.GetEntity<MonsterEntity>();
		if (!entity.data.controlProperty.CanWaterSurface)
		{
			return result;
		}
		using (new ProfilerScopeName("PathFinder.QueryWaterDepth"))
		{
			if (PathFinder.QueryWater(tar, out var surface, out var depth))
			{
				entity.data.characterControlProperty.waterDepth = depth;
				entity.data.characterControlProperty.waterLevel = surface;
			}
			else
			{
				entity.data.characterControlProperty.CheckPositionHeight(m_entity, tar);
			}
		}
		entity.UpdateSwimParameter(tar);
		RebornPosCheck(ref tar);
		return result;
	}

	private void MoveToBornPos()
	{
		if (ResetBornPosEffId != 0)
		{
			MediaPackUtility.MediaPackRemove(m_entity, ResetBornPosEffId);
			ResetBornPosEffId = 0;
		}
		MonsterEntity entity = m_entity.GetEntity<MonsterEntity>();
		CharacterMovementRecord.DebugPosition("保底 MoveToBornPos", entity.transform.GetRawTransform(), entity.data.bornPos);
		entity.SafeSetPosition(entity.data.bornPos);
		entity.GraduallyFade(visible: true, 0.6f);
		string petSwitchEnterEffectNameInBattle = BattleConfigManager.Data.petSwitchEnterEffectNameInBattle;
		ResetBornPosEffId = MediaPackUtility.MediaPackPlay(petSwitchEnterEffectNameInBattle, m_entity, BattleConfigManager.Data.petFlashEffectDuration, EEffectBindType.Local, "HitPoint", Vector3.zero, EEffectBindTarget.Self, isUseWorldEffectScale: true);
	}

	private RestrictMoveConstraint WaterMoveConstraint(float waterDepth)
	{
		RestrictMoveConstraint restrictMoveConstraint = RestrictMoveConstraint.None;
		MonsterEntity entity = m_entity.GetEntity<MonsterEntity>();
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
		if ((restrict & (RestrictMoveConstraint.ConstrainXZAxis | RestrictMoveConstraint.WaterConstrainXZAxis)) > RestrictMoveConstraint.None)
		{
			velocity = velocity.projectedOn(m_entity.entity.transform.up);
		}
		if ((restrict & RestrictMoveConstraint.ConstrainYDownAxis) > RestrictMoveConstraint.None)
		{
			velocity.y = Mathf.Max(0f, velocity.y);
		}
		if ((restrict & RestrictMoveConstraint.ConstrainYUpAxis) > RestrictMoveConstraint.None)
		{
			velocity.y = Mathf.Min(0f, velocity.y);
		}
		if ((restrict & RestrictMoveConstraint.WaterConstrainYDownAxis) > RestrictMoveConstraint.None && !m_entity.GetEntity<MonsterEntity>().data.controlProperty.CanWaterSurface)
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
		PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(collider);
		if (entityFromCollider.entityHandle == null)
		{
			if (!m_entity.GetEntity<MonsterEntity>().data.moveProperty.IgnoreBarrierBlock)
			{
				CollisionSoundTag component = WorldSceneManager.GetSoundTagComponent(collider);
				if (component == null)
				{
					collider.TryGetComponent<CollisionSoundTag>(out component);
				}
				if ((bool)component)
				{
					return m_entity.GetEntity<MonsterEntity>().CheckMask((int)component.colliderType, ECollisionDefinitionType.Ignore);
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
		if (m_entity.GetEntity<MonsterEntity>().data.moveProperty.IgnoreEntityBlock)
		{
			return true;
		}
		AliveData data = aliveEntity.data;
		if (data.moveProperty.IgnoreEntityBeBlocker)
		{
			return true;
		}
		if (m_entity.GetEntity<MonsterEntity>().data.characterControlProperty.IgnoreRootCollider)
		{
			return true;
		}
		if (data.characterControlProperty.IgnoreRootCollider && collider.gameObject.layer == 7)
		{
			return true;
		}
		bool flag = collider.gameObject.layer == 31;
		Fsm state = aliveEntity.state;
		if (state != null && state.currentFsmStateType == EFsmStateType.Ride)
		{
			flag = (collider.gameObject.layer == 7) | flag;
		}
		if (flag)
		{
			bool flag2 = aliveEntity.CheckMask(m_entity.GetEntity<MonsterEntity>().data.collisionType, ECollisionDefinitionType.CanPush);
			if (m_entity.GetEntity<MonsterEntity>().data.moveProperty.cantBePushedCounter || aliveEntity.data.moveProperty.cantPushCounter || !flag2)
			{
				return true;
			}
		}
		if (m_entity.GetEntity<MonsterEntity>().CheckMask(data.collisionType, ECollisionDefinitionType.Ignore) || aliveEntity.CheckMask(m_entity.GetEntity<MonsterEntity>().data.collisionType, ECollisionDefinitionType.Ignore))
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
			CollisionSoundTag component = WorldSceneManager.GetSoundTagComponent(collider);
			if (component == null)
			{
				collider.TryGetComponent<CollisionSoundTag>(out component);
			}
			CollisionBehavior collisionBehavior = CollisionBehavior.Default;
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
		if (m_entity.GetEntity<AliveEntity>().data.moveProperty.IgnoreSlide)
		{
			return (CollisionBehavior)544;
		}
		if (!EntityUtility.CheckBlacklistCollisionBehavior(entityFromCollider.entityHandle))
		{
			return CollisionBehavior.Default;
		}
		return (CollisionBehavior)34;
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
	}

	public override void OnBeforeUpdate()
	{
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		using (new ProfilerScopeName("MonsterControlSystem::OnUpdate"))
		{
			MonsterEntity entity = m_entity.GetEntity<MonsterEntity>();
			bool flag = entity.data.characterControlProperty.IsGrounded();
			entity.state.SetBool(entity.state.globalData.OnGround, flag);
			entity.data.animator.SetBool(m_OnGroudHashCode, flag);
			entity.state.SetBool(entity.state.globalData.CanMove, entity.data.controlProperty.canMove);
			entity.state.HandlePlayerInput();
		}
	}

	public override void OnLateUpdate()
	{
		CheckLegitimacyOfPosition();
	}

	private void CheckLegitimacyOfPosition()
	{
		if (m_entity == null || !m_entity.IsValid())
		{
			return;
		}
		MonsterEntity entity = m_entity.GetEntity<MonsterEntity>();
		if (entity.state.GetCurrentStateType() != EFsmStateType.Engage && entity.state.GetCurrentStateType() != EFsmStateType.Run)
		{
			return;
		}
		if (m_legitimacyCheckTime == 0f)
		{
			m_legitimacyCheckPosition = entity.transform.position;
		}
		m_legitimacyCheckTime += entity.deltaTime;
		if (!(m_legitimacyCheckTime >= m_legitimacyCheckintervalTime))
		{
			return;
		}
		m_legitimacyCheckTime = 0f;
		if (Vector3.Distance(entity.transform.position, m_legitimacyCheckPosition) <= m_legitimacyCheckDistance && entity.data.characterControlProperty.restrictMoveType == CharacterControlProperty.RestrictMoveType.Cliff)
		{
			PathFinder.ETagFlag eTagFlag = PathFinder.ETagFlag.None;
			if (entity.data.controlProperty.CanGround)
			{
				eTagFlag |= PathFinder.ETagFlag.Ground;
			}
			if (entity.data.controlProperty.CanWaterSurface)
			{
				eTagFlag |= PathFinder.ETagFlag.Water;
			}
			if (WorldSceneManager.FindNearestNavPoint(entity.transform.position, out var _nearest) && Vector3.SqrMagnitude(_nearest - entity.transform.position) <= 0.01f)
			{
				float radius = entity.characterMovement.radius;
				float agentWadeDepth = entity.data.characterControlProperty.MinSwimmingDepth();
				NavMeshManager.CalculatePath(entity.transform.position, entity.data.bornPos, onPathFinded, onPathFindFail, radius, agentWadeDepth, PathFinder.GraphType.World, eTagFlag, BattleManager.IsInKiBoBattle());
			}
			else
			{
				MoveToBornPos();
			}
		}
	}

	private void OnPathFindFail()
	{
		MoveToBornPos();
	}

	private void OnPathFindSuc(List<Vector3> points)
	{
	}

	public override void OnReset()
	{
		if (ResetBornPosEffId != 0)
		{
			MediaPackUtility.MediaPackRemove(m_entity, ResetBornPosEffId);
			ResetBornPosEffId = 0;
		}
		MonsterEntity entity = m_entity.GetEntity<MonsterEntity>();
		entity.data.animator.stateNotify.Remove(OnAnimateChange);
		UnityEngine.Object.DestroyImmediate(entity.data.transform.gameObject.GetComponent<Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement>());
		UnityEngine.Object.DestroyImmediate(entity.model.gameObject.GetComponent<PlayerInput>());
		UnityEngine.Object.DestroyImmediate(entity.transform.gameObject.GetComponent<ColliderProbe>());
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

	public void OnAnimateChange(int layer, StateNotifyType notifyType, string stateName)
	{
		if (notifyType == StateNotifyType.PrepEnter && stateName == "Evade_BackTurnFastRun")
		{
			MonsterEntity entity = m_entity.GetEntity<MonsterEntity>();
			Vector2 vector = new Vector2(entity.transform.forward.x, entity.transform.forward.z);
			Vector2.Angle(vector, entity.data.inputVector);
			Quaternion rotation = Quaternion.LookRotation(new Vector3(vector.x, 0f, vector.y) * -1f, Vector3.up);
			entity.SetRotation(rotation);
		}
	}
}
