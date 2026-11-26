using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.Units.World.UnitMove;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.World;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("移动到指定位置", 0)]
[Description("简易版，使用NewNavMeshAgent进行移动")]
public class SimpleMove : EntityUpdateBaseAction
{
	[Name("目标位置", 0)]
	public BBParameter<Vector3> targetPosition;

	protected Vector3 m_LastTargetPos;

	[Name("限陆地", 0)]
	public BBParameter<bool> isGroundOnly = false;

	[Name("限水域", 0)]
	public BBParameter<bool> isWaterSurfaceOnly = false;

	[Name("移动速度类型", 0)]
	public BBParameter<EWorldMoveSpeedType> moveSpeedType = EWorldMoveSpeedType.Walk;

	[Name("移动速度", 0)]
	public BBParameter<float> moveSpeed;

	[Name("检测到达目标点的阈值", 0)]
	public BBParameter<float> precision = 0.7f;

	[Name("达到阈值后强制停止", 0)]
	public bool forceStopReachPrecision;

	[Name("自动重新寻路时间间隔", 0)]
	public BBParameter<float> findPathInterval = 3f;

	[Name("移动上限时间(大于0生效)", 0)]
	public float limitTime;

	[Name("如果卡住(移动距离不超过1)超过此时间，自动结束", 0)]
	public float stuckMaxTime = 5f;

	[Name("卡住超时处理方式", 0)]
	public EStuckProcess stuckProcess;

	[Name("移动速度加速度", 0)]
	public BBParameter<float> speedAcceleration = 0f;

	[Name("转向方式", 0)]
	public ESteeringTureMode turnMode = ESteeringTureMode.ModVelSeparated;

	[Name("朝向转向角速度(度每秒)", 0)]
	public BBParameter<float> angularVelocity = 0f;

	[Name("移动方向插值变化率", 0)]
	public BBParameter<float> dirChangeSlerpTime = 0f;

	public ECornerTurMode cornerturnMode = ECornerTurMode.SpeedDown;

	[Name("过度转向角度", 0)]
	public BBParameter<float> cornerturnAngle = 90f;

	[Name("过弯目标速度(正常速度百分比)", 0)]
	[ShowIf("cornerturnMode", 1, false)]
	public BBParameter<float> cornerturnMaxSpeedRatio = 0.6f;

	[Name("无论寻路成不成功都强制执行成功", 0)]
	public bool isForceSuccess;

	[Name("根据速度自动调整抵达目标的阈值", 0)]
	public bool isAutoChangePrecision;

	[Name("开启精确到目的点功能", 0)]
	public BBParameter<bool> precisePosCorrectionEnabled = false;

	[Name("精确到点修正距离", 0)]
	[Tooltip("到点距离与预计到点时间其中之一符合要求时开始触发修正，修正时长取用距离估算时间与修正时长间的较小值")]
	[ShowIf("maybePrecisePosCorrectionEnabled", 1, false)]
	public float precisePosCorrectionDistance = 1.4f;

	[Name("精确到点修正时长", 0)]
	[Tooltip("到点距离与预计到点时间其中之一符合要求时开始触发修正，修正时长取距离估算时间与修正时长间的较小值")]
	[ShowIf("maybePrecisePosCorrectionEnabled", 1, false)]
	public float precisePosCorrectionDuration = 1.5f;

