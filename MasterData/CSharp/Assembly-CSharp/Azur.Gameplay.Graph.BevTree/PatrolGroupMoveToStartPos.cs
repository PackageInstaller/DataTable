using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("巡逻组聚集到起点", 0)]
[Description("巡逻组聚集到起点")]
public class PatrolGroupMoveToStartPos : PatrolUpdateBaseAction
{
	[Name("目标坐标", 0)]
	[BlackboardOnly]
	public BBParameter<Vector3> targetPosition;

	[Name("移动速度类型", 0)]
	public BBParameter<EWorldMoveSpeedType> moveSpeedType = EWorldMoveSpeedType.Walk;

	[Name("移动速度", 0)]
	public BBParameter<float> moveSpeed;

	[Name("检测到达目标点的阈值", 0)]
	public float precision = 0.7f;

	[Tooltip("如果卡住(移动距离不超过1)超过此时间，自动结束")]
	[Name("最大卡住时间", 0)]
	public float stuckMaxTime = 5f;

	[Name("目标距离", 0)]
	public BBParameter<float> targetDistance;

	private MonsterEntity m_moveEntity;

	private DoMoveHandler m_moveHandler;

	protected override EStartStatus OnStart()
	{
		m_moveEntity = null;
		if (entity.entity is MonsterEntity monsterEntity && monsterEntity != null)
		{
			m_moveEntity = monsterEntity;
			GroupMoveManager.RegisterOnGroupOtherMonsterReady(m_moveEntity, OnGroupOtherMonsterReady);
			float num = monsterEntity.transform.position.x - targetPosition.value.x;
			float num2 = monsterEntity.transform.position.z - targetPosition.value.z;
			if ((double)(num * num + num2 * num2) < 0.01)
			{
				return EStartStatus.Failure;
			}
			m_moveEntity.data.animator.CrossFade("Idle");
			DoStartMove();
			return EStartStatus.Running;
		}
		MJLog.LogError("MonsterEntity is null");
		return EStartStatus.Failure;
	}

	private void DoStartMove()
	{
		m_moveHandler = entity.GetEntity<AliveEntity>().DoMoveToWorldPoint(targetPosition.value);
		m_moveHandler.WithAutoFinish(autoFinish: true);
		m_moveHandler.WithAngularVelocity(0f);
		m_moveHandler.WithDirChangeSlerpTime(0f);
		if (m_moveHandler.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior)
		{
			worldPathMoveBehavior.NearWaypointThresh = precision;
			worldPathMoveBehavior.FindPathInternalTime = 3000f;
			worldPathMoveBehavior.StuckMaxTime = stuckMaxTime;
			worldPathMoveBehavior.SetWorldMoveSpeed(moveSpeedType.GetValue(), moveSpeed.GetValue());
		}
	}

	private void OnGroupOtherMonsterReady(Vector3 lastPosition)
	{
		targetPosition.value = lastPosition;
		m_moveHandler?.Kill();
		DoStartMove();
	}

	protected override bool OnPlay()
	{
		if (m_moveEntity != null)
		{
			if (!m_moveHandler.IsValid)
			{
				OnEndPlay();
			}
			else
			{
				if (m_moveHandler.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior && worldPathMoveBehavior.IsInStuck())
				{
					EventAdapter<EGraphEvent>.instance.Dispatch(EGraphEvent.OnMoveFailStuck, VarList.Get() < entity.GetEntity<AliveEntity>().data.entityId);
					m_moveHandler.Kill();
					return false;
				}
				float num = m_moveEntity.transform.position.x - targetPosition.value.x;
				float num2 = m_moveEntity.transform.position.z - targetPosition.value.z;
				if (num * num + num2 * num2 <= targetDistance.value * targetDistance.value)
				{
					OnEndPlay();
				}
			}
			return true;
		}
		return false;
	}

	protected override void OnStop()
	{
		m_moveHandler?.Kill();
		m_moveHandler = null;
		if (m_moveEntity != null)
		{
			GroupMoveManager.UnRegisterOnGroupOtherMonsterReady(m_moveEntity, OnGroupOtherMonsterReady);
			GroupMoveManager.OnGroupMoveReady(m_moveEntity.BindHandle);
			m_moveEntity = null;
		}
	}
}
