using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/移动")]
[Description("跟随某单位移动")]
[Name("跟随某单位", 0)]
[Icon("WheelchairMove", false, "")]
public class FollowEntity : ActionTask
{
	[Name("跟随Entity", 0)]
	public BBParameter<EntityWrap> targetEntity;

	[Name("跟随点", 0)]
	public BBParameter<Vector3> followPos = Vector3.zero;

	[Name("追赶距离(米)", 0)]
	public BBParameter<float> catchUpDistance;

	[Name("持续移动时间", 0)]
	public BBParameter<float> continueMoveTime;

	[Name("追赶时间", 0)]
	public BBParameter<float> catchUpTime;

	[Name("跟随距离(米)", 0)]
	public BBParameter<float> followDistance;

	[Name("跟随角度", 0)]
	public BBParameter<float> offsetAngle;

	[Name("跟随半径(米)", 0)]
	public BBParameter<float> followRadius;

	[Name("变速时间", 0)]
	public BBParameter<float> shiftingTime;

	[Name("朝向转向角速度(度每秒)", 0)]
	public BBParameter<float> angularVelocity = 1f;

	[Name("移动方向插值变化率", 0)]
	public BBParameter<float> dirChangeSlerpTime = 1f;

	[BlackboardOnly]
	[Name("是否空中寻路，不是就是两栖寻路", 0)]
	public BBParameter<bool> FindPathInAir = false;

	[Name("是否开启寻路", 0)]
	public bool isFindPath;

	[Name("是否画出寻路路径", 0)]
	public bool isDrawPath;

	public float precision = 0.1f;

	private DoMoveHandler m_moveHandler;

	private float m_moveThreshold = 0.5f;

	private float m_continueMoveTime;

	private float m_stopFollowDelay = 0.3f;

	private float m_stopFollowTimer;

	private float m_targetSpeed;

	private List<Vector3> recordPos = new List<Vector3>();

	private readonly Action onKillMoveHandler;

	private FollowEntityBehavior m_followEntityBehavior;

	private float followDistanceCfg = float.MinValue;

	private float offsetAngleCfg = float.MinValue;

	private float followRadiusCfg = float.MinValue;

	public FollowEntity()
	{
		onKillMoveHandler = OnKillMoveHandler;
	}

	private void OnKillMoveHandler()
	{
		m_moveHandler = null;
		m_followEntityBehavior = null;
	}

	private void InitBehaviorData()
	{
		if (m_moveHandler != null)
		{
			float value = followDistance.value;
			float value2 = offsetAngle.value;
			float value3 = followRadius.value;
			m_moveHandler.WithAngularVelocity(angularVelocity.value);
			m_moveHandler.WithDirChangeSlerpTime(dirChangeSlerpTime.value);
			m_moveHandler.WithSpeedAcceleration(Mathf.Abs(value) / shiftingTime.value);
			m_moveHandler.onKillCB.Add(onKillMoveHandler);
			if (m_followEntityBehavior != null)
			{
				m_followEntityBehavior.NearWaypointThresh = precision;
				m_followEntityBehavior.CatchUpTime = catchUpTime.value;
				m_followEntityBehavior.FollowDistance = value;
				m_followEntityBehavior.OffsetAngle = value2;
				m_followEntityBehavior.FollowRadius = value3;
				m_followEntityBehavior.ShiftingTime = shiftingTime.value;
				m_followEntityBehavior.IsFindPath = isFindPath;
				m_followEntityBehavior.IsDrawPath = isDrawPath;
			}
		}
	}

	protected override string OnInit()
	{
		int followId = entity.GetEntity<AliveEntity>().data.unitPropertyConfig.followId;
		if (followId >= 0 && BattleConfigManager.Data.petFollowDis.Count > followId)
		{
			followDistanceCfg = BattleConfigManager.Data.petFollowDis.get_Item(followId);
			offsetAngleCfg = BattleConfigManager.Data.petFollowAngle.get_Item(followId);
			followRadiusCfg = BattleConfigManager.Data.petFollowRadius.get_Item(followId);
			followDistance.value = followDistanceCfg;
			offsetAngle.value = offsetAngleCfg;
			followRadius.value = followRadiusCfg;
		}
		return base.OnInit();
	}

