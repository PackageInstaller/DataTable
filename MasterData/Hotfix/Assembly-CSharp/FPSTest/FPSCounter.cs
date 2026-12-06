using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Experimental.Rendering.Universal;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace FPSTest;

[RequireComponent(typeof(SRPBatcherProfiler))]
[RequireComponent(typeof(ShowTextureStreamingSummary))]
public class FPSCounter : MonoBehaviour
{
	public enum CMLGHNNLJNL
	{
		RESERVED,
		REPLACED,
		COUNT
	}

	public enum JHBBHNKHOCD
	{
		MULITI,
		SINGLE,
		COUNT
	}

	public enum JGEDAFMKPDC
	{
		ZERO,
		ONE,
		TWO,
		THREE,
		FOUR,
		COUNT
	}

	public enum AEBGKHPHFFO
	{
		BONE,
		MESH,
		COUNT
	}

	public TextAnchor anchor0;

	public TextAnchor anchor1 = TextAnchor.UpperRight;

	public TextAnchor anchor2 = TextAnchor.LowerLeft;

	public TextAnchor anchor3 = TextAnchor.LowerRight;

	public TextAnchor anchor4 = TextAnchor.MiddleCenter;

	public Material GFOpaqueMaterial;

	public Material GFTransparentMaterial;

	public Material GFCharforwardMaterial;

	public Material GFCharoutlineMaterial;

	private RenderObjects GCLAJKJCCDI;

	private RenderObjects CDOILKHPDIB;

	private RenderObjects KBPLDGOHJML;

	private RenderObjects BOEEMGPMFEH;

	private GUIContent FCMKJABEDAA = new GUIContent();

	private GUIContent KPDMIODCDOO = new GUIContent();

	private GUIContent CHDOPFGECMI = new GUIContent();

	private GUIContent IEBCCCPEDCM = new GUIContent();

	private GUIContent NAPAACPHKCC = new GUIContent();

	private GUIContent ECHINCPPNKL = new GUIContent();

	private GUIContent FOCJFBEFKAL = new GUIContent();

	private GUIContent PIPKPLMBOCH = new GUIContent();

	private GUIContent HGNOJJKPJDE = new GUIContent();

	private GUIContent BFMPBCKHKMB = new GUIContent();

	private Font MHKLKGLANFF;

	private float OJKKNAFKLLD;

	private float LMOJOLOLOCJ;

	private int DPGPOHAPDAE = 1;

	private int IBMHHMOBLOA;

	private int KPJJBFCPHEK;

	private int OIDNAONAKFL;

	private int AKGHGGBKOHJ;

	private int GHFELFBDNIP;

	private float[] OEEDBAHGGIC = new float[7] { 0.9f, 0.85f, 0.8f, 0.75f, 0.7f, 0.65f, 0.6f };

	private float[] OJPOINKJKBN = new float[7] { 0.9f, 0.85f, 0.8f, 0.75f, 0.7f, 0.65f, 0.6f };

	private float[] HMCOFJDEFFP = new float[7];

	private int[] KDDLMOBAAJO = new int[6] { 0, 1, 2, 3, 4, 5 };

	private int CIKBMNCFLKC;

	private int HJHNBIFJDJO;

	private int APHGCKNNFGB;

	private int ENMMCLMBPDK;

	private int KDAPEMALBFD;

	private int DCNHJPCCAIC;

	private float[] OCKBBKAHGDN = new float[2] { -5f, 5f };

	private float EGLHMKOGCCI = 1f;

	private float PCPMDNCEAFA;

	public static float mFPS;

	public int frames;

	private float NCNIKOGBKEJ;

	private float FMELNGMAHGA;

	private bool HDINMDCENBF;

	private bool LIDGICBAIBH;

	private Vector2 AOCEFPBEPBB = new Vector2(200f, 60f);

	private Rect BIANLBLAKIF;

	private Rect EJGIHPDPHIB;

	private Rect LGEBMOHMGCE;

	private Rect FBJIEKKPMML;

	private Rect LKNMHFEOPOK;

	private Rect PODADBBDNME;

	private Rect GDGEGOMFFOJ;

	private Rect PKGHPBAPINH;

	private Rect PFHAOIMCDLC;

	private GUIContent BAIHNMGABII = new GUIContent();

	private Rect KOAHKMDJALA;

	private GUIContent KJPLCIBLIMI = new GUIContent();

	private Rect OCKAINMOBIG;

	private GUIContent DNOMLKNCEKH = new GUIContent();

	private Rect ICDDLHCPAFJ;

	private GUIContent MAKMJEMMONO = new GUIContent();

