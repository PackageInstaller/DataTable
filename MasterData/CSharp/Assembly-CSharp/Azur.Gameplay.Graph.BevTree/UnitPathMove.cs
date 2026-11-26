using Azur.Gameplay.Units.World.UnitMove;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.AITree;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Category("Unit")]
[Name("Unit按路径移动", 0)]
[Description("Unit按路径进行移动")]
public class UnitPathMove : UnitMoveActionBase
{
	public PatrolPathData pathData = new PatrolPathData();

	[Name("提前检测下一个目标点的阈值", 0)]
	[Tooltip("当距离当前节点一定距离内时，提前计算到达下一个的路径，以使移动平滑")]
	public BBParameter<float> checkDistance = 2f;

	[BlackboardOnly]
	[Name("已经抵达的节点索引", 0)]
	public BBParameter<int> pathPosReach;

	protected override void InitMoveHandlerAndPostPipeline()
	{
		m_AutoFinish = false;
		if (pathData.NextNode())
		{
			Vector3 value = pathData.patrolPosition.value;
			UnitMoveComponent component = AzurWorld.worldUnitMgr.GetWorldUnit(unitId).GetComponent<UnitMoveComponent>();
			m_MoveHandlerID = component.MoveToPoint(value, moveSpeedType.GetValue(), moveSpeed.GetValue(), precision, stuckMaxTime);
		}
	}

	protected override void UpdateMoving()
	{
		Vector3 value = pathData.patrolPosition.value;
		float num = checkDistance.value * checkDistance.value;
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		float num2 = 0f;
		num2 = ((aliveEntity.data.controlProperty.currentMoveType != ControlProperty.EMoveType.Air) ? Vector2.SqrMagnitude((entity.GetEntity<AliveEntity>().transform.position - value).ToVector2XZ()) : Vector3.SqrMagnitude(entity.GetEntity<AliveEntity>().transform.position - value));
		if (!(num2 <= num))
		{
			return;
		}
		pathPosReach.value = pathData.pathPosNo.value;
		if (pathData.NextNode())
		{
			UnitPathMoveBehaviour moveBehaviour = AzurWorld.worldUnitMgr.GetWorldUnit(unitId).GetComponent<UnitMoveComponent>().GetMoveBehaviour<UnitPathMoveBehaviour>(m_MoveHandlerID);
			if (moveBehaviour != null)
			{
				moveBehaviour.Destination = pathData.patrolPosition.value;
				moveBehaviour.TriggerFindPath();
			}
		}
		else
		{
			OnSteeringSuccess();
			TryEndAction();
		}
	}
}
