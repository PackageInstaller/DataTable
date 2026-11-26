using Azur.Core.MMap;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;

namespace Lens.Gameplay.Modules.BigWorld;

public class BulletLoopCondition : BulletConditionBase
{
	private int m_loopCount;

	private int m_delayTime;

	private int m_totalTime;

	private int m_loopInterval;

	private int m_curLoopCount;

	private int m_curLoopTime;

	private BulletConditionObject.LoopType m_loopType;

	private bool m_end;

	public override void Init(BulletConditionHitInfo bulletConditionInfo, ConfigBulletConditionObject _bulletConditionObject)
	{
		base.Init(bulletConditionInfo, _bulletConditionObject);
		m_curLoopCount = 0;
		m_curLoopTime = 0;
		m_loopCount = m_bulletConditionConfig.loopCount;
		m_delayTime = m_bulletConditionConfig.delayTime;
		m_totalTime = m_bulletConditionConfig.totalTime;
		m_loopInterval = m_bulletConditionConfig.loopInterval;
		m_loopType = m_bulletConditionConfig.loopType;
		m_end = false;
	}

	public override bool MeetTheCondition()
	{
		if (m_end)
		{
			return false;
		}
		float lifeTime = m_bulletConditionInfo.bulletLogicAgent.GetEntity().GetData<BulletData>().lifeTime;
		if (m_delayTime > 0 && lifeTime * 1000f < (float)m_delayTime)
		{
			return false;
		}
		if (m_curLoopCount == 0)
		{
			m_curLoopCount++;
			return true;
		}
		m_curLoopTime = (int)(lifeTime * 1000f - (float)m_delayTime);
		int num = m_curLoopCount * m_loopInterval;
		switch (m_loopType)
		{
		case BulletConditionObject.LoopType.TotalTime:
			if (m_curLoopTime >= m_totalTime)
			{
				m_end = true;
			}
			break;
		case BulletConditionObject.LoopType.LoopCount:
			if (m_curLoopCount >= m_loopCount)
			{
				m_end = true;
			}
			break;
		}
		if (m_curLoopTime > num)
		{
			m_curLoopCount++;
			return true;
		}
		return false;
	}
}