	private Rect ILFMLICONFK;

	private GUIContent IPDMDODHBHC = new GUIContent();

	private Rect KKFHCOCHKPN;

	private GUIContent EEDFMGFCALN = new GUIContent();

	private Rect GGOJBPALCIB;

	private GUIContent KDDPKFPHJEE = new GUIContent();

	private Rect NMDDCHIFIHE;

	private GUIContent LPELHPIAOLE = new GUIContent();

	private Rect KJPBFKCKGLG;

	private GUIContent EHMCAAPNLCO = new GUIContent();

	private Rect EMAKOBAIMKH;

	private GUIContent CELDELEMGFM = new GUIContent();

	private Rect KHDACGGHGCI;

	private GUIContent OAFPMKNCPON = new GUIContent();

	private Rect CEPGGGGNFFJ;

	private GUIContent AINDPAFCIGP = new GUIContent();

	private Rect MGJKHJIIPDO;

	private GUIContent OCMIHPOJOMG = new GUIContent();

	private Rect OIHOFHCKCNM;

	private GUIContent KFBIPAOMKBP = new GUIContent();

	private Rect ICFHHALMJGC;

	private GUIContent NFJECNNHJGC = new GUIContent();

	private Rect MBJNDBACBHO;

	private GUIContent NEDDDPIHEKF = new GUIContent();

	private Rect PIJPBHEKJDM;

	private GUIContent IJNALHOKKJD = new GUIContent();

	private Rect BNGKMKPBKAM;

	private GUIContent JEALHKBDFOH = new GUIContent();

	private Rect KMKAALMMLOI;

	private GUIContent JAJOIIFMLCM = new GUIContent();

	private Rect MPKCMFCHJPL;

	private GUIContent PMDKCKJIKGA = new GUIContent();

	private Rect EJELKLFJIKL;

	private GUIContent JCPDGECABNK = new GUIContent();

	private Rect CMGABHOJMCF;

	private GUIContent HIKFNPLDHKG = new GUIContent();

	private Rect DPOLNHAGMNN;

	private int EKHOGOAGEMD = 1;

	private int[] OJPIDLKCHFP = new int[4] { 0, 16, 24, 32 };

	private SRPBatcherProfiler JNLOEBALFOM;

	private AndroidPackageValidation KNAFFECPDKA;

	private Camera NOBOLIFIBCB;

	private Camera LBIENJNLDJC;

	private UniversalAdditionalCameraData DBCBOILGDLI;

	private float KALAGDKGJGJ;

	private Terrain[] KJOHMNNBDKN;

	private ParticleSystem[] ANDDECCALCP;

	private List<ParticleSystem> ENHGIECOOAI;

	private MeshRenderer[] JHCJABJHFLD;

	private SkinnedMeshRenderer[] KGPCIJPEILK;

	private GameObject HPLDBFAODJA;

	private GameObject NBAICODIILH;

	private BloomExt EFLJEDKGPJL;

	private ExponentialHeightFog PPBNEHDBNEI;

	private TemporalAntiAliasing IBGPBCMMADC;

	private Vignette LHMKKHKACPG;

	private DepthOfField CKIAOMHEMKK;

	private Tonemapping LJLDBHNPJHH;

	private ColorAdjustments IINLKJIJKDH;

	private ForwardRendererData JPLOLHGODIE;

	private bool EKCEPBIFEEC;

	private bool OOFELLEHEJL;

	private bool OHJNDEHJFMC;

	private bool EFPEHLLCLCG;

	private bool APHKBIDHBGI = true;

	private bool COJMMDLIPGO;

	private OPAIOHOAACK HCICGDFMKDK = OPAIOHOAACK.Battle;

	private GraphicsProfile LLPBGDFHLBJ;

	private const int FONLBIHCBOH = 60;

	private bool HLMFAGGJCIG;

	private bool BLOOAOEBLKF;

	private bool AALBNCJNNIH;

	private void OnEnable()
	{
		BLOOAOEBLKF = false;
		KMFDKAKKFGD.IJANCPEJPBA.label.fontSize = 20;
		KMFDKAKKFGD.IJANCPEJPBA.button.fontSize = 20;
		Rect kOAHKMDJALA = new Rect(KMFDKAKKFGD.BMPKMJAHGJB(AOCEFPBEPBB, anchor4), AOCEFPBEPBB);
		KOAHKMDJALA = kOAHKMDJALA;
		BAIHNMGABII.text = "START";
	}

