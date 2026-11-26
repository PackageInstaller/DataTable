using Azur.Gameplay.Units.World;
using Azur.Gameplay.Units.World.UnitMove;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.World;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

public class UnitMoveActionBase : EntityUpdateBaseAction
{
	[Name("目标位置", 0)]
	public BBParameter<Vector3> targetPosition;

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

	[Name("无论寻路成不成功都强制执行成功", 0)]
	public bool isForceSuccess;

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

	private bool m_IsWaitingSpeedZero;

	protected int m_MoveHandlerID;

	protected Vector3 m_LastTargetPos;

	private bool m_IsSteeringSuccess;

	protected bool m_AutoFinish = true;

	protected override EStartStatus OnStart()
	{
		m_IsWaitingSpeedZero = false;
		m_IsSteeringSuccess = false;
		m_LastTargetPos = targetPosition.GetValue();
		InitMoveHandlerAndPostPipeline();
		return EStartStatus.Running;
	}

	protected override bool OnPlay()
	{
		if (precisePosCorrectionEnabled.GetValue())
		{
			if (!CheckPreciseCorrection())
			{
				CheckMove();
				if (m_MoveHandlerID > 0)
				{
					UpdateMoving();
				}
			}
		}
		else if (m_IsWaitingSpeedZero)
		{
			CheckSpeedZero();
		}
		else
		{
			CheckMove();
			if (m_MoveHandlerID > 0)
			{
				UpdateMoving();
			}
		}
		return true;
	}

	protected virtual void InitMoveHandlerAndPostPipeline()
	{
		Vector3 value = targetPosition.GetValue();
		UnitMoveComponent component = AzurWorld.worldUnitMgr.GetWorldUnit(unitId).GetComponent<UnitMoveComponent>();
		m_MoveHandlerID = component.MoveToPoint(value, moveSpeedType.GetValue(), moveSpeed.GetValue(), precision, stuckMaxTime);
		if (precisePosCorrectionEnabled.GetValue())
		{
			component.ActivatePrecisePosCorrection(value, precisePosCorrectionDistance, precisePosCorrectionDuration, precisePosCorrectionCurve);
		}
		else
		{
			component.ResetPrecisePosCorrection();
		}
	}

	protected virtual void UpdateMoving()
	{
	}

	protected void CheckMove()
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
				OnSteeringFail();
				TryEndAction();
			}
			else if (moveBehaviour != null)
			{
				Vector3 vector = worldUnit.GetCurrentPos() - m_LastTargetPos;
				vector.y = 0f;
				float num = precision + 0.5f;
				if (vector.sqrMagnitude > num * num)
				{
					flag = true;
					OnSteeringFail();
					TryEndAction();
				}
			}
			if (!flag && m_AutoFinish)
			{
				OnSteeringSuccess();
				TryEndAction();
			}
		}
		else if (limitTime > 0f && elapsedTime > limitTime)
		{
			OnSteeringFail();
			TryEndAction();
		}
		else if (component.CheckInStuckByID(m_MoveHandlerID))
		{
			OnSteeringFail();
			TryEndAction();
		}
	}

	protected void TryEndAction()
	{
		m_IsWaitingSpeedZero = true;
		if (precisePosCorrectionEnabled.GetValue())
		{
			CheckPreciseCorrection();
			return;
		}
		AzurWorld.worldUnitMgr.GetWorldUnit(unitId).GetComponent<UnitMoveComponent>().StopMoveByID(m_MoveHandlerID);
		m_MoveHandlerID = 0;
		CheckSpeedZero();
	}

	private bool CheckPreciseCorrection()
	{
		if (AzurWorld.worldUnitMgr.GetWorldUnit(unitId).GetComponent<UnitMoveComponent>().GetPrecisePosCorrectionState() == BaseMovePostPipeline.EPrecisePosCorrectionState.Finished)
		{
			OnEndPlay();
			return true;
		}
		return false;
	}

	private void CheckSpeedZero()
	{
		if (AzurWorld.worldUnitMgr.GetWorldUnit(unitId).GetComponent<UnitMoveComponent>().GetCurrentSpeed() < 0.01f)
		{
			OnEndPlay(isForceSuccess || m_IsSteeringSuccess);
		}
	}

	protected override void OnEnd(bool interrupted)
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

	protected void OnSteeringSuccess()
	{
		m_IsSteeringSuccess = true;
	}

	protected void OnSteeringFail()
	{
		m_IsSteeringSuccess = false;
		if (stuckProcess == EStuckProcess.TransferImmediately)
		{
			WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
			if (NavmeshHelper.SamplePosition(targetPosition.value, out var nearest, 2f))
			{
				worldUnit?.SetCurrentPos(nearest);
			}
			precisePosCorrectionEnabled.value = false;
			(worldUnit?.GetComponent<UnitMoveComponent>())?.ResetPrecisePosCorrection();
		}
	}
}
