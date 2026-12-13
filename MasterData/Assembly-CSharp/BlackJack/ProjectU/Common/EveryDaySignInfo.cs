using System;

namespace BlackJack.ProjectU.Common;

public class EveryDaySignInfo
{
	public DateTime m_signedDateTime;

	public int m_signedDays;

	public EveryDaySignInfo()
	{
		m_signedDateTime = DateTime.MinValue;
		m_signedDays = 0;
	}

	public EveryDaySignInfo(DateTime _1, int _1)
	{
		m_signedDateTime = _1;
		m_signedDays = _1;
	}
}
