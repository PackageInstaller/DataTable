using System.Collections.Generic;
using Azur.Core.MMap;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Modules.BigWorld;

public class LinkBulletShoot : BulletShoot
{
	protected EntityHandle m_linkBulletEntity;

	protected List<EntityHandle> m_linkTargets;

	protected ConfigBulletConfig m_linkBulletConfig;

	protected List<EntityHandle> m_waitLinkTargets;

	private bool m_shoot;

	private bool m_shootComplete;

	private int m_nodeCount;

	private int m_lintShotIndex;

	public override bool IsEmpty
	{
		get
		{
			if (m_nodeCount < m_bulletShootDataConfig.bullets.Count || !m_shootComplete)
			{
				return !owner.CanShoot;
			}
			return true;
		}
	}

	public override void OnInit(IShootOwner _owner, ConfigBulletShootDataConfig bulletShootDataConfig, BulletShootCallBack bulletShootCallBack, BulletShootManager.BulletSourceInfo sourceInfo, int shootTargetEntityId, EntityHandle _detectTarget)
	{
		base.OnInit(_owner, bulletShootDataConfig, bulletShootCallBack, sourceInfo, shootTargetEntityId, _detectTarget);
		m_linkBulletConfig = SkillConfigManager.GetBulletConfig((uint)bulletShootDataConfig.linkBulletId);
		m_linkTargets = ListPool<EntityHandle>.Get();
		m_waitLinkTargets = ListPool<EntityHandle>.Get();
		m_lintShotIndex = -1;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_lintShotIndex = -1;
		if (m_linkTargets != null)
		{
			m_linkTargets.Clear();
			ListPool<EntityHandle>.Release(m_linkTargets);
			m_linkTargets = null;
		}
		if (m_waitLinkTargets != null)
		{
			m_waitLinkTargets.Clear();
			ListPool<EntityHandle>.Release(m_waitLinkTargets);
			m_waitLinkTargets = null;
		}
		m_shoot = false;
		m_shootComplete = false;
		m_linkBulletEntity = null;
		m_nodeCount = 0;
	}

	public override void Shot(float curTime)
	{
		OnBatchShot();
	}

	public override void AddBullet(EntityHandle bullet)
	{
		base.AddBullet(bullet);
		m_nodeCount++;
		int shotIndex = bullet.GetData<BulletData>().shotIndex;
		if (m_lintShotIndex == -1)
		{
			if (shotIndex == 0)
			{
				AddLink(bullet);
			}
			else
			{
				OnAddWaitBullet(bullet);
			}
		}
		else if (m_lintShotIndex + 1 == shotIndex)
		{
			AddLink(bullet);
		}
		else
		{
			OnAddWaitBullet(bullet);
		}
		Shot();
	}

	private void OnAddWaitBullet(EntityHandle bullet)
	{
		m_waitLinkTargets.Add(bullet);
		m_waitLinkTargets.Sort(OnSortWait);
		EntityHandle entityHandle = m_waitLinkTargets.get_Item(0);
		int shotIndex = entityHandle.GetData<BulletData>().shotIndex;
		if (m_lintShotIndex == -1 && shotIndex == 0)
		{
			m_waitLinkTargets.RemoveAt(0);
			AddLink(entityHandle);
		}
		else
		{
			ProcessWaitList();
		}
	}

	private void ProcessWaitList()
	{
		while (m_waitLinkTargets.Count > 0)
		{
			EntityHandle entityHandle = m_waitLinkTargets.get_Item(0);
			int shotIndex = entityHandle.GetData<BulletData>().shotIndex;
			if (m_lintShotIndex + 1 == shotIndex)
			{
				m_waitLinkTargets.RemoveAt(0);
				AddLink(entityHandle);
				continue;
			}
			break;
		}
	}

	private int OnSortWait(EntityHandle x, EntityHandle y)
	{
		return x.GetData<BulletData>().shotIndex.CompareTo(y.GetData<BulletData>().shotIndex);
	}

	private void AddLink(EntityHandle bullet)
	{
		m_lintShotIndex = bullet.GetData<BulletData>().shotIndex;
		if (m_linkBulletEntity != null && m_linkBulletEntity.IsValid())
		{
			AddLinkBulletTargetArgs addLinkBulletTargetArgs = ClassManager.Get<AddLinkBulletTargetArgs>();
			addLinkBulletTargetArgs.bullet = bullet;
			m_linkBulletEntity.GetEntity<LinkBulletEntity>().Transmit(ETransmitType.AddBulletLinkTarget, addLinkBulletTargetArgs);
			ClassManager.Free(addLinkBulletTargetArgs);
		}
		else
		{
			m_linkTargets.Add(bullet);
		}
	}

	private void Shot()
	{
		if (m_shoot)
		{
			return;
		}
		bool flag = false;
		switch (m_linkBulletConfig.linkBulletInfo.startPointType)
		{
		case LinkBulletInfo.EStartPointType.Owner:
		case LinkBulletInfo.EStartPointType.Shooter:
			if (m_lintShotIndex == 0)
			{
				flag = true;
			}
			break;
		case LinkBulletInfo.EStartPointType.FirstBullet:
			if (m_lintShotIndex == 1)
			{
				flag = true;
			}
			break;
		}
		if (flag)
		{
			BulletBornInfo item = new BulletBornInfo
			{
				bulletId = m_bulletShootDataConfig.linkBulletId,
				bornRotation = Quaternion.identity,
				bornDir = Vector3.zero,
				bornPosition = Vector3.zero,
				bornShootMatrix = Matrix4x4.zero,
				bornShootOwnerMatrix = m_shootOwnerMatrix,
				sourceInfo = sourceInfo,
				shootTargetEntityId = m_shootTargetEntityID
			};
			if (m_linkBulletConfig.linkBulletInfo.startPointType == LinkBulletInfo.EStartPointType.FirstBullet)
			{
				item.linkTargetCount = m_bulletShootDataConfig.bullets.Count - 1;
			}
			else
			{
				item.linkTargetCount = m_bulletShootDataConfig.bullets.Count;
			}
			m_bulletBornInfos.Add(item);
			m_shoot = true;
		}
	}

	public void SetLinkBullet(EntityHandle bulletHandle)
	{
		m_linkBulletEntity = bulletHandle;
		if (m_linkBulletConfig.linkBulletInfo.startPointType == LinkBulletInfo.EStartPointType.FirstBullet)
		{
			m_linkBulletEntity.GetData<LinkBulletData>().SetTargetCount(m_bulletShootDataConfig.bullets.Count - 1);
		}
		else
		{
			m_linkBulletEntity.GetData<LinkBulletData>().SetTargetCount(m_bulletShootDataConfig.bullets.Count);
		}
		if (m_linkTargets.Count > 0)
		{
			foreach (EntityHandle linkTarget in m_linkTargets)
			{
				AddLinkBulletTargetArgs addLinkBulletTargetArgs = ClassManager.Get<AddLinkBulletTargetArgs>();
				addLinkBulletTargetArgs.bullet = linkTarget;
				m_linkBulletEntity.GetEntity<LinkBulletEntity>().Transmit(ETransmitType.AddBulletLinkTarget, addLinkBulletTargetArgs);
				ClassManager.Free(addLinkBulletTargetArgs);
			}
			m_linkTargets.Clear();
			ProcessWaitList();
		}
		m_shootComplete = true;
	}
}
