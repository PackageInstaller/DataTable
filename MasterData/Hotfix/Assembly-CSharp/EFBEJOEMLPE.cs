using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using DefaultNamespace;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class EFBEJOEMLPE : NNKPNGPMLDC
{
	[CompilerGenerated]
	private bool HGDNKENPPHI__BackingField;

	[CompilerGenerated]
	private Scene AFFFFNJLBNO__BackingField;

	private GameObject GCMJDPMOHGA;

	private GameObject NBMNFGMMBOH;

	private GameObject MHHHJGPHONL;

	private GameObject HABHLEHIKIP;

	private GameObject ANLDPACMLGM;

	private bool MHFBJAOGDHC;

	private SerializedLightProbes MEELODAOFLK;

	private SceneGaussianBlur JDCGLENBKDM;

	private GameObject IAMFIMKNFHI;

	private TweenerCore<float, float, FloatOptions> OCODHNLDCFA;

	private Camera AOGMDGDAEIG;

	private CinemachineBrain MFKCCCJIMFF;

	private float NPLJCGBIFAP = 0.01f;

	private float LFKMEBFAEKH = 35f;

	private bool NACJKHONLCA;

	[CompilerGenerated]
	private GameObject GELJJOKIDLP__BackingField;

	private bool ILNEOBIPJOC;

	private bool MFKJPPDANFP;

	public bool NFPCBJLKFBL
	{
		[CompilerGenerated]
		get
		{
			return HGDNKENPPHI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HGDNKENPPHI__BackingField = value;
		}
	}

	public Scene GAIJCGKOOKH
	{
		[CompilerGenerated]
		get
		{
			return AFFFFNJLBNO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AFFFFNJLBNO__BackingField = value;
		}
	}

	public GameObject KKDPCNKOEHF => ANLDPACMLGM;

	public GameObject BBKGLFHJDIK
	{
		[CompilerGenerated]
		get
		{
			return GELJJOKIDLP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GELJJOKIDLP__BackingField = value;
		}
	}

	protected override void GDFIIIIBNKO()
	{
		string name = DMLAAAJAFLL.IGCJFEMAFAG.Split(FOLNGIKNDAM.NPALCHGPCEG).FirstOrDefault();
		GAIJCGKOOKH = SceneManager.GetSceneByName(name);
		SceneManager.SetActiveScene(GAIJCGKOOKH);
		BBKGLFHJDIK = new GameObject("[LoungeModelPool]");
		BBKGLFHJDIK.AddComponent<LoungeHelper>();
		BBKGLFHJDIK.gameObject.layer = KBEBLHEANKM.HFBHJCMDEBI;
		GameObject[] rootGameObjects = GAIJCGKOOKH.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			switch (gameObject.name)
			{
			case "_ArtNode":
				GCMJDPMOHGA = gameObject;
				MEELODAOFLK = GCMJDPMOHGA.GetComponent<SerializedLightProbes>();
				if (null != MEELODAOFLK)
				{
					MEELODAOFLK.BBEBLHDCPCN(IMHJBDDPHGM);
				}
				break;
			case "Weather":
				MHHHJGPHONL = gameObject.transform.Find("_LightSetting").gameObject;
				HABHLEHIKIP = gameObject.transform.Find("_PostEffect").gameObject;
				break;
			case "_CameraRoot":
			{
				ANLDPACMLGM = gameObject;
				LoungeHelper.OKCIGDAPKMO.GALHEAOOGBF(ANLDPACMLGM);
				Transform transform = gameObject.transform.Find("Camera");
				if (transform != null)
				{
					AOGMDGDAEIG = transform.GetComponent<Camera>();
					if (AOGMDGDAEIG != null)
					{
						LFKMEBFAEKH = AOGMDGDAEIG.fieldOfView;
						NPLJCGBIFAP = AOGMDGDAEIG.nearClipPlane;
					}
					MFKCCCJIMFF = transform.GetComponent<CinemachineBrain>();
					if (MFKCCCJIMFF != null)
					{
						MFKCCCJIMFF.m_DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.Cut, 0f);
						MFKCCCJIMFF.enabled = false;
					}
				}
				break;
			}
			case "[CameraPreObj]":
				LoungeHelper.OKCIGDAPKMO.NADMBLCOLOA(gameObject);
				break;
			case "[PosManager]":
				Singleton<IMKEPHDNLPG>.Instance.NLEIGGELMFP(gameObject);
				break;
			case "_LightSetting":
			{
				GameObject aKGFJPOGHIF = gameObject.transform.Find("main_light")?.gameObject;
				IAMFIMKNFHI = gameObject.transform.Find("_PostEffect")?.gameObject;
				Singleton<IMKEPHDNLPG>.Instance.JCFOLEHMBND(aKGFJPOGHIF);
				GameObject aKGFJPOGHIF2 = gameObject.transform.Find("huanyijian_CHrimLight")?.gameObject;
				Singleton<IMKEPHDNLPG>.Instance.FHHFJNBJHBL(aKGFJPOGHIF2);
				break;
			}
			}
		}
		if (IAMFIMKNFHI != null)
		{
			Volume component = IAMFIMKNFHI.GetComponent<Volume>();
			if (component != null)
			{
				foreach (VolumeComponent component2 in component.profile.components)
				{
					if (component2 is SceneGaussianBlur jDCGLENBKDM)
					{
						JDCGLENBKDM = jDCGLENBKDM;
					}
				}
			}
		}
		NFPCBJLKFBL = true;
		if (Singleton<CBKFICBBIIB>.Instance.LAECOJEMGMH)
		{
			NFPCBJLKFBL = false;
			LoggerHelper.Info("[Lounge] OnEnter 隐藏所有节点！");
			rootGameObjects = GAIJCGKOOKH.GetRootGameObjects();
			foreach (GameObject gameObject2 in rootGameObjects)
			{
				if (null != gameObject2)
				{
					gameObject2.SetActive(value: false);
				}
			}
		}
		else
		{
			DHEEPDDFIEI(KGLHBNLBMMA: false);
		}
		((Action)DMLAAAJAFLL.JOKJKBCBJAG("OnComplete"))?.Invoke();
		Singleton<GGMNGOPDEGJ>.Instance.ODPBIIOOGJG(IMHJBDDPHGM);
	}

	public override int CNPBKPOBKKB()
	{
		if (!MFKJPPDANFP)
		{
			uint num = Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH();
			if (Singleton<CBKFICBBIIB>.Instance.INPHGNPMMBC() && Singleton<CBKFICBBIIB>.Instance.IJNOENNNCEH() && !Singleton<CBKFICBBIIB>.Instance.LAECOJEMGMH)
			{
				num = Singleton<CBKFICBBIIB>.Instance.FBAGOHPHENI();
				LoggerHelper.Info($"[Lounge] PreloadRes 切换风物巡游GunId = {num}");
			}
			Singleton<IMKEPHDNLPG>.Instance.CDODJDILIDJ(num, GHCPMAFPGOI);
			MFKJPPDANFP = true;
			Singleton<CBKFICBBIIB>.Instance.BBHJLJFLFOP(NFGFOJEIDEJ: true);
		}
		if (!ILNEOBIPJOC)
		{
			return 0;
		}
		return 100;
	}

	public override void DKJLAHHEPNA(float IMBDBDFDNLH)
	{
		base.DKJLAHHEPNA(IMBDBDFDNLH);
		NADNHMPLMBJ(JDCGLENBKDM, IAMFIMKNFHI, IMBDBDFDNLH);
	}

	private void NKBDKIFCFNG(PAKFDMOIIFN BPNAMLNEDMJ = null)
	{
		if (GAIJCGKOOKH.isLoaded)
		{
			SceneManager.SetActiveScene(GAIJCGKOOKH);
			LoungeHelper.OKCIGDAPKMO.CameraObj.BKJOMOAMDFM();
			LoungeHelper.OKCIGDAPKMO.CameraObj.ELCFALOJNOP();
		}
	}

	public override void ACDFLGJCIBK()
	{
	}

	public override void EAFKOLJEMLL()
	{
		base.EAFKOLJEMLL();
		Singleton<CBKFICBBIIB>.Instance.EIIDELNOANF();
	}

	public void DPFICIBAILK(GameObject PJIBLJBPEAO)
	{
		LoungeHelper.OKCIGDAPKMO.AEJBAHMAKIE(PJIBLJBPEAO);
	}

	public override void IEHELNOGDLE(uint OFCGONAHHGK = 0u)
	{
		if (Singleton<CBKFICBBIIB>.Instance.IJNOENNNCEH() && Singleton<CBKFICBBIIB>.Instance.INPHGNPMMBC())
		{
			SceneManager.SetActiveScene(GAIJCGKOOKH);
			Singleton<EBENCENPCAO>.Instance.PCOBCCKECOO(Singleton<CBKFICBBIIB>.Instance.FBAGOHPHENI());
			Singleton<IMKEPHDNLPG>.Instance.CDODJDILIDJ(Singleton<CBKFICBBIIB>.Instance.FBAGOHPHENI());
			Singleton<CBKFICBBIIB>.Instance.HKJGFPBNLAN(Singleton<CBKFICBBIIB>.Instance.FBAGOHPHENI());
			if (LoungeHelper.OKCIGDAPKMO != null)
			{
				LoungeHelper.OKCIGDAPKMO.enabled = false;
				LoungeHelper.OKCIGDAPKMO.CameraObj.MFOBBBPJCLH();
				LoungeHelper.OKCIGDAPKMO.CameraObj.ELCFALOJNOP();
				LoungeHelper.OKCIGDAPKMO.CameraPreObj.PDLJLNELPNK();
				Singleton<GGMNGOPDEGJ>.Instance.ODPBIIOOGJG(IMHJBDDPHGM);
			}
			ILNFNOGCAIG(DOPNDNCHIAB: false);
		}
	}

	public void EFKKLOBKKDP(bool KGLHBNLBMMA)
	{
		NACJKHONLCA = KGLHBNLBMMA;
		MHHHJGPHONL.SetActive(KGLHBNLBMMA);
	}

	public override void NIFKNICFMKK()
	{
		Singleton<CBKFICBBIIB>.Instance.OKNJGAMIAAF = true;
	}

	private uint DKIGAHEKDIH()
	{
		uint result = Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH();
		if (Singleton<CBKFICBBIIB>.Instance.INPHGNPMMBC() && Singleton<CBKFICBBIIB>.Instance.IJNOENNNCEH())
		{
			result = Singleton<CBKFICBBIIB>.Instance.FBAGOHPHENI();
		}
		return result;
	}

	public new void FCHGPGONDMM(bool HAMJCPFIONN)
	{
		DHEEPDDFIEI(HAMJCPFIONN);
	}

	public Transform KOEFOKLCFDL()
	{
		return GCMJDPMOHGA.transform;
	}

	private void ILNFNOGCAIG(bool DOPNDNCHIAB)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}

	protected override void DHEEPDDFIEI(bool KGLHBNLBMMA)
	{
		if (NFPCBJLKFBL.Equals(KGLHBNLBMMA) && !KGLHBNLBMMA)
		{
			return;
		}
		NFPCBJLKFBL = KGLHBNLBMMA;
		if (KGLHBNLBMMA)
		{
			SceneManager.SetActiveScene(GAIJCGKOOKH);
			if (MFKCCCJIMFF != null)
			{
				MFKCCCJIMFF.enabled = true;
			}
			if (AOGMDGDAEIG != null && !Singleton<CBKFICBBIIB>.Instance.PIGKHMPKHDA())
			{
				if (LFKMEBFAEKH != AOGMDGDAEIG.fieldOfView)
				{
					AOGMDGDAEIG.fieldOfView = LFKMEBFAEKH;
				}
				if (NPLJCGBIFAP != AOGMDGDAEIG.nearClipPlane)
				{
					AOGMDGDAEIG.nearClipPlane = NPLJCGBIFAP;
				}
			}
			if (Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM != null && Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM.LLJMDMEOLKJ != null)
			{
				if (Singleton<CBKFICBBIIB>.Instance.BCCCNDPPDIA)
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
					Singleton<IMKEPHDNLPG>.Instance.CDODJDILIDJ(Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH(), (PAKFDMOIIFN x) =>
					{
						Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object a) =>
						{
							Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.3f);
						});
						Singleton<MessageSystemEx>.Instance.SendMessage(1980u, null);
					});
					NKBDKIFCFNG();
					LoungeHelper.OKCIGDAPKMO.CameraPreObj.BEOBMAFHMNH();
				}
				else if (Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM.EOICOPLMKAL.OMPKIALFHKL == DKIGAHEKDIH() && Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM.GALMEHJOKJL == Singleton<CBKFICBBIIB>.Instance.HBIKIDDDINF()?.BHPPBAAOGMK)
				{
					Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM.ELJEPKGBGHM();
					Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM.HDPIPHPJHBL(LHAKAMMMCHM: true);
					NKBDKIFCFNG();
				}
				else
				{
					Singleton<IMKEPHDNLPG>.Instance.CDODJDILIDJ(Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH(), NKBDKIFCFNG);
				}
			}
		}
		else
		{
			LoungeHelper.JPDJAOLLJPE.MELLBHMPEDF();
		}
		if (!GAIJCGKOOKH.IsValid())
		{
			return;
		}
		LoggerHelper.Info($"[Lounge] OnVisibleChange={KGLHBNLBMMA} 设置所有节点显隐！");
		GameObject[] rootGameObjects = GAIJCGKOOKH.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			if (null != gameObject)
			{
				gameObject.SetActive(KGLHBNLBMMA);
			}
		}
	}

	public override void IDDOJLJBHFE()
	{
		base.IDDOJLJBHFE();
		EABKBIGJMEO(JDCGLENBKDM);
	}

	private void GHCPMAFPGOI(PAKFDMOIIFN BPNAMLNEDMJ)
	{
		ILNEOBIPJOC = true;
		NKBDKIFCFNG();
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		MHFBJAOGDHC = false;
		if (Singleton<CBKFICBBIIB>.Instance.ENMLPKKEFDF == Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM)
		{
			ILNFNOGCAIG(DOPNDNCHIAB: true);
		}
		LoungeHelper.JPDJAOLLJPE.JBBJADLOCNL();
		Singleton<IMKEPHDNLPG>.Instance.GCOIBHGFMOC();
		Singleton<CBKFICBBIIB>.Instance.EJEGKPANDLI();
		Singleton<CBKFICBBIIB>.Instance.ACNJDJLOOEB();
		LoungeHelper.OKCIGDAPKMO.CameraObj.KOEMFGEAAPA();
		Singleton<CBKFICBBIIB>.Instance.GNMDMLHOAHH();
		Singleton<CBKFICBBIIB>.Instance.CEIIPPLLHKO = false;
		Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF = false;
		Singleton<CBKFICBBIIB>.Instance.GGMBBFPLMHH();
	}
}
