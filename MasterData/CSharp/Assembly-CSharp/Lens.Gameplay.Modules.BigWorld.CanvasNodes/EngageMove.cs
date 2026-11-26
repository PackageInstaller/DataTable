using System;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/移动")]
[Description("朝周围任意方向移动,且时刻保持面朝玩家")]
[Name("Engage移动", 0)]
public class EngageMove : ActionTask
{
	public enum MoveType
	{
		[InspectorName("向指定方向")]
		Direction = 1,
		[InspectorName("向指定单位")]
		Entity = 2,
		[InspectorName("向指定坐标")]
		Position = 4
	}

	[Name("注视目标", 0)]
	public BBParameter<EntityWrap> lookAtEntity;

	[Name("移动类型", 0)]
	public MoveType moveType;

	[ShowIf("moveType", 1, false)]
	[Name("方向", 0)]
	public BBParameter<Vector3> direction;

	[ShowIf("moveType", 1, false)]
	[Name("时间", 0)]
	[Tooltip("大于0时，会在指定时间后停止移动")]
	public BBParameter<float> duration = -1f;

	[ShowIf("moveType", 2, false)]
	[Name("Entity", 0)]
	public BBParameter<EntityWrap> targetEntity;

	[ShowIf("moveType", 4, false)]
	[Name("坐标", 0)]
	public BBParameter<Vector3> targetPosition;

	[Name("朝向转向角速度(度每秒)", 0)]
	public BBParameter<float> angularVelocity = 1f;

	[Name("移动方向插值变化率", 0)]
	public BBParameter<float> dirChangeSlerpTime = 1f;

	[ShowIf("moveType", 6, true)]
	[Name("到达时停止", 0)]
	public bool autoFinish;

	[Name("是否避让", 0)]
	public bool IsHeatMapAvoid;

	[Name("是否启用RootMotion移动", 0)]
	public bool IsRootMotionMove;

	private DoMoveHandler m_moveHandler;

	private readonly Action onKillMoveHandler;

	private EngageBehavior m_engageBehavior;

	private LookAtTargetBehavior m_lookAtTargetBehavior;

	private float m_timer;

	private bool m_autoFinish;

	public EngageMove()
	{
		onKillMoveHandler = OnKillMoveHandler;
	}

	private void OnKillMoveHandler()
	{
		m_moveHandler = null;
		m_engageBehavior = null;
		m_lookAtTargetBehavior = null;
	}

	protected override void OnExecute()
	{
		switch (moveType)
		{
		case MoveType.Direction:
			m_moveHandler = entity.GetEntity<AliveEntity>().DoMoveEngage(moveType, GetDirection(), lookAtEntity.value.entity, null, DoMoveSystem.PostPipelineType.Tank, IsHeatMapAvoid);
			m_moveHandler.WithAngularVelocity(angularVelocity.value);
			m_moveHandler.WithDirChangeSlerpTime(dirChangeSlerpTime.value);
			m_moveHandler.onKillCB.Add(onKillMoveHandler);
			m_engageBehavior = m_moveHandler.GetSteeringBehavior<EngageBehavior>() as EngageBehavior;
			if (m_engageBehavior != null)
			{
				m_engageBehavior.IsRootMotionMove = IsRootMotionMove;
			}
			m_lookAtTargetBehavior = m_moveHandler.GetSteeringBehavior<LookAtTargetBehavior>() as LookAtTargetBehavior;
			if (duration.value >= 0f)
			{
				m_timer = TimeManager.globalTime;
			}
			m_moveHandler.WithAutoFinish(autoFinish: false);
			break;
		case MoveType.Entity:
		case MoveType.Position:
			m_moveHandler = entity.GetEntity<AliveEntity>().DoMoveEngage(moveType, GetPosition(), lookAtEntity.value.entity, targetEntity.value.entity, DoMoveSystem.PostPipelineType.Tank, IsHeatMapAvoid);
			m_moveHandler.WithAngularVelocity(angularVelocity.value);
			m_moveHandler.WithDirChangeSlerpTime(dirChangeSlerpTime.value);
			m_moveHandler.onKillCB.Add(onKillMoveHandler);
			m_engageBehavior = m_moveHandler.GetSteeringBehavior<EngageBehavior>() as EngageBehavior;
			if (m_engageBehavior != null)
			{
				m_engageBehavior.IsRootMotionMove = IsRootMotionMove;
			}
			m_lookAtTargetBehavior = m_moveHandler.GetSteeringBehavior<LookAtTargetBehavior>() as LookAtTargetBehavior;
			m_moveHandler.WithAutoFinish(autoFinish: false);
			m_autoFinish = autoFinish;
			break;
		default:
			Debug.LogError("EngageMove 没有选择移动类型");
			EndAction();
			break;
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
		if (m_autoFinish && m_engageBehavior.IsFinished())
		{
			EndAction();
			return;
		}
		if (entity.GetEntity<AliveEntity>().data.aiProperty.targetEntity != lookAtEntity.value.entity)
		{
			entity.GetEntity<AliveEntity>().data.aiProperty.SetTargetEntity(lookAtEntity.value.entity);
		}
		if (m_lookAtTargetBehavior != null)
		{
			m_lookAtTargetBehavior.targetEntityId = ((lookAtEntity.value.entity?.GetEntity<AliveEntity>() == null) ? (-1) : lookAtEntity.value.entity.GetEntity<AliveEntity>().data.entityId);
		}
		if (moveType == MoveType.Direction)
		{
			if (m_engageBehavior != null)
			{
				m_engageBehavior.Direction = GetDirection();
			}
		}
		else if (moveType == MoveType.Entity || moveType == MoveType.Position)
		{
			Vector3 position = GetPosition();
			if (m_engageBehavior != null && (position - m_engageBehavior.Destination).sqrMagnitude > 0.01f)
			{
				m_engageBehavior.ChangeDestination(position);
			}
		}
	}

	protected override void OnStop()
	{
		m_moveHandler?.Kill();
		entity.GetEntity<AliveEntity>().data.aiProperty.SetTargetEntity(null);
		m_timer = 0f;
		m_autoFinish = false;
	}

	private Vector3 GetDirection()
	{
		return entity.GetEntity<AliveEntity>().transform.rotation * direction.value;
	}

	private Vector3 GetPosition()
	{
		Vector3 vector = Vector3.zero;
		switch (moveType)
		{
		case MoveType.Position:
			vector = targetPosition.value;
			break;
		case MoveType.Entity:
		{
			AliveEntity aliveEntity = targetEntity.value.entity.GetEntity<AliveEntity>();
			if (aliveEntity == null)
			{
				return entity.GetEntity<AliveEntity>().transform.position;
			}
			vector = aliveEntity.transform.position;
			MountEntity mountEntity;
			if (aliveEntity is HeroEntity heroEntity)
			{
				mountEntity = heroEntity.data.mountPetEntity.GetEntity<MountEntity>();
			}
			else
			{
				mountEntity = ((!(aliveEntity is MountEntity mountEntity2)) ? null : mountEntity2);
			}
			MountEntity mountEntity3 = mountEntity;
			if (mountEntity3 == null || mountEntity3.data.controlProperty.currentMoveType != ControlProperty.EMoveType.Air)
			{
				break;
			}
			if (entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air)
			{
				return vector;
			}
			WorldSceneManager.GetPositionHeight(vector, out var height, out var waterDepth);
			if (height > float.MinValue)
			{
				float num = height;
				if (waterDepth > float.MinValue && waterDepth > 0f)
				{
					num += waterDepth;
				}
				vector.y = num;
			}
			break;
		}
		}
		return vector;
	}
}
