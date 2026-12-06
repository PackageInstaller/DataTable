using UnityEngine;

internal static class NBFEICPABGC
{
	public const float HHFMPOOCNNB = 100f;

	public static float NFPCDELAPBH(BNDOBNBJFBP HIBJHKBGELE)
	{
		if (HIBJHKBGELE == null)
		{
			return 0f;
		}
		return HIBJHKBGELE.IONGNCKDGBP;
	}

	public static Vector3 GHLNHNCEAKO(BNDOBNBJFBP HIBJHKBGELE)
	{
		if (HIBJHKBGELE == null)
		{
			return Vector3.zero;
		}
		return new Vector3((float)HIBJHKBGELE.IKJFNPEOLAC / 100f, (float)HIBJHKBGELE.GDHJNDIODKJ / 100f, (float)HIBJHKBGELE.EBPAPNPPMIB / 100f);
	}

	public static BNDOBNBJFBP EMGOMKBJNKO(Vector3 HIBJHKBGELE, float DHGMFPJDFNG)
	{
		return new BNDOBNBJFBP
		{
			IKJFNPEOLAC = (int)(HIBJHKBGELE.x * 100f),
			GDHJNDIODKJ = (int)(HIBJHKBGELE.y * 100f),
			EBPAPNPPMIB = (int)(HIBJHKBGELE.z * 100f),
			IONGNCKDGBP = (int)DHGMFPJDFNG
		};
	}
}