	private void Update()
	{
		if (BLOOAOEBLKF)
		{
			frames++;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (realtimeSinceStartup > PCPMDNCEAFA + EGLHMKOGCCI)
			{
				mFPS = (float)frames / (realtimeSinceStartup - PCPMDNCEAFA);
				PCPMDNCEAFA = realtimeSinceStartup;
				frames = 0;
				FCMKJABEDAA.text = $"FPS:{mFPS:f}\nSize:{Screen.currentResolution.width:f0}-{Screen.currentResolution.height:f0}\nRenderScale:{UniversalRenderPipeline.asset.renderScale:f}+Qua:{QualitySettings.GetQualityLevel():d}";
			}
		}
	}

	private void OnGUI()
	{
		HDOOEEMOJLC();
	}

	public void HDOOEEMOJLC()
	{
		if (!BLOOAOEBLKF)
		{
			if (KMFDKAKKFGD.EFDKONBCKGP(KOAHKMDJALA, BAIHNMGABII))
			{
				LLAFLEJCFBN();
			}
			return;
		}
		KMFDKAKKFGD.NGKDJOAJPGD(FCMKJABEDAA, anchor0);
		KMFDKAKKFGD.NGKDJOAJPGD(KPDMIODCDOO, anchor3);
		if (KMFDKAKKFGD.EFDKONBCKGP(BIANLBLAKIF, CHDOPFGECMI))
		{
			COJMMDLIPGO = !COJMMDLIPGO;
			if (!COJMMDLIPGO)
			{
				LLAFLEJCFBN();
			}
			else
			{
				JNLOEBALFOM = GetComponent<SRPBatcherProfiler>();
				JNLOEBALFOM.enabled = false;
			}
		}
		if (COJMMDLIPGO)
		{
			return;
		}
		if (KMFDKAKKFGD.EFDKONBCKGP(EJGIHPDPHIB, IEBCCCPEDCM))
		{
			IBMHHMOBLOA = ++IBMHHMOBLOA % HMCOFJDEFFP.Length;
			UniversalRenderPipeline.asset.renderScale = HMCOFJDEFFP[IBMHHMOBLOA];
			IEBCCCPEDCM.text = "Scale:" + UniversalRenderPipeline.asset.renderScale;
		}
		if (KMFDKAKKFGD.EFDKONBCKGP(PFHAOIMCDLC, FOCJFBEFKAL))
		{
			JPLOLHGODIE.MultiRenderTarget = !JPLOLHGODIE.MultiRenderTarget;
			FOCJFBEFKAL.text = "MRT:" + JPLOLHGODIE.MultiRenderTarget;
		}
		if (KMFDKAKKFGD.EFDKONBCKGP(GGOJBPALCIB, EEDFMGFCALN))
		{
			NOBOLIFIBCB.allowMSAA = !NOBOLIFIBCB.allowMSAA;
			EEDFMGFCALN.text = "MSAA:" + NOBOLIFIBCB.allowMSAA;
		}
		if (KMFDKAKKFGD.EFDKONBCKGP(LGEBMOHMGCE, ECHINCPPNKL))
		{
			JPLOLHGODIE.MobileTarget = !JPLOLHGODIE.MobileTarget;
			ECHINCPPNKL.text = "MobileTarget:" + JPLOLHGODIE.MobileTarget;
		}
		if (KMFDKAKKFGD.EFDKONBCKGP(FBJIEKKPMML, NAPAACPHKCC))
		{
			DBCBOILGDLI.renderPostProcessing = !DBCBOILGDLI.renderPostProcessing;
			NAPAACPHKCC.text = (DBCBOILGDLI.renderPostProcessing ? "PP ON" : "PP OFF");
		}
		if (DBCBOILGDLI.renderPostProcessing)
		{
			if (KMFDKAKKFGD.EFDKONBCKGP(LKNMHFEOPOK, PIPKPLMBOCH))
			{
				CIKBMNCFLKC = ++CIKBMNCFLKC % 3;
				DBCBOILGDLI.antialiasing = (AntialiasingMode)CIKBMNCFLKC;
				PIPKPLMBOCH.text = DBCBOILGDLI.antialiasing.ToString();
			}
			if (DBCBOILGDLI.antialiasing == AntialiasingMode.FastApproximateAntialiasing)
			{
				if (KMFDKAKKFGD.EFDKONBCKGP(PODADBBDNME, HGNOJJKPJDE))
				{
					HJHNBIFJDJO = ++HJHNBIFJDJO % 3;
					DBCBOILGDLI.fxaaQuality = (FXAAQuality)HJHNBIFJDJO;
					HGNOJJKPJDE.text = DBCBOILGDLI.fxaaQuality.ToString();
				}
			}
			else if (DBCBOILGDLI.antialiasing == AntialiasingMode.SubpixelMorphologicalAntiAliasing && KMFDKAKKFGD.EFDKONBCKGP(PODADBBDNME, HGNOJJKPJDE))
			{
				HJHNBIFJDJO = ++HJHNBIFJDJO % 3;
				DBCBOILGDLI.smaaQuality = (SMAAQuality)HJHNBIFJDJO;
				HGNOJJKPJDE.text = DBCBOILGDLI.smaaQuality.ToString();
			}
		}
		if (KMFDKAKKFGD.EFDKONBCKGP(PKGHPBAPINH, BFMPBCKHKMB))
		{
			EFLJEDKGPJL.active = !EFLJEDKGPJL.active;
			BFMPBCKHKMB.text = "BLOOM:" + EFLJEDKGPJL.active;
		}
		if (KMFDKAKKFGD.EFDKONBCKGP(ICDDLHCPAFJ, DNOMLKNCEKH))
		{
			PPBNEHDBNEI.active = !PPBNEHDBNEI.active;
			DNOMLKNCEKH.text = "EHF:" + PPBNEHDBNEI.active;
		}
		if (KMFDKAKKFGD.EFDKONBCKGP(OCKAINMOBIG, KJPLCIBLIMI))
		{
			IBGPBCMMADC.active = !IBGPBCMMADC.active;
			KJPLCIBLIMI.text = "TAA:" + IBGPBCMMADC.active;
		}
		if (KMFDKAKKFGD.EFDKONBCKGP(KKFHCOCHKPN, IPDMDODHBHC))
		{
			CKIAOMHEMKK.active = !CKIAOMHEMKK.active;
			IPDMDODHBHC.text = "DOF:" + CKIAOMHEMKK.active;
		}
		if (KMFDKAKKFGD.EFDKONBCKGP(NMDDCHIFIHE, KDDPKFPHJEE))
		{
			UniversalRenderPipeline.asset.useSRPBatcher = !UniversalRenderPipeline.asset.useSRPBatcher;
			KDDPKFPHJEE.text = "SRPBatcher:" + UniversalRenderPipeline.asset.useSRPBatcher;
		}
		if (KMFDKAKKFGD.EFDKONBCKGP(KJPBFKCKGLG, LPELHPIAOLE))
		{
			APHGCKNNFGB = ++APHGCKNNFGB % 3;
			LPELHPIAOLE.text = "EnvLod:" + APHGCKNNFGB;
			FAACJNEEKPB.FFANHNKBLOH(APHGCKNNFGB);
		}
		if (KMFDKAKKFGD.EFDKONBCKGP(EMAKOBAIMKH, EHMCAAPNLCO))
		{
			ENMMCLMBPDK = ++ENMMCLMBPDK % 3;
			EHMCAAPNLCO.text = "CharLod:" + ENMMCLMBPDK;
			FAACJNEEKPB.BDNLAAMGANC(ENMMCLMBPDK);
		}
		if (KMFDKAKKFGD.EFDKONBCKGP(KHDACGGHGCI, CELDELEMGFM) && JHCJABJHFLD != null && JHCJABJHFLD.Length != 0)
		{
			MeshRenderer[] jHCJABJHFLD = JHCJABJHFLD;
			foreach (MeshRenderer meshRenderer in jHCJABJHFLD)
			{
				meshRenderer.gameObject.SetActive(!meshRenderer.gameObject.activeSelf);
			}
			CELDELEMGFM.text = "MRs:" + JHCJABJHFLD[0].gameObject.activeSelf;
		}
		if (KMFDKAKKFGD.EFDKONBCKGP(CEPGGGGNFFJ, OAFPMKNCPON) && KGPCIJPEILK != null && KGPCIJPEILK.Length != 0)
		{
			SkinnedMeshRenderer[] kGPCIJPEILK = KGPCIJPEILK;
			foreach (SkinnedMeshRenderer skinnedMeshRenderer in kGPCIJPEILK)
			{
				skinnedMeshRenderer.gameObject.SetActive(!skinnedMeshRenderer.gameObject.activeSelf);
			}
			OAFPMKNCPON.text = "SMRs:" + KGPCIJPEILK[0].gameObject.activeSelf;
		}
		if (KMFDKAKKFGD.EFDKONBCKGP(ICFHHALMJGC, KFBIPAOMKBP) && ANDDECCALCP != null && ANDDECCALCP.Length != 0)
		{
			ParticleSystem[] aNDDECCALCP = ANDDECCALCP;
			foreach (ParticleSystem particleSystem in aNDDECCALCP)
			{
				if (particleSystem != null)
				{
					particleSystem.gameObject.SetActive(!particleSystem.gameObject.activeSelf);
				}
			}
			KFBIPAOMKBP.text = "PSs:" + ANDDECCALCP[0].gameObject.activeSelf;
		}
		if (KMFDKAKKFGD.EFDKONBCKGP(MGJKHJIIPDO, AINDPAFCIGP) && KJOHMNNBDKN != null && KJOHMNNBDKN.Length != 0)
		{
			Terrain[] kJOHMNNBDKN = KJOHMNNBDKN;
			foreach (Terrain terrain in kJOHMNNBDKN)
			{
				terrain.gameObject.SetActive(!terrain.gameObject.activeSelf);
			}
			AINDPAFCIGP.text = "Terrains:" + KJOHMNNBDKN[0].gameObject.activeSelf;
		}
		if (KMFDKAKKFGD.EFDKONBCKGP(OIHOFHCKCNM, OCMIHPOJOMG))
		{
			UniversalRenderPipeline.asset.supportsMainLightShadows = !UniversalRenderPipeline.asset.supportsMainLightShadows;
			OCMIHPOJOMG.text = "Shadowmap:" + UniversalRenderPipeline.asset.supportsMainLightShadows;
		}
		if (KMFDKAKKFGD.EFDKONBCKGP(CMGABHOJMCF, JCPDGECABNK))
		{
			if (HPLDBFAODJA != null)
			{
				HPLDBFAODJA.SetActive(!HPLDBFAODJA.activeSelf);
			}
			JCPDGECABNK.text = "CommandCenterLayer:" + ((HPLDBFAODJA != null) ? HPLDBFAODJA.activeSelf.ToString() : "Null");
		}
		if (KMFDKAKKFGD.EFDKONBCKGP(DPOLNHAGMNN, HIKFNPLDHKG))
		{
			if (NBAICODIILH != null)
			{
				NBAICODIILH.SetActive(!NBAICODIILH.activeSelf);
			}
			HIKFNPLDHKG.text = "3DUI:" + ((NBAICODIILH != null) ? NBAICODIILH.activeSelf.ToString() : "Null");
		}
		if (KMFDKAKKFGD.EFDKONBCKGP(MBJNDBACBHO, NFJECNNHJGC))
		{
			APHKBIDHBGI = !APHKBIDHBGI;
			if (APHKBIDHBGI)
			{
				Shader.DisableKeyword("_TEST_DITHERFADE_OFF");
			}
			else
			{
				Shader.EnableKeyword("_TEST_DITHERFADE_OFF");
			}
			NFJECNNHJGC.text = "DITHER: " + APHKBIDHBGI;
		}
		if (KMFDKAKKFGD.EFDKONBCKGP(PIJPBHEKJDM, NEDDDPIHEKF))
		{
			DBCBOILGDLI.requiresDepthTexture = !DBCBOILGDLI.requiresDepthTexture;
			NEDDDPIHEKF.text = "CopyDepth:" + DBCBOILGDLI.requiresDepthTexture;
		}
		if (KMFDKAKKFGD.EFDKONBCKGP(BNGKMKPBKAM, IJNALHOKKJD))
		{
			KDAPEMALBFD = ++KDAPEMALBFD % 2;
			DBCBOILGDLI.depthPipelineSetting = (DepthPassPipelineSetting)KDAPEMALBFD;
			IJNALHOKKJD.text = "DepthPipeline:" + DBCBOILGDLI.depthPipelineSetting;
		}
		if (KMFDKAKKFGD.EFDKONBCKGP(KMKAALMMLOI, JEALHKBDFOH) && LBIENJNLDJC != null)
		{
			LBIENJNLDJC.GetComponent<UniversalAdditionalCameraData>().clearDepth = !LBIENJNLDJC.GetComponent<UniversalAdditionalCameraData>().clearDepth;
			JEALHKBDFOH.text = "UI Camera ClearDepth:" + LBIENJNLDJC.GetComponent<UniversalAdditionalCameraData>().clearDepth;
		}
	}

