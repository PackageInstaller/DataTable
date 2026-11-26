using System;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Category("World/Common")]
[Name("移动到指定对象", 0)]
[Description("简易版，使用NewNavMeshAgent进行移动")]
public class MoveToWorldMapObj : EntityUpdateBaseAction
{
	[Name("目标world_map_id", 0)]
	public BBParameter<int> tarId;

	[Name("移动动画", 0)]
	public BBParameter<string> moveAnim;

	[Name("移动速度", 0)]
	public BBParameter<float> moveSpeed;

	private EntityHandle m_targetEntity;

	private bool m_findingPath;

	private DoMoveHandler m_moveHandler;

	private Action _updateAction;

	protected override EStartStatus OnStart()
	{
		EntityHandle entityHandle = EntityManager.GetEntity(tarId.GetValue());
		if (entityHandle == null || entityHandle.entity == null)
		{
			return EStartStatus.Failure;
		}
		Vector3 position = entityHandle.entity.transform.position;
		if (entity.entity is NpcEntity npcEntity)
		{
			m_targetEntity = EntityManager.GetEntity(npcEntity.data.entityId);
			float value = moveSpeed.GetValue();
			string value2 = moveAnim.GetValue();
			m_findingPath = true;
			npcEntity.MoveToDestination(position, value2, value, OnMoveStart, null);
			_updateAction = UpdateNpcMove;
			return EStartStatus.Success;
		}
		if (entity.entity is MonsterEntity)
		{
			m_moveHandler = entity.GetEntity<AliveEntity>().DoMoveToPoint(position, isHeatMapAvoid: true, null);
			m_moveHandler.WithAutoFinish(autoFinish: true);
			m_moveHandler.WithAngularVelocity(0f);
			m_moveHandler.WithDirChangeSlerpTime(0f);
			if (m_moveHandler.GetSteeringBehavior<PathMoveBehavior>() is PathMoveBehavior pathMoveBehavior)
			{
				pathMoveBehavior.NearWaypointThresh = 0.7f;
				pathMoveBehavior.IsFindPath = true;
				pathMoveBehavior.FindPathInternalTime = 500f;
			}
			_updateAction = UpdateMonsterMove;
			return EStartStatus.Success;
		}
		return EStartStatus.Failure;
	}

	private void OnMoveStart()
	{
		m_findingPath = false;
	}

	protected override bool OnPlay()
	{
		if (_updateAction == null)
		{
			OnEndPlay();
			return true;
		}
		_updateAction();
		return true;
	}

	protected void UpdateNpcMove()
	{
		if (!m_findingPath && m_targetEntity.entity is NpcEntity npcEntity && !npcEntity.data.navMeshAgent.InPathing)
		{
			OnEndPlay();
		}
	}

	protected void UpdateMonsterMove()
	{
		if (!m_moveHandler.IsValid)
		{
			OnEndPlay();
		}
	}

	protected override void OnEnd(bool interrupted)
	{
		m_moveHandler?.Kill();
		_updateAction = null;
	}
}
