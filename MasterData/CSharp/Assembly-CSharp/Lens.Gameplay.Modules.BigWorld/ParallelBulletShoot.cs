using Azur.Core.MMap;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class ParallelBulletShoot : BulletShoot
{
	protected override void OnShot(ConfigBulletBornConfig bornConfig)
	{
		base.OnShot(bornConfig);
		float num = (float)(-(m_bulletShootDataConfig.bulletCount - 1)) / 2f;
		num += (float)bornConfig.shootSlotId;
		Vector3 point = new Vector3(num * m_bulletShootDataConfig.horDistance, 0f, 0f);
		Matrix4x4 shotPointMatrix4x = owner.GetShotPointMatrix4x4(m_bulletShootDataConfig);
		BulletBornInfo item = new BulletBornInfo
		{
			bulletId = bornConfig.bulletId,
			bornRotation = shotPointMatrix4x.rotation
		};
		Vector3 normalized = (item.bornRotation * Vector3.forward).normalized;
		if (m_bulletShootDataConfig.horizontalY)
		{
			normalized.y = 0f;
			normalized = normalized.normalized;
			item.bornRotation = Quaternion.Euler(0f, item.bornRotation.eulerAngles.y, 0f);
		}
		item.bornDir = normalized;
		item.bornPosition = shotPointMatrix4x.MultiplyPoint3x4(point);
		item.bornShootMatrix = shotPointMatrix4x;
		item.bornShootOwnerMatrix = m_shootOwnerMatrix;
		item.sourceInfo = sourceInfo;
		item.shootTargetEntityId = m_shootTargetEntityID;
		m_bulletBornInfos.Add(item);
	}
}
