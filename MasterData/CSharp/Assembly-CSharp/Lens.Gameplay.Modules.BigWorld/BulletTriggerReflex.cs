using System.Collections.Generic;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class BulletTriggerReflex : BulletTriggerBase
{
	private List<RaycastHit> m_hitInfos = new List<RaycastHit>();

	protected override void OnDoAction(BulletActionActuator bulletActionActuator)
	{
		m_hitInfos.Clear();
		LineRaycast raycast = new LineRaycast
		{
			origin = bulletData.GetPosition() + -bulletData.curDir.normalized * 0.5f,
			dir = bulletData.curDir,
			maxDistance = 10f
		};
		CollisionManager.Raycast(raycast, m_hitInfos, -1);
		RaycastHit raycastHit = default;
		bool flag = false;
		if (m_hitInfos == null || m_hitInfos.Count <= 0)
		{
			return;
		}
		int count = m_hitInfos.Count;
		float num = float.MaxValue;
		for (int i = 0; i < count; i++)
		{
			RaycastHit raycastHit2 = m_hitInfos.get_Item(i);
			if (!(raycastHit2.collider == null))
			{
				CollisionSoundTag soundTagComponent = WorldSceneManager.GetSoundTagComponent(raycastHit2.collider);
				if (soundTagComponent != null && BulletUtility.CheckLayer(m_bulletActionConfig.actionReflexBulletParameter.collisionLayer, (int)soundTagComponent.colliderType) && Vector3.SqrMagnitude(raycastHit2.point - raycast.origin) < num)
				{
					flag = true;
					raycastHit = raycastHit2;
				}
			}
		}
		if (!flag)
		{
			return;
		}
		Vector3 normalized = raycastHit.normal.normalized;
		switch (m_bulletActionConfig.actionReflexBulletParameter.reflex)
		{
		case BulletActionObject.ActionReflexBulletParameter.ReflexDir.Normal:
			Reflex(normalized.normalized);
			break;
		case BulletActionObject.ActionReflexBulletParameter.ReflexDir.IncidenceAngle:
			Reflex(Vector3.Reflect(bulletData.curDir, normalized).normalized);
			break;
		case BulletActionObject.ActionReflexBulletParameter.ReflexDir.WorldUp:
		{
			Vector3 normalized2 = Vector3.Reflect(bulletData.curDir, Vector3.up).normalized;
			if (Vector3.Angle(normalized, normalized2) < 90f)
			{
				Reflex(normalized2);
			}
			else
			{
				Reflex(normalized);
			}
			break;
		}
		}
	}

	private void Reflex(Vector3 dir)
	{
		BulletEntity entity = m_bulletLogicAgent.GetEntity().GetEntity<BulletEntity>();
		BulletData bulletData = entity?.data;
		if (entity != null && bulletData != null)
		{
			if (Macro.displayCollisionCheckBox)
			{
				VisualizeDebugManager.DrawLine(entity.transform.position, entity.transform.position + dir * 2f, Color.yellow, 3f);
			}
			bulletData.SetBornDir(dir);
			bulletData.SetCurDir(dir);
			bulletData.SetBornRotation(Quaternion.LookRotation(dir));
			bulletData.SetCurMoveLifeTime(0f);
			entity.SetRotation(bulletData.bornRotation);
			ServiceProxy.Instance.Get<BulletService>().SendBulletChange(entity.data.ownerUid, bulletData.UUID, 4, entity.data.curPos, entity.data.curDir, bulletData.verifyInfo, triggerActionIndex, 0uL);
		}
	}
}
