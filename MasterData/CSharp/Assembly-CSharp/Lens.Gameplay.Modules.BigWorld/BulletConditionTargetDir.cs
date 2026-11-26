using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BulletConditionTargetDir : BulletConditionBase
{
	public override bool MeetTheCondition()
	{
		BulletData bulletData = m_bulletConditionInfo.bulletLogicAgent.GetEntity()?.GetEntity<BulletEntity>()?.data;
		Vector3 zero = Vector3.zero;
		if (bulletData.curBulletTargetType == EBulletTargetType.SkillTargetPosition)
		{
			if (bulletData.skillTargetPosition == Vector3.zero)
			{
				return false;
			}
			zero = bulletData.skillTargetPosition - bulletData.curPos;
		}
		else if (bulletData.curBulletTargetType == EBulletTargetType.Custom)
		{
			zero = bulletData.bulletTargetPosition - bulletData.curPos;
		}
		else
		{
			if (bulletData == null || bulletData.lockTarget == null || !bulletData.lockTarget.IsValid())
			{
				return false;
			}
			zero = bulletData.lockTarget.GetEntity<AliveEntity>().transform.position - bulletData.curPos;
		}
		zero.y = 0f;
		Vector3 normalized = new Vector3(bulletData.curDir.x, 0f, bulletData.curDir.z).normalized;
		float num = normalized.x * zero.z - normalized.z * zero.x;
		switch (m_bulletConditionConfig.targetDirType)
		{
		case BulletConditionObject.ETargetDirType.Left:
			return num > 0.0001f;
		case BulletConditionObject.ETargetDirType.Right:
			return num < -0.0001f;
		case BulletConditionObject.ETargetDirType.Forward:
		{
			float num2 = Vector3.Dot(normalized, zero);
			if (Mathf.Abs(num) < 0.0001f)
			{
				return num2 > 0f;
			}
			return false;
		}
		default:
			return false;
		}
	}
}
