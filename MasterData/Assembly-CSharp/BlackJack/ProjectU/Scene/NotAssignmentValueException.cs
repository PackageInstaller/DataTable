using System;

namespace BlackJack.ProjectU.Scene;

public class NotAssignmentValueException : Exception
{
	public NotAssignmentValueException(string _1)
		: base(_1)
	{
	}
}
