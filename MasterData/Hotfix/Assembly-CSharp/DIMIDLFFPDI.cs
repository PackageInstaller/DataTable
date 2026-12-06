using UnityEngine;
using VLB;

public static class DIMIDLFFPDI
{
	private static Mesh AINGIBOGJBG;

	private static bool FAEHJMBHIFJ;

	public static Mesh GMBACJEEACH()
	{
		bool useSinglePassShader = Config.Instance.useSinglePassShader;
		if (AINGIBOGJBG == null || FAEHJMBHIFJ != useSinglePassShader)
		{
			BGEOHDGJPOC();
			AINGIBOGJBG = KBKMBFLLLPN.CECCCPIENGI(1f, 1f, 1f, Config.Instance.sharedMeshSides, Config.Instance.sharedMeshSegments, LADEAMDNBOM: true, useSinglePassShader);
			AINGIBOGJBG.hideFlags = CMMJLJNNANI.BKNPEPNPAHK;
			FAEHJMBHIFJ = useSinglePassShader;
		}
		return AINGIBOGJBG;
	}

	public static void BGEOHDGJPOC()
	{
		if (AINGIBOGJBG != null)
		{
			Object.DestroyImmediate(AINGIBOGJBG);
			AINGIBOGJBG = null;
		}
	}
}
