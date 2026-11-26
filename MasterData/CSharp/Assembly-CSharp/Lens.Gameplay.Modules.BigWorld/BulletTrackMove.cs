using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class BulletTrackMove : BulletBaseMove
{
	private enum ETrackState
	{
		None,
		Tracking,
		StopTrack
	}

	private enum ETrackMode
	{
		None,
		DynamicTarget,
		StaticPoint
	}

	private float m_curRotSpeed;

	private bool m_horizontal;

	private Vector3 m_targetPos;

	private Vector3 m_shooterOffset;

	private ETrackState m_trackState;

	private ETrackMode m_tarckMode;

	public override void Init(IBulletMoveAgent bulletMove, IBulletMoveData bulletMoveData)
	{
		base.Init(bulletMove, bulletMoveData);
		m_curRotSpeed = m_bulletMoveData.curStartRotateSpeed;
		m_horizontal = m_bulletMoveData.keepHorizontal;
		m_bulletMoveAgent.SetPosition(bulletMoveData.bornPosition);
		m_bulletMoveAgent.SetRotation(bulletMoveData.bornRotation);
		m_shooterOffset = m_bulletMoveData.shooterOffset;
		if (m_bulletMoveAgent.GetTarget(out m_targetPos) && !m_bulletMoveData.forceToDecoyTarget)
		{
			m_tarckMode = ETrackMode.DynamicTarget;
			m_trackState = ETrackState.Tracking;
			return;
		}
		if (m_bulletMoveData.baseShooter)
		{
			m_targetPos = m_bulletMoveAgent.GetShooterPosition(m_shooterOffset);
		}
		else
		{
			m_targetPos = m_bulletMoveAgent.GetShooterOwnerPosition(m_shooterOffset);
		}
		if (m_shooterOffset == Vector3.zero)
		{
			m_tarckMode = ETrackMode.None;
			m_trackState = ETrackState.None;
		}
		else
		{
			m_tarckMode = ETrackMode.StaticPoint;
			m_trackState = ETrackState.Tracking;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_trackState = ETrackState.None;
		m_tarckMode = ETrackMode.None;
	}

	private float GetCurCaptureDistance(float deltaTime)
	{
		return Mathf.Max(m_bulletMoveData.curSpeed(m_bulletMoveData.curMoveLifeTime) * deltaTime * 1.5f, m_bulletMoveData.curCaptureDistance);
	}

	private Vector3 GetDir(float deltaTime, out float distance)
	{
		Vector3 result = m_targetPos - m_bulletMoveData.curPos;
		distance = Vector3.Distance(m_bulletMoveData.curPos, m_targetPos);
		if (distance < GetCurCaptureDistance(deltaTime))
		{
			m_curRotSpeed = float.MaxValue;
			return result;
		}
		m_curRotSpeed += m_bulletMoveData.curRotateAcceleratedSpeed * deltaTime;
		return result;
	}

	public override void Move(float deltaTime, out BulletMoveResult moveResult)
	{
		Vector3 vector = m_bulletMoveData.curDir;
		Vector3 vector2 = m_bulletMoveData.curDir;
		if (m_trackState == ETrackState.Tracking)
		{
			float distance = 0f;
			switch (m_tarckMode)
			{
			case ETrackMode.DynamicTarget:
				if (m_bulletMoveAgent.GetTarget(out m_targetPos))
				{
					vector2 = GetDir(deltaTime, out distance);
					if (distance < GetCurCaptureDistance(deltaTime))
					{
						m_bulletMoveAgent.SetTrackPos(m_targetPos);
					}
				}
				else
				{
					m_trackState = ETrackState.StopTrack;
				}
				break;
			case ETrackMode.StaticPoint:
				vector2 = GetDir(deltaTime, out distance);
				if (distance < GetCurCaptureDistance(deltaTime))
				{
					m_trackState = ETrackState.StopTrack;
				}
				break;
			}
		}
		if (m_trackState == ETrackState.Tracking)
		{
			if (m_horizontal)
			{
				vector2 = Vector3.ProjectOnPlane(vector2, Vector3.up).normalized;
			}
			Vector3 normalized = Vector3.Cross(m_bulletMoveData.curDir, vector2.normalized).normalized;
			if (normalized != Vector3.zero)
			{
				vector = (Quaternion.AngleAxis(Mathf.Min(Vector3.Angle(vector2.normalized, m_bulletMoveData.curDir), deltaTime * m_curRotSpeed), normalized) * m_bulletMoveData.curDir).normalized;
			}
		}
		moveResult = new BulletMoveResult
		{
			toDir = vector,
			toTarget = m_bulletMoveData.curPos + vector * (deltaTime * m_bulletMoveData.curSpeed(m_bulletMoveData.curMoveLifeTime)),
			rotation = Quaternion.LookRotation(vector)
		};
	}
}
