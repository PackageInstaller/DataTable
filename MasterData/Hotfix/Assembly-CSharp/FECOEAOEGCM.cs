using System;
using System.Collections.Generic;

public static class FECOEAOEGCM
{
	public static bool EBPGEEGBHOF<T>(this List<T> JPFCMHEDDEJ, T OIAPNLFMIFI)
	{
		int num = JPFCMHEDDEJ.IndexOf(OIAPNLFMIFI);
		if (num < 0)
		{
			return false;
		}
		JPFCMHEDDEJ.ENLPLKELCGK(num);
		return true;
	}

	public static void ENLPLKELCGK<T>(this List<T> JPFCMHEDDEJ, int JFDBEBMJNEE)
	{
		int index = JPFCMHEDDEJ.Count - 1;
		JPFCMHEDDEJ.set_Item(JFDBEBMJNEE, JPFCMHEDDEJ.get_Item(index));
		JPFCMHEDDEJ.RemoveAt(index);
	}

	public static bool EBPGEEGBHOF<T>(this List<T> JPFCMHEDDEJ, Predicate<T> IKOJBBBDEAB)
	{
		int num = JPFCMHEDDEJ.FindIndex(IKOJBBBDEAB);
		if (num < 0)
		{
			return false;
		}
		JPFCMHEDDEJ.ENLPLKELCGK(num);
		return true;
	}
}
