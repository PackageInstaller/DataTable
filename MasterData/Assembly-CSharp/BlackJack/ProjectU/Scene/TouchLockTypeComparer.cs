using System.Collections.Generic;

namespace BlackJack.ProjectU.Scene;

public class TouchLockTypeComparer : IEqualityComparer<TouchLockType>
{
	public bool Equals(TouchLockType p1, TouchLockType p2)
	{
		return p1 == p2;
	}

	public int GetHashCode(TouchLockType p1)
	{
		return (int)p1;
	}
}