	private void OnDisable()
	{
	}

	private void OnApplicationQuit()
	{
		if ((bool)DBCBOILGDLI)
		{
			DBCBOILGDLI.SetRenderer(0);
		}
		foreach (ScriptableRendererFeature rendererFeature in DBCBOILGDLI.scriptableRenderer.rendererFeatures)
		{
			RenderObjects renderObjects = rendererFeature as RenderObjects;
			if ((bool)renderObjects)
			{
				renderObjects.settings.overrideMaterial = null;
			}
		}
	}

	private void LLAFLEJCFBN()
	{
		_ = SystemInfo.hasHiddenSurfaceRemovalOnGPU;
		KPDMIODCDOO.text = SystemInfo.graphicsDeviceVersion + "/" + SystemInfo.graphicsDeviceVendor + "/" + SystemInfo.deviceModel;
		CHDOPFGECMI.text = "Refresh";
		BIANLBLAKIF = new Rect(KMFDKAKKFGD.BMPKMJAHGJB(AOCEFPBEPBB, anchor1), AOCEFPBEPBB);
		EJGIHPDPHIB = BIANLBLAKIF;
		EJGIHPDPHIB.y += 60f;
		BIANLBLAKIF.x = 0.5f * ((float)Screen.width - AOCEFPBEPBB.x);
		PIPKPLMBOCH.text = "NONE";
		HGNOJJKPJDE.text = "LOW";
		BFMPBCKHKMB.text = "BLOOM:STANDARD";
		PFHAOIMCDLC = EJGIHPDPHIB;
		PFHAOIMCDLC.y += 60f;
		GGOJBPALCIB = PFHAOIMCDLC;
		GGOJBPALCIB.y += 60f;
		LGEBMOHMGCE = GGOJBPALCIB;
		LGEBMOHMGCE.y += 60f;
		FBJIEKKPMML = LGEBMOHMGCE;
		FBJIEKKPMML.y += 60f;
		LKNMHFEOPOK = FBJIEKKPMML;
		LKNMHFEOPOK.x += 25f;
		LKNMHFEOPOK.y += 60f;
		PODADBBDNME = LKNMHFEOPOK;
		PODADBBDNME.x += 25f;
		PODADBBDNME.y += 60f;
		NMDDCHIFIHE = FBJIEKKPMML;
		NMDDCHIFIHE.y += 180f;
		PKGHPBAPINH = NMDDCHIFIHE;
		PKGHPBAPINH.y += 60f;
		OCKAINMOBIG = PKGHPBAPINH;
		OCKAINMOBIG.y += 60f;
		KKFHCOCHKPN = OCKAINMOBIG;
		KKFHCOCHKPN.y += 60f;
		ICDDLHCPAFJ = KKFHCOCHKPN;
		ICDDLHCPAFJ.y += 60f;
		Volume volume = Object.FindObjectOfType<Volume>();
		if (volume != null)
		{
			volume.profile.TryGet<BloomExt>(out EFLJEDKGPJL);
			volume.profile.TryGet<ExponentialHeightFog>(out PPBNEHDBNEI);
			volume.profile.TryGet<TemporalAntiAliasing>(out IBGPBCMMADC);
			volume.profile.TryGet<Vignette>(out LHMKKHKACPG);
			volume.profile.TryGet<Tonemapping>(out LJLDBHNPJHH);
			volume.profile.TryGet<ColorAdjustments>(out IINLKJIJKDH);
			volume.profile.TryGet<DepthOfField>(out CKIAOMHEMKK);
		}
		ENHGIECOOAI = new List<ParticleSystem>();
		ParticleSystem[] array = Object.FindObjectsOfType<ParticleSystem>();
		EKCEPBIFEEC = false;
		if (array != null && array.Length != 0 && array[0].gameObject.activeSelf)
		{
			EKCEPBIFEEC = true;
			ANDDECCALCP = array;
			ParticleSystem[] array2 = array;
			foreach (ParticleSystem particleSystem in array2)
			{
				if (particleSystem.particleCount > 10)
				{
					ENHGIECOOAI.Add(particleSystem);
				}
			}
		}
		Terrain[] array3 = Object.FindObjectsOfType<Terrain>();
		OOFELLEHEJL = false;
		if (array3 != null && array3.Length != 0 && array3[0].gameObject.activeSelf)
		{
			OOFELLEHEJL = true;
			KJOHMNNBDKN = array3;
		}
		MeshRenderer[] array4 = Object.FindObjectsOfType<MeshRenderer>();
		OHJNDEHJFMC = false;
		if (array4 != null && array4.Length != 0 && array4[0].gameObject.activeSelf)
		{
			OHJNDEHJFMC = true;
			JHCJABJHFLD = array4;
		}
		SkinnedMeshRenderer[] array5 = Object.FindObjectsOfType<SkinnedMeshRenderer>();
		EFPEHLLCLCG = false;
		if (array5 != null && array5.Length != 0 && array5[0].gameObject.activeSelf)
		{
			EFPEHLLCLCG = true;
			KGPCIJPEILK = array5;
		}
		HPLDBFAODJA = GameObject.Find("Layer1");
		NBAICODIILH = GameObject.Find("Frontier_DayLightNormal");
		for (int j = 0; j < HMCOFJDEFFP.Length; j++)
		{
			HMCOFJDEFFP[j] = OEEDBAHGGIC[j];
		}
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB != null)
		{
			HCICGDFMKDK = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.OCBKAFDGGAJ();
			LLPBGDFHLBJ = Singleton<MBHDLHCPHHN>.Instance.FFJMAOCJMNE(HCICGDFMKDK);
			APHGCKNNFGB = LLPBGDFHLBJ.EnvLODLevel.value;
			ENMMCLMBPDK = LLPBGDFHLBJ.CharLODLevel.value;
			if (HCICGDFMKDK != OPAIOHOAACK.Battle)
			{
				for (int k = 0; k < HMCOFJDEFFP.Length; k++)
				{
					HMCOFJDEFFP[k] = OJPOINKJKBN[k];
				}
			}
		}
		else
		{
			HCICGDFMKDK = OPAIOHOAACK.Battle;
			APHGCKNNFGB = (ENMMCLMBPDK = 0);
		}
		IBMHHMOBLOA = 0;
		for (int l = 0; l < HMCOFJDEFFP.Length; l++)
		{
			if (UniversalRenderPipeline.asset.renderScale == HMCOFJDEFFP[l])
			{
				IBMHHMOBLOA = l;
				break;
			}
		}
		Rect kJPBFKCKGLG = new Rect(KMFDKAKKFGD.BMPKMJAHGJB(AOCEFPBEPBB, anchor0), AOCEFPBEPBB);
		KJPBFKCKGLG = kJPBFKCKGLG;
		KJPBFKCKGLG.y += 300f;
		LPELHPIAOLE.text = "EnvLod:" + APHGCKNNFGB;
		EMAKOBAIMKH = KJPBFKCKGLG;
		EMAKOBAIMKH.y += 60f;
		EHMCAAPNLCO.text = "CharLod:" + ENMMCLMBPDK;
		KHDACGGHGCI = EMAKOBAIMKH;
		KHDACGGHGCI.y += 60f;
		CELDELEMGFM.text = (OHJNDEHJFMC ? "MRs:True" : "MRs:False");
		CEPGGGGNFFJ = KHDACGGHGCI;
		CEPGGGGNFFJ.y += 60f;
		OAFPMKNCPON.text = (EFPEHLLCLCG ? "SMRs:True" : "SMRs:False");
		ICFHHALMJGC = CEPGGGGNFFJ;
		ICFHHALMJGC.y += 60f;
		KFBIPAOMKBP.text = (EKCEPBIFEEC ? "PSs:True" : "PSs:False");
		MGJKHJIIPDO = ICFHHALMJGC;
		MGJKHJIIPDO.y += 60f;
		AINDPAFCIGP.text = (OOFELLEHEJL ? "Terrains:True" : "Terrains:False");
		OIHOFHCKCNM = MGJKHJIIPDO;
		OIHOFHCKCNM.y += 60f;
		OCMIHPOJOMG.text = "ShadowMap:" + UniversalRenderPipeline.asset.supportsMainLightShadows;
		CMGABHOJMCF = OIHOFHCKCNM;
		CMGABHOJMCF.y += 60f;
		JCPDGECABNK.text = "CommandCenterLayer:" + ((HPLDBFAODJA != null) ? HPLDBFAODJA.activeSelf.ToString() : "Null");
		DPOLNHAGMNN = CMGABHOJMCF;
		DPOLNHAGMNN.y += 60f;
		HIKFNPLDHKG.text = "3DUI:" + ((NBAICODIILH != null) ? NBAICODIILH.activeSelf.ToString() : "Null");
		NOBOLIFIBCB = Camera.main;
		LBIENJNLDJC = null;
		Camera camera = null;
		Camera[] array6 = Object.FindObjectsOfType<Camera>();
		if (array6 != null)
		{
			Camera[] array7 = array6;
			foreach (Camera camera2 in array7)
			{
				UniversalAdditionalCameraData component = camera2.GetComponent<UniversalAdditionalCameraData>();
				if (NOBOLIFIBCB == null && component.renderType == CameraRenderType.Base)
				{
					if (camera2.targetTexture == null)
					{
						NOBOLIFIBCB = camera2;
					}
					else
					{
						camera = camera2;
					}
				}
				if (component.renderType == CameraRenderType.CustomUILinear || component.renderType == CameraRenderType.CustomUIGamma)
				{
					LBIENJNLDJC = camera2;
				}
			}
		}
		if (NOBOLIFIBCB == null && camera != null)
		{
			NOBOLIFIBCB = camera;
		}
		DBCBOILGDLI = NOBOLIFIBCB.GetComponent<UniversalAdditionalCameraData>();
		JPLOLHGODIE = UniversalRenderPipeline.asset.GetRendererData(DBCBOILGDLI.GetRenderer()) as ForwardRendererData;
		IEBCCCPEDCM.text = "Scale:" + UniversalRenderPipeline.asset.renderScale;
		FOCJFBEFKAL.text = "MRT:" + JPLOLHGODIE.MultiRenderTarget;
		ECHINCPPNKL.text = "MobileTarget:" + JPLOLHGODIE.MobileTarget;
		NAPAACPHKCC.text = (DBCBOILGDLI.renderPostProcessing ? "PP ON" : "PP OFF");
		if (DBCBOILGDLI.renderPostProcessing)
		{
			PIPKPLMBOCH.text = DBCBOILGDLI.antialiasing.ToString();
			if (DBCBOILGDLI.antialiasing == AntialiasingMode.FastApproximateAntialiasing)
			{
				HGNOJJKPJDE.text = DBCBOILGDLI.fxaaQuality.ToString();
			}
			else if (DBCBOILGDLI.antialiasing == AntialiasingMode.SubpixelMorphologicalAntiAliasing)
			{
				HGNOJJKPJDE.text = DBCBOILGDLI.smaaQuality.ToString();
			}
		}
		EEDFMGFCALN.text = "MSAA:" + NOBOLIFIBCB.allowMSAA;
		KDDPKFPHJEE.text = "SRPBatcher:" + UniversalRenderPipeline.asset.useSRPBatcher;
		JNLOEBALFOM = GetComponent<SRPBatcherProfiler>();
		JNLOEBALFOM.enabled = true;
		BLOOAOEBLKF = true;
		KOAHKMDJALA = new Rect(KMFDKAKKFGD.BMPKMJAHGJB(AOCEFPBEPBB, anchor4), AOCEFPBEPBB);
		BAIHNMGABII.text = "PLAYING";
		HLMFAGGJCIG = true;
		KJPLCIBLIMI.text = ((IBGPBCMMADC != null) ? ("TAA:" + IBGPBCMMADC.active) : "TAA:NULL");
		DNOMLKNCEKH.text = ((PPBNEHDBNEI != null) ? ("EHF:" + PPBNEHDBNEI.active) : "EHF:NULL");
		BFMPBCKHKMB.text = ((EFLJEDKGPJL != null) ? ("BLOOM:" + EFLJEDKGPJL.active) : "BLOOM:NULL");
		MAKMJEMMONO.text = ((LHMKKHKACPG != null) ? ("Vignette" + LHMKKHKACPG.active) : "Vignette:NULL");
		IPDMDODHBHC.text = ((CKIAOMHEMKK != null) ? ("DOF" + CKIAOMHEMKK.active) : "DOF:NULL");
		Rect rect = (MBJNDBACBHO = new Rect(KMFDKAKKFGD.BMPKMJAHGJB(AOCEFPBEPBB, anchor4), AOCEFPBEPBB));
		MBJNDBACBHO.x -= 180f;
		MBJNDBACBHO.y -= 60f;
		NFJECNNHJGC.text = "DITHER: true";
		PIJPBHEKJDM = rect;
		PIJPBHEKJDM.x += 180f;
		PIJPBHEKJDM.y -= 60f;
		NEDDDPIHEKF.text = "CopyDepth:" + DBCBOILGDLI.requiresDepthTexture;
		OIDNAONAKFL = 0;
		for (int m = 0; m < KDDLMOBAAJO.Length; m++)
		{
			if (UniversalRenderPipeline.asset.maxAdditionalLightsCount == KDDLMOBAAJO[m])
			{
				OIDNAONAKFL = m;
				break;
			}
		}
		BNGKMKPBKAM = rect;
		BNGKMKPBKAM.x -= 180f;
		BNGKMKPBKAM.y += 60f;
		KDAPEMALBFD = (int)DBCBOILGDLI.depthPipelineSetting;
		IJNALHOKKJD.text = "DepthPipeline:" + DBCBOILGDLI.depthPipelineSetting;
		KMKAALMMLOI = rect;
		KMKAALMMLOI.x += 180f;
		KMKAALMMLOI.y += 60f;
		JEALHKBDFOH.text = "UI Camera:NULL";
		if (LBIENJNLDJC != null)
		{
			JEALHKBDFOH.text = "UI Camera ClearDepth:" + LBIENJNLDJC.GetComponent<UniversalAdditionalCameraData>().clearDepth;
		}
	}
}
