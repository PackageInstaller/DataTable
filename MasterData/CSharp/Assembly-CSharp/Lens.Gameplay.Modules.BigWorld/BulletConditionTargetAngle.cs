using Azur.Core.MMap;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BulletConditionTargetAngle : BulletConditionBase
{
	public override bool MeetTheCondition()
	{
		BulletData bulletData = m_bulletConditionInfo.bulletLogicAgent.GetEntity()?.GetEntity<BulletEntity>()?.data;
		if (bulletData != null && !m_bulletConditionConfig.useBulletTarget && bulletData.lockTarget != null && bulletData.lockTarget.IsValid())
		{
			Vector3 to = bulletData.lockTarget.GetEntity<AliveEntity>().transform.position - bulletData.curPos;
			float num = Vector3.Angle(bulletData.curDir, to);
			ConfigFloatValueInfo targetAngleInfo = m_bulletConditionConfig.targetAngleInfo;
			if (num >= targetAngleInfo.minDistance)
			{
				return num <= targetAngleInfo.maxDistance;
			}
			return false;
		}
		if (bulletData != null && m_bulletConditionConfig.useBulletTarget)
		{
			Vector3 to2 = bulletData.bulletTargetPosition - bulletData.curPos;
			float num2 = Vector3.Angle(bulletData.curDir, to2);
			ConfigFloatValueInfo targetAngleInfo2 = m_bulletConditionConfig.targetAngleInfo;
			if (num2 >= targetAngleInfo2.minDistance)
			{
				return num2 <= targetAngleInfo2.maxDistance;
			}
			return false;
		}
		return false;
	}
}
