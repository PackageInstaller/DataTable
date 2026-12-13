namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class NeedItemEventDecorate : EventDecorateBase
{
	public NeedItemEventDecorate(IPointEvent _1)
		: base(_1)
	{
	}

	public override bool _0024SfE(out int _1, int _1 = 0)
	{
		if (!base._0024SfE(out _1, _1))
		{
			return false;
		}
		if (!_0024QRc(_1))
		{
			return true;
		}
		if (m_logicData == null)
		{
			_1 = 3101;
			return false;
		}
		IWayPointEnv wayPointEnv = m_event._0024xfE()._0024sfE();
		if (_1 == 0)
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
				else if (wayPointEnv._0024qJe(m_logicData.NeedItems))
				{
					return true;
				}
			}
			return false;
		}
		if (!wayPointEnv._0024qJe(m_logicData.NeedItems))
		{
			_1 = 3002;
			return false;
		}
		return true;
	}

	public override void _0024UfE(int _1)
	{
		if (_0024QRc(_1) && !m_dc._0024xdE(m_eventId, _1))
		{
			m_event._0024xfE()._0024sfE()._0024QJe(m_eventId, m_logicData.NeedItems);
		}
		base._0024UfE(_1);
	}

	private bool _0024QRc(int _1)
	{
		if (_1 == 0)
		{
			return true;
		}
		if (m_logicData == null)
		{
			return false;
		}
		if (m_logicData.OptionConsumeNeedItem.Count <= _1)
		{
			return false;
		}
		if (m_logicData.OptionConsumeNeedItem.get_Item(_1 - 1) == 0)
		{
			return false;
		}
		return true;
	}
}
