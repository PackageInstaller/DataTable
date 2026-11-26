using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class BulletRotationMove : BulletBaseMove
{
	public override void Init(IBulletMoveAgent bulletMove, IBulletMoveData bulletMoveData)
	{
		base.Init(bulletMove, bulletMoveData);
		m_bulletMoveAgent.SetPosition(bulletMoveData.bornPosition);
		m_bulletMoveAgent.SetRotation(bulletMoveData.bornRotation);
	}

	public override void Move(float deltaTime, out BulletMoveResult moveResult)
	{
		Vector3 toDir = CalculateDir(deltaTime, out var rotation);
		Vector3 toTarget = m_bulletMoveData.curPos + m_bulletMoveData.curDir * (deltaTime * m_bulletMoveData.curSpeed(m_bulletMoveData.curMoveLifeTime));
		moveResult = new BulletMoveResult
		{
			toDir = toDir,
			toTarget = toTarget,
			rotation = rotation
		};
	}

	private Vector3 CalculateDir(float deltaTime, out Quaternion rotation)
	{
		Vector3 axis = m_bulletMoveData.curRotation * m_bulletMoveData.curRotationAxis.normalized;
		Quaternion quaternion = Quaternion.AngleAxis(m_bulletMoveData.curAngularSpeed(m_bulletMoveData.curMoveLifeTime) * deltaTime, axis);
		rotation = quaternion * m_bulletMoveData.curRotation;
		if (Macro.displayCollisionCheckBox)
		{
			Debug.DrawLine(m_bulletMoveData.curPos, m_bulletMoveData.curPos + rotation * Vector3.forward * 0.5f, Color.blue, 3f);
		}
		return rotation * Vector3.forward;
	}
}
