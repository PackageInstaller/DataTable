using Azur.Core.MMap;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class BulletConditionRotationAngle : BulletConditionBase
{
	public override bool MeetTheCondition()
	{
		BulletEntity bulletEntity = m_bulletConditionInfo.bulletLogicAgent.GetEntity()?.GetEntity<BulletEntity>();
		Quaternion initMoveRotation = bulletEntity.data.initMoveRotation;
		if (m_bulletConditionConfig.rotationInfos != null)
		{
			for (int i = 0; i < m_bulletConditionConfig.rotationInfos.Count; i++)
			{
				float num = 0f;
				ConfigRotationInfo configRotationInfo = m_bulletConditionConfig.rotationInfos[i];
				switch (configRotationInfo.rotationType)
				{
				case BulletConditionObject.ERotationType.X:
					num = CalculateRotationAroundAxis(initMoveRotation, bulletEntity.data.GetRotation(), Vector3.left);
					break;
				case BulletConditionObject.ERotationType.Y:
					num = CalculateRotationAroundAxis(initMoveRotation, bulletEntity.data.GetRotation(), Vector3.up);
					break;
				case BulletConditionObject.ERotationType.Z:
					num = CalculateRotationAroundAxis(initMoveRotation, bulletEntity.data.GetRotation(), Vector3.forward);
					break;
				}
				if (num < configRotationInfo.angle)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public float CalculateRotationAroundAxis(Quaternion start, Quaternion end, Vector3 axis)
	{
		(Quaternion.Inverse(start) * end).ToAngleAxis(out var angle, out var axis2);
		float num = Vector3.Dot(axis2.normalized, axis.normalized);
		return angle * num;
	}
}
