using GPUGrass;
using UnityEngine;

public class LMPAPNMOPGP : AGGEPOIHAFN
{
	private const string HOAOAMEMJKM = "Assets/ArtsResource/CommonRes/GrassCtrl/GrassCollision.prefab";

	private KLEJAKJNEKA KOKFKDIKNLF;

	protected override void CPEILANIBLM(GameObject LLJMDMEOLKJ)
	{
		LLJMDMEOLKJ.name = "GrassCollision";
		if (KOKFKDIKNLF != null)
		{
			LLJMDMEOLKJ.transform.SetParent(KOKFKDIKNLF.FMFKPIGFEJD, worldPositionStays: false);
			LLJMDMEOLKJ.transform.localPosition = Vector3.zero;
			LLJMDMEOLKJ.transform.localRotation = Quaternion.identity;
		}
		InteractiveGrassCamera interactiveGrassCamera = Object.FindObjectOfType<InteractiveGrassCamera>();
		if (interactiveGrassCamera != null)
		{
			interactiveGrassCamera.followTarget = LLJMDMEOLKJ.transform;
		}
	}

	protected override void MHEEICBDOEE()
	{
		if (MPLBMOBPADA(out var BPNAMLNEDMJ))
		{
			BPNAMLNEDMJ.transform.SetParent(null);
		}
		KOKFKDIKNLF = null;
	}

	public override void GCOIBHGFMOC()
	{
	}

	public override void LPGHBBNLIFA()
	{
	}

	public LMPAPNMOPGP(KLEJAKJNEKA APNOCJCNMKF)
	{
		KOKFKDIKNLF = APNOCJCNMKF;
		BEDLNMOFOIA = "Assets/ArtsResource/CommonRes/GrassCtrl/GrassCollision.prefab";
	}
}
