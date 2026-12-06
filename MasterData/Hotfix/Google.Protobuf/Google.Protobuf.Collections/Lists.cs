using System;
using System.Collections.Generic;

namespace Google.Protobuf.Collections;

public static class Lists : Object
{
	public static bool Equals<T>(List<T> left, List<T> right)
	{
		if (left == right)
		{
			return true;
		}
		if (left == null || right == null)
		{
			return false;
		}
		if (left.Count != right.Count)
		{
			return false;
		}
		IEqualityComparer<T> val = (IEqualityComparer<T>)(object)EqualityComparer<T>.Default;
		for (int i = 0; i < left.Count; i++)
		{
			if (!val.Equals(left[i], right[i]))
			{
				return false;
			}
		}
		return true;
	}

	public static int GetHashCode<T>(List<T> list)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (list == null)
		{
			return 0;
		}
		int num = 31;
		Enumerator<T> enumerator = list.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				num = num * 29 + ((Object)enumerator.Current/*cast due to constrained. prefix*/).GetHashCode();
			}
			return num;
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}
}
