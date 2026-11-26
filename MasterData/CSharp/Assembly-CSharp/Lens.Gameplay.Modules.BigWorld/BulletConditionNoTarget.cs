namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class BulletConditionNoTarget : BulletConditionBase
{
	public override bool MeetTheCondition()
	{
		return (m_bulletConditionInfo.bulletLogicAgent.GetEntity()?.GetEntity<BulletEntity>())?.data.lockTarget == null;
	}
}
