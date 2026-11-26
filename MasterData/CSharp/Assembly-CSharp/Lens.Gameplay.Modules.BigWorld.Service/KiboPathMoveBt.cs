using System;
using Lens.Gameplay.Modules.BigWorld.CanvasNodes;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Service;

public class KiboPathMoveBt : BtActionTaskBase
{
	public int m_moveActionType;

	public float m_angularVelocity;

	public float m_dirChangeSlerpTime;

	private float precision = 1.5f;

	public Vector3 m_targetPosition;

	public DoMoveHandler m_moveHandler;

	public Action onKillMoveHandler;

	public ulong m_selfEntityUUID;

	public AliveEntity m_selfEntity;

	public ulong m_targetEntityUUID;

	private AliveEntity m_targetEntity;

	public int m_positionType;

	private SCKiboMove m_netData;

	protected override void OnBtReset()
	{
		status = BtTaskStatus.Resting;
		m_selfEntityUUID = 0uL;
		m_selfEntity = null;
		m_targetEntityUUID = 0uL;
		m_targetEntity = null;
		m_moveHandler = null;
		m_positionType = 0;
		m_netData.Release();
		m_netData = null;
	}

	public void Init(SCKiboMove netData)
	{
		netData.Retain();
		m_netData = netData;
		onKillMoveHandler = OnKillMoveHandler;
	}

	private void OnKillMoveHandler()
	{
		m_moveHandler = null;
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
		m_angularVelocity = 360f;
		m_dirChangeSlerpTime = 360f;
		m_moveActionType = (int)m_netData.moveActionType;
		m_positionType = 0;
		if (m_targetEntity != null && m_targetEntity.IsValid())
		{
			m_positionType = 1;
		}
	}

	protected override void OnExecute()
	{
		InitData();
		m_moveHandler = m_selfEntity.DoMoveToPoint(GetPosition(out var dir));
		m_moveHandler.WithAutoFinish(autoFinish: false);
		m_moveHandler.WithAngularVelocity(m_angularVelocity);
		m_moveHandler.WithDirChangeSlerpTime(m_dirChangeSlerpTime);
		if (m_moveHandler.GetSteeringBehavior<KiboPathMoveBehavior>() is KiboPathMoveBehavior kiboPathMoveBehavior)
		{
			kiboPathMoveBehavior.NearWaypointThresh = precision;
			kiboPathMoveBehavior.IsFindPath = true;
			kiboPathMoveBehavior.FindPathInternalTime = 2000f;
			kiboPathMoveBehavior.UseStuckBasedRepath = true;
			kiboPathMoveBehavior.IsDrawPath = false;
			kiboPathMoveBehavior.SegementDir = dir;
			kiboPathMoveBehavior.MoveActionType = ((m_moveActionType != 1) ? KiboMove.MoveActionType.EngageForward : KiboMove.MoveActionType.Run);
			kiboPathMoveBehavior.TargetEntityRadius = m_targetEntity?.characterMovement.radius ?? 0f;
		}
	}

	protected override void OnUpdate()
	{
		if (m_moveHandler == null || !m_moveHandler.IsValid)
		{
			EndAction(success: true);
		}
		else if (m_moveHandler.GetSteeringBehavior<KiboPathMoveBehavior>() is KiboPathMoveBehavior kiboPathMoveBehavior)
		{
			if (kiboPathMoveBehavior.IsFinished())
			{
				EndAction(success: true);
				return;
			}
			kiboPathMoveBehavior.ChangeDestination(GetPosition(out var dir));
			kiboPathMoveBehavior.SegementDir = dir;
		}
	}

	protected override void OnStop()
	{
		m_moveHandler?.Kill();
		base.OnStop();
	}

	private Vector3 GetPosition(out Vector3 dir)
	{
		switch (m_positionType)
		{
		case 0:
			dir = m_targetPosition - m_selfEntity.data.transform.position;
			return m_targetPosition;
		case 1:
		{
			Vector3 vector = m_targetPosition;
			if (m_targetEntity != null && m_targetEntity.IsValid())
			{
				vector = m_targetEntity.data.transform.position;
			}
			dir = vector - m_selfEntity.data.transform.position;
			return vector;
		}
		default:
			dir = m_targetPosition - m_selfEntity.data.transform.position;
			return m_targetPosition;
		}
	}
}
