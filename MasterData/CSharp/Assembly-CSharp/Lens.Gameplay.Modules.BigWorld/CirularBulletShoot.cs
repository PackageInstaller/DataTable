using System;
using Azur.Core.MMap;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class CirularBulletShoot : BulletShoot
{
	protected override void OnShot(ConfigBulletBornConfig bornConfig)
	{
		base.OnShot(bornConfig);
		float num = m_bulletShootDataConfig.angle * (float)bornConfig.shootSlotId;
		float radius = m_bulletShootDataConfig.radius;
		Matrix4x4 shotPointMatrix4x = owner.GetShotPointMatrix4x4(m_bulletShootDataConfig);
		float x = radius * Mathf.Sin(num * (MathF.PI / 180f));
		float y = radius * Mathf.Cos(num * (MathF.PI / 180f));
		BulletBornInfo item = new BulletBornInfo
		{
			bulletId = bornConfig.bulletId,
			bornPosition = shotPointMatrix4x.MultiplyPoint3x4(new Vector3(x, y, 0f))
		};
		float f = num * (MathF.PI / 180f);
		float num2 = Mathf.Sin(f);
		float x2 = Mathf.Cos(f);
		Vector3 vector = new Vector3(x2, 0f - num2, 0f);
		Quaternion quaternion;
		if (m_bulletShootDataConfig.isLocalRotation)
		{
			quaternion = shotPointMatrix4x.rotation * Quaternion.AngleAxis(m_bulletShootDataConfig.bulletCircleAngle, vector) * Quaternion.Euler(0f, 0f, 0f - num);
		}
		else
		{
			Vector3 axis = shotPointMatrix4x.rotation * vector;
			quaternion = Quaternion.AngleAxis(m_bulletShootDataConfig.bulletCircleAngle, axis) * shotPointMatrix4x.rotation;
		}
		Vector3 normalized = (quaternion * Vector3.forward).normalized;
		item.bornRotation = quaternion;
		if (m_bulletShootDataConfig.horizontalY)
		{
			normalized.y = 0f;
			normalized = normalized.normalized;
			item.bornRotation = Quaternion.Euler(0f, item.bornRotation.eulerAngles.y, 0f);
		}
		item.bornDir = normalized;
		item.bornShootMatrix = shotPointMatrix4x;
		item.bornShootOwnerMatrix = m_shootOwnerMatrix;
		item.sourceInfo = sourceInfo;
		item.shootTargetEntityId = m_shootTargetEntityID;
		m_bulletBornInfos.Add(item);
	}
}
