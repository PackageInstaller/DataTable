using System;
using Azur.Core.MMap;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class SectorBulletShoot : BulletShoot
{
	protected override void OnShot(ConfigBulletBornConfig bornConfig)
	{
		base.OnShot(bornConfig);
		float num = (float)(-(m_bulletShootDataConfig.bulletCount - 1)) / 2f;
		num += (float)bornConfig.shootSlotId;
		float num2 = m_bulletShootDataConfig.angle * num;
		Vector3 euler = new Vector3(0f, num2, 0f);
		float radius = m_bulletShootDataConfig.radius;
		Matrix4x4 shotPointMatrix4x = owner.GetShotPointMatrix4x4(m_bulletShootDataConfig);
		BulletBornInfo item = new BulletBornInfo
		{
			bulletId = bornConfig.bulletId,
			bornRotation = shotPointMatrix4x.rotation * Quaternion.Euler(euler)
		};
		Vector3 normalized = (item.bornRotation * Vector3.forward).normalized;
		if (m_bulletShootDataConfig.horizontalY)
		{
			normalized.y = 0f;
			normalized = normalized.normalized;
			item.bornRotation = Quaternion.Euler(0f, item.bornRotation.eulerAngles.y, 0f);
		}
		item.bornDir = normalized;
		float x = radius * Mathf.Sin(num2 * (MathF.PI / 180f));
		float z = radius * Mathf.Cos(num2 * (MathF.PI / 180f));
		item.bornPosition = shotPointMatrix4x.MultiplyPoint3x4(new Vector3(x, 0f, z));
		item.bornShootMatrix = shotPointMatrix4x;
		item.bornShootOwnerMatrix = m_shootOwnerMatrix;
		item.sourceInfo = sourceInfo;
		item.shootTargetEntityId = m_shootTargetEntityID;
		m_bulletBornInfos.Add(item);
	}
}
