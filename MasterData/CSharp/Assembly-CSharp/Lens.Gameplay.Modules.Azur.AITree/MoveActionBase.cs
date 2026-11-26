using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Graph.BevTree;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.Units.World.UnitMove;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.World;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.AITree;

public abstract class MoveActionBase : EntityUpdateBaseAction
{
	[Name("移动速度类型", 0)]
	public BBParameter<EWorldMoveSpeedType> moveSpeedType = EWorldMoveSpeedType.Walk;

	[Name("移动速度", 0)]
	public BBParameter<float> moveSpeed;

	[Name("检测到达目标点的阈值", 0)]
	public float precision = 0.7f;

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

	private bool m_findingPath;

	protected DoMoveHandler m_moveHandler;

	private bool m_IsWaitintSpeedZero;

	private bool m_IsSuccess;

	protected bool m_AutoFinish = true;

	private bool m_IsWaitingSpeedZero;

	protected int m_MoveHandlerID;

	private bool m_IsSteeringSuccess;

	protected override EStartStatus OnStart()
	{
		if (unitId != 0)
		{
			return OnUnitStart();
		}
		m_IsWaitintSpeedZero = false;
		m_IsSuccess = false;
		InitMoveHandler();
		return EStartStatus.Running;
	}

	protected void InitMoveHandler()
	{
		m_moveHandler = CreateMoveHandler();
		InitMoveHandlerParams();
	}

	protected abstract DoMoveHandler CreateMoveHandler();

	protected abstract Vector3 GetCurrentTargetPosition();

	protected void InitMoveHandlerParams()
	{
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
		if (m_moveHandler.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior)
		{
			worldPathMoveBehavior.NearWaypointThresh = precision;
			worldPathMoveBehavior.FindPathInternalTime = 3000f;
			worldPathMoveBehavior.StuckMaxTime = stuckMaxTime;
			worldPathMoveBehavior.AutoChangeThreshold = isAutoChangePrecision;
			worldPathMoveBehavior.SetWorldMoveSpeed(moveSpeedType.GetValue(), moveSpeed.GetValue());
		}
	}

	protected DoMoveSystem.PostPipelineType GetPostPipelineType()
	{
		if (entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType != ControlProperty.EMoveType.Air)
		{
			return DoMoveSystem.PostPipelineType.World;
		}
		return DoMoveSystem.PostPipelineType.Air;
	}

	protected override bool OnPlay()
	{
		if (unitId != 0)
		{
			return OnUnitPlay();
		}
		if (m_moveHandler == null)
		{
			EndAction();
			return false;
		}
		if (!m_moveHandler.IsValid)
		{
			TryEndAction();
			return false;
		}
		if (m_IsWaitintSpeedZero)
		{
			CheckSpeedZero();
		}
		else
		{
			CheckMove();
			if (m_moveHandler != null && m_moveHandler.IsValid)
			{
				UpdateMoving();
			}
		}
		return true;
	}

	protected virtual void UpdateMoving()
	{
	}

	protected void CheckMove()
	{
		if (m_moveHandler.IsFinish())
		{
			bool flag = false;
			if (m_moveHandler.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior { FindPathState: WorldPathMoveBehavior.EFindPathState.Fail })
			{
				flag = true;
				OnSteeringFail();
				TryEndAction(success: false);
			}
			if (!flag && m_AutoFinish)
			{
				TryEndAction();
			}
		}
		else if (limitTime > 0f && elapsedTime > limitTime)
		{
			m_moveHandler.Kill();
			OnSteeringFail();
			TryEndAction(success: false);
		}
		else if (m_moveHandler.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior2 && worldPathMoveBehavior2.IsInStuck())
		{
			EventAdapter<EGraphEvent>.instance.Dispatch(EGraphEvent.OnMoveFailStuck, VarList.Get() < entity.GetEntity<AliveEntity>().data.entityId);
			if (!TryHandleMoveStuck())
			{
				m_moveHandler.Kill();
				OnSteeringFail();
				TryEndAction(success: false);
			}
		}
	}

	protected virtual bool TryHandleMoveStuck()
	{
		return false;
	}

	protected virtual bool TryHandleUnitMoveStuck()
	{
		return false;
	}

	protected void TryEndAction(bool success = true)
	{
		m_moveHandler?.Kill();
		m_moveHandler = null;
		m_IsWaitintSpeedZero = true;
		m_IsSuccess = success;
		CheckSpeedZero();
	}

	private void CheckSpeedZero()
	{
		string currentStateName = entity.GetEntity<AliveEntity>().data.animator.GetCurrentStateName(0);
		if (currentStateName.StartsWith("Idle") || currentStateName == "Locomotion")
		{
			OnEndPlay(isForceSuccess || m_IsSuccess);
		}
	}

	protected override void OnEnd(bool interrupted)
	{
		if (unitId != 0)
		{
			OnUnitEnd(interrupted);
			return;
		}
		if (m_moveHandler != null)
		{
			m_moveHandler.Kill();
			m_moveHandler = null;
			entity.entity.Transmit(Lens.Gameplay.Modules.BigWorld.ETransmitType.ResetVelocity, null);
		}
		m_IsSuccess = false;
		m_IsWaitintSpeedZero = false;
	}

	private void OnSteeringFail()
	{
		if (stuckProcess == EStuckProcess.TransferImmediately)
		{
			Vector3 nearest;
			if (entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air)
			{
				entity.GetEntity<AliveEntity>().SetWorldPosition(GetCurrentTargetPosition());
			}
			else if (NavmeshHelper.SamplePosition(GetCurrentTargetPosition(), out nearest, 2f))
			{
				entity.GetEntity<AliveEntity>().SafeSetPosition(nearest);
			}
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
		if (m_IsWaitingSpeedZero)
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
		Vector3 currentTargetPosition = GetCurrentTargetPosition();
		UnitMoveComponent component = AzurWorld.worldUnitMgr.GetWorldUnit(unitId).GetComponent<UnitMoveComponent>();
		m_MoveHandlerID = component.MoveToPoint(currentTargetPosition, moveSpeedType.GetValue(), moveSpeed.GetValue(), precision, stuckMaxTime);
		component.ResetPrecisePosCorrection();
	}

	protected virtual void UpdateUnitMoving()
	{
	}

	protected void CheckUnitMove()
	{
		if (m_IsSteeringSuccess)
		{
			return;
		}
		UnitMoveComponent component = AzurWorld.worldUnitMgr.GetWorldUnit(unitId).GetComponent<UnitMoveComponent>();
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
		else if (component.CheckInStuckByID(m_MoveHandlerID) && !TryHandleUnitMoveStuck())
		{
			OnUnitSteeringFail();
			TryEndUnitAction();
		}
	}

	protected void TryEndUnitAction()
	{
		AzurWorld.worldUnitMgr.GetWorldUnit(unitId).GetComponent<UnitMoveComponent>().StopMoveByID(m_MoveHandlerID);
		m_MoveHandlerID = 0;
		m_IsWaitingSpeedZero = true;
		CheckUnitSpeedZero();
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
		if (stuckProcess == EStuckProcess.TransferImmediately && NavmeshHelper.SamplePosition(GetCurrentTargetPosition(), out var nearest, 2f))
		{
			AzurWorld.worldUnitMgr.GetWorldUnit(unitId)?.SetCurrentPos(nearest);
		}
	}
}
