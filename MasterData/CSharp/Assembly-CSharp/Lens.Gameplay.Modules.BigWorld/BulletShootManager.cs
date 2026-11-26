using System.Collections.Generic;
using Azur.Core.MMap;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld;

public class BulletShootManager : Singleton<BulletShootManager>
{
	public struct BulletSourceInfo
	{
		public ulong relatedIndex;

		public int sourceId;

		public SkillVerifyType skillVerifyType;

		public string behaviorName;
	}

	private List<IBulletShootAgent> m_shootAgents = new List<IBulletShootAgent>();

	private Dictionary<int, IBulletShootAgent> m_linkShootAgents = new Dictionary<int, IBulletShootAgent>();

	private int linkGroupId = 100000;

	public static void CreateBulletShot(BulletShootOwner _owner, ConfigBulletShootDataConfig _bulletShootConfig, BulletSourceInfo bulletSourceInfo, int shootTargetEntityId = 0, EntityHandle detectTarget = null)
	{
		BulletShoot bulletShoot = null;
		switch (_bulletShootConfig.shotLayoutType)
		{
		case EShotLayoutType.CircularBullet:
			bulletShoot = ClassManager.Get<CirularBulletShoot>();
			break;
		case EShotLayoutType.SectorBullet:
			bulletShoot = ClassManager.Get<SectorBulletShoot>();
			break;
		case EShotLayoutType.ParallelBullet:
			bulletShoot = ClassManager.Get<ParallelBulletShoot>();
			break;
		case EShotLayoutType.Ring:
			bulletShoot = ClassManager.Get<RingBulletShoot>();
			break;
		}
		if (bulletShoot != null)
		{
			int key = 0;
			if (_bulletShootConfig.buildLink)
			{
				key = GenerateLinkGroupId();
				LinkBulletShoot linkBulletShoot = ClassManager.Get<LinkBulletShoot>();
				linkBulletShoot.SetLinkGroupId(key);
				BulletShotAgent bulletShotAgent = ClassManager.Get<BulletShotAgent>();
				linkBulletShoot.RegisterBatchCreateComplete(OnBatchCreateComplete);
				linkBulletShoot.OnInit(_owner, _bulletShootConfig, OnBulletBorn, bulletSourceInfo, shootTargetEntityId, detectTarget);
				bulletShotAgent.bulletShoot = linkBulletShoot;
				bulletShotAgent.Init();
				Singleton<BulletShootManager>.p_instance.m_linkShootAgents.Add(key, bulletShotAgent);
				Singleton<BulletShootManager>.p_instance.m_shootAgents.Add(bulletShotAgent);
			}
			bulletShoot.SetLinkGroupId(key);
			BulletShotAgent bulletShotAgent2 = ClassManager.Get<BulletShotAgent>();
			_owner.shootTargetEntityId = shootTargetEntityId;
			bulletShoot.RegisterBatchCreateComplete(OnBatchCreateComplete);
			bulletShoot.OnInit(_owner, _bulletShootConfig, OnBulletBorn, bulletSourceInfo, shootTargetEntityId, detectTarget);
			bulletShotAgent2.bulletShoot = bulletShoot;
			Singleton<BulletShootManager>.p_instance.m_shootAgents.Add(bulletShotAgent2);
			bulletShotAgent2.Init();
		}
	}

	private static int GenerateLinkGroupId()
	{
		return ++Singleton<BulletShootManager>.p_instance.linkGroupId;
	}

	private static void OnBulletBorn(BulletBornInfo bulletborninfo, IShootOwner _shootOwner, EntityHandle _detectTarget)
	{
		EntityManager.CreateBullet(bulletborninfo, _shootOwner, _detectTarget);
	}

	public static void OnBulletCreateSuccess(EntityHandle bulletEntity)
	{
		BulletEntity entity = bulletEntity.GetEntity<BulletEntity>();
		if (entity.data.linkGroupId > 0 && Singleton<BulletShootManager>.p_instance.m_linkShootAgents.TryGetValue(entity.data.linkGroupId, out var value))
		{
			if (entity.data.bulletConfig.bulletType == EBulletType.NormalBullet)
			{
				value.bulletShoot.AddBullet(bulletEntity);
			}
			else if (value.bulletShoot is LinkBulletShoot linkBulletShoot)
			{
				linkBulletShoot.SetLinkBullet(bulletEntity);
			}
		}
	}

	private static void OnBatchCreateComplete()
	{
		EntityManager.BatchCreateBullet();
	}

	public override void Update()
	{
		base.Update();
		UpdateBulletShoot();
	}

	public override void ExitGame()
	{
		base.ExitGame();
		Clear();
	}

	public static void Clear()
	{
		foreach (IBulletShootAgent shootAgent in Singleton<BulletShootManager>.p_instance.m_shootAgents)
		{
			ClassManager.Free(shootAgent);
		}
		Singleton<BulletShootManager>.p_instance.m_shootAgents.Clear();
	}

	private void UpdateBulletShoot()
	{
		for (int num = m_shootAgents.Count - 1; num >= 0; num--)
		{
			IBulletShootAgent bulletShootAgent = m_shootAgents.get_Item(num);
			if (bulletShootAgent.bulletShoot.IsEmpty)
			{
				m_shootAgents.RemoveAt(num);
				ClassManager.Free(bulletShootAgent);
			}
		}
		for (int i = 0; i < m_shootAgents.Count; i++)
		{
			m_shootAgents.get_Item(i).UpdateTime();
		}
	}
}
