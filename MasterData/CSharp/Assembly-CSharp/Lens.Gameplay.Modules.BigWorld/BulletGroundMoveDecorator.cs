using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class BulletGroundMoveDecorator : BulletBaseMoveDecorator
{
	private bool m_moveUp;

	private bool m_moveDown;

	private const float s_checkVecDistance = 30f;

	private const float s_checkVecOffset = 10f;

	private const float s_checkHorDistance = 1f;

	private Vector3 m_currentVelocity;

	public override void Decorator(BulletBaseMove _decoratedMove)
	{
		BulletAdGroundParameter.EAdhereGroundType adhereGroundType = m_bulletMoveData.adhereGroundType;
		if ((uint)adhereGroundType <= 2u || adhereGroundType != BulletAdGroundParameter.EAdhereGroundType.ForceAdGround)
		{
			base.Decorator(_decoratedMove);
			if (m_bulletMoveData.keepHorizontal)
			{
				BulletMoveResult moveResult = new BulletMoveResult
				{
					toDir = new Vector3(m_bulletMoveData.curDir.x, 0f, m_bulletMoveData.curDir.z).normalized,
					toTarget = m_bulletMoveData.curPos
				};
				Apply(moveResult);
			}
			return;
		}
		base.Decorator(_decoratedMove);
		Vector3 curPos = m_bulletMoveData.curPos;
		curPos.y += 10f;
		bool flag = CheckTerrian(curPos, Vector3.down, 30f, out var _hitPos);
		Vector3 curPos2 = m_bulletMoveData.curPos;
		if (flag)
		{
			curPos2.y = _hitPos.y;
		}
		BulletMoveResult moveResult2 = new BulletMoveResult
		{
			toDir = m_bulletMoveData.curDir,
			toTarget = curPos2
		};
		Apply(moveResult2);
	}

	public override void OnReset()
	{
		base.OnReset();
	}

	public override void Move(float deltaTime, out BulletMoveResult moveResult)
	{
		m_decorated.Move(deltaTime, out moveResult);
		switch (m_bulletMoveData.adhereGroundType)
		{
		case BulletAdGroundParameter.EAdhereGroundType.ForwardFollowGround:
			AdhereToTheGroundMove(deltaTime, out moveResult, moveResult);
			break;
		case BulletAdGroundParameter.EAdhereGroundType.ForwardHor:
			HorizontalAdhereToTheGroundMove(deltaTime, out moveResult, moveResult);
			break;
		case BulletAdGroundParameter.EAdhereGroundType.ForceAdGround:
			ForceAdhereToTheGroundMove(deltaTime, out moveResult, moveResult);
			break;
		}
	}

	private void HorizontalAdhereToTheGroundMove(float deltaTime, out BulletMoveResult moveResult, BulletMoveResult curReult)
	{
		float groundHeightUpRange = m_bulletMoveData.groundHeightUpRange;
		float groundHeightDownRange = m_bulletMoveData.groundHeightDownRange;
		float num = groundHeightUpRange;
		float num2 = 0f - groundHeightDownRange;
		Vector3 curPos = m_bulletMoveData.curPos;
		Vector3 toTarget = curReult.toTarget;
		Vector3 curPos2 = toTarget;
		curPos2.y += 10f;
		bool flag = CheckTerrian(curPos2, Vector3.down, 30f, out var _hitPos);
		_hitPos.y += m_bulletMoveData.groundHeight;
		float num3 = curPos.y - _hitPos.y;
		if (Mathf.Abs(num3) > m_bulletMoveData.allowGroundHeightDifference)
		{
			flag = false;
		}
		if (flag)
		{
			m_moveDown = num3 >= num;
			m_moveUp = num3 <= num2;
			if (m_moveDown)
			{
				toTarget += Vector3.down * (deltaTime * m_bulletMoveData.curSpeed(m_bulletMoveData.curMoveLifeTime)) * m_bulletMoveData.adhereToTheGroundVecSpeed;
			}
			if (m_moveUp)
			{
				toTarget += Vector3.up * (deltaTime * m_bulletMoveData.curSpeed(m_bulletMoveData.curMoveLifeTime)) * m_bulletMoveData.adhereToTheGroundVecSpeed;
			}
		}
		moveResult = new BulletMoveResult
		{
			toDir = curReult.toDir,
			toTarget = toTarget
		};
	}

	private void ForceAdhereToTheGroundMove(float deltaTime, out BulletMoveResult moveResult, BulletMoveResult curReult)
	{
		float groundHeight = m_bulletMoveData.groundHeight;
		float groundHeightUpRange = m_bulletMoveData.groundHeightUpRange;
		float groundHeightDownRange = m_bulletMoveData.groundHeightDownRange;
		float num = groundHeight + groundHeightUpRange;
		float num2 = groundHeight - groundHeightDownRange;
		Vector3 curPos = m_bulletMoveData.curPos;
		Vector3 toTarget = curReult.toTarget;
		Vector3 curPos2 = toTarget;
		curPos2.y += 10f;
		Vector3 vector = (m_bulletMoveData.forceAdGroundIgnoreRot ? curReult.toDir : Vector3.ProjectOnPlane(curReult.toDir, Vector3.up).normalized);
		bool flag = CheckTerrian(curPos2, vector, 1f, out var _hitPos);
		bool flag2 = CheckTerrian(curPos2, Vector3.down, 30f, out var _hitPos2);
		_hitPos2.y += m_bulletMoveData.groundHeight;
		float num3 = curPos.y - _hitPos2.y;
		if (Mathf.Abs(num3) > m_bulletMoveData.allowGroundHeightDifference)
		{
			flag2 = false;
		}
		if (!m_bulletMoveData.forceAdGroundIgnoreRot & flag & flag2)
		{
			vector = _hitPos - curPos;
		}
		toTarget = m_bulletMoveData.curPos + vector * (deltaTime * m_bulletMoveData.curSpeed(m_bulletMoveData.curMoveLifeTime));
		if (flag2)
		{
			if (num3 < num2 || num3 > num)
			{
				toTarget.y = _hitPos2.y + groundHeight;
			}
		}
		else
		{
			m_bulletMoveAgent.SetBulletMoveState(EBulletMoveState.Stop);
		}
		moveResult = new BulletMoveResult
		{
			toDir = vector,
			toTarget = toTarget
		};
	}

	private void AdhereToTheGroundMove(float deltaTime, out BulletMoveResult moveResult, BulletMoveResult curReult)
	{
		Vector3 normalized = Vector3.ProjectOnPlane(curReult.toDir, Vector3.up).normalized;
		Vector3 curDir = m_bulletMoveData.curDir;
		Vector3 normalized2 = Vector3.Cross(curReult.toDir.normalized, normalized).normalized;
		float groundHeight = m_bulletMoveData.groundHeight;
		float groundHeightUpRange = m_bulletMoveData.groundHeightUpRange;
		float groundHeightDownRange = m_bulletMoveData.groundHeightDownRange;
		float num = groundHeight + groundHeightUpRange;
		float num2 = groundHeight - groundHeightDownRange;
		Vector3 curPos = m_bulletMoveData.curPos;
		Vector3 toTarget = curReult.toTarget;
		toTarget.y += 10f;
		bool flag = CheckTerrian(toTarget, Vector3.down, 30f, out var _hitPos);
		_hitPos.y += m_bulletMoveData.groundHeight;
		float num3 = curPos.y - _hitPos.y;
		float maxDistance = 1f;
		toTarget = curPos;
		bool flag2 = false;
		if (!KiboDuelAPI.IsInKiBoDuel())
		{
			flag2 = CheckTerrian(toTarget, normalized, maxDistance, out var _);
		}
		if ((flag | flag2) && flag && (num3 < num2 || num3 > num))
		{
			toTarget = curReult.toTarget;
			toTarget.y += 10f;
			bool flag3 = CheckTerrian(toTarget, Vector3.down, 30f, out var _hitPos3);
			_hitPos3.y += m_bulletMoveData.groundHeight;
			if (flag3)
			{
				bool flag4 = m_bulletMoveData is BulletData bulletData && bulletData.IsBulletKiBoNestCoopScale();
				if (Mathf.Abs(_hitPos3.y - curPos.y) > 5f && !flag4)
				{
					flag = false;
				}
			}
		}
		Vector3 curDir2 = m_bulletMoveData.curDir;
		Vector3 to = Vector3.ProjectOnPlane(curDir2, Vector3.up);
		curDir = (Quaternion.AngleAxis(Vector3.Angle(curDir2, to), normalized2) * normalized).normalized;
		Vector3 vector = m_bulletMoveData.curPos + curDir * (deltaTime * m_bulletMoveData.curSpeed(m_bulletMoveData.curMoveLifeTime));
		if (flag)
		{
			vector.y = _hitPos.y;
		}
		Vector3.SmoothDamp(m_bulletMoveData.curPos, vector, ref m_currentVelocity, deltaTime);
		moveResult = new BulletMoveResult
		{
			toDir = curDir,
			toTarget = vector
		};
	}

	public override void Apply(BulletMoveResult moveResult)
	{
		curDistance += Vector3.Distance(m_bulletMoveData.curPos, moveResult.toTarget);
		m_bulletMoveAgent?.SetPosition(moveResult.toTarget);
		m_bulletMoveAgent?.SetMoveDistance(curDistance);
		m_bulletMoveAgent?.SetCurDir(moveResult.toDir.normalized);
		switch (m_bulletMoveData.adhereGroundType)
		{
		case BulletAdGroundParameter.EAdhereGroundType.ForwardFollowGround:
			if (moveResult.toDir != Vector3.zero)
			{
				m_bulletMoveAgent?.SetRotation(Quaternion.LookRotation(moveResult.toDir));
			}
			else
			{
				m_bulletMoveAgent?.SetRotation(Quaternion.identity);
			}
			break;
		case BulletAdGroundParameter.EAdhereGroundType.ForwardHor:
			if (m_bulletMoveData.keepHorizontal)
			{
				if (moveResult.toDir != Vector3.zero)
				{
					m_bulletMoveAgent?.SetRotation(Quaternion.LookRotation(moveResult.toDir).normalized);
				}
				else
				{
					m_bulletMoveAgent?.SetRotation(Quaternion.identity);
				}
			}
			break;
		case BulletAdGroundParameter.EAdhereGroundType.ForceAdGround:
		{
			BulletData obj = m_bulletMoveData as BulletData;
			if (obj == null || !obj.forceAdGroundIgnoreRot)
			{
				if (moveResult.toDir != Vector3.zero)
				{
					m_bulletMoveAgent?.SetRotation(Quaternion.LookRotation(moveResult.toDir).normalized);
				}
				else
				{
					m_bulletMoveAgent?.SetRotation(Quaternion.identity);
				}
			}
			break;
		}
		}
	}
}
