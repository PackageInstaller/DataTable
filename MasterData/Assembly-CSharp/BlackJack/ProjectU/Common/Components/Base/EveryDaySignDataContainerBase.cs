using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public class EveryDaySignDataContainerBase : IEveryDaySignDataContainerBase
{
	protected EveryDaySignDataSectionBase m_dsBase;

	public virtual void _0024pXe(EveryDaySignDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public DateTime _0024nXe()
	{
		return m_dsBase.m_everyDaySignInfo.m_signedDateTime;
	}

	public int _0024NXe()
	{
		return m_dsBase.m_everyDaySignInfo.m_signedDays;
	}

	public void _0024oXe(DateTime _1)
	{
		m_dsBase.m_everyDaySignInfo.m_signedDateTime = _1;
		m_dsBase._0024uGd();
	}

	public void _0024OXe()
	{
		m_dsBase.m_everyDaySignInfo.m_signedDays = 0;
		m_dsBase._0024uGd();
	}
}
