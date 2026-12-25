namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class NeedItemEventDecorate : EventDecorateBase
{
	public NeedItemEventDecorate(IPointEvent p1)
		: base(p1)
	{
	}

	public override bool _0024AoE(out int p1, int p2 = 0)
	{
		if (!base._0024AoE(out p1, p2))
		{
			return false;
		}
		if (!_0024Hxc(p2))
		{
			return true;
		}
		if (m_logicData == null)
		{
			p1 = 3101;
			return false;
		}
		IWayPointEnv wayPointEnv = m_event._0024foE()._0024aoE();
		if (p2 == 0)
		{
			for (int i = 0; i < m_logicData.OptionConsumeNeedItem.Count; i++)
			{
				if (m_logicData.OptionConsumeNeedItem.get_Item(i) == 0)
				{
					if (m_logicData.Option.get_Item(i) != 0)
					{
						return true;
					}
				}
				else if (wayPointEnv._0024zre(m_logicData.NeedItems))
				{
					return true;
				}
			}
			return false;
		}
		if (!wayPointEnv._0024zre(m_logicData.NeedItems))
		{
			p1 = 3002;
			return false;
		}
		return true;
	}

	public override void _0024CoE(int p1)
	{
		if (_0024Hxc(p1) && !m_dc._0024fmE(m_eventId, p1))
		{
			m_event._0024foE()._0024aoE()._0024Zre(m_eventId, m_logicData.NeedItems);
		}
		base._0024CoE(p1);
	}

	private bool _0024Hxc(int p1)
	{
		if (p1 == 0)
		{
			return true;
		}
		if (m_logicData == null)
		{
			return false;
		}
		if (m_logicData.OptionConsumeNeedItem.Count <= p1)
		{
			return false;
		}
		if (m_logicData.OptionConsumeNeedItem.get_Item(p1 - 1) == 0)
		{
			return false;
		}
		return true;
	}
}
