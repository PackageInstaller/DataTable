using System;

namespace BlackJack.CrossProjectTools.Extensions;

public static class EnumHelper
{
	public static T[] GetEnums<T>(bool p1 = false)
	{
		T[] array = (T[])Enum.GetValues(typeof(T));
		if (array[0].ToString() == "None")
		{
			T[] array2 = new T[array.Length - 1];
			Array.Copy(array, 1, array2, 0, array.Length - 1);
			return array2;
		}
		return array;
	}

	public static T GetEnum<T>(string p1, bool p2 = false)
	{
		if (p2 && string.IsNullOrEmpty(p1))
		{
			p1 = "None";
		}
		return (T)Enum.Parse(typeof(T), p1);
	}
}
