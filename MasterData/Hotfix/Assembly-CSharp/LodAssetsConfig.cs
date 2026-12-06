using System.Collections.Generic;
using UnityEngine;

public class LodAssetsConfig : ScriptableObject
{
	private static LodAssetsConfig cachesConfig;

	public const uint IDStart = 100000000u;

	public readonly bool allowEditor;

	public List<string> assetConfig = new List<string>(1000);

	public uint PMOAKGBKGMM(GF2LODMeshData HCPOPOKGELF)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public uint[] PMOAKGBKGMM(GF2LODMeshData[] FPFLAGBJMOA)
	{
		/*Error: Read out of bounds.*/;
	}

	public static LodAssetsConfig EDDMFMPOKID()
	{
		if (null != cachesConfig)
		{
			return cachesConfig;
		}
		string lJOKKHADJFE = "Assets/ConfigPrefab/Darkzone/Lod/LodAssetsConfig.asset";
		cachesConfig = DMAIBPDOCDD.GJAFHCNKCGF.EOOJPPCBNLE<LodAssetsConfig>(lJOKKHADJFE);
		return cachesConfig;
	}

	private static void DFMPFBAHPGE(string LJOKKHADJFE, GF2LODMeshData DMLAAAJAFLL)
	{
	}

	public bool GMEGHCMIGMJ(uint JJLFFNNKIIO, out string LJOKKHADJFE)
	{
		LJOKKHADJFE = null;
		int num = (int)(JJLFFNNKIIO - 1 - 100000000);
		if (num >= assetConfig.Count)
		{
			return false;
		}
		if (num < 0)
		{
			return false;
		}
		LJOKKHADJFE = assetConfig.get_Item(num);
		return true;
	}

	public void EMIPHNEDBMN()
	{
	}

	public void OMLOLPKPFOL()
	{
	}
}
