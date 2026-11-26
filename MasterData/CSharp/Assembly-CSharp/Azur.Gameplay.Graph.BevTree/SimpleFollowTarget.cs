using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("跟随移动目标(关卡临时版)", 0)]
[Description("简易版")]
public class SimpleFollowTarget : EntityUpdateBaseAction
{
	[Name("跟随目标Entity", 0)]
	public BBParameter<EntityWrap> targetEntity;

	[Name("移动速度类型", 0)]
	public BBParameter<EWorldMoveSpeedType> moveSpeedType = EWorldMoveSpeedType.Walk;

	[Name("移动速度", 0)]
	public BBParameter<float> moveSpeed;

	[Name("检测到达目标点的阈值", 0)]
	public float precision = 1f;

	[Name("每隔多久重新寻路", 0)]
	public float findPathInterval = 0.5f;

	private DoMoveHandler m_moveHandler;

	protected override EStartStatus OnStart()
	{
		if (targetEntity.value.entity == null || targetEntity.value.entity.entity.transform == null)
		{
			return EStartStatus.Failure;
		}
		Vector3 position = targetEntity.value.entity.entity.transform.position;
		bool flag = false;
		if (entity.entity is MonsterEntity monsterEntity)
		{
			flag = true;
			if (monsterEntity.data.animator.GetCurrentStateName(0) != "Idle")
			{
				monsterEntity.data.animator.CrossFade("Idle");
			}
		}
		bool flag2 = false;
		if (entity.entity is NpcEntity npcEntity)
		{
			flag2 = true;
			if (npcEntity.data.animator.GetCurrentStateName(0) != "Idle")
			{
				npcEntity.data.animator.CrossFade("Idle");
			}
		}
		if (!flag && !flag2)
		{
			return EStartStatus.Failure;
		}
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		aliveEntity.MarkManualSystemDirty<DoMoveSystem>(resetTime: true);
		m_moveHandler = aliveEntity.DoMoveToWorldPoint(position);
		m_moveHandler.WithAutoFinish(autoFinish: false);
		m_moveHandler.WithAngularVelocity(0f);
		m_moveHandler.WithDirChangeSlerpTime(0f);
		if (m_moveHandler.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior)
		{
			worldPathMoveBehavior.NearWaypointThresh = precision;
			worldPathMoveBehavior.FindPathInternalTime = findPathInterval * 1000f;
			worldPathMoveBehavior.SetWorldMoveSpeed(moveSpeedType.GetValue(), moveSpeed.GetValue());
		}
		return EStartStatus.Running;
	}

	protected override bool OnPlay()
	{
		if (targetEntity.value.entity == null || targetEntity.value.entity.entity.transform == null)
		{
			OnEndPlay();
			return true;
		}
		Vector3 position = targetEntity.value.entity.entity.transform.position;
		if (m_moveHandler == null)
		{
			OnEndPlay();
			return true;
		}
		if (m_moveHandler.IsValid)
		{
			if (Vector3.Distance(entity.GetEntity<AliveEntity>().transform.position, position) > precision)
			{
				if (m_moveHandler.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior)
				{
					worldPathMoveBehavior.Destination = position;
					worldPathMoveBehavior.TriggerFindPath();
				}
			}
			else
			{
				OnEndPlay();
			}
		}
		else
		{
			OnEndPlay();
		}
		return true;
	}

	protected override void OnEnd(bool interrupted)
	{
		m_moveHandler?.Kill();
		m_moveHandler = null;
	}
}
