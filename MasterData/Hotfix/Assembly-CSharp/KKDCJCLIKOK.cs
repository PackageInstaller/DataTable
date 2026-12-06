using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using DarkSpace;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class KKDCJCLIKOK
{
	public Camera IDIFDAKBCOE;

	[CompilerGenerated]
	private LKDADFKJFFO HJELIGFONIB__BackingField;

	[CompilerGenerated]
	private TrackBlend DFBLKIJLGIF__BackingField;

	[CompilerGenerated]
	private GameObject HCAIGMMCOLM__BackingField;

	[CompilerGenerated]
	private TextureOverlay NMMKEMABFDA__BackingField;

	[CompilerGenerated]
	private GameObject DLEAJFOBHNL__BackingField;

	[CompilerGenerated]
	private MotionBlur BAELCLGBDEC__BackingField;

	private EANDAENIPDI BHCNAGJLDJL = EANDAENIPDI.KFEPNBEHGIC();

	public CinemachineBlenderSettings HEPJPCJGOKO;

	private string MCKNCOHPNLN;

	public DzCameraStateBlenderSettings BKHJIAKBIBJ;

	private string OEECAEJNFKM;

	public NKMEGFHDCHN EPGLPEMPNMK => DMAIBPDOCDD.LHPMBLEIAIJ.FACDEKEBKPA;

	public LKDADFKJFFO MOAJPNJBOCC
	{
		[CompilerGenerated]
		get
		{
			return HJELIGFONIB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HJELIGFONIB__BackingField = value;
		}
	}

	public TrackBlend BECFNOLJPHN
	{
		[CompilerGenerated]
		get
		{
			return DFBLKIJLGIF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DFBLKIJLGIF__BackingField = value;
		}
	}

	public GameObject HKPKKMMGOEA
	{
		[CompilerGenerated]
		get
		{
			return HCAIGMMCOLM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HCAIGMMCOLM__BackingField = value;
		}
	}

	public TextureOverlay KKIHDHKOMID
	{
		[CompilerGenerated]
		get
		{
			return NMMKEMABFDA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NMMKEMABFDA__BackingField = value;
		}
	}

	public GameObject FKKJFMHNPKI
	{
		[CompilerGenerated]
		get
		{
			return DLEAJFOBHNL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DLEAJFOBHNL__BackingField = value;
		}
	}

	public bool EHLGANKEMHA => BECFNOLJPHN?.gameObject.activeSelf ?? false;

	public MotionBlur MEGMDLKBABI
	{
		[CompilerGenerated]
		get
		{
			return BAELCLGBDEC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BAELCLGBDEC__BackingField = value;
		}
	}

	public void PFIEFKIAKAN(EANDAENIPDI OHOBGIGFMNL)
	{
		if (BHCNAGJLDJL.OFBPCIJCCGC != OHOBGIGFMNL.OFBPCIJCCGC)
		{
			BHCNAGJLDJL.OFBPCIJCCGC = OHOBGIGFMNL.OFBPCIJCCGC;
			if (Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI != null)
			{
				Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGINJPHMCPM = OHOBGIGFMNL.OFBPCIJCCGC;
			}
		}
		if (BHCNAGJLDJL.BDDMFIDHNCE != OHOBGIGFMNL.BDDMFIDHNCE)
		{
			BHCNAGJLDJL.BDDMFIDHNCE = OHOBGIGFMNL.BDDMFIDHNCE;
			HKPKKMMGOEA?.SetActive(OHOBGIGFMNL.BDDMFIDHNCE);
		}
		if (null != KKIHDHKOMID && BHCNAGJLDJL.IFFBMACOKKC != OHOBGIGFMNL.IFFBMACOKKC)
		{
			BHCNAGJLDJL.IFFBMACOKKC = OHOBGIGFMNL.IFFBMACOKKC;
			KKIHDHKOMID.active = OHOBGIGFMNL.IFFBMACOKKC;
		}
	}

	public void GCOIBHGFMOC()
	{
		if (HEPJPCJGOKO != null)
		{
			CKABOMNFOLJ.DEAGFOOGAHP(MCKNCOHPNLN);
			HEPJPCJGOKO = null;
		}
		if (BKHJIAKBIBJ != null)
		{
			CKABOMNFOLJ.DEAGFOOGAHP(OEECAEJNFKM);
			BKHJIAKBIBJ = null;
		}
		if (BECFNOLJPHN != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BECFNOLJPHN.gameObject);
			BECFNOLJPHN = null;
		}
		if (FKKJFMHNPKI != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(FKKJFMHNPKI);
		}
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
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.KMMGLNHOJDD("BlendAsset/DzTrackBlend");
		gameObject.SetActive(value: false);
		gameObject.transform.SetParent(GLBFMEOGCKC);
		BECFNOLJPHN = gameObject.GetComponent<TrackBlend>();
		OIDPMOEIMBI();
		Volume component = NKAHKKJICGA.GetComponent<Volume>();
		if (component != null)
		{
			foreach (VolumeComponent component2 in component.profile.components)
			{
				if (component2 is TextureOverlay iMBDBDFDNLH)
				{
					KKIHDHKOMID = iMBDBDFDNLH;
				}
				else if (component2 is MotionBlur iMBDBDFDNLH2)
				{
					MEGMDLKBABI = iMBDBDFDNLH2;
				}
			}
		}
		Transform transform = NKAHKKJICGA.transform.Find("ProFlareSetup");
		if (transform != null)
		{
			HKPKKMMGOEA = transform.gameObject;
		}
		else
		{
			Debug.LogWarningFormat("当前场景并未配置镜头眩光效果，请确认MainCamera节点下是否存在ProFlareSetup！");
		}
		if (NKAHKKJICGA.transform.Find("MainCameraEffectRoot") != null)
		{
			string lJOKKHADJFE = "Assets/ArtsResource/Effect/TimeLine/P_ScreenStop.prefab";
			FKKJFMHNPKI = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(lJOKKHADJFE) as GameObject;
			FKKJFMHNPKI.SetActive(value: false);
		}
		else
		{
			Debug.LogWarningFormat("请确认MainCamera下是否存在MainCameraEffectRoot节点！");
		}
	}

	public void OIDPMOEIMBI()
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
			MCKNCOHPNLN = Singleton<JIHMNDGPNMF>.Instance.JIFMMLMOBGI("BlendAsset/DzCameraBlends");
			HEPJPCJGOKO = CKABOMNFOLJ.EOOJPPCBNLE<CinemachineBlenderSettings>(MCKNCOHPNLN);
		}
		cinemachineBrain.m_CustomBlends = HEPJPCJGOKO;
		if (BKHJIAKBIBJ == null)
		{
			OEECAEJNFKM = Singleton<JIHMNDGPNMF>.Instance.JIFMMLMOBGI("BlendAsset/DzCameraStateBlenderSettings");
			BKHJIAKBIBJ = CKABOMNFOLJ.EOOJPPCBNLE<DzCameraStateBlenderSettings>(OEECAEJNFKM);
		}
		cinemachineBrain.m_DefaultBlend = BKHJIAKBIBJ.m_DefaultBlend;
	}
}
