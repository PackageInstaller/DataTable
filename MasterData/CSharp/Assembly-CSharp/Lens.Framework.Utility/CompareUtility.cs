using System.Collections.Generic;

namespace Lens.Framework.Utility;

public static class CompareUtility
{
	public static EqualityComparer<T> GetComparer<T>()
	{
		return EqualityComparer<T>.Default;
	}

	public static bool SafeEquals<T>(T x, T y)
	{
		return EqualityComparer<T>.Default.Equals(x, y);
	}
}
