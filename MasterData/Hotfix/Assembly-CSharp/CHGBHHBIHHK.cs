using System.Collections.Generic;
using UnityEngine;

public static class CHGBHHBIHHK
{
	public static T[] LHBMBMGGOCP<T>(this Component[] OCFPBMHKNFO) where T : Component
	{
		T[] array = new T[OCFPBMHKNFO.Length];
		for (int i = 0; i < OCFPBMHKNFO.Length; i++)
		{
			array[i] = OCFPBMHKNFO[i].gameObject.AddComponent<T>();
		}
		return array;
	}

	public static T[] EFAPEMFCKID<T>(this Component[] OCFPBMHKNFO) where T : Component
	{
		if (OCFPBMHKNFO == null)
		{
			return new T[0];
		}
		List<T> list = new List<T>();
		for (int i = 0; i < OCFPBMHKNFO.Length; i++)
		{
			T[] components = OCFPBMHKNFO[i].GetComponents<T>();
			if (components != null && components.Length != 0)
			{
				list.AddRange(components);
			}
		}
		return list.ToArray();
	}
}
