using System.Collections.Generic;

namespace BlackJack.ProjectU.Scene;

public class TouchLockTypeComparer : IEqualityComparer<TouchLockType>
{
	public bool Equals(TouchLockType _1, TouchLockType _1)
	{
		return _1 == _1;
	}

	public int GetHashCode(TouchLockType _1)
	{
		return (int)_1;
	}
}
