using LogEngine;
using UnityEngine;

internal static class NFAIGNKEFFH
{
	private static bool ILKBJOILFNA;

	internal static void CMHFCBLMKEL(string DKMPBDOFJNA)
	{
		if (!ILKBJOILFNA)
		{
			ILKBJOILFNA = true;
			LoggerHelper.Info($"[MapRegionUnlock] Diagnostics v1 editor={Application.isEditor} development={Debug.isDebugBuild} version={Application.version} platform={Application.platform}");
		}
		LoggerHelper.Info("[MapRegionUnlock] " + DKMPBDOFJNA);
	}
}
