using System;
using System.Collections;
using UnityEngine;

namespace Lens.Framework.Utility;

public static class CaptureDataArrayEquals
{
	public static bool EqualsArrays(Array a, Array b)
	{
		if (a == b)
		{
			return true;
		}
		if (a == null && b == null)
		{
			return true;
		}
		if (a == null || b == null)
		{
			return false;
		}
		if (a.Length != b.Length)
		{
			return false;
		}
		Type elementType = a.GetType().GetElementType();
		if (elementType != null && typeof(UnityEngine.Object).IsAssignableFrom(elementType))
		{
			for (int i = 0; i < a.Length; i++)
			{
				UnityEngine.Object obj = a.GetValue(i) as UnityEngine.Object;
				UnityEngine.Object obj2 = b.GetValue(i) as UnityEngine.Object;
				if (obj != obj2)
				{
					return false;
				}
			}
			return true;
		}
		return StructuralComparisons.StructuralEqualityComparer.Equals(a, b);
	}
}
