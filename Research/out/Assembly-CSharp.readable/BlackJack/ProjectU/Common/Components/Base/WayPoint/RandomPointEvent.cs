namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class RandomPointEvent : PointEventBase
{
	protected RandomEvent m_randomInfo;

	public RandomPointEvent(RandomEvent p1, IEventDataContainer p2, IEventOwner p3)
		: base(p1.EventId, p2, p3)
	{
		m_randomInfo = p1;
	}

	public override bool _0024boE()
	{
		return true;
	}

	public override bool _0024BoE(byte p1 = 0)
	{
		return false;
	}

	public override void _0024CoE(int p1)
	{
		if (m_randomInfo != null)
		{
			m_owner._0024aoE()._0024ARe(m_randomInfo.WayPointId, m_randomInfo.EventId);
		}
		else
		{
			DebugUtility._0024WDb("random event is null");
		}
	}
}
