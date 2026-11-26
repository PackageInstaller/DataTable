using Azur.Gameplay.Units.World;
using Azur.Gameplay.Units.World.UnitMove;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.AITree;

[Name("指定路径移动", 0)]
[Description("按照路径进行移动，使用NewNavMeshAgent进行移动")]
public class PathMove : MoveActionBase
{
	public enum EStuckPathProcess
	{
		[Name("往回寻找（默认，沿用原行为）", 0)]
		ContinuePath,
		[Name("继续尝试前往当前目标点", 0)]
		RetryCurrentTarget
	}

	public PatrolPathData pathData = new PatrolPathData();

	[Name("提前检测下一个目标点的阈值", 0)]
	[Tooltip("当距离当前节点一定距离内时，提前计算到达下一个的路径，以使移动平滑")]
	public BBParameter<float> checkDistance = 2f;

	[Name("巡逻卡住后的路径策略", 0)]
	[Tooltip("0：沿用原行为，结束当前移动，重入时推进路径（往返巡逻可能提前折返）；1：保持当前目标点和往返方向，重新寻路并继续尝试")]
	public BBParameter<EStuckPathProcess> stuckPathProcess = EStuckPathProcess.ContinuePath;

	[BlackboardOnly]
	[Name("已经抵达的节点索引", 0)]
	public BBParameter<int> pathPosReach;

	private float m_FinishedPathWaitStartTime = -1f;

	protected override void OnReset()
	{
		base.OnReset();
		m_FinishedPathWaitStartTime = -1f;
	}

	protected override void OnPause()
	{
		base.OnPause();
		m_FinishedPathWaitStartTime = -1f;
	}

	protected override void OnResume()
	{
		base.OnResume();
		m_FinishedPathWaitStartTime = -1f;
	}

	private bool ShouldRetryFinishedPath(bool isFinished)
	{
		if (!isFinished)
		{
			m_FinishedPathWaitStartTime = -1f;
			return false;
		}
		if (m_FinishedPathWaitStartTime < 0f)
		{
			m_FinishedPathWaitStartTime = elapsedTime;
		}
		float num = ((stuckMaxTime > 0f) ? stuckMaxTime : 1f);
		return elapsedTime - m_FinishedPathWaitStartTime >= num;
	}

	protected override DoMoveHandler CreateMoveHandler()
	{
		m_AutoFinish = false;
		if (pathData.NextNode())
		{
			Vector3 value = pathData.patrolPosition.value;
			return entity.GetEntity<AliveEntity>().DoMoveToWorldPoint(value, isCloseRVO: false, null, GetPostPipelineType());
		}
		return null;
	}

	protected override Vector3 GetCurrentTargetPosition()
	{
		return pathData.patrolPosition.value;
	}

	protected override bool TryHandleMoveStuck()
	{
		if (stuckPathProcess.value != EStuckPathProcess.RetryCurrentTarget)
		{
			return false;
		}
		RetryCurrentTarget("移动卡住");
		return true;
	}

	private void RetryCurrentTarget(string reason)
	{
		m_FinishedPathWaitStartTime = -1f;
		m_moveHandler.Kill();
		m_moveHandler = entity.GetEntity<AliveEntity>().DoMoveToWorldPoint(GetCurrentTargetPosition(), isCloseRVO: false, null, GetPostPipelineType());
		InitMoveHandlerParams();
	}

	protected override void UpdateMoving()
	{
		base.UpdateMoving();
		Vector3 currentTargetPosition = GetCurrentTargetPosition();
		float num = checkDistance.value * checkDistance.value;
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		float num2 = 0f;
		num2 = ((aliveEntity.data.controlProperty.currentMoveType != ControlProperty.EMoveType.Air) ? Vector2.SqrMagnitude((entity.GetEntity<AliveEntity>().transform.position - currentTargetPosition).ToVector2XZ()) : Vector3.SqrMagnitude(entity.GetEntity<AliveEntity>().transform.position - currentTargetPosition));
		if (num2 <= num)
		{
			m_FinishedPathWaitStartTime = -1f;
			pathPosReach.value = pathData.pathPosNo.value;
			if (pathData.NextNode())
			{
				if (m_moveHandler.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior)
				{
					worldPathMoveBehavior.Destination = GetCurrentTargetPosition();
					worldPathMoveBehavior.TriggerFindPath();
				}
			}
			else
			{
				TryEndAction();
			}
		}
		else if (ShouldRetryFinishedPath(stuckPathProcess.value == EStuckPathProcess.RetryCurrentTarget && m_moveHandler.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior { Enabled: not false, FindPathState: WorldPathMoveBehavior.EFindPathState.Success } worldPathMoveBehavior2 && worldPathMoveBehavior2.IsRealFinished()))
		{
			RetryCurrentTarget("路径已结束但未到巡逻目标");
		}
	}

	protected override bool TryHandleUnitMoveStuck()
	{
		if (stuckPathProcess.value != EStuckPathProcess.RetryCurrentTarget)
		{
			return false;
		}
		RetryUnitCurrentTarget("移动卡住");
		return true;
	}

	private void RetryUnitCurrentTarget(string reason)
	{
		m_FinishedPathWaitStartTime = -1f;
		base.InitUnitMoveHandlerAndPostPipeline();
	}

	protected override void InitUnitMoveHandlerAndPostPipeline()
	{
		m_AutoFinish = false;
		if (pathData.NextNode())
		{
			base.InitUnitMoveHandlerAndPostPipeline();
		}
	}

	protected override void UpdateUnitMoving()
	{
		base.UpdateUnitMoving();
		Vector3 currentTargetPosition = GetCurrentTargetPosition();
		float num = checkDistance.value * checkDistance.value;
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
		UnitMoveComponent component = worldUnit.GetComponent<UnitMoveComponent>();
		if (component == null)
		{
			return;
		}
		if (Vector2.SqrMagnitude((worldUnit.GetCurrentPos() - currentTargetPosition).ToVector2XZ()) <= num)
		{
			m_FinishedPathWaitStartTime = -1f;
			pathPosReach.value = pathData.pathPosNo.value;
			if (pathData.NextNode())
			{
				UnitPathMoveBehaviour moveBehaviour = component.GetMoveBehaviour<UnitPathMoveBehaviour>(m_MoveHandlerID);
				if (moveBehaviour != null)
				{
					moveBehaviour.Destination = GetCurrentTargetPosition();
					moveBehaviour.TriggerFindPath();
				}
			}
			else
			{
				TryEndUnitAction();
			}
			return;
		}
		int isFinished;
		if (stuckPathProcess.value == EStuckPathProcess.RetryCurrentTarget && component.CheckMoveEnd(m_MoveHandlerID))
		{
			UnitPathMoveBehaviour moveBehaviour2 = component.GetMoveBehaviour<UnitPathMoveBehaviour>(m_MoveHandlerID);
			if (moveBehaviour2 != null && moveBehaviour2.FindPathState == WorldPathMoveBehavior.EFindPathState.Success)
			{
				isFinished = (moveBehaviour2.IsFinished() ? 1 : 0);
				goto IL_00fe;
			}
		}
		isFinished = 0;
		goto IL_00fe;
		IL_00fe:
		if (ShouldRetryFinishedPath((byte)isFinished != 0))
		{
			RetryUnitCurrentTarget("路径已结束但未到巡逻目标");
		}
	}
}
