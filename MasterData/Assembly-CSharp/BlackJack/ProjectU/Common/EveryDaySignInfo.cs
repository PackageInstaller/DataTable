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

	public EveryDaySignInfo(DateTime p1, int p2)
	{
		m_signedDateTime = p1;
		m_signedDays = p2;
	}
}
