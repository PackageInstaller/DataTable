using Gameplay.Utility;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class SkillState : BaseState
{
	private bool m_leave;

	private RaycastHit[] m_raycastHit = new RaycastHit[8];

	private float limitDistance;

	private float[] heightCollection = new float[3] { 0.5f, 1.2f, 2.5f };

	private bool isLimitMove;

	private bool _layerMaskCache;

	private int _layerMask;

	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		if (!m_entity.GetEntity<AliveEntity>().data.isMainControl || (m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.curFrame < m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.frameCount && m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.skillState != ESkillStateType.None))
		{
			return;
		}
		if (m_entity.GetEntity<AliveEntity>().state.globalData.movementInput.magnitude > 0f)
		{
			if (m_entity.GetEntity<AliveEntity>().data.onWalk)
			{
				m_entity.GetEntity<AliveEntity>().data.animator.CrossFadeInFixedTime("Walk", 0.25f);
			}
			else if (m_entity.GetEntity<AliveEntity>() is HeroEntity)
			{
				m_entity.GetEntity<AliveEntity>().data.animator.CrossFadeInFixedTime("RunStart", 0.25f);
			}
			else
			{
				m_entity.GetEntity<AliveEntity>().data.animator.CrossFadeInFixedTime("Run", 0.25f);
			}
			m_entity.GetEntity<AliveEntity>().state.ChangeState(EFsmStateType.Run);
		}
		else
		{
			m_entity.GetEntity<AliveEntity>().data.animator.CrossFadeInFixedTime("Idle", 0.25f);
			m_entity.GetEntity<AliveEntity>().state.ChangeState(EFsmStateType.Idle);
		}
		OnLeave();
	}

	public override void OnFixedUpdate()
	{
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void Translate(Vector3 velocity, bool accumulatedVelocity, float deltaTime = 0f)
	{
		if (m_entity.GetEntity<AliveEntity>().data.controlProperty.canSkillMove && !isLimitMove)
		{
			SkillTranslate(velocity, accumulatedVelocity, deltaTime);
		}
	}

	public override Vector3 TranslateTransform(Vector3 velocity, bool accumulatedVelocity, float deltaTime, bool applyToTransform = true)
	{
		if (!m_entity.GetEntity<AliveEntity>().data.controlProperty.canSkillMove)
		{
			return m_entity.GetEntity<AliveEntity>().data.transform.position;
		}
		return BaseTranslateTransform(velocity, accumulatedVelocity, deltaTime, applyToTransform);
	}

	private void OnLeave()
	{
		if (!m_leave)
		{
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanMove(canMove: true);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: true);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: true);
			m_leave = true;
			m_entity.GetEntity<AliveEntity>().data.moveProperty.SetIgnoreSlide(_ignoreSlide: false);
		}
	}

	public override void Leave(long toStateId)
	{
		OnLeave();
		if (m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.skillState != ESkillStateType.None && m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillSlot != 102 && m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillSlot != 101)
		{
			SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
			skillStopTransmitArgs.stopNormalAttack = true;
			m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
			skillStopTransmitArgs.Free();
		}
		if (!m_entity.GetEntity<AliveEntity>().data.isMainControl)
		{
			if (m_entity.GetEntity<AliveEntity>().state.globalData.movementInput.magnitude > 0f)
			{
				if (m_entity.GetEntity<AliveEntity>().data.onWalk)
				{
					m_entity.GetEntity<AliveEntity>().data.animator.CrossFadeInFixedTime("Walk", 0.25f);
				}
				else if (m_entity.GetEntity<AliveEntity>() is HeroEntity)
				{
					m_entity.GetEntity<AliveEntity>().data.animator.CrossFadeInFixedTime("RunStart", 0.25f);
				}
				else
				{
					m_entity.GetEntity<AliveEntity>().data.animator.CrossFadeInFixedTime("Run", 0.25f);
				}
				m_entity.GetEntity<AliveEntity>().state.ChangeState(EFsmStateType.Run);
			}
			else
			{
				m_entity.GetEntity<AliveEntity>().data.animator.CrossFadeInFixedTime("Idle", 0.25f);
				m_entity.GetEntity<AliveEntity>().state.ChangeState(EFsmStateType.Idle);
			}
		}
		base.Leave(toStateId);
	}

	public override void OnReset()
	{
		base.OnReset();
		_layerMaskCache = false;
		_layerMask = 0;
		m_raycastHit = new RaycastHit[8];
		heightCollection = new float[2] { 0.5f, 2.5f };
		m_leave = false;
		limitDistance = 0f;
		isLimitMove = false;
	}

	protected override void EnterDefaultPose()
	{
		m_leave = false;
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanMove(canMove: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: false);
		m_entity.GetEntity<AliveEntity>().data.moveProperty.SetIgnoreSlide(_ignoreSlide: true);
	}

	private bool IsBlock(Vector3 velocity)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (velocity == Vector3.zero || entity == null || entity.characterMovement == null || entity.data.collisionType == 1024 || entity.data.moveProperty.IgnoreEntityBlock || entity != EntityManager.ControllingEntity?.entity || !BattleManager.IsInBattle(m_entity))
		{
			return false;
		}
		float distance = entity.characterMovement.radius * 3f;
		for (int i = 0; i < heightCollection.Length; i++)
		{
			Vector3 pos = entity.transform.position + Vector3.up * heightCollection[i];
			if (ProcessRayCastHit(pos, velocity.normalized, distance))
			{
				return true;
			}
		}
		return false;
	}

	private bool ProcessRayCastHit(Vector3 pos, Vector3 direction, float distance)
	{
		using (new ProfilerScopeName("ProcessRayCastHit"))
		{
			if (!_layerMaskCache)
			{
				_layerMaskCache = true;
				_layerMask = LayerMask.GetMask("Character", "CharacterHit");
			}
			bool result = false;
			int num = Physics.RaycastNonAlloc(pos, direction, m_raycastHit, distance, _layerMask);
			if (num > 0)
			{
				float num2 = distance;
				for (int i = 0; i < num; i++)
				{
					AliveEntity entity = CollisionManager.GetEntityFromCollider(m_raycastHit[i].collider).entityHandle.GetEntity<AliveEntity>();
					if (entity == null)
					{
						continue;
					}
					ECampTypeFilter targetCampType = LockUtility.GetTargetCampType(m_entity.GetEntity<AliveEntity>().data.campType, ETargetType.Ally);
					if (((uint)(1 << (int)entity.data.campType) & (uint)targetCampType) == 0)
					{
						float num3 = 0f;
						if (m_raycastHit[i].point != Vector3.zero)
						{
							num3 = Vector3.Distance(m_entity.GetEntity<AliveEntity>().transform.position, m_raycastHit[i].point) - m_entity.GetEntity<AliveEntity>().characterMovement.radius;
						}
						result = true;
						if (num2 > num3)
						{
							num2 = num3;
						}
					}
				}
				limitDistance = num2;
			}
			return result;
		}
	}

	public override Vector3 CalcDesiredVelocity()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (!entity.data.controlProperty.canSkillMove)
		{
			return Vector3.zero;
		}
		if (isLimitMove)
		{
			return entity.characterMovement.velocity;
		}
		Vector3 zero = Vector3.zero;
		if ((calculationVelocityType & EFsmCharacterVelocityType.RootMotion) == EFsmCharacterVelocityType.RootMotion)
		{
			zero += entity.transform.rotation * Quaternion.Inverse(blackBoard.rootRot) * entity.GetRootMotionVelocity(blackBoard.skillOffsetTime, blackBoard.deltaTime);
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.Logic) == EFsmCharacterVelocityType.Logic)
		{
			zero += entity.data.characterControlProperty.GetMovementDirection() * GetMaxSpeed();
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.Forward) == EFsmCharacterVelocityType.Forward)
		{
			zero += entity.data.transform.forward * GetMaxSpeed();
		}
		_ = calculationVelocityType & EFsmCharacterVelocityType.Translate;
		_ = 8;
		if ((calculationVelocityType & EFsmCharacterVelocityType.Curve) == EFsmCharacterVelocityType.Curve)
		{
			zero += CalcDesiredCurveVelocity();
		}
		zero += blackBoard.skillVelocity;
		entity.rootMotionController.FlushAccumulatedDeltas();
		zero = entity.characterMovement.ConstrainVectorToPlane(zero);
		EntityHandle mainPlayer = EntityManager.MainPlayer;
		if (mainPlayer != null)
		{
			PlayerEntity entity2 = mainPlayer.GetEntity<PlayerEntity>();
			if (entity2 != null && entity2.data != null)
			{
				EntityHandle controllingEntity = entity2.data.controllingEntity;
				if (controllingEntity != null && controllingEntity.entity == entity)
				{
					float skillMoveBlockDistance = 0.3f;
					if (entity is HeroEntity heroEntity)
					{
						skillMoveBlockDistance = heroEntity.data.heroConfig.skillMaintainDistance;
					}
					CollisionManager.IsMoveBlock(m_entity, ref zero, heightCollection, skillMoveBlockDistance);
				}
			}
		}
		return zero;
	}
}
