using System;

public static class IJNMPMFMLIE<T> where T : Enum
{
	private static T[] IFFKLFFDDHF;

	public static T[] GFJKEOGENKD => IFFKLFFDDHF;

	static IJNMPMFMLIE()
	{
		Array values = Enum.GetValues(typeof(T));
		IFFKLFFDDHF = new T[values.Length];
		int num = 0;
		foreach (T item in values)
		{
			IFFKLFFDDHF[num++] = item;
		}
	}
}
