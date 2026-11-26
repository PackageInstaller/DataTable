using System;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/移动")]
[Description("命令该单位向指定方向移动")]
[Name("向指定方向移动", 0)]
[Icon("WheelchairMove", false, "")]
public class MoveTowards : ActionTask
{
	public enum SpaceType
	{
		[InspectorName("自身")]
		Local,
		[InspectorName("世界")]
		World,
		[InspectorName("相对目标")]
		Target
	}

	[Name("方向类型", 0)]
	public SpaceType spaceType;

	[ShowIf("spaceType", 2, false)]
	[Name("Entity", 0)]
	public BBParameter<EntityWrap> targetEntity;

	[Name("方向", 0)]
	public BBParameter<Vector3> direction;

	[Name("持续更新方向", 0)]
	[Tooltip("如果勾选，每帧都会更新方向")]
	public bool keepUpdateDir;

	[Name("时间", 0)]
	[Tooltip("大于0时，会在指定时间后停止移动")]
	public BBParameter<float> duration = -1f;

	[Name("是否热力避让(用于友军分散站位)", 0)]
	public bool IsHeatMapAvoid;

	[Name("是否雷达传感器避让(用于避让障碍物)", 0)]
	public bool IsAvoidBarrier;

	[Name("雷达传感器感知距离", 0)]
	public BBParameter<float> sensorLength;

	[Name("是否开启头部注视IK", 0)]
	public bool IsLookAtIk;

	private DoMoveHandler m_moveHandler;

	private readonly Action onKillMoveHandler;

	private AvoidBarrierBehavior m_avoidBarrierBehavior;

	private DirectionMoveBehavior m_directionMoveBehavior;

	public MoveTowards()
	{
		onKillMoveHandler = OnKillMoveHandler;
	}

	private void OnKillMoveHandler()
	{
		m_moveHandler = null;
		m_avoidBarrierBehavior = null;
		m_directionMoveBehavior = null;
	}

	protected override void OnExecute()
	{
		m_moveHandler = entity.GetEntity<AliveEntity>().DoMoveDirection(GetDirection(), IsHeatMapAvoid);
		m_moveHandler.WithAngularVelocity(0f);
		m_moveHandler.WithDirChangeSlerpTime(0f);
		m_moveHandler.onKillCB.Add(onKillMoveHandler);
		if (duration.value >= 0f)
		{
			m_moveHandler.WithTimer(duration.value);
		}
		if (IsAvoidBarrier)
		{
			m_avoidBarrierBehavior = m_moveHandler.GetSteeringBehavior<AvoidBarrierBehavior>() as AvoidBarrierBehavior;
			if (m_avoidBarrierBehavior != null)
			{
				m_avoidBarrierBehavior.sensorLength = sensorLength.value;
			}
		}
		m_directionMoveBehavior = m_moveHandler.GetSteeringBehavior<DirectionMoveBehavior>() as DirectionMoveBehavior;
	}

	protected override void OnUpdate()
	{
		if (keepUpdateDir && m_moveHandler != null && m_directionMoveBehavior != null)
		{
			m_directionMoveBehavior.Direction = GetDirection();
		}
		if (m_moveHandler == null || !m_moveHandler.IsValid)
		{
			EndAction();
		}
		else if (IsLookAtIk && entity.GetEntity<AliveEntity>().data.aiProperty.targetEntity != targetEntity.value.entity)
		{
			entity.GetEntity<AliveEntity>().data.aiProperty.SetTargetEntity(targetEntity.value.entity);
		}
	}

	protected override void OnStop()
	{
		m_moveHandler?.Kill();
		entity.GetEntity<AliveEntity>().data.aiProperty.SetTargetEntity(null);
	}

	public override void OnDrawGizmosSelected()
	{
		Gizmos.DrawRay(entity.GetEntity<AliveEntity>().transform.position, direction.value);
	}

	private Vector3 GetDirection()
	{
		if (spaceType == SpaceType.Local)
		{
			return entity.GetEntity<AliveEntity>().transform.rotation * direction.value;
		}
		if (spaceType == SpaceType.World)
		{
			return direction.value;
		}
		AliveEntity aliveEntity = targetEntity.value.entity?.GetEntity<AliveEntity>();
		Vector3 result = Vector3.zero;
		if (aliveEntity != null)
		{
			Vector3 position = aliveEntity.transform.position;
			MountEntity mountEntity;
			if (aliveEntity is HeroEntity heroEntity)
			{
				mountEntity = heroEntity.data.mountPetEntity?.GetEntity<MountEntity>();
			}
			else
			{
				mountEntity = ((!(aliveEntity is MountEntity mountEntity2)) ? null : mountEntity2);
			}
			MountEntity mountEntity3 = mountEntity;
			if (mountEntity3 != null && mountEntity3.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air && entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType != ControlProperty.EMoveType.Air)
			{
				WorldSceneManager.GetPositionHeight(position, out var height, out var waterDepth);
				if (height > float.MinValue)
				{
					float num = height;
					if (waterDepth > float.MinValue && waterDepth > 0f)
					{
						num += waterDepth;
					}
					position.y = num;
				}
			}
			result = Quaternion.LookRotation(position - entity.GetEntity<AliveEntity>().transform.position) * direction.value;
		}
		return result;
	}
}
