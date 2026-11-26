using System;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Service;

public class MoveToPosBt : BtActionTaskBase
{
	public int m_positionType;

	public Vector3 m_targetPosition;

	public ulong m_selfEntityUUID;

	public ulong m_targetEntityUUID;

	public float m_angularVelocity;

	public float m_dirChangeSlerpTime;

	public float m_offset;

	public float m_offsetAngle;

	public float precision = 0.1f;

	public DoMoveHandler m_moveHandler;

	public Action onKillMoveHandler;

	private PathMoveBehavior m_moveBehavior;

	private AliveEntity m_targetEntity;

	public AliveEntity m_selfEntity;

	private SCEntityMove m_netData;

	protected override void OnBtReset()
	{
		status = BtTaskStatus.Resting;
		m_selfEntityUUID = 0uL;
		m_selfEntity = null;
		m_moveHandler = null;
		m_moveBehavior = null;
		m_netData.Release();
		m_netData = null;
	}

	public void Init(SCEntityMove netData)
	{
		netData.Retain();
		m_netData = netData;
		onKillMoveHandler = OnKillMoveHandler;
	}

	private void OnKillMoveHandler()
	{
		m_moveHandler = null;
		m_moveBehavior = null;
	}

	private void InitData()
	{
		m_selfEntityUUID = m_netData.uuid;
		m_selfEntity = EntityManager.GetAliveEntityByUUIDFast(m_selfEntityUUID)?.GetEntity<AliveEntity>();
		m_targetEntityUUID = m_netData.targetUuid;
		m_targetEntity = EntityManager.GetAliveEntityByUUIDFast(m_targetEntityUUID)?.GetEntity<AliveEntity>();
		precision = m_netData.precision;
		float num = m_selfEntity?.characterMovement.radius ?? 0f;
		float num2 = m_targetEntity?.characterMovement.radius ?? 0f;
		float num3 = num + num2;
		if (precision < num3)
		{
			precision = num3;
		}
		m_targetPosition = m_netData.target.ToClientPos();
		m_positionType = 0;
		if (m_targetEntity != null && m_targetEntity.IsValid())
		{
			m_positionType = 1;
		}
		m_angularVelocity = 360f;
		m_dirChangeSlerpTime = 360f;
		m_offset = 0f;
		m_offsetAngle = 0f;
	}

	protected override void OnExecute()
	{
		InitData();
		m_moveHandler = m_selfEntity.DoMoveToPoint(GetPosition(), isHeatMapAvoid: true, m_targetEntity?.BindHandle);
		m_moveHandler.WithAutoFinish(autoFinish: true);
		m_moveHandler.WithAngularVelocity(m_angularVelocity);
		m_moveHandler.WithDirChangeSlerpTime(m_dirChangeSlerpTime);
		m_moveHandler.onKillCB.Add(onKillMoveHandler);
		m_moveBehavior = m_moveHandler.GetSteeringBehavior<PathMoveBehavior>() as PathMoveBehavior;
		if (m_moveBehavior != null)
		{
			m_moveBehavior.NearWaypointThresh = precision;
			m_moveBehavior.Offest = m_offset;
			m_moveBehavior.OffsetAngle = m_offsetAngle;
			m_moveBehavior.IsFindPath = true;
			m_moveBehavior.FindPathInternalTime = 2000f;
			m_moveBehavior.UseStuckBasedRepath = true;
			m_moveBehavior.TargetEntityRadius = m_targetEntity?.characterMovement.radius ?? 0f;
			m_moveBehavior.IsDrawPath = false;
		}
	}

	protected override void OnUpdate()
	{
		if (m_moveHandler == null || !m_moveHandler.IsValid)
		{
			EndAction(success: true);
			return;
		}
		if (m_positionType == 1 && m_targetEntity == null)
		{
			EndAction(success: true);
			return;
		}
		Vector3 position = GetPosition();
		if (m_moveBehavior != null && (position - m_moveBehavior.Destination).sqrMagnitude > 0.01f)
		{
			m_moveBehavior.ChangeDestination(position);
			if (m_offsetAngle != 0f && m_positionType == 1)
			{
				m_moveBehavior.FollowEntityRight = m_targetEntity.transform.right;
			}
		}
	}

	protected override void OnStop()
	{
		m_moveHandler?.Kill();
		base.OnStop();
	}

	private Vector3 GetPosition()
	{
		switch (m_positionType)
		{
		case 0:
			return m_targetPosition;
		case 1:
			if (m_targetEntity == null || !m_targetEntity.IsValid())
			{
				return m_selfEntity.transform.position;
			}
			return m_targetEntity.transform.position;
		default:
			return Vector3.zero;
		}
	}
}
