using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class DemonRefineServerAgent
{
	public RefineDemonGameInstance m_gameInstance;

	public List<RefineDemonOrder> m_refiningOrders;

	public static DemonRefineServerAgent _0024RRc(RefineDemonGameInstance _1)
	{
		return new DemonRefineServerAgent
		{
			m_gameInstance = _1,
			m_refiningOrders = new List<RefineDemonOrder>()
		};
	}

	public void _0024sRc()
	{
		_0024SRc();
		_0024tRc();
	}

	public void _0024SRc()
	{
		foreach (DemonRefiningFurnace furnace in m_gameInstance.m_context.m_furnaces)
		{
			if (furnace.m_state == DemonRefiningFurnace.State.Complete)
			{
				m_gameInstance._0024esc(furnace.m_index);
			}
		}
	}

	public void _0024tRc()
	{
	}
}
