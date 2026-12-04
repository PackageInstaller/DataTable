namespace System.Collections.Generic;

public static class ArrayExtension
{
	public static List<T> ToList<T>(this T[] array)
	{
		return new List<T>(array);
	}

	public static T[] Clone<T>(this T[] array)
	{
		T[] array2 = new T[array.Length];
		Array.Copy(array, array2, array.Length);
		return array2;
	}
}
