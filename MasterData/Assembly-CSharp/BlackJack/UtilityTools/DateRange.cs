using System;

namespace BlackJack.UtilityTools;

public class DateRange
{
	public DateTime Start { get; private set; }

	public DateTime End { get; private set; }

	public DateRange(DateTime _1, DateTime _1)
	{
		if (_1 > _1)
		{
			throw new ArgumentException("start >= end");
		}
		Start = _1;
		End = _1;
	}

	public bool Includes(DateTime _1)
	{
		if (Start <= _1)
		{
			return _1 <= End;
		}
		return false;
	}

	public bool Includes(DateRange _1)
	{
		if (Start <= _1.Start)
		{
			return _1.End <= End;
		}
		return false;
	}
}
