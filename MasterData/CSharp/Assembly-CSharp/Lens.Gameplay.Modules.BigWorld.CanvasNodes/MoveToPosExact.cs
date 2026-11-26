using System;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/移动")]
[Description("命令该单位向指定坐标精确移动")]
[Name("向指定坐标精确移动", 0)]
[Icon("WheelchairMove", false, "")]
public class MoveToPosExact : ActionTask
{
	public enum PositionType
	{
		[InspectorName("位置")]
		Vector3,
		[InspectorName("Entity")]
		Entity
	}

	[Name("坐标来源", 0)]
	public PositionType positionType;

	[ShowIf("positionType", 0, false)]
	[Name("坐标", 0)]
	public BBParameter<Vector3> targetPosition;

	[ShowIf("positionType", 1, false)]
	[Name("Entity", 0)]
	public BBParameter<EntityWrap> targetEntity;

	[Name("朝向转向角速度(度每秒)", 0)]
	public BBParameter<float> angularVelocity = 0f;

	[Name("移动方向插值变化率", 0)]
	public BBParameter<float> dirChangeSlerpTime = 0f;

	[Name("到达时停止", 0)]
	public bool autoFinish;

	[Name("目标位置向自己偏移(米)", 0)]
	public BBParameter<float> offset;

	[Name("目标位置向自己偏移角度", 0)]
	public BBParameter<float> offsetAngle;

	[Name("是否避让", 0)]
	public bool IsHeatMapAvoid;

	public float precision = 0.1f;

	private DoMoveHandler m_moveHandler;

	private readonly Action onKillMoveHandler;

	public MoveToPosExact()
	{
		onKillMoveHandler = OnKillMoveHandler;
	}

	private void OnKillMoveHandler()
	{
		m_moveHandler = null;
	}

	protected override void OnExecute()
	{
		Entity entity = null;
		if (PositionType.Entity == positionType)
		{
			entity = targetEntity.value.entity.GetEntity<AliveEntity>();
		}
		m_moveHandler = base.entity.GetEntity<AliveEntity>().DoMoveToPoint(GetPosition(), IsHeatMapAvoid, entity?.BindHandle);
		m_moveHandler.WithAutoFinish(autoFinish);
		m_moveHandler.WithAngularVelocity(angularVelocity.value);
		m_moveHandler.WithDirChangeSlerpTime(dirChangeSlerpTime.value);
		m_moveHandler.onKillCB.Add(onKillMoveHandler);
		if (m_moveHandler.GetSteeringBehavior<PathMoveBehavior>() is PathMoveBehavior pathMoveBehavior)
		{
			pathMoveBehavior.NearWaypointThresh = precision;
			pathMoveBehavior.Offest = offset.value;
			pathMoveBehavior.OffsetAngle = offsetAngle.value;
			pathMoveBehavior.IsFindPath = true;
			pathMoveBehavior.FindPathInternalTime = 500f;
		}
	}

	protected override void OnUpdate()
	{
		if (m_moveHandler == null || !m_moveHandler.IsValid)
		{
			EndAction();
			return;
		}
		if (positionType == PositionType.Entity && targetEntity.value.entity.GetEntity<AliveEntity>() == null)
		{
			EndAction();
			return;
		}
		Vector3 position = GetPosition();
		if (m_moveHandler.GetSteeringBehavior<PathMoveBehavior>() is PathMoveBehavior pathMoveBehavior && position != pathMoveBehavior.Destination)
		{
			pathMoveBehavior.ChangeDestination(position);
			if (offsetAngle.value != 0f && positionType == PositionType.Entity)
			{
				pathMoveBehavior.FollowEntityRight = targetEntity.value.entity.GetEntity<AliveEntity>().transform.right;
			}
		}
	}

	protected override void OnStop()
	{
		m_moveHandler?.Kill();
	}

	public override void OnDrawGizmosSelected()
	{
		Gizmos.DrawLine(entity.GetEntity<AliveEntity>().transform.position, GetPosition());
	}

	private Vector3 GetPosition()
	{
		Vector3 vector = Vector3.zero;
		if (EntityManager.MainPlayer == null || !EntityManager.MainPlayer.IsValid())
		{
			return vector;
		}
		EntityHandle controllingEntity = EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.controllingEntity;
		if (controllingEntity == null || !controllingEntity.IsValid())
		{
			return vector;
		}
		switch (positionType)
		{
		case PositionType.Vector3:
			vector = targetPosition.value;
			break;
		case PositionType.Entity:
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
