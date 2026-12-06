using UnityEngine;
using VLB;

public static class FDPPNMCDFEG
{
	public const bool OMBNAKNOKJP = true;

	public static bool ELAFDMGEONK => Config.Instance.actualRenderingMode == KJJJHADPOKE.GPUInstancing;

	private static void MJHGEHLMJBD(ref string DKMPBDOFJNA, string KCMNIKPMLPE)
	{
		if (DKMPBDOFJNA != "")
		{
			DKMPBDOFJNA += "\n";
		}
		DKMPBDOFJNA = DKMPBDOFJNA + "- " + KCMNIKPMLPE;
	}

	public static void LDDGELEBMDC(Material GBHHJDCNCLH, bool EHPGMFCOBAG)
	{
		GBHHJDCNCLH.enableInstancing = EHPGMFCOBAG;
		GBHHJDCNCLH.EFKECMIBHKG("VLB_GPU_INSTANCING", EHPGMFCOBAG);
	}

	public static bool MLGKPFANEME(VolumetricLightBeam EFAKNCHOHHN, VolumetricLightBeam HEDFOBFNMHG, ref string BOCCAHPDEDD)
	{
		bool result = true;
		if (!MLGKPFANEME(EFAKNCHOHHN, ref BOCCAHPDEDD))
		{
			result = false;
		}
		if (!MLGKPFANEME(HEDFOBFNMHG, ref BOCCAHPDEDD))
		{
			result = false;
		}
		if (EFAKNCHOHHN.colorMode != HEDFOBFNMHG.colorMode)
		{
			MJHGEHLMJBD(ref BOCCAHPDEDD, "Color Mode mismatch");
			result = false;
		}
		if (EFAKNCHOHHN.blendingMode != HEDFOBFNMHG.blendingMode)
		{
			MJHGEHLMJBD(ref BOCCAHPDEDD, "Blending Mode mismatch");
			result = false;
		}
		if (EFAKNCHOHHN.JADFOEKNKFM != HEDFOBFNMHG.JADFOEKNKFM)
		{
			MJHGEHLMJBD(ref BOCCAHPDEDD, "3D Noise enabled mismatch");
			result = false;
		}
		if (!ELAFDMGEONK && EFAKNCHOHHN.depthBlendDistance > 0f != HEDFOBFNMHG.depthBlendDistance > 0f)
		{
			MJHGEHLMJBD(ref BOCCAHPDEDD, "Opaque Geometry Blending mismatch");
			result = false;
		}
		return result;
	}

	public static bool MLGKPFANEME(VolumetricLightBeam GAAHCNJFAFP, ref string MOCNOCHBIGD)
	{
		bool result = true;
		if (GAAHCNJFAFP.geomMeshType != GKIOONBCBCP.Shared)
		{
			MJHGEHLMJBD(ref MOCNOCHBIGD, $"{GAAHCNJFAFP.name} is not using shared mesh");
			result = false;
		}
		if ((bool)GAAHCNJFAFP.GetComponent<DynamicOcclusion>())
		{
			MJHGEHLMJBD(ref MOCNOCHBIGD, $"{GAAHCNJFAFP.name}: dynamically occluded and non occluded beams cannot be batched together");
			result = false;
		}
		return result;
	}
}
