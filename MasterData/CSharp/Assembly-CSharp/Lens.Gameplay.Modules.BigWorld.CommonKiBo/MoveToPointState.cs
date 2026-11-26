using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CommonKiBo;

public class MoveToPointState : BaseState
{
	private Vector3 m_targetPos;

	private EntityHandle m_hero;

	private DoMoveHandler m_moveHandler;

	private bool m_running;

	private Vector3 m_lastPoint;

	private float m_lastPointSimilarDistance = 0.25f;

	private float m_lastPointMaxTime = 1f;

	private float m_lastPointTimer;

	private float angularVelocity = 360f;

	private float dirChangeSlerpTime = 360f;

	private float precision = 0.25f;

	private EMovementDirectionType m_originalDirectionType;

	private bool orientateCorrect;

	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.StartMoveToPoint, OnStartMoveToPoint);
	}

	public override void OnReset()
	{
		base.OnReset();
		m_running = false;
		m_moveHandler?.onKillCB.Clear();
		m_moveHandler?.Kill();
		m_moveHandler = null;
		m_hero = null;
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.StartMoveToPoint, OnStartMoveToPoint);
	}

	private void OnStartMoveToPoint(BaseTriggerParams obj)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (obj is StartMoveToPointParams startMoveToPointParams && startMoveToPointParams.KiboID == entity.data.entityId)
		{
			m_targetPos = startMoveToPointParams.Position;
			m_hero = EntityManager.GetHero(startMoveToPointParams.HeroID);
			entity.state.SetTrigger(entity.state.globalData.MoveToPoint);
		}
	}

	public override void OnUpdate()
	{
		if (m_moveHandler == null || !m_moveHandler.IsValid || !(m_moveHandler.GetSteeringBehavior<PathMoveBehavior>() is PathMoveBehavior pathMoveBehavior) || pathMoveBehavior.IsFinished())
		{
			return;
		}
		if (Vector3.Distance(pathMoveBehavior.GetWayPoint(), m_lastPoint) <= m_lastPointSimilarDistance)
		{
			m_lastPointTimer += blackBoard.deltaTime;
			if (m_lastPointTimer >= m_lastPointMaxTime)
			{
				m_moveHandler.Kill();
			}
		}
		else
		{
			m_lastPoint = pathMoveBehavior.GetWayPoint();
			m_lastPointTimer = 0f;
		}
	}

	public override void OnFixedUpdate()
	{
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		m_running = false;
		m_moveHandler?.onKillCB.Clear();
		m_moveHandler?.Kill();
		m_moveHandler = null;
		m_hero = null;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity is PetEntity petEntity)
		{
			petEntity.data.SetIsManualStopBT(isStop: false);
		}
		entity.data.controlProperty.SetMovementDirectionType(m_originalDirectionType);
		entity.data.aiProperty.IsOrientateCorrect = orientateCorrect;
		entity.ai?.StartBehaviour();
	}

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity is PetEntity petEntity)
		{
			petEntity.data.SetIsManualStopBT(isStop: true);
		}
		entity.ai?.StopBehaviour();
		switch (entity.data.animator.GetCurrentStateName(0))
		{
		case "Fondle_Start":
		case "Fondle_Loop":
		case "Fondle_End":
			entity.data.animator.CrossFade("Idle");
			break;
		}
		entity.data.animator.SetBool(AnimParamHash.Fondle, value: false);
		m_originalDirectionType = entity.data.controlProperty.movementDirectionType;
		entity.data.controlProperty.SetMovementDirectionType(EMovementDirectionType.NavAgent);
		orientateCorrect = entity.data.aiProperty.IsOrientateCorrect;
		entity.data.aiProperty.IsOrientateCorrect = false;
		Vector3 vector = m_hero.entity.transform.position - entity.transform.position;
		vector = Vector3.ProjectOnPlane(vector, Vector3.up);
		entity.transform.GetRawTransform().forward = vector;
		m_running = true;
		m_lastPointTimer = 0f;
		m_moveHandler = entity.DoMoveToPoint(m_targetPos, isHeatMapAvoid: true, m_hero, isStuckChangeDir: false);
		m_moveHandler.WithAutoFinish(autoFinish: true);
		m_moveHandler.WithAngularVelocity(angularVelocity);
		m_moveHandler.WithDirChangeSlerpTime(dirChangeSlerpTime);
		m_moveHandler.onKillCB.Add(() =>
		{
			if (m_running)
			{
				m_running = false;
				entity.SafeSetPosition(m_targetPos);
				Vector3 vector2 = m_hero.entity.transform.position - entity.transform.position;
				vector2 = Vector3.ProjectOnPlane(vector2, Vector3.up);
				entity.transform.GetRawTransform().forward = vector2;
				using (StartCaressTriggerParams startCaressTriggerParams = ClassManager.Get<StartCaressTriggerParams>())
				{
					startCaressTriggerParams.HeroID = m_hero.entity.data.entityId;
					startCaressTriggerParams.KiboID = entity.data.entityId;
					startCaressTriggerParams.TargetPosition = m_targetPos;
					SmartTriggerManager.Trigger(ETriggerType.KiboStartCaress, startCaressTriggerParams);
				}
				m_moveHandler = null;
			}
		});
		if (m_moveHandler.GetSteeringBehavior<PathMoveBehavior>() is PathMoveBehavior pathMoveBehavior)
		{
			pathMoveBehavior.NearWaypointThresh = precision;
			pathMoveBehavior.Offest = 0f;
			pathMoveBehavior.OffsetAngle = 0f;
			pathMoveBehavior.IsFindPath = true;
			pathMoveBehavior.FindPathInternalTime = 500f;
			pathMoveBehavior.DisNear = 0.2f;
			pathMoveBehavior.IsPreciseMove = true;
		}
		entity.data.animator.SetInteger(AnimParamHash.MoveStateEnum, 2);
		if (entity.data.animator.useRunWorld)
		{
			entity.data.animator.CrossFadeInFixedTime("Run_World", 0.25f, -1, 0f, 0f, TransitionInterruptionSource.Destination);
		}
		else
		{
			entity.data.animator.CrossFadeInFixedTime("Run", 0.25f, -1, 0f, 0f, TransitionInterruptionSource.Destination);
		}
	}

	protected override void UpdateStateParameter_localControlled()
	{
	}
}
