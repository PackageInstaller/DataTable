using System;

namespace BlackJack.ProjectU.Scene;

public class NotAssignmentValueException : Exception
{
	public NotAssignmentValueException(string p1)
		: base(p1)
	{
	}
}
