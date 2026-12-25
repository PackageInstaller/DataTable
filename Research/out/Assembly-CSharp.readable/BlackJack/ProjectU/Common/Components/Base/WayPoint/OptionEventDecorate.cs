using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class OptionEventDecorate : EventDecorateBase
{
	public static bool _0024ixc(int p1)
	{
		ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(p1);
		if (configDataWayPointEventLogicFuncInfo == null)
		{
			return false;
		}
		return configDataWayPointEventLogicFuncInfo.Option.Count > 0;
	}

	public OptionEventDecorate(IPointEvent p1)
		: base(p1)
	{
	}

	public override bool _0024AoE(out int p1, int p2 = 0)
	{
		if (!base._0024AoE(out p1, p2))
		{
			return false;
		}
		if (_0024jxc())
		{
			p1 = 3121;
			return false;
		}
		return true;
	}

	public override void _0024CoE(int p1)
	{
		m_dc._0024ImE(m_eventId, p1);
		base._0024CoE(p1);
	}

	public bool _0024Ixc()
	{
		if (m_logicData == null || m_logicData.Option.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < m_logicData.Option.Count; i++)
		{
			if (m_logicData.Option.get_Item(i) != 0 && !m_dc._0024fmE(m_eventId, i + 1))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024jxc()
	{
		if (_0024Ixc())
		{
			return m_logicData.IsCompleteOnceOptionDisappear;
		}
		return false;
	}

	public int _0024Jxc()
	{
		if (m_logicData == null || m_logicData.Option.Count == 0)
		{
			return 0;
		}
		return m_logicData.Option.Count;
	}
}
