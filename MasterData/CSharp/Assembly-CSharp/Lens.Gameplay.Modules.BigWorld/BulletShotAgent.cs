using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class BulletShotAgent : IBulletShootAgent, IClass
{
	private float m_remainder;

	private readonly LiteTimer m_updateTimer = new LiteTimer();

	public float curTime { get; private set; }

	public BulletShoot bulletShoot { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void UpdateTime()
	{
		if (bulletShoot == null || bulletShoot.owner == null)
		{
			return;
		}
		AliveEntity aliveEntity = (bulletShoot.owner as BulletShootOwner)?.SkillOwner.GetEntity<AliveEntity>();
		if (aliveEntity != null && aliveEntity.IsValid())
		{
			m_updateTimer.Update(TimeManager.globalTimeAsDouble);
			AliveData data = aliveEntity.data;
			float num = (data.isIgnoreGlobalTimeScale ? 1f : TimeScaleManager.GetTimeScale(data.campType, data.entityType));
			SkillUtility.UpdateSkillFrame(m_updateTimer.deltaTime * num, ref m_remainder, out var _updateCount);
			for (int i = 0; i < _updateCount; i++)
			{
				curTime += TimeManager.fixedDeltaTime;
				bulletShoot?.Shot(curTime);
			}
		}
	}

	public void Init()
	{
		bulletShoot?.Shot(curTime);
	}

	public void OnReset()
	{
		if (bulletShoot != null)
		{
			ClassManager.Free(bulletShoot);
			bulletShoot = null;
		}
		curTime = 0f;
		m_remainder = 0f;
		m_updateTimer.OnReset();
	}
}
