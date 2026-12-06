using System;
using CommonFrameWork;
using CustomLive2d;
using UnityEngine;

public class KCEMGIFGEAP : global::MHBIAGNFBKD<KCEMGIFGEAP>
{
	private CustomLive2dMaskTexture CNFPOEPFBGF;

	public GameObject DCJAMIGBOOG;

	private Material FBKMNHGMCEP;

	private Material ADMOHOIALJI;

	private bool ACIECADOCDA;

	public CustomLive2dMaskTexture HAGDABKHDIN => CNFPOEPFBGF;

	public Material EDPHPKPNMKK => FBKMNHGMCEP;

	public Material FMLIMIIDNLP => ADMOHOIALJI;

	public void GCOIBHGFMOC()
	{
		if (HAGDABKHDIN != null)
		{
			HAGDABKHDIN.GCOIBHGFMOC();
		}
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(HAGDABKHDIN);
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(FBKMNHGMCEP);
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(ADMOHOIALJI);
		if (DCJAMIGBOOG != null)
		{
			UnityEngine.Object.Destroy(DCJAMIGBOOG);
		}
		ACIECADOCDA = false;
	}

	public void LPGHBBNLIFA()
	{
		Console.WriteLine("  CustomLive2dController Init  " + ACIECADOCDA);
		if (!ACIECADOCDA)
		{
			CNFPOEPFBGF = Singleton<JIHMNDGPNMF>.Instance.EKFIJHICOJE<CustomLive2dMaskTexture>("Live2D/Custom/GlobalMaskTexture.asset");
			if (CNFPOEPFBGF != null)
			{
				CNFPOEPFBGF.LPGHBBNLIFA();
			}
			if (CNFPOEPFBGF == null)
			{
				Console.WriteLine("  customLive2DMaskTexture == null ");
			}
			FBKMNHGMCEP = Singleton<JIHMNDGPNMF>.Instance.EKFIJHICOJE<Material>("Live2D/Cubism/Materials/Mask.mat");
			if (FBKMNHGMCEP == null)
			{
				Console.WriteLine("  live2DMask == null ");
			}
			ADMOHOIALJI = Singleton<JIHMNDGPNMF>.Instance.EKFIJHICOJE<Material>("Live2D/Cubism/Materials/MaskCulling.mat");
			if (ADMOHOIALJI == null)
			{
				Console.WriteLine("  live2DMaskCulling == null ");
			}
			ACIECADOCDA = true;
		}
	}
}
