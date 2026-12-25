using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class DemonRefineServerAgent
{
	public RefineDemonGameInstance m_gameInstance;

	public List<RefineDemonOrder> m_refiningOrders;

	public static DemonRefineServerAgent _0024LSc(RefineDemonGameInstance p1)
	{
		return new DemonRefineServerAgent
		{
			m_gameInstance = p1,
			m_refiningOrders = new List<RefineDemonOrder>()
		};
	}

	public void _0024mSc()
	{
		_0024MSc();
		_0024nSc();
	}

	public void _0024MSc()
	{
		foreach (DemonRefiningFurnace furnace in m_gameInstance.m_context.m_furnaces)
		{
			if (furnace.m_state == DemonRefiningFurnace.State.Complete)
			{
				m_gameInstance._0024ySc(furnace.m_index);
			}
		}
	}

	public void _0024nSc()
	{
	}
}
