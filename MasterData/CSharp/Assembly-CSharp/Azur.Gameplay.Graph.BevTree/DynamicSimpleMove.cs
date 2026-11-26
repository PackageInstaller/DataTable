using Azur.Gameplay.Units.World.UnitMove;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("动态移动到指定位置", 0)]
[Description("支持动态调整目标的SimpleMove版本")]
public class DynamicSimpleMove : SimpleMove
{
	[Name("重新寻路距离阈值", 0)]
	[Tooltip("当目标点移动超过此距离时，强制触发重新寻路")]
	public float repathThreshold = 0.5f;

	protected override EStartStatus OnStart()
	{
		return base.OnStart();
	}

	protected override bool OnPlay()
	{
		Vector3 value = targetPosition.value;
		if (Vector3.Distance(value, m_LastTargetPos) > repathThreshold)
		{
			UpdateHandlerTarget(value);
		}
		return base.OnPlay();
	}

	private void UpdateHandlerTarget(Vector3 newPos)
	{
		m_LastTargetPos = newPos;
		if (unitId != 0)
		{
			UpdateHanderTargetHelperForUnit(newPos);
		}
		else if (m_moveHandler != null && m_moveHandler.IsValid)
		{
			if (m_moveHandler.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior)
			{
				worldPathMoveBehavior.Destination = newPos;
				worldPathMoveBehavior.TriggerFindPath();
			}
			if (precisePosCorrectionEnabled.value && m_movePostPipeline != null)
			{
				m_movePostPipeline.SetPipeLineParam("precisePosCorrectionTarget", newPos);
			}
			m_moveHandler.SetPipelineParam("precisePosCorrectionTarget", newPos);
		}
	}

	private void UpdateHanderTargetHelperForUnit(Vector3 newPos)
	{
		if (m_MoveHandlerID == 0)
		{
			return;
		}
		UnitMoveComponent component = AzurWorld.worldUnitMgr.GetWorldUnit(unitId).GetComponent<UnitMoveComponent>();
		if (component != null)
		{
			UnitPathMoveBehaviour moveBehaviour = component.GetMoveBehaviour<UnitPathMoveBehaviour>(m_MoveHandlerID);
			if (moveBehaviour != null)
			{
				moveBehaviour.Destination = newPos;
				moveBehaviour.TriggerFindPath();
			}
			if (precisePosCorrectionEnabled.value)
			{
				component.ActivatePrecisePosCorrection(newPos, precisePosCorrectionDistance, precisePosCorrectionDuration, precisePosCorrectionCurve);
			}
			else
			{
				component.ResetPrecisePosCorrection();
			}
		}
	}
}
