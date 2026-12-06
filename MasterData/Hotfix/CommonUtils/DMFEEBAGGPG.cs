using System;
using System.Collections.Generic;

public static class DMFEEBAGGPG
{
	public static int[] BDIDKHIJCNN(this string EFBNCCHMFCE, char[] BLCBEJLFACK)
	{
		if (!string.IsNullOrEmpty(EFBNCCHMFCE))
		{
			return EFBNCCHMFCE.MNPKAMFPDKC(BLCBEJLFACK);
		}
		return Array.Empty<int>();
	}

	public static T HEJGPLMDMNJ<T>(this IReadOnlyList<T> JPFCMHEDDEJ, int JFDBEBMJNEE, T IEMBGKKIHJK = default(T), bool EDAIPNMLICD = false)
	{
		if (JPFCMHEDDEJ == null)
		{
			if (EDAIPNMLICD)
			{
				NKPCJIMOOLG.HCACLDKOOCC("异常，数组为空");
			}
			return IEMBGKKIHJK;
		}
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= JPFCMHEDDEJ.Count)
		{
			if (EDAIPNMLICD)
			{
				NKPCJIMOOLG.HCACLDKOOCC("异常，数组越界，Index：" + JFDBEBMJNEE);
			}
			return IEMBGKKIHJK;
		}
		return JPFCMHEDDEJ.get_Item(JFDBEBMJNEE);
	}
}
