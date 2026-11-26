using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/移动")]
[Description("朝周围任意方向移动,且时刻保持即将面朝玩家")]
[Name("4足Engage移动", 0)]
public class EngageMove4 : ActionTask
{
	public enum DirectionType
	{
		Left,
		Right,
		Forward,
		Back
	}

	public enum EngageType
	{
		Direction,
		Vector
	}

	public EngageType engageType;

	[Name("方向", 0)]
	[ShowIf("engageType", 1, false)]
	public BBParameter<Vector3> direction;

	[Name("注视目标", 0)]
	public BBParameter<EntityWrap> lookAtEntity;

	[Name("方向", 0)]
	[ShowIf("engageType", 0, false)]
	public BBParameter<DirectionType> directionType = DirectionType.Right;

	[Name("时间", 0)]
	[Tooltip("大于0时，会在指定时间后停止移动")]
	public BBParameter<float> duration = -1f;

	[Name("朝向转向角速度(度每秒)", 0)]
	public BBParameter<float> angularVelocity = 180f;

	[Name("移动方向插值变化率", 0)]
	public BBParameter<float> dirChangeSlerpTime = 180f;

	[Name("是否避让", 0)]
	public bool IsHeatMapAvoid;

	[Name("是否启用RootMotion移动", 0)]
	public bool IsRootMotionMove;

	private DoMoveHandler m_moveHandler;

	private Vector3 m_dir;

	private bool GoLeft;

	private EngageBehavior4 m_behavior;

	private readonly Action onKillMoveHandler;

	private float m_timer;

	public EngageMove4()
	{
		onKillMoveHandler = OnKillMoveHandler;
	}

	private void OnKillMoveHandler()
	{
		m_moveHandler = null;
		m_behavior = null;
	}

	protected override void OnExecute()
	{
		m_moveHandler = entity.GetEntity<AliveEntity>().DoMoveEngage(EngageMove.MoveType.Entity, GetPosition(), lookAtEntity.value.entity, null, DoMoveSystem.PostPipelineType.Warship, IsHeatMapAvoid);
		if (duration.value >= 0f)
		{
			m_timer = TimeManager.globalTime;
		}
		m_moveHandler.WithAutoFinish(autoFinish: false);
		m_moveHandler.onKillCB.Add(onKillMoveHandler);
		m_behavior = m_moveHandler.GetSteeringBehavior<EngageBehavior4>() as EngageBehavior4;
		if (m_behavior != null)
		{
			m_behavior.IsRootMotionMove = IsRootMotionMove;
			m_moveHandler.WithAngularVelocity(angularVelocity.value);
			m_moveHandler.WithDirChangeSlerpTime(dirChangeSlerpTime.value);
		}
	}

	protected override void OnUpdate()
	{
		if (m_moveHandler == null || !m_moveHandler.IsValid)
		{
			EndAction();
			return;
		}
		if (m_timer > 0f && TimeManager.globalTime - m_timer > duration.value)
		{
			m_timer = 0f;
			EndAction();
			return;
		}
		if (m_behavior.IsFinished())
		{
			EndAction();
			return;
		}
		if (entity.GetEntity<AliveEntity>().data.aiProperty.targetEntity != lookAtEntity.value.entity)
		{
			entity.GetEntity<AliveEntity>().data.aiProperty.SetTargetEntity(lookAtEntity.value.entity);
		}
		Vector3 position = GetPosition();
		if (m_behavior != null && (position - m_behavior.Destination).sqrMagnitude > 0.01f)
		{
			m_behavior.ChangeDestination(position);
		}
	}

	protected override void OnStop()
	{
		m_moveHandler?.Kill();
		entity.GetEntity<AliveEntity>().data.aiProperty.SetTargetEntity(null);
		m_timer = 0f;
	}

	private Vector3 GetPosition()
	{
		AliveEntity aliveEntity = lookAtEntity.value.entity?.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			Vector3 vector = aliveEntity.data.transform.position - entity.GetEntity<AliveEntity>().data.transform.position;
			vector.y = 0f;
			vector.Normalize();
			if (engageType == EngageType.Direction)
			{
				m_dir = Quaternion.AngleAxis(90f, Vector3.up) * vector;
				if (directionType.value == DirectionType.Left)
				{
					m_dir = -m_dir;
				}
				else if (directionType.value != DirectionType.Right)
				{
					if (directionType.value == DirectionType.Forward)
					{
						m_dir = vector;
					}
					else if (directionType.value == DirectionType.Back)
					{
						m_dir = -vector;
					}
				}
			}
			else if (engageType == EngageType.Vector)
			{
				m_dir = Quaternion.LookRotation(vector) * direction.value;
			}
			return entity.GetEntity<AliveEntity>().data.transform.position + m_dir;
		}
		return entity.GetEntity<AliveEntity>().data.transform.position;
	}
}
