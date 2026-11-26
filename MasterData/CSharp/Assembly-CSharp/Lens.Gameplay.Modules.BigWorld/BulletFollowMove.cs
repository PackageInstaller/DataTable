using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class BulletFollowMove : BulletBaseMove
{
	private Quaternion m_rotation;

	private Vector3 m_position;

	private Vector3 m_dir;

	public override void Init(IBulletMoveAgent bulletMove, IBulletMoveData bulletMoveData)
	{
		base.Init(bulletMove, bulletMoveData);
		UpdatePosAndRotation();
		m_bulletMoveAgent.SetPosition(m_position);
		m_bulletMoveAgent.SetRotation(m_rotation);
		m_bulletMoveAgent.SetCurDir(m_dir);
	}

	private void UpdatePosAndRotation()
	{
		if (m_bulletMoveAgent.GetTargetMatrix4x4(out var _targetMatrix4x, checkNearstSurface: false))
		{
			m_rotation = _targetMatrix4x.rotation * Quaternion.Euler(m_bulletMoveData.followRotation);
			m_position = _targetMatrix4x.MultiplyPoint(m_bulletMoveData.followOffset);
			m_dir = m_rotation * Vector3.forward;
		}
		else
		{
			m_dir = m_bulletMoveData.curDir;
			m_rotation = m_bulletMoveData.curRotation;
			m_position = m_bulletMoveData.curPos;
		}
	}

	public override void Move(float deltaTime, out BulletMoveResult moveResult)
	{
		UpdatePosAndRotation();
		moveResult = new BulletMoveResult
		{
			toTarget = m_position,
			toDir = m_dir,
			rotation = m_rotation
		};
	}
}
