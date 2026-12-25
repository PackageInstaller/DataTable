using System;

namespace BlackJack.UtilityTools;

public class DateRange
{
	public DateTime Start { get; private set; }

	public DateTime End { get; private set; }

	public DateRange(DateTime p1, DateTime p2)
	{
		if (p1 > p2)
		{
			throw new ArgumentException("start >= end");
		}
		Start = p1;
		End = p2;
	}

	public bool Includes(DateTime p1)
	{
		if (Start <= p1)
		{
			return p1 <= End;
		}
		return false;
	}

	public bool Includes(DateRange p1)
	{
		if (Start <= p1.Start)
		{
			return p1.End <= End;
		}
		return false;
	}
}
