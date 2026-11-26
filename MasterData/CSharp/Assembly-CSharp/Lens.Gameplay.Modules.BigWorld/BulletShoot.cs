using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Pool;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class BulletShoot : IClass
{
	public delegate void BulletShootCallBack(BulletBornInfo bulletBornInfo, IShootOwner shootOwner, EntityHandle detectHandle);

	protected ConfigBulletShootDataConfig m_bulletShootDataConfig;

	private HashSet<int> m_shotSlots;

	protected float m_startTime;

	protected Matrix4x4 m_shootOwnerMatrix;

	protected int m_shootTargetEntityID;

	protected BulletShootManager.BulletSourceInfo sourceInfo;

	protected List<BulletBornInfo> m_bulletBornInfos = new List<BulletBornInfo>(16);

	protected int m_shotIndex;

	public virtual bool IsEmpty
	{
		get
		{
			if (m_shotSlots.Count < m_bulletShootDataConfig.bulletCount)
			{
				return !owner.CanShoot;
			}
			return true;
		}
	}

	public ConfigBulletShootDataConfig bulletShootDataConfig => m_bulletShootDataConfig;

	public IShootOwner owner { get; protected set; }

	public EntityHandle detectTarget { get; protected set; }

	public int linkGroupId { get; protected set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	protected BulletShootCallBack m_bulletShootCallBack { get; private set; }

	protected Action m_onBatchCreateComplete { get; private set; }

	public virtual void OnReset()
	{
		if (owner is IClass obj)
		{
			ClassManager.Free(obj);
		}
		owner = null;
		AzurCollectionPool<HashSet<int>, int>.Release(m_shotSlots);
		m_shotSlots.Clear();
		m_shotSlots = null;
		m_startTime = 0f;
		m_bulletShootDataConfig = default;
		m_shootOwnerMatrix = Matrix4x4.identity;
		m_shootTargetEntityID = 0;
		m_bulletBornInfos.Clear();
		m_bulletShootCallBack = null;
		m_onBatchCreateComplete = null;
		linkGroupId = 0;
		m_shotIndex = 0;
	}

	public void SetLinkGroupId(int linkGroupId)
	{
		this.linkGroupId = linkGroupId;
	}

	public void RegisterBatchCreateComplete(Action onBatchCreateComplete)
	{
		m_onBatchCreateComplete = (Action)Delegate.Combine(m_onBatchCreateComplete, onBatchCreateComplete);
	}

	public virtual void OnInit(IShootOwner _owner, ConfigBulletShootDataConfig bulletShootDataConfig, BulletShootCallBack bulletShootCallBack, BulletShootManager.BulletSourceInfo sourceInfo, int shootTargetEntityId, EntityHandle _detectTarget)
	{
		owner = _owner;
		detectTarget = _detectTarget;
		this.sourceInfo = sourceInfo;
		m_shotSlots = AzurCollectionPool<HashSet<int>, int>.Get();
		m_bulletShootDataConfig = bulletShootDataConfig;
		m_bulletShootCallBack = bulletShootCallBack;
		m_shootOwnerMatrix = _owner.GetShootMatrix4x4();
		m_shootTargetEntityID = shootTargetEntityId;
		m_bulletBornInfos.Clear();
	}

	public virtual void Shot(float curTime)
	{
		int bulletCount = m_bulletShootDataConfig.bulletCount;
		if (m_shotSlots.Count >= bulletCount)
		{
			return;
		}
		for (int i = 0; i < bulletCount; i++)
		{
			ConfigBulletBornConfig bornConfig = m_bulletShootDataConfig.bullets[i];
			if (!m_shotSlots.Contains(bornConfig.shootSlotId) && curTime >= m_startTime + (float)bornConfig.delayTime / 1000f)
			{
				OnShot(bornConfig);
			}
		}
		OnBatchShot();
	}

	protected virtual void OnBatchShot()
	{
		if (m_bulletBornInfos.Count > 0)
		{
			for (int i = 0; i < m_bulletBornInfos.Count; i++)
			{
				BulletBornInfo bulletBornInfo = m_bulletBornInfos.get_Item(i);
				bulletBornInfo.linkGroupId = linkGroupId;
				bulletBornInfo.shotIndex = m_shotIndex;
				m_bulletBornInfos.set_Item(i, bulletBornInfo);
				m_shotIndex++;
				m_bulletShootCallBack?.Invoke(bulletBornInfo, owner, detectTarget);
			}
			m_bulletBornInfos.Clear();
			m_onBatchCreateComplete?.Invoke();
		}
	}

	public virtual void AddBullet(EntityHandle bullet)
	{
	}

	protected virtual void OnShot(ConfigBulletBornConfig bornConfig)
	{
		m_shotSlots.Add(bornConfig.shootSlotId);
	}
}
