using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using UnityEngine;

public class NPBEOIKACNH
{
	private Camera IDIFDAKBCOE;

	[CompilerGenerated]
	private TrackBlend DFBLKIJLGIF__BackingField;

	private readonly EANDAENIPDI BHCNAGJLDJL = EANDAENIPDI.KFEPNBEHGIC();

	private CinemachineBlenderSettings HEPJPCJGOKO;

	public EBNOJDBIKCL EPGLPEMPNMK => DMAIBPDOCDD.GOCAFCKIFMO.EOBFAMOFIGH;

	private TrackBlend BECFNOLJPHN
	{
		[CompilerGenerated]
		get
		{
			return DFBLKIJLGIF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DFBLKIJLGIF__BackingField = value;
		}
	}

	private void OIDPMOEIMBI()
	{
		if (IDIFDAKBCOE == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC("MainCamera is is null");
			return;
		}
		CinemachineBrain cinemachineBrain = IDIFDAKBCOE.gameObject.GetComponent<CinemachineBrain>();
		if (cinemachineBrain == null)
		{
			cinemachineBrain = IDIFDAKBCOE.gameObject.AddComponent<CinemachineBrain>();
		}
		if (HEPJPCJGOKO == null)
		{
			HEPJPCJGOKO = PBBDCHLHEGL.EOOJPPCBNLE<CinemachineBlenderSettings>(POEMHGDMEHJ());
		}
		cinemachineBrain.m_CustomBlends = HEPJPCJGOKO;
	}

	public void COPPGJFDFPJ(Transform GLBFMEOGCKC, Camera NKAHKKJICGA)
	{
		if (null == NKAHKKJICGA)
		{
			NKPCJIMOOLG.HCACLDKOOCC("activeCamera is is null");
			return;
		}
		if (null == GLBFMEOGCKC)
		{
			NKPCJIMOOLG.HCACLDKOOCC("rootTransform is is null");
			return;
		}
		IDIFDAKBCOE = NKAHKKJICGA;
		OIDPMOEIMBI();
	}

	public void PFIEFKIAKAN(EANDAENIPDI OHOBGIGFMNL)
	{
		if (!BHCNAGJLDJL.OFBPCIJCCGC.Equals(OHOBGIGFMNL.OFBPCIJCCGC))
		{
			BHCNAGJLDJL.OFBPCIJCCGC = OHOBGIGFMNL.OFBPCIJCCGC;
		}
	}

	private string POEMHGDMEHJ()
	{
		return FFHMEDHDOCG.GILENMABJKH("DarKovCameraBlends");
	}

	public void GCOIBHGFMOC()
	{
		if (HEPJPCJGOKO != null)
		{
			PBBDCHLHEGL.DEAGFOOGAHP(POEMHGDMEHJ());
			HEPJPCJGOKO = null;
		}
		if (BECFNOLJPHN != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BECFNOLJPHN.gameObject);
			BECFNOLJPHN = null;
		}
	}
}
