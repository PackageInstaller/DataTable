using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class OptionEventDecorate : EventDecorateBase
{
	public static bool _0024nwc(int _1)
	{
		ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(_1);
		if (configDataWayPointEventLogicFuncInfo == null)
		{
			return false;
		}
		return configDataWayPointEventLogicFuncInfo.Option.Count > 0;
	}

	public OptionEventDecorate(IPointEvent _1)
		: base(_1)
	{
	}

	public override bool _0024jME(out int _1, int _1 = 0)
	{
		if (!base._0024jME(out _1, _1))
		{
			return false;
		}
		if (_0024owc())
		{
			_1 = 3121;
			return false;
		}
		return true;
	}

	public override void _0024lME(int _1)
	{
		m_dc._0024rKE(m_eventId, _1);
		base._0024lME(_1);
	}

	public bool _0024Nwc()
	{
		if (m_logicData == null || m_logicData.Option.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < m_logicData.Option.Count; i++)
		{
			if (m_logicData.Option.get_Item(i) != 0 && !m_dc._0024NKE(m_eventId, i + 1))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024owc()
	{
		if (_0024Nwc())
		{
			return m_logicData.IsCompleteOnceOptionDisappear;
		}
		return false;
	}

	public int _0024Owc()
	{
		if (m_logicData == null || m_logicData.Option.Count == 0)
		{
			return 0;
		}
		return m_logicData.Option.Count;
	}
}