	protected override void OnExecute()
	{
		if (targetEntity == null || targetEntity.value.entity == null || !targetEntity.value.entity.IsValid())
		{
			EndAction(success: false);
			return;
		}
		Entity entity = targetEntity.value.entity.GetEntity<AliveEntity>();
		recordPos.Add(entity.transform.position);
		m_moveHandler = base.entity.GetEntity<AliveEntity>().DoMoveFollow(entity);
		m_followEntityBehavior = m_moveHandler.GetSteeringBehavior<FollowEntityBehavior>() as FollowEntityBehavior;
		InitBehaviorData();
	}

	protected override void OnUpdate()
	{
		if (m_moveHandler == null || !m_moveHandler.IsValid)
		{
			EndAction();
		}
		else if (targetEntity.value.entity.GetEntity<AliveEntity>() == null)
		{
			EndAction(success: false);
		}
		else
		{
			if (m_followEntityBehavior == null)
			{
				return;
			}
			if (entity.GetEntity<AliveEntity>().data.aiProperty.LandType != CheckEntityIsChangeMoveType.MoveTypeTransition.None && entity.GetEntity<AliveEntity>().data.aiProperty.LandPos != Vector3.zero)
			{
				m_followEntityBehavior.CanFollow = true;
				m_followEntityBehavior.TargetSpeed = m_targetSpeed;
			}
			else if (IsNeedFollow())
			{
				m_followEntityBehavior.CanFollow = true;
				m_followEntityBehavior.TargetSpeed = m_targetSpeed;
				m_stopFollowTimer = m_stopFollowDelay;
			}
			else
			{
				m_stopFollowTimer -= entity.GetEntity<AliveEntity>().deltaTimeFrame;
				if (m_stopFollowTimer <= 0f)
				{
					m_followEntityBehavior.CanFollow = false;
				}
				m_followEntityBehavior.TargetSpeed = m_targetSpeed;
			}
			m_followEntityBehavior.FindPathAir = FindPathInAir.value;
		}
	}

	private bool IsNeedFollow()
	{
		Vector3 position = targetEntity.value.entity.GetEntity<AliveEntity>().transform.position;
		float num = Vector3.Distance(entity.GetEntity<AliveEntity>().transform.position, position);
		if (recordPos.Count < 2)
		{
			recordPos.Add(position);
		}
		else
		{
			recordPos.set_Item(0, recordPos.get_Item(1));
			recordPos.set_Item(1, position);
		}
		float num2 = Vector3.Distance(recordPos.get_Item(0), recordPos.get_Item(1)) / entity.GetEntity<AliveEntity>().deltaTimeFrame;
		if (float.IsNaN(num2) || float.IsInfinity(num2))
		{
			num2 = 0f;
		}
		float num3 = 1f - Mathf.Exp(-5f * entity.GetEntity<AliveEntity>().deltaTimeFrame);
		if (float.IsNaN(num3))
		{
			num3 = 0f;
		}
		m_targetSpeed = Mathf.Lerp(m_targetSpeed, num2, num3);
		if (float.IsNaN(m_targetSpeed))
		{
			m_targetSpeed = 0f;
		}
		if (num > catchUpDistance.value)
		{
			return true;
		}
		if (m_targetSpeed > m_moveThreshold)
		{
			m_continueMoveTime += entity.GetEntity<AliveEntity>().deltaTimeFrame;
		}
		else
		{
			m_continueMoveTime = 0f;
		}
		if (m_continueMoveTime > continueMoveTime.value)
		{
			return true;
		}
		return false;
	}

	protected override void OnStop()
	{
		m_moveHandler?.Kill();
	}

	public override void OnDrawGizmosSelected()
	{
	}
}
