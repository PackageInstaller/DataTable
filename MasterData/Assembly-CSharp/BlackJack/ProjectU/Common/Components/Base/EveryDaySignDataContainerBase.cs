using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public class EveryDaySignDataContainerBase : IEveryDaySignDataContainerBase
{
	protected EveryDaySignDataSectionBase m_dsBase;

	public virtual void _0024vre(EveryDaySignDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public DateTime _0024tre()
	{
		return m_dsBase.m_everyDaySignInfo.m_signedDateTime;
	}

	public int _0024Tre()
	{
		return m_dsBase.m_everyDaySignInfo.m_signedDays;
	}

	public void _0024ure(DateTime _1)
	{
		m_dsBase.m_everyDaySignInfo.m_signedDateTime = _1;
		m_dsBase._0024scd();
	}

	public void _0024Ure()
	{
		m_dsBase.m_everyDaySignInfo.m_signedDays = 0;
		m_dsBase._0024scd();
	}
}