	[Name("精确到点修正插值曲线", 0)]
	[Tooltip("正常移动计算的速度与精确到点所需速度的插值比例随修正时间进度变化的曲线")]
	[ShowIf("maybePrecisePosCorrectionEnabled", 1, false)]
	public AnimationCurve precisePosCorrectionCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Name("Out: 是否移动中", 0)]
	public BBParameter<bool> isMoving = false;

	private bool m_findingPath;

	protected DoMoveHandler m_moveHandler;

	protected MovePostPipeline m_movePostPipeline;

	private Action _updateAction;

	private bool m_IsWaitingSpeedZero;

	private bool m_IsSteeringSuccess;

	protected int m_MoveHandlerID;

	protected bool m_AutoFinish = true;

	protected override EStartStatus OnStart()
	{
		if (unitId != 0)
		{
			return OnUnitStart();
		}
		isMoving.value = true;
		m_IsWaitingSpeedZero = false;
		m_IsSteeringSuccess = false;
		Vector3 vector = (m_LastTargetPos = targetPosition.value);
		entity.GetEntity<AliveEntity>().MarkManualSystemDirty<DoMoveSystem>(resetTime: true);
		DoMoveSystem.PostPipelineType ppType = ((entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air) ? DoMoveSystem.PostPipelineType.Air : DoMoveSystem.PostPipelineType.World);
		m_moveHandler = entity.GetEntity<AliveEntity>().DoMoveToWorldPoint(vector, isCloseRVO: false, null, ppType);
		m_moveHandler.WithHandlerAutoFinish(autoFinish: false);
		m_moveHandler.WithAutoFinish(autoFinish: true);
		m_moveHandler.WithSpeedAcceleration(speedAcceleration.value);
		m_moveHandler.WithAngularVelocity(angularVelocity.value);
		m_moveHandler.WithDirChangeSlerpTime(dirChangeSlerpTime.value);
		m_moveHandler.SetPipelineParam("steeringTureMode", turnMode);
		m_moveHandler.SetPipelineParam("conerTurnMode", cornerturnMode);
		m_moveHandler.SetPipelineParam("conerTurnAngle", cornerturnAngle.value);
		cornerturnMaxSpeedRatio.value = Mathf.Clamp(cornerturnMaxSpeedRatio.value, 0f, 1f);
		m_moveHandler.SetPipelineParam("cornerturnMaxSpeedRatio", cornerturnMaxSpeedRatio.value);
		if (precisePosCorrectionEnabled.value)
		{
			m_movePostPipeline = m_moveHandler.GetPostPipeline();
			if (m_movePostPipeline != null)
			{
				m_movePostPipeline.requirePreciseDestination = true;
				m_movePostPipeline.SetPipeLineParam("precisePosCorrectionTarget", vector);
				m_movePostPipeline.SetPipeLineParam("precisePosCorrectionDistance", precisePosCorrectionDistance);
				m_movePostPipeline.SetPipeLineParam("precisePosCorrectionDuration", precisePosCorrectionDuration);
				m_movePostPipeline.SetPipeLineParam("precisePosCorrectionCurve", precisePosCorrectionCurve);
			}
		}
		if (m_moveHandler.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior)
		{
			worldPathMoveBehavior.IsAvoidGround = !isGroundOnly.value && isWaterSurfaceOnly.value;
			worldPathMoveBehavior.IsAvoidWaterSurface = isGroundOnly.value && !isWaterSurfaceOnly.value;
			worldPathMoveBehavior.NearWaypointThresh = precision.value;
			worldPathMoveBehavior.FindPathInternalTime = findPathInterval.value * 1000f;
			worldPathMoveBehavior.StuckMaxTime = stuckMaxTime;
			worldPathMoveBehavior.AutoChangeThreshold = isAutoChangePrecision;
			worldPathMoveBehavior.SetWorldMoveSpeed(moveSpeedType.value, moveSpeed.value);
		}
		_updateAction = UpdateMonsterMove;
		return EStartStatus.Running;
	}

	protected override bool OnPlay()
	{
		if (unitId != 0)
		{
			return OnUnitPlay();
		}
		if (_updateAction == null)
		{
			OnEndPlay(isForceSuccess || m_IsSteeringSuccess);
			return true;
		}
		if (ShouldCheckPreciseCorrection())
		{
			if (!CheckPreciseCorrection())
			{
				_updateAction();
			}
		}
		else if (m_IsWaitingSpeedZero)
		{
			CheckSpeedZero();
		}
		else
		{
			_updateAction();
		}
		return true;
	}

	protected void UpdateMonsterMove()
	{
		if (m_IsWaitingSpeedZero)
		{
			return;
		}
		if (!m_moveHandler.IsValid || m_moveHandler.IsFinish())
		{
			if (m_moveHandler.IsValid && m_moveHandler.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior)
			{
				if (worldPathMoveBehavior.FindPathState == WorldPathMoveBehavior.EFindPathState.Fail)
				{
					OnSteeringFail();
				}
				else
				{
					AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
					Vector3 vector = aliveEntity.data.GetPosition() - m_LastTargetPos;
					vector.y = 0f;
					CapsuleCollider capsuleCollider = aliveEntity.characterMovement.collider as CapsuleCollider;
					float num = precision.value;
					if ((bool)capsuleCollider)
					{
						Vector3 center = capsuleCollider.center;
						center.y = 0f;
						num += center.magnitude + capsuleCollider.radius + 0.5f;
					}
					if (vector.sqrMagnitude > num * num)
					{
						_ = $"到达寻路点但未达目标点。EntityId: {entity.entity.data.entityId}，原目标点: {m_LastTargetPos}，判定半径: {num}，寻路终点：{worldPathMoveBehavior.FinalWayPoint}，寻路到达阈值：{worldPathMoveBehavior.Threshold}，当前位置：{entity.entity.data.GetPosition()}";
						OnSteeringFail();
					}
					else
					{
						OnSteeringSuccess();
					}
				}
			}
			else
			{
				OnSteeringSuccess();
			}
			TryEndAction(forceStopReachPrecision);
		}
		else if (limitTime > 0f && elapsedTime > limitTime)
		{
			m_moveHandler.Kill();
			OnSteeringFail();
			TryEndAction();
		}
		else if (m_moveHandler.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior2 && worldPathMoveBehavior2.IsInStuck())
		{
			EventAdapter<EGraphEvent>.instance.Dispatch(EGraphEvent.OnMoveFailStuck, VarList.Get() < entity.GetEntity<AliveEntity>().data.entityId);
			m_moveHandler.Kill();
			OnSteeringFail();
			TryEndAction();
		}
	}

	protected void TryEndAction(bool isForceStop = false)
	{
		m_IsWaitingSpeedZero = true;
		if (ShouldCheckPreciseCorrection())
		{
			CheckPreciseCorrection();
			return;
		}
		m_moveHandler?.Kill();
		m_moveHandler = null;
		CheckSpeedZero(isForceStop);
	}

	private bool ShouldCheckPreciseCorrection()
	{
		if (precisePosCorrectionEnabled.value)
		{
			return m_movePostPipeline != null;
		}
		return false;
	}

	private bool CheckPreciseCorrection()
	{
		if (m_movePostPipeline.precisePosCorrectionState == MovePostPipeline.EPrecisePosCorrectionState.Finished)
		{
			OnEndPlay();
			return true;
		}
		return false;
	}

	private void CheckSpeedZero(bool isForceStop = false)
	{
		if (entity.GetEntity<AliveEntity>().data.moveProperty.CurMoveSpeed < 0.01f)
		{
			OnEndPlay(isForceSuccess || m_IsSteeringSuccess);
		}
		else if (isForceStop)
		{
			entity.GetEntity<AliveEntity>().data.moveProperty.SetCurMoveSpeed(0);
		}
	}

	protected override void OnEnd(bool interrupted)
	{
		if (unitId != 0)
		{
			OnUnitEnd(interrupted);
			return;
		}
		isMoving.value = false;
		m_moveHandler?.Kill();
		m_moveHandler = null;
		m_movePostPipeline?.ResetPreciseCorrection();
		m_movePostPipeline = null;
		_updateAction = null;
		m_IsSteeringSuccess = false;
		m_IsWaitingSpeedZero = false;
	}

	private void OnSteeringSuccess()
	{
		m_IsSteeringSuccess = true;
	}

	private void OnSteeringFail()
	{
		m_IsSteeringSuccess = false;
		if (stuckProcess == EStuckProcess.TransferImmediately)
		{
			Vector3 nearest;
			if (entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air)
			{
				entity.GetEntity<AliveEntity>().SetWorldPosition(m_LastTargetPos);
			}
			else if (NavmeshHelper.SamplePosition(m_LastTargetPos, out nearest, 2f))
			{
				entity.GetEntity<AliveEntity>().SafeSetPosition(nearest);
			}
			precisePosCorrectionEnabled.value = false;
			m_movePostPipeline?.ResetPreciseCorrection();
		}
	}

	protected EStartStatus OnUnitStart()
	{
		m_IsWaitingSpeedZero = false;
		m_IsSteeringSuccess = false;
		InitUnitMoveHandlerAndPostPipeline();
		return EStartStatus.Running;
	}

	protected bool OnUnitPlay()
	{
		if (precisePosCorrectionEnabled.value)
		{
			if (!CheckUnitPreciseCorrection())
			{
				CheckUnitMove();
				if (m_MoveHandlerID > 0)
				{
					UpdateUnitMoving();
				}
			}
		}
		else if (m_IsWaitingSpeedZero)
		{
			CheckUnitSpeedZero();
		}
		else
		{
			CheckUnitMove();
			if (m_MoveHandlerID > 0)
			{
				UpdateUnitMoving();
			}
		}
		return true;
	}

	protected virtual void InitUnitMoveHandlerAndPostPipeline()
	{
		Vector3 vector = (m_LastTargetPos = targetPosition.value);
		UnitMoveComponent component = AzurWorld.worldUnitMgr.GetWorldUnit(unitId).GetComponent<UnitMoveComponent>();
		m_MoveHandlerID = component.MoveToPoint(vector, moveSpeedType.value, moveSpeed.value, precision.value, stuckMaxTime);
		if (precisePosCorrectionEnabled.value)
		{
			component.ActivatePrecisePosCorrection(vector, precisePosCorrectionDistance, precisePosCorrectionDuration, precisePosCorrectionCurve);
		}
		else
		{
			component.ResetPrecisePosCorrection();
		}
	}

	protected virtual void UpdateUnitMoving()
	{
	}

	protected void CheckUnitMove()
	{
		if (m_IsWaitingSpeedZero)
		{
			return;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
		UnitMoveComponent component = worldUnit.GetComponent<UnitMoveComponent>();
		if (component.CheckMoveEnd(m_MoveHandlerID))
		{
			bool flag = false;
			UnitPathMoveBehaviour moveBehaviour = component.GetMoveBehaviour<UnitPathMoveBehaviour>(m_MoveHandlerID);
			if (moveBehaviour != null && moveBehaviour.FindPathState == WorldPathMoveBehavior.EFindPathState.Fail)
			{
				flag = true;
				OnUnitSteeringFail();
				TryEndUnitAction();
			}
			else if (moveBehaviour != null)
			{
				Vector3 vector = worldUnit.GetCurrentPos() - m_LastTargetPos;
				vector.y = 0f;
				float num = precision.value + 0.5f;
				if (vector.sqrMagnitude > num * num)
				{
					flag = true;
					OnUnitSteeringFail();
					TryEndUnitAction();
				}
			}
			if (!flag && m_AutoFinish)
			{
				OnUnitSteeringSuccess();
				TryEndUnitAction();
			}
		}
		else if (limitTime > 0f && elapsedTime > limitTime)
		{
			OnUnitSteeringFail();
			TryEndUnitAction();
		}
		else if (component.CheckInStuckByID(m_MoveHandlerID))
		{
			OnUnitSteeringFail();
			TryEndUnitAction();
		}
	}

	protected void TryEndUnitAction()
	{
		m_IsWaitingSpeedZero = true;
		if (precisePosCorrectionEnabled.value)
		{
			CheckUnitPreciseCorrection();
			return;
		}
		AzurWorld.worldUnitMgr.GetWorldUnit(unitId).GetComponent<UnitMoveComponent>().StopMoveByID(m_MoveHandlerID);
		m_MoveHandlerID = 0;
		CheckUnitSpeedZero();
	}

	private bool CheckUnitPreciseCorrection()
	{
		if (AzurWorld.worldUnitMgr.GetWorldUnit(unitId).GetComponent<UnitMoveComponent>().GetPrecisePosCorrectionState() == BaseMovePostPipeline.EPrecisePosCorrectionState.Finished)
		{
			OnEndPlay();
			return true;
		}
		return false;
	}

	private void CheckUnitSpeedZero()
	{
		if (AzurWorld.worldUnitMgr.GetWorldUnit(unitId).GetComponent<UnitMoveComponent>().GetCurrentSpeed() < 0.01f)
		{
			OnEndPlay(isForceSuccess || m_IsSteeringSuccess);
		}
	}

	protected void OnUnitEnd(bool interrupted)
	{
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
		if (worldUnit != null)
		{
			UnitMoveComponent component = worldUnit.GetComponent<UnitMoveComponent>();
			component.StopMoveByID(m_MoveHandlerID);
			component.ResetPrecisePosCorrection();
		}
		m_MoveHandlerID = 0;
		m_IsSteeringSuccess = false;
		m_IsWaitingSpeedZero = false;
	}

	protected void OnUnitSteeringSuccess()
	{
		m_IsSteeringSuccess = true;
	}

	protected void OnUnitSteeringFail()
	{
		m_IsSteeringSuccess = false;
		if (stuckProcess == EStuckProcess.TransferImmediately)
		{
			WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
			if (NavmeshHelper.SamplePosition(m_LastTargetPos, out var nearest, 2f))
			{
				worldUnit?.SetCurrentPos(nearest);
			}
			precisePosCorrectionEnabled.value = false;
			(worldUnit?.GetComponent<UnitMoveComponent>())?.ResetPrecisePosCorrection();
		}
	}
}
