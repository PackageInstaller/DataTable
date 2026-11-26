using Azur.Core.MMap;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class BulletConditionBase : IClass
{
	protected BulletConditionHitInfo m_bulletConditionInfo;

	protected ConfigBulletConditionObject m_bulletConditionConfig;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void Init(BulletConditionHitInfo bulletConditionInfo, ConfigBulletConditionObject _bulletConditionObject)
	{
		m_bulletConditionInfo = bulletConditionInfo;
		m_bulletConditionConfig = _bulletConditionObject;
	}

	public abstract bool MeetTheCondition();

	public virtual bool CheckTarget(EntityHandle handle, BulletHitResult bulletHitResult)
	{
		AliveEntity entity = handle.GetEntity<AliveEntity>();
		if (entity == null || !entity.IsValid())
		{
			return false;
		}
		if (m_bulletConditionConfig.conditionType == EBulletConditionType.MoveToTargetEntityType || m_bulletConditionConfig.conditionType == EBulletConditionType.MoveToTargetEntityTypeCount)
		{
			if ((m_bulletConditionConfig.collisionEntityType & 0x20) != 0 && handle == m_bulletConditionInfo.bulletLogicAgent.GetEntity().GetEntity<BulletEntity>().data.detectTarget)
			{
				return true;
			}
			long num = 1L << (int)entity.data.entityType;
			if ((m_bulletConditionConfig.collisionEntityType & 1) != 0 && (num & 0x21044846) != 0L)
			{
				return true;
			}
			if ((m_bulletConditionConfig.collisionEntityType & 2) != 0 && (num & 0xC000000) != 0L)
			{
				return true;
			}
			if ((m_bulletConditionConfig.collisionEntityType & 0x40) != 0 && (num & 0x4000) != 0L)
			{
				return true;
			}
			if ((m_bulletConditionConfig.collisionEntityType & 4) != 0 && (num & 0x700000000L) != 0L)
			{
				return true;
			}
			if ((m_bulletConditionConfig.collisionEntityType & 8) != 0 && (bulletHitResult.collisionLayer & 0x3C1) != 0L)
			{
				return true;
			}
			if ((m_bulletConditionConfig.collisionEntityType & 0x10) != 0 && (bulletHitResult.collisionLayer & 0x301000) != 0L)
			{
				return true;
			}
			return false;
		}
		return false;
	}

	public virtual void OnReset()
	{
		m_bulletConditionInfo = null;
		m_bulletConditionConfig = default;
	}

	protected bool CheckLayer(int configLayer, int collisionLayer)
	{
		return BulletUtility.CheckLayer(configLayer, collisionLayer);
	}
}
