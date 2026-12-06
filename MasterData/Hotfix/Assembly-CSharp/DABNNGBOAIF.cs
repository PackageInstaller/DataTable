using UnityEngine;

public static class DABNNGBOAIF
{
	public static float OANBBMDBBEE(this OIMGAMBFGMK LPGLJLFKGKP, float AOEBDFCEBEN)
	{
		float num = 0f;
		NACLBMPBJGO nACLBMPBJGO = LPGLJLFKGKP.JOKJKBCBJAG("RootT.z");
		if (nACLBMPBJGO == null)
		{
			do
			{
				num += EBCJIPKAPGO.HLBOKFABCKD();
			}
			while (LPGLJLFKGKP.DIGBPALPCIE(num).magnitude < AOEBDFCEBEN && num < 20f);
			if (num >= 20f)
			{
				Debug.LogError("检测到异常的移动动画，位移数据异常");
			}
			return num;
		}
		float num2 = 0f;
		do
		{
			num += EBCJIPKAPGO.HLBOKFABCKD();
			num2 = nACLBMPBJGO.NNANHFAGKBI(num);
		}
		while (num2 < AOEBDFCEBEN && num < 20f);
		if (num >= 20f)
		{
			Debug.LogError("检测到异常的移动动画，位移数据异常");
		}
		return num;
	}

	public static float NNANHFAGKBI(this OIMGAMBFGMK LPGLJLFKGKP, float LMPKNNDBFFF)
	{
		return LPGLJLFKGKP.JOKJKBCBJAG("RootT.z")?.NNANHFAGKBI(LMPKNNDBFFF) ?? LPGLJLFKGKP.DIGBPALPCIE(LMPKNNDBFFF).magnitude;
	}
}
