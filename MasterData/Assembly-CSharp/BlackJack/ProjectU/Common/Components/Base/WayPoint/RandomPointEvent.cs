namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class RandomPointEvent : PointEventBase
{
	protected RandomEvent m_randomInfo;

	public RandomPointEvent(RandomEvent _1, IEventDataContainer _1, IEventOwner _1)
		: base(_1.EventId, _1, _1)
	{
		m_randomInfo = _1;
	}

	public override bool _0024JME()
	{
		return true;
	}

	public override bool _0024kME(byte _1 = 0)
	{
		return false;
	}

	public override void _0024lME(int _1)
	{
		if (m_randomInfo != null)
		{
			m_owner._0024IME()._0024Lqe(m_randomInfo.WayPointId, m_randomInfo.EventId);
		}
		else
		{
			DebugUtility._0024rdb("random event is null");
		}
	}
}
