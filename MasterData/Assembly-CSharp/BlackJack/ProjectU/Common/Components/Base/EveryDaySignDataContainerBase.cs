using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public class EveryDaySignDataContainerBase : IEveryDaySignDataContainerBase
{
	protected EveryDaySignDataSectionBase m_dsBase;

	public virtual void _0024eze(EveryDaySignDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public DateTime _0024cze()
	{
		return m_dsBase.m_everyDaySignInfo.m_signedDateTime;
	}

	public int _0024Cze()
	{
		return m_dsBase.m_everyDaySignInfo.m_signedDays;
	}

	public void _0024dze(DateTime p1)
	{
		m_dsBase.m_everyDaySignInfo.m_signedDateTime = p1;
		m_dsBase._0024wHd();
	}

	public void _0024Dze()
	{
		m_dsBase.m_everyDaySignInfo.m_signedDays = 0;
		m_dsBase._0024wHd();
	}
}
