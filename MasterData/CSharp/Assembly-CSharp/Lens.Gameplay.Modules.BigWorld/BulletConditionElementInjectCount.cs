namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class BulletConditionElementInjectCount : BulletConditionBase
{
	public override bool MeetTheCondition()
	{
		if (m_bulletConditionInfo.GetElementInjectCount(m_bulletConditionConfig.elementId, m_bulletConditionConfig.sumInjectCount) < m_bulletConditionConfig.injectCount)
		{
			return false;
		}
		return true;
	}
}
