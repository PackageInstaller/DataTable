using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GF.DarKov.FogOfWar.SDF;

public class VisionOcclusionSystem : MonoBehaviour
{
	private struct DJHEGPMPMIE
	{
		public int CINCEPAENNM;

		public Vector2 LAAAPEMFIIJ;

		public float EAEOCKOMKAO;
	}

	private const int MILIKBOBGLF = 0;

	private static readonly int LMNOBCMGGGP = Shader.PropertyToID("_DarKovFOWEnabled");

	[Header("Resource Paths")]
	public string visionSDFAssetPath;

	public string blueNoiseTexPath;

	public string spotCookieTexPath;

	public bool initializeOnAwake;

	[Header("Runtime Control")]
	public bool enableFogRendering = true;

	[Header("Runtime SDF Mode")]
	public BFFHCHOAKFP runtimeSdfMode = BFFHCHOAKFP.FinalMerged;

	[Header("Runtime Module Settings")]
	public RuntimeStaticSdfBakeSettings staticSdfSettings = new RuntimeStaticSdfBakeSettings();

	public RuntimeDynamicSdfBakeSettings dynamicSdfSettings = new RuntimeDynamicSdfBakeSettings();

	public RuntimeSdfMergeSettings mergeSdfSettings = new RuntimeSdfMergeSettings();

	public VisionSDFAsset fallbackSdfAsset;

	[Header("Dynamic SDF")]
	public bool requestDynamicBakeWhenOccluderDirty = true;

	[Header("Runtime Reference")]
	public Transform runtimeBakeTarget;

	public bool runtimeKeepTargetY;

	public bool requestRuntimeBakeOnInitialize = true;

	[Header("Static SDF Update")]
	public Vector2 staticBakeAreaSizeXZ = new Vector2(30f, 30f);

	public float staticRebakeDistanceThreshold = 6f;

	[Header("Dynamic SDF Update")]
	public Vector2 dynamicBakeAreaSizeXZ = new Vector2(30f, 30f);

	public float dynamicRebakeDistanceThreshold = 3f;

	[Header("Final SDF Update")]
	public Vector2 finalSdfAreaSizeXZ = new Vector2(30f, 30f);

	public float finalSdfUpdateDistanceThreshold = 6f;

	[Header("Common Textures")]
	public Texture2D blueNoiseTex;

	public Texture2D spotCookieTex;

	[Header("Debug Preview")]
	public MKDNDLDNAAM sdfPreviewTarget = MKDNDLDNAAM.CurrentOutput;

	public AGCJHPMFEBK sdfPreviewChannel = AGCJHPMFEBK.DistanceR;

	[Range(64f, 512f)]
	public int sdfPreviewSize = 192;

	public bool sdfPreviewAutoRepaint = true;

	[Header("Gizmos")]
	public bool drawReferenceCenterGizmo = true;

	public bool drawStaticBakeAreaGizmo = true;

	public bool drawDynamicBakeAreaGizmo = true;

	public bool drawFinalSdfAreaGizmo = true;

	public bool drawOnlyWhenSelected = true;

	public Color referenceCenterGizmoColor = new Color(1f, 1f, 0f, 1f);

	public Color staticBakeAreaGizmoColor = new Color(0.2f, 0.7f, 1f, 0.9f);

	public Color dynamicBakeAreaGizmoColor = new Color(1f, 0.55f, 0.15f, 0.9f);

	public Color finalSdfAreaGizmoColor = new Color(0.35f, 1f, 0.35f, 0.9f);

	private VisionOcclusionFeature HONJNJIILPD;

	private MCHMLMJEMNL FIPCNPJCJCO;

	private HPINGKIBKNF JBEMPFLHNEK;

	private AOFEJNOKAAK JEPNFKNPONJ;

	private bool HBEMINHNHFF;

	private bool NABIMBMIPHN;

	private bool PCHOBDNFICH;

	private bool KPMJBKPONNK;

	private bool LGOKCFGDOMI;

	private bool BAHDCEPEDIP;

	private Vector3 ACAACOEALAF;

	private Vector3 NIDMGLEOMGN;

	private Vector2 BBNEDIPMJCP;

	private Vector2 IKKHHOACFEK;

	private Vector3 HEPAIAHBLGM;

	private Vector2 NKDDDIBGHND;

	private int FDEPHGCHBHB = -1;

	private int HLJBPCFAECB = -1;

	private LPMMBJPBAOD ABOPKDBAHFC;

	private PLNBGKPDHLD GDPHEGLLJBJ;

	private MIIEKALKKGP HKDKMKNHOGE = MIIEKALKKGP.FMGDOJANIPK;

	private int FOBAGMDPAOB = -1;

	private BFFHCHOAKFP BFMDPKGKKOD;

	private readonly List<DJHEGPMPMIE> GOAANNLFHMG = new List<DJHEGPMPMIE>(4);

	private int OPFONOPDHGM = 1;

	private int JODBEHGAFGF;

	[CompilerGenerated]
	private static VisionOcclusionSystem PAOHMIJMEPF__BackingField;

	public static VisionOcclusionSystem CPBCCELOMJJ
	{
		[CompilerGenerated]
		get
		{
			return PAOHMIJMEPF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PAOHMIJMEPF__BackingField = value;
		}
	}

	public bool IIIIEDEGGIB => HBEMINHNHFF;

	public MCHMLMJEMNL IKDMFKABDGF => FIPCNPJCJCO;

	public HPINGKIBKNF CNHNLNJAMGF => JBEMPFLHNEK;

	public AOFEJNOKAAK FBGEHGHLCEE => JEPNFKNPONJ;

	public BFFHCHOAKFP AHMOEEDJHMA => runtimeSdfMode;

	public LPMMBJPBAOD GDLIDCHPBFK => ABOPKDBAHFC;

	public PLNBGKPDHLD MHMKICIEHAB => GDPHEGLLJBJ;

	public MIIEKALKKGP LFDAMEGAFBE => HKDKMKNHOGE;

	public int BHIKNADNEFN => FOBAGMDPAOB;

	public Vector3 PDIJNMCMBAG => ACAACOEALAF;

	public Vector3 DJJHIEBEDID => NIDMGLEOMGN;

	public Vector3 DPJOPKJDFIK => HEPAIAHBLGM;

	public bool OCJJHDCMNGK => NABIMBMIPHN;

	public bool IDNHFFBFPAI => PCHOBDNFICH;

	public bool JCLBLBOGDPF => KPMJBKPONNK;

	public bool EPANHAMBLMO => LGOKCFGDOMI;

	public bool LOJMJDNKFED => BAHDCEPEDIP;

	public int ICMFDAAPDMI => FDEPHGCHBHB;

	public int CKEBJNJGHBC => HLJBPCFAECB;

	public bool KMIJKDLIODH => MMDFOKHECIO();

	public int JOLODLOACFD => IJGFCDNMIKA();

	public int IBJLKEFPOCH => GOAANNLFHMG.Count;

	public int KAACDCOIKBJ => JODBEHGAFGF;

	private Vector3 OBPICCAJAFO(Vector3 MMONGFBFEKC)
	{
		bool num = !NABIMBMIPHN || GMPBOOIAEAC(BBNEDIPMJCP, staticBakeAreaSizeXZ) > 1E-06f;
		bool flag = !NABIMBMIPHN || MBKCLKABGPO(MMONGFBFEKC, ACAACOEALAF) >= staticRebakeDistanceThreshold * staticRebakeDistanceThreshold;
		if (!(num | flag))
		{
			return ACAACOEALAF;
		}
		return MMONGFBFEKC;
	}

	private Vector3 KEEEECNBHPA(Vector3 MMONGFBFEKC)
	{
		bool num = !KPMJBKPONNK || GMPBOOIAEAC(NKDDDIBGHND, finalSdfAreaSizeXZ) > 1E-06f;
		bool flag = !KPMJBKPONNK || MBKCLKABGPO(MMONGFBFEKC, HEPAIAHBLGM) >= finalSdfUpdateDistanceThreshold * finalSdfUpdateDistanceThreshold;
		if (!(num | flag))
		{
			return HEPAIAHBLGM;
		}
		return MMONGFBFEKC;
	}

	private void NGLMEFJCHOH()
	{
		if (ANKPBCJMLEP())
		{
			if (fallbackSdfAsset == null && !string.IsNullOrEmpty(visionSDFAssetPath))
			{
				fallbackSdfAsset = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<VisionSDFAsset>(visionSDFAssetPath);
			}
		}
		else
		{
			FNJFCJJNHJG();
		}
	}

	public bool CGAPMEJEBCL(out MIIEKALKKGP DMLAAAJAFLL, out LPMMBJPBAOD JIOGAHLDAJJ)
	{
		if (LLABFBNMEKG(out DMLAAAJAFLL, out JIOGAHLDAJJ))
		{
			return true;
		}
		DMLAAAJAFLL = MIIEKALKKGP.FMGDOJANIPK;
		JIOGAHLDAJJ = LPMMBJPBAOD.None;
		return false;
	}

	private static void GPMALLJJOGD(bool DOPNDNCHIAB)
	{
		Shader.SetGlobalFloat(LMNOBCMGGGP, DOPNDNCHIAB ? 1f : 0f);
	}

	private int FNKLEEJIEBH()
	{
		for (int i = 0; i <= 4; i++)
		{
			int oPFONOPDHGM = OPFONOPDHGM;
			OPFONOPDHGM = ((oPFONOPDHGM == int.MaxValue) ? 1 : (oPFONOPDHGM + 1));
			if (oPFONOPDHGM != 0 && OHJONLJBABM(oPFONOPDHGM) < 0)
			{
				return oPFONOPDHGM;
			}
		}
		return 0;
	}

	private void IHJPCKFOABP()
	{
		if (FIPCNPJCJCO == null)
		{
			FIPCNPJCJCO = new MCHMLMJEMNL();
		}
		if (JBEMPFLHNEK == null)
		{
			JBEMPFLHNEK = new HPINGKIBKNF();
		}
		if (JEPNFKNPONJ == null)
		{
			JEPNFKNPONJ = new AOFEJNOKAAK();
		}
	}

	private bool OMEONEAJLPP(out MIIEKALKKGP DMLAAAJAFLL)
	{
		return HEIFGCEGEIH(out DMLAAAJAFLL);
	}

	private void MGMNAMEGGHH(Bounds? AIKANJIDJAM, List<OKOIFJCENEH> JNPKKNPHAOK)
	{
		switch (runtimeSdfMode)
		{
		case BFFHCHOAKFP.StaticOnly:
			HMEIJAPCLMI(AIKANJIDJAM, JNPKKNPHAOK);
			break;
		case BFFHCHOAKFP.DynamicOnly:
			FJLAGFNNFHB(AIKANJIDJAM, JNPKKNPHAOK);
			break;
		case BFFHCHOAKFP.FinalMerged:
			if (LGOKCFGDOMI)
			{
				HMEIJAPCLMI(AIKANJIDJAM, JNPKKNPHAOK);
			}
			if (BAHDCEPEDIP)
			{
				FJLAGFNNFHB(AIKANJIDJAM, JNPKKNPHAOK);
			}
			break;
		}
	}

	private void ANNLENOPCCP(Vector3 MMONGFBFEKC)
	{
		if (runtimeSdfMode != BFFHCHOAKFP.FinalMerged || FBGEHGHLCEE == null || !LGOKCFGDOMI || !BAHDCEPEDIP)
		{
			return;
		}
		bool flag = HEIFGCEGEIH(out var DMLAAAJAFLL);
		bool flag2 = CNAGHPKBDJI(out var DMLAAAJAFLL2);
		bool num = flag && IKDMFKABDGF != null && IKDMFKABDGF.OCGIIHIBNEN;
		bool flag3 = flag2 && CNHNLNJAMGF != null && CNHNLNJAMGF.OCGIIHIBNEN;
		if (!(num & flag3))
		{
			AMOFDFCLLFJ();
			return;
		}
		bool flag4 = !FBGEHGHLCEE.BEELHMPFGNK;
		bool num2 = (!KPMJBKPONNK | flag4) || GMPBOOIAEAC(NKDDDIBGHND, finalSdfAreaSizeXZ) > 1E-06f;
		bool flag5 = !KPMJBKPONNK || MBKCLKABGPO(MMONGFBFEKC, HEPAIAHBLGM) >= finalSdfUpdateDistanceThreshold * finalSdfUpdateDistanceThreshold;
		int num3 = ((IKDMFKABDGF != null) ? IKDMFKABDGF.NLOBBBBJICN : (-1));
		int num4 = ((CNHNLNJAMGF != null) ? CNHNLNJAMGF.NLOBBBBJICN : (-1));
		bool flag6 = num3 != FDEPHGCHBHB || num4 != HLJBPCFAECB;
		if (num2 || flag5 || flag6)
		{
			Vector3 vector = ((flag5 || !KPMJBKPONNK) ? MMONGFBFEKC : HEPAIAHBLGM);
			FBGEHGHLCEE.ANNLENOPCCP(DMLAAAJAFLL, DMLAAAJAFLL2, vector, finalSdfAreaSizeXZ);
			HEPAIAHBLGM = vector;
			NKDDDIBGHND = finalSdfAreaSizeXZ;
			FDEPHGCHBHB = num3;
			HLJBPCFAECB = num4;
			KPMJBKPONNK = true;
		}
	}

	private static float GMPBOOIAEAC(Vector2 ACCGGGPIHAM, Vector2 FMDHHEJLPML)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Read out of bounds.*/;
	}

	private static bool LMJODGPLHNL(Vector3 AEEHMLBOOPB, float KKLLNAOJDIL)
	{
		if (KHJMECKLPGG(AEEHMLBOOPB.x) && KHJMECKLPGG(AEEHMLBOOPB.z) && KHJMECKLPGG(KKLLNAOJDIL))
		{
			return KKLLNAOJDIL > 0f;
		}
		return false;
	}

	private void CEGGHNPECHH(Vector3 BPEEOHDBHCJ, LLKHNJCLGHL MJCKAFAFJCH)
	{
		if (CNHNLNJAMGF != null)
		{
			CNHNLNJAMGF.EFPGIPBKBBE(BPEEOHDBHCJ, dynamicBakeAreaSizeXZ, MJCKAFAFJCH);
			KCPLMGDDMCK(BPEEOHDBHCJ);
		}
	}

	public bool GAOMPBAFCDF(Color EFIENNJDGKC, float PHHGNGBFMMD)
	{
		VisionOcclusionFeature visionOcclusionFeature = ((HONJNJIILPD != null) ? HONJNJIILPD : NBJMBHLIHDP());
		if (visionOcclusionFeature == null)
		{
			return false;
		}
		HONJNJIILPD = visionOcclusionFeature;
		visionOcclusionFeature.settings.FogColor = EFIENNJDGKC;
		visionOcclusionFeature.settings.FogStrength = Mathf.Clamp(PHHGNGBFMMD, 0f, 2f);
		return true;
	}

	private static bool KHJMECKLPGG(float IMBDBDFDNLH)
	{
		if (!float.IsNaN(IMBDBDFDNLH))
		{
			return !float.IsInfinity(IMBDBDFDNLH);
		}
		return false;
	}

	private void MMKAFPJOPCJ()
	{
		MIIEKALKKGP DMLAAAJAFLL;
		LPMMBJPBAOD JIOGAHLDAJJ;
		PLNBGKPDHLD GAKGIKHKHOG;
		if (HONJNJIILPD == null)
		{
			GPMALLJJOGD(DOPNDNCHIAB: false);
		}
		else if (!enableFogRendering)
		{
			GPMALLJJOGD(DOPNDNCHIAB: false);
			HONJNJIILPD.runtimeData.NIJCKENBIHJ();
			HONJNJIILPD.MCGIACGGMJJ();
			HONJNJIILPD.SetActive(active: false);
			FOBAGMDPAOB = Time.frameCount;
		}
		else if (LLABFBNMEKG(out DMLAAAJAFLL, out JIOGAHLDAJJ, out GAKGIKHKHOG))
		{
			HONJNJIILPD.runtimeData.FAFNPIONEHO = DMLAAAJAFLL.FAFNPIONEHO;
			HONJNJIILPD.runtimeData.OCJLGOIBFNE = DMLAAAJAFLL.MIMGLFFHFCK;
			HONJNJIILPD.runtimeData.EGFGMHOGHHP = DMLAAAJAFLL.APLLBGLKBNN;
			HONJNJIILPD.runtimeData.ABMHDAJPEBC = blueNoiseTex;
			HONJNJIILPD.runtimeData.OHIFEPNBLJP = spotCookieTex;
			IJEKEEKLFFG();
			HONJNJIILPD.SetActive(active: true);
			GPMALLJJOGD(DOPNDNCHIAB: true);
			ABOPKDBAHFC = JIOGAHLDAJJ;
			GDPHEGLLJBJ = GAKGIKHKHOG;
			HKDKMKNHOGE = DMLAAAJAFLL;
			FOBAGMDPAOB = Time.frameCount;
		}
		else
		{
			GPMALLJJOGD(DOPNDNCHIAB: false);
			HONJNJIILPD.runtimeData.NIJCKENBIHJ();
			HONJNJIILPD.MCGIACGGMJJ();
			HONJNJIILPD.SetActive(active: false);
			ABOPKDBAHFC = LPMMBJPBAOD.None;
			GDPHEGLLJBJ = PLNBGKPDHLD.None;
			HKDKMKNHOGE = MIIEKALKKGP.FMGDOJANIPK;
			FOBAGMDPAOB = Time.frameCount;
		}
	}

	private bool LLABFBNMEKG(out MIIEKALKKGP DMLAAAJAFLL, out LPMMBJPBAOD JIOGAHLDAJJ)
	{
		bool result = LLABFBNMEKG(out DMLAAAJAFLL, out JIOGAHLDAJJ, out var GAKGIKHKHOG);
		GDPHEGLLJBJ = GAKGIKHKHOG;
		return result;
	}

	private bool FENHGEFDKIL(bool MMDMBAFNIJG)
	{
		if (MMDMBAFNIJG && CNHNLNJAMGF != null)
		{
			return CNHNLNJAMGF.OCGIIHIBNEN;
		}
		return false;
	}

	public void AHPIOHAMIKL()
	{
		if (GOAANNLFHMG.Count != 0)
		{
			GOAANNLFHMG.Clear();
			POGJBCCNGHE();
		}
	}

	private void OnDestroy()
	{
		if (CPBCCELOMJJ == this)
		{
			CPBCCELOMJJ = null;
		}
		AHPIOHAMIKL();
		GPMALLJJOGD(DOPNDNCHIAB: false);
		FHIKAIEBOKM();
		FNJFCJJNHJG();
		if (blueNoiseTex != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(blueNoiseTex);
		}
		if (spotCookieTex != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(spotCookieTex);
		}
		VisionOcclusionFeature visionOcclusionFeature = NBJMBHLIHDP();
		if (visionOcclusionFeature != null)
		{
			visionOcclusionFeature.runtimeData.NIJCKENBIHJ();
			visionOcclusionFeature.MCGIACGGMJJ();
			visionOcclusionFeature.SetActive(active: false);
		}
	}

	private void MNIEEKGGBKI(Vector3 MMONGFBFEKC, LLKHNJCLGHL MJCKAFAFJCH)
	{
		if (BEELANGHIFE())
		{
			CNHNLNJAMGF.OEJLEDMAKFE(MMONGFBFEKC, dynamicBakeAreaSizeXZ, MJCKAFAFJCH);
			KCPLMGDDMCK(MMONGFBFEKC);
		}
	}

	private void LJIFLEEFOCK(Vector3 MMONGFBFEKC)
	{
		switch (runtimeSdfMode)
		{
		case BFFHCHOAKFP.FallbackAssetOnly:
			AMOFDFCLLFJ();
			break;
		case BFFHCHOAKFP.StaticOnly:
			if (BGLCBBFIANJ(MMONGFBFEKC, staticBakeAreaSizeXZ))
			{
				HFPKHJDNLKI(MMONGFBFEKC);
			}
			else if (IKDMFKABDGF != null)
			{
				IKDMFKABDGF.EFPGIPBKBBE(MMONGFBFEKC, staticBakeAreaSizeXZ);
				GMPAOKDMDBE(MMONGFBFEKC);
			}
			AMOFDFCLLFJ();
			break;
		case BFFHCHOAKFP.DynamicOnly:
		{
			LLKHNJCLGHL mJCKAFAFJCH2 = AHFPCPDOIBL(MMONGFBFEKC);
			if (mJCKAFAFJCH2.OCGIIHIBNEN)
			{
				MNIEEKGGBKI(MMONGFBFEKC, mJCKAFAFJCH2);
			}
			else
			{
				CEGGHNPECHH(MMONGFBFEKC, mJCKAFAFJCH2);
			}
			AMOFDFCLLFJ();
			break;
		}
		case BFFHCHOAKFP.FinalMerged:
		{
			LGOKCFGDOMI = BGLCBBFIANJ(MMONGFBFEKC, staticBakeAreaSizeXZ);
			LLKHNJCLGHL mJCKAFAFJCH = AHFPCPDOIBL(MMONGFBFEKC);
			BAHDCEPEDIP = mJCKAFAFJCH.OCGIIHIBNEN;
			if (LGOKCFGDOMI)
			{
				HFPKHJDNLKI(MMONGFBFEKC);
			}
			else
			{
				IIHDMOEKPEF(MMONGFBFEKC);
			}
			if (BAHDCEPEDIP)
			{
				MNIEEKGGBKI(MMONGFBFEKC, mJCKAFAFJCH);
			}
			else
			{
				CEGGHNPECHH(MMONGFBFEKC, mJCKAFAFJCH);
			}
			if (!LGOKCFGDOMI && !BAHDCEPEDIP && FBGEHGHLCEE != null)
			{
				FBGEHGHLCEE.EFPGIPBKBBE(MMONGFBFEKC, finalSdfAreaSizeXZ);
				HDGLKMMPEEH(MMONGFBFEKC);
			}
			else
			{
				AMOFDFCLLFJ();
			}
			break;
		}
		}
	}

	private int OHJONLJBABM(int CBFDFEGPHDG)
	{
		for (int i = 0; i < GOAANNLFHMG.Count; i++)
		{
			if (GOAANNLFHMG.get_Item(i).CINCEPAENNM == CBFDFEGPHDG)
			{
				return i;
			}
		}
		return -1;
	}

	private void Awake()
	{
		if (initializeOnAwake)
		{
			NPDMGKJOMDO();
		}
	}

	private void HMEIJAPCLMI(Bounds? AIKANJIDJAM, List<OKOIFJCENEH> JNPKKNPHAOK)
	{
		if (IKDMFKABDGF != null)
		{
			if (AIKANJIDJAM.HasValue)
			{
				IKDMFKABDGF.PGHFFIHACLJ(AIKANJIDJAM.Value, JNPKKNPHAOK);
			}
			else
			{
				IKDMFKABDGF.PGHFFIHACLJ(JNPKKNPHAOK);
			}
		}
	}

	private void POGJBCCNGHE()
	{
		JODBEHGAFGF++;
		if (JODBEHGAFGF == 0)
		{
			JODBEHGAFGF = 1;
		}
	}

	private void OnValidate()
	{
		IHJPCKFOABP();
		JHAAGGNOAIB();
	}

	private bool BEADEJOBAMM()
	{
		if (IKDMFKABDGF != null)
		{
			if (runtimeSdfMode != BFFHCHOAKFP.StaticOnly)
			{
				return runtimeSdfMode == BFFHCHOAKFP.FinalMerged;
			}
			return true;
		}
		return false;
	}

	private void OnDisable()
	{
		if (CPBCCELOMJJ == this)
		{
			CPBCCELOMJJ = null;
		}
		GPMALLJJOGD(DOPNDNCHIAB: false);
		if (HONJNJIILPD != null)
		{
			HONJNJIILPD.runtimeData.NIJCKENBIHJ();
			HONJNJIILPD.MCGIACGGMJJ();
			HONJNJIILPD.SetActive(active: false);
		}
	}

	private void LCOLOJPIIML(Vector3 MMONGFBFEKC)
	{
		switch (runtimeSdfMode)
		{
		case BFFHCHOAKFP.FallbackAssetOnly:
			break;
		case BFFHCHOAKFP.StaticOnly:
		{
			Vector3 vector2 = OBPICCAJAFO(MMONGFBFEKC);
			if (BGLCBBFIANJ(vector2, staticBakeAreaSizeXZ))
			{
				HHAJCOKBMGO(vector2);
			}
			else
			{
				IIHDMOEKPEF(vector2);
			}
			break;
		}
		case BFFHCHOAKFP.DynamicOnly:
		{
			Vector3 vector = OCHBKAJOEFN(MMONGFBFEKC);
			LLKHNJCLGHL mJCKAFAFJCH = AHFPCPDOIBL(vector);
			if (mJCKAFAFJCH.OCGIIHIBNEN)
			{
				JKDMOJGCFEA(vector, mJCKAFAFJCH);
			}
			else
			{
				CEGGHNPECHH(vector, mJCKAFAFJCH);
			}
			break;
		}
		case BFFHCHOAKFP.FinalMerged:
			AHCCAOKNMCP(MMONGFBFEKC);
			break;
		}
	}

	private void MDCMEEBKEIL()
	{
		Vector3 vector = IJJNBAADCDK();
		if (drawReferenceCenterGizmo)
		{
			Gizmos.color = referenceCenterGizmoColor;
			Gizmos.DrawSphere(vector, 0.18f);
		}
		if (drawStaticBakeAreaGizmo)
		{
			GLDNFPLDPOE(NABIMBMIPHN ? ACAACOEALAF : vector, staticBakeAreaSizeXZ, staticBakeAreaGizmoColor);
		}
		if (drawDynamicBakeAreaGizmo)
		{
			GLDNFPLDPOE(PCHOBDNFICH ? NIDMGLEOMGN : vector, dynamicBakeAreaSizeXZ, dynamicBakeAreaGizmoColor);
		}
		if (drawFinalSdfAreaGizmo)
		{
			GLDNFPLDPOE(KPMJBKPONNK ? HEPAIAHBLGM : vector, finalSdfAreaSizeXZ, finalSdfAreaGizmoColor);
		}
	}

	private bool HEIFGCEGEIH(out MIIEKALKKGP DMLAAAJAFLL)
	{
		if (IKDMFKABDGF != null && IKDMFKABDGF.CCDHDCKDPDD(out DMLAAAJAFLL))
		{
			return true;
		}
		DMLAAAJAFLL = MIIEKALKKGP.FMGDOJANIPK;
		return false;
	}

	private bool BEELANGHIFE()
	{
		if (CNHNLNJAMGF != null)
		{
			if (runtimeSdfMode != BFFHCHOAKFP.DynamicOnly)
			{
				return runtimeSdfMode == BFFHCHOAKFP.FinalMerged;
			}
			return true;
		}
		return false;
	}

	private void IIHDMOEKPEF(Vector3 BPEEOHDBHCJ)
	{
		if (IKDMFKABDGF != null)
		{
			IKDMFKABDGF.EFPGIPBKBBE(BPEEOHDBHCJ, staticBakeAreaSizeXZ);
			GMPAOKDMDBE(BPEEOHDBHCJ);
		}
	}

	public void NPDMGKJOMDO()
	{
		GPMALLJJOGD(DOPNDNCHIAB: false);
		IHJPCKFOABP();
		HONJNJIILPD = NBJMBHLIHDP();
		if (HONJNJIILPD == null)
		{
			LoggerHelper.Error("[DarKov FOW] 初始化失败，未找到 feature！");
			return;
		}
		NGLMEFJCHOH();
		if (runtimeSdfMode == BFFHCHOAKFP.FallbackAssetOnly && fallbackSdfAsset == null)
		{
			LoggerHelper.Error("[DarKov FOW] 初始化失败，VisionSDFAsset path: " + visionSDFAssetPath);
			return;
		}
		blueNoiseTex = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Texture2D>(blueNoiseTexPath);
		if (blueNoiseTex == null)
		{
			LoggerHelper.Error("[DarKov FOW] 初始化失败，BlueNoise texture path: " + blueNoiseTexPath);
			return;
		}
		spotCookieTex = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Texture2D>(spotCookieTexPath);
		if (spotCookieTex == null)
		{
			LoggerHelper.Error("[DarKov FOW] 初始化失败，SpotCookie texture path: " + spotCookieTexPath);
			return;
		}
		GJAIONFHBMA();
		BFMDPKGKKOD = runtimeSdfMode;
		HBEMINHNHFF = true;
		if (requestRuntimeBakeOnInitialize)
		{
			Vector3 mMONGFBFEKC = IJJNBAADCDK();
			LJIFLEEFOCK(mMONGFBFEKC);
			DKDKBCDAFAD();
		}
		ANNLENOPCCP(IJJNBAADCDK());
		MMKAFPJOPCJ();
	}

	public bool HLFNMDJIFPD(int CBFDFEGPHDG, Vector3 AEEHMLBOOPB, float KKLLNAOJDIL)
	{
		if (CBFDFEGPHDG == 0 || !LMJODGPLHNL(AEEHMLBOOPB, KKLLNAOJDIL))
		{
			return false;
		}
		int num = OHJONLJBABM(CBFDFEGPHDG);
		if (num < 0)
		{
			return false;
		}
		DJHEGPMPMIE value = GOAANNLFHMG.get_Item(num);
		if (value.LAAAPEMFIIJ.x == AEEHMLBOOPB.x && value.LAAAPEMFIIJ.y == AEEHMLBOOPB.z && value.EAEOCKOMKAO == KKLLNAOJDIL)
		{
			return true;
		}
		value.LAAAPEMFIIJ = new Vector2(AEEHMLBOOPB.x, AEEHMLBOOPB.z);
		value.EAEOCKOMKAO = KKLLNAOJDIL;
		GOAANNLFHMG.set_Item(num, value);
		POGJBCCNGHE();
		return true;
	}

	private bool DKOHACACJIO(out MIIEKALKKGP DMLAAAJAFLL)
	{
		if (HEIFGCEGEIH(out DMLAAAJAFLL))
		{
			return true;
		}
		return CKPMLINCNNN(out DMLAAAJAFLL);
	}

	private bool CNAGHPKBDJI(out MIIEKALKKGP DMLAAAJAFLL)
	{
		//IL_001f: Unsupported input type for neg.
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			return (byte)(int)/*OpCode not supported: Nop*/ != 0;
		}
		if (/*Error near IL_001f: Stack underflow*/ != /*Error near IL_001f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 0 - /*Error near IL_0020: Stack underflow*/;
		/*Error near IL_0020: Not a type handle*/;
	}

	private void FJLAGFNNFHB(Bounds? AIKANJIDJAM, List<OKOIFJCENEH> JNPKKNPHAOK)
	{
		if (CNHNLNJAMGF != null)
		{
			if (AIKANJIDJAM.HasValue)
			{
				CNHNLNJAMGF.PGHFFIHACLJ(AIKANJIDJAM.Value, JNPKKNPHAOK);
			}
			else
			{
				CNHNLNJAMGF.PGHFFIHACLJ(JNPKKNPHAOK);
			}
		}
	}

	private void HMEEAANCKIA()
	{
		if (BFMDPKGKKOD != runtimeSdfMode)
		{
			BFMDPKGKKOD = runtimeSdfMode;
			NGLMEFJCHOH();
			HLNMDPDCNFB();
		}
	}

	public bool PGHFFIHACLJ(Bounds AIKANJIDJAM, List<OKOIFJCENEH> JNPKKNPHAOK)
	{
		if (JNPKKNPHAOK == null)
		{
			return false;
		}
		JNPKKNPHAOK.Clear();
		MGMNAMEGGHH(AIKANJIDJAM, JNPKKNPHAOK);
		return JNPKKNPHAOK.Count > 0;
	}

	private bool ANKPBCJMLEP()
	{
		return runtimeSdfMode == BFFHCHOAKFP.FallbackAssetOnly;
	}

	private bool MCIJLPHPJLN(bool ENHMKDBCPBK)
	{
		if (!ENHMKDBCPBK)
		{
			return false;
		}
		if (IKDMFKABDGF != null && IKDMFKABDGF.IEFAOCEHEED())
		{
			return IKDMFKABDGF.OCGIIHIBNEN;
		}
		if (fallbackSdfAsset != null)
		{
			return fallbackSdfAsset.sdfTexture != null;
		}
		return false;
	}

	private static void GLDNFPLDPOE(Vector3 BPEEOHDBHCJ, Vector2 EKHGOMIKJMD, Color DEMILDDLMBN)
	{
		if (!(EKHGOMIKJMD.x <= 0f) && !(EKHGOMIKJMD.y <= 0f))
		{
			Color color = Gizmos.color;
			Gizmos.color = DEMILDDLMBN;
			Gizmos.DrawWireCube(BPEEOHDBHCJ, new Vector3(EKHGOMIKJMD.x, 0.05f, EKHGOMIKJMD.y));
			Gizmos.color = new Color(DEMILDDLMBN.r, DEMILDDLMBN.g, DEMILDDLMBN.b, 0.08f);
			Gizmos.DrawCube(BPEEOHDBHCJ, new Vector3(EKHGOMIKJMD.x, 0.02f, EKHGOMIKJMD.y));
			Gizmos.color = color;
		}
	}

	private void KCPLMGDDMCK(Vector3 BPEEOHDBHCJ)
	{
		NIDMGLEOMGN = BPEEOHDBHCJ;
		IKKHHOACFEK = dynamicBakeAreaSizeXZ;
		PCHOBDNFICH = true;
	}

	public Vector3 OEKKBINOCMJ()
	{
		return IJJNBAADCDK();
	}

	private void IJEKEEKLFFG()
	{
		VisionOcclusionFeature.MJCPCGIDJCO runtimeData = HONJNJIILPD.runtimeData;
		Vector4[] kOMOPPALEIA = runtimeData.KOMOPPALEIA;
		int num = Mathf.Min(GOAANNLFHMG.Count, kOMOPPALEIA.Length);
		int i;
		for (i = 0; i < num; i++)
		{
			DJHEGPMPMIE dJHEGPMPMIE = GOAANNLFHMG.get_Item(i);
			kOMOPPALEIA[i] = new Vector4(dJHEGPMPMIE.LAAAPEMFIIJ.x, dJHEGPMPMIE.LAAAPEMFIIJ.y, dJHEGPMPMIE.EAEOCKOMKAO, 0f);
		}
		for (; i < kOMOPPALEIA.Length; i++)
		{
			kOMOPPALEIA[i] = Vector4.zero;
		}
		runtimeData.IBJLKEFPOCH = num;
		runtimeData.KAACDCOIKBJ = JODBEHGAFGF;
	}

	private void LateUpdate()
	{
		if (HBEMINHNHFF)
		{
			HMEEAANCKIA();
			JHAAGGNOAIB();
			Vector3 mMONGFBFEKC = IJJNBAADCDK();
			LCOLOJPIIML(mMONGFBFEKC);
			DKDKBCDAFAD();
			GNGEDEMBFBJ(mMONGFBFEKC);
			MMKAFPJOPCJ();
		}
	}

	private void GJAIONFHBMA()
	{
		JHAAGGNOAIB();
		if (IKDMFKABDGF != null)
		{
			IKDMFKABDGF.NPDMGKJOMDO();
		}
		if (CNHNLNJAMGF != null)
		{
			CNHNLNJAMGF.NPDMGKJOMDO();
		}
		if (FBGEHGHLCEE != null)
		{
			FBGEHGHLCEE.NPDMGKJOMDO();
		}
	}

	private void HDGLKMMPEEH(Vector3 BPEEOHDBHCJ)
	{
		HEPAIAHBLGM = BPEEOHDBHCJ;
		NKDDDIBGHND = finalSdfAreaSizeXZ;
		FDEPHGCHBHB = -1;
		HLJBPCFAECB = -1;
		KPMJBKPONNK = true;
	}

	private void DKDKBCDAFAD()
	{
		if ((runtimeSdfMode == BFFHCHOAKFP.StaticOnly || runtimeSdfMode == BFFHCHOAKFP.FinalMerged) && IKDMFKABDGF != null)
		{
			IKDMFKABDGF.OKLKJLAPMGP();
		}
		if ((runtimeSdfMode == BFFHCHOAKFP.DynamicOnly || runtimeSdfMode == BFFHCHOAKFP.FinalMerged) && CNHNLNJAMGF != null)
		{
			CNHNLNJAMGF.OKLKJLAPMGP();
		}
	}

	private void AMOFDFCLLFJ()
	{
		if (FBGEHGHLCEE != null)
		{
			FBGEHGHLCEE.HLPBBAHGKHL();
		}
		KPMJBKPONNK = false;
		FDEPHGCHBHB = -1;
		HLJBPCFAECB = -1;
	}

	private int IJGFCDNMIKA()
	{
		int num = 17;
		num = (int)(num * 31 + runtimeSdfMode);
		num = (int)(num * 31 + GDPHEGLLJBJ);
		if (runtimeSdfMode == BFFHCHOAKFP.StaticOnly || runtimeSdfMode == BFFHCHOAKFP.FinalMerged)
		{
			num = num * 31 + ((IKDMFKABDGF != null) ? IKDMFKABDGF.JOLODLOACFD : 0);
		}
		if (runtimeSdfMode == BFFHCHOAKFP.DynamicOnly || runtimeSdfMode == BFFHCHOAKFP.FinalMerged)
		{
			num = num * 31 + ((CNHNLNJAMGF != null) ? CNHNLNJAMGF.JOLODLOACFD : 0);
		}
		num = num * 31 + (LGOKCFGDOMI ? 1 : 0);
		return num * 31 + (BAHDCEPEDIP ? 1 : 0);
	}

	private void GNGEDEMBFBJ(Vector3 MMONGFBFEKC)
	{
		if (runtimeSdfMode == BFFHCHOAKFP.FinalMerged && LGOKCFGDOMI && BAHDCEPEDIP)
		{
			ANNLENOPCCP(MMONGFBFEKC);
		}
	}

	private void OnEnable()
	{
		CPBCCELOMJJ = this;
	}

	public bool HMKJPLKEEOK(MKDNDLDNAAM IEELGIJIDAL, out MIIEKALKKGP DMLAAAJAFLL, out LPMMBJPBAOD JIOGAHLDAJJ)
	{
		switch (IEELGIJIDAL)
		{
		case MKDNDLDNAAM.Static:
			JIOGAHLDAJJ = LPMMBJPBAOD.Static;
			return PLOPFEPKIMG(out DMLAAAJAFLL);
		case MKDNDLDNAAM.Dynamic:
			JIOGAHLDAJJ = LPMMBJPBAOD.Dynamic;
			return EGBOLLHLAML(out DMLAAAJAFLL);
		case MKDNDLDNAAM.Final:
			JIOGAHLDAJJ = LPMMBJPBAOD.Final;
			return NFIKFACBEPJ(out DMLAAAJAFLL);
		default:
			return CGAPMEJEBCL(out DMLAAAJAFLL, out JIOGAHLDAJJ);
		}
	}

	private int OAJOPPBIMNE(bool MMDEPPNMIEA)
	{
		if (!MMDEPPNMIEA)
		{
			return -1;
		}
		if (IKDMFKABDGF != null && IKDMFKABDGF.IEFAOCEHEED())
		{
			return IKDMFKABDGF.NLOBBBBJICN;
		}
		return 0;
	}

	private LLKHNJCLGHL AHFPCPDOIBL(Vector3 BPEEOHDBHCJ)
	{
		if (CNHNLNJAMGF == null)
		{
			return default;
		}
		return CNHNLNJAMGF.EBOCGDLLLIB(BPEEOHDBHCJ, dynamicBakeAreaSizeXZ);
	}

	private void OnDrawGizmosSelected()
	{
		if (drawOnlyWhenSelected)
		{
			MDCMEEBKEIL();
		}
	}

	private void JKDMOJGCFEA(Vector3 MMONGFBFEKC, LLKHNJCLGHL MJCKAFAFJCH)
	{
		if (!BEELANGHIFE())
		{
			return;
		}
		bool flag = false;
		bool flag2 = !PCHOBDNFICH || GMPBOOIAEAC(IKKHHOACFEK, dynamicBakeAreaSizeXZ) > 1E-06f;
		if ((!PCHOBDNFICH | flag2) || !CNHNLNJAMGF.IEFAOCEHEED())
		{
			flag = true;
		}
		else
		{
			flag = MBKCLKABGPO(MMONGFBFEKC, NIDMGLEOMGN) >= dynamicRebakeDistanceThreshold * dynamicRebakeDistanceThreshold;
			if (!flag && requestDynamicBakeWhenOccluderDirty)
			{
				flag = CNHNLNJAMGF.ACEGODCPONK(MMONGFBFEKC, dynamicBakeAreaSizeXZ, MJCKAFAFJCH);
			}
		}
		if (flag)
		{
			MNIEEKGGBKI(MMONGFBFEKC, MJCKAFAFJCH);
		}
	}

	private VisionOcclusionFeature NBJMBHLIHDP()
	{
		UniversalRenderPipelineAsset universalRenderPipelineAsset = (UniversalRenderPipelineAsset)GraphicsSettings.renderPipelineAsset;
		if (universalRenderPipelineAsset == null)
		{
			return null;
		}
		ScriptableRenderer scriptableRenderer = universalRenderPipelineAsset.scriptableRenderer;
		if (scriptableRenderer == null)
		{
			return null;
		}
		foreach (ScriptableRendererFeature rendererFeature in scriptableRenderer.rendererFeatures)
		{
			if (rendererFeature.name == "VisionOcclusionFeature")
			{
				return (VisionOcclusionFeature)rendererFeature;
			}
		}
		return null;
	}

	private void OnDrawGizmos()
	{
		if (!drawOnlyWhenSelected)
		{
			MDCMEEBKEIL();
		}
	}

	private bool LLABFBNMEKG(out MIIEKALKKGP DMLAAAJAFLL, out LPMMBJPBAOD JIOGAHLDAJJ, out PLNBGKPDHLD GAKGIKHKHOG)
	{
		switch (runtimeSdfMode)
		{
		case BFFHCHOAKFP.FallbackAssetOnly:
			if (CKPMLINCNNN(out DMLAAAJAFLL))
			{
				JIOGAHLDAJJ = LPMMBJPBAOD.Fallback;
				GAKGIKHKHOG = PLNBGKPDHLD.FallbackAsset;
				return true;
			}
			break;
		case BFFHCHOAKFP.StaticOnly:
			if (OMEONEAJLPP(out DMLAAAJAFLL))
			{
				JIOGAHLDAJJ = LPMMBJPBAOD.Static;
				GAKGIKHKHOG = PLNBGKPDHLD.StaticOnly;
				return true;
			}
			break;
		case BFFHCHOAKFP.DynamicOnly:
			if (CNAGHPKBDJI(out DMLAAAJAFLL))
			{
				JIOGAHLDAJJ = LPMMBJPBAOD.Dynamic;
				GAKGIKHKHOG = PLNBGKPDHLD.DynamicOnly;
				return true;
			}
			break;
		case BFFHCHOAKFP.FinalMerged:
			return HOCINNKMLKF(out DMLAAAJAFLL, out JIOGAHLDAJJ, out GAKGIKHKHOG);
		}
		DMLAAAJAFLL = MIIEKALKKGP.FMGDOJANIPK;
		JIOGAHLDAJJ = LPMMBJPBAOD.None;
		GAKGIKHKHOG = PLNBGKPDHLD.None;
		return false;
	}

	private Vector3 IJJNBAADCDK()
	{
		Vector3 result = ((runtimeBakeTarget != null) ? runtimeBakeTarget.position : transform.position);
		if (!runtimeKeepTargetY)
		{
			result.y = 0f;
		}
		return result;
	}

	public bool PLOPFEPKIMG(out MIIEKALKKGP DMLAAAJAFLL)
	{
		return OMEONEAJLPP(out DMLAAAJAFLL);
	}

	public bool NFIKFACBEPJ(out MIIEKALKKGP DMLAAAJAFLL)
	{
		if (FBGEHGHLCEE != null && FBGEHGHLCEE.CCDHDCKDPDD(out DMLAAAJAFLL))
		{
			return true;
		}
		DMLAAAJAFLL = MIIEKALKKGP.FMGDOJANIPK;
		return false;
	}

	private bool CKPMLINCNNN(out MIIEKALKKGP DMLAAAJAFLL)
	{
		if (!ANKPBCJMLEP())
		{
			DMLAAAJAFLL = MIIEKALKKGP.FMGDOJANIPK;
			return false;
		}
		NGLMEFJCHOH();
		if (fallbackSdfAsset != null && fallbackSdfAsset.sdfTexture != null)
		{
			DMLAAAJAFLL = new MIIEKALKKGP
			{
				AFFJPPPMDLD = true,
				FAFNPIONEHO = fallbackSdfAsset.sdfTexture,
				MIMGLFFHFCK = fallbackSdfAsset.centerWS,
				APLLBGLKBNN = fallbackSdfAsset.sizeXZ
			};
			return true;
		}
		DMLAAAJAFLL = MIIEKALKKGP.FMGDOJANIPK;
		return false;
	}

	private void HLNMDPDCNFB()
	{
		if (runtimeSdfMode != BFFHCHOAKFP.StaticOnly && runtimeSdfMode != BFFHCHOAKFP.FinalMerged)
		{
			if (IKDMFKABDGF != null)
			{
				IKDMFKABDGF.HAEOFKFOMGJ();
			}
			NABIMBMIPHN = false;
		}
		if (runtimeSdfMode != BFFHCHOAKFP.DynamicOnly && runtimeSdfMode != BFFHCHOAKFP.FinalMerged)
		{
			if (CNHNLNJAMGF != null)
			{
				CNHNLNJAMGF.HAEOFKFOMGJ();
			}
			PCHOBDNFICH = false;
		}
		if (runtimeSdfMode != BFFHCHOAKFP.FinalMerged)
		{
			AMOFDFCLLFJ();
		}
	}

	private void FNJFCJJNHJG()
	{
		if (!(fallbackSdfAsset == null))
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(fallbackSdfAsset);
			fallbackSdfAsset = null;
		}
	}

	private static float MBKCLKABGPO(Vector3 ACCGGGPIHAM, Vector3 FMDHHEJLPML)
	{
		float num = ACCGGGPIHAM.x - FMDHHEJLPML.x;
		float num2 = ACCGGGPIHAM.z - FMDHHEJLPML.z;
		return num * num + num2 * num2;
	}

	public bool PBKIFMNMGIL(Vector3 AFEANGCIHIP)
	{
		if (!KHJMECKLPGG(AFEANGCIHIP.x) || !KHJMECKLPGG(AFEANGCIHIP.z))
		{
			return false;
		}
		for (int i = 0; i < GOAANNLFHMG.Count; i++)
		{
			DJHEGPMPMIE dJHEGPMPMIE = GOAANNLFHMG.get_Item(i);
			double num = (double)AFEANGCIHIP.x - (double)dJHEGPMPMIE.LAAAPEMFIIJ.x;
			double num2 = (double)AFEANGCIHIP.z - (double)dJHEGPMPMIE.LAAAPEMFIIJ.y;
			double num3 = dJHEGPMPMIE.EAEOCKOMKAO;
			if (num * num + num2 * num2 <= num3 * num3)
			{
				return true;
			}
		}
		return false;
	}

	public bool MHPJOIHAJAL(Vector3 AEEHMLBOOPB, float KKLLNAOJDIL, out int CBFDFEGPHDG)
	{
		CBFDFEGPHDG = 0;
		if (!LMJODGPLHNL(AEEHMLBOOPB, KKLLNAOJDIL) || GOAANNLFHMG.Count >= 4)
		{
			return false;
		}
		int num = FNKLEEJIEBH();
		if (num == 0)
		{
			return false;
		}
		GOAANNLFHMG.Add(new DJHEGPMPMIE
		{
			CINCEPAENNM = num,
			LAAAPEMFIIJ = new Vector2(AEEHMLBOOPB.x, AEEHMLBOOPB.z),
			EAEOCKOMKAO = KKLLNAOJDIL
		});
		POGJBCCNGHE();
		CBFDFEGPHDG = num;
		return true;
	}

	public bool EGBOLLHLAML(out MIIEKALKKGP DMLAAAJAFLL)
	{
		//IL_001f: Unsupported input type for neg.
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			return (byte)(int)/*OpCode not supported: Nop*/ != 0;
		}
		if (/*Error near IL_001f: Stack underflow*/ != /*Error near IL_001f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 0 - /*Error near IL_0020: Stack underflow*/;
		/*Error near IL_0020: Not a type handle*/;
	}

	private Vector3 OCHBKAJOEFN(Vector3 MMONGFBFEKC)
	{
		bool num = !PCHOBDNFICH || GMPBOOIAEAC(IKKHHOACFEK, dynamicBakeAreaSizeXZ) > 1E-06f;
		bool flag = !PCHOBDNFICH || MBKCLKABGPO(MMONGFBFEKC, NIDMGLEOMGN) >= dynamicRebakeDistanceThreshold * dynamicRebakeDistanceThreshold;
		if (!(num | flag))
		{
			return NIDMGLEOMGN;
		}
		return MMONGFBFEKC;
	}

	private void HHAJCOKBMGO(Vector3 MMONGFBFEKC)
	{
		if (BEADEJOBAMM())
		{
			bool flag = !NABIMBMIPHN || GMPBOOIAEAC(BBNEDIPMJCP, staticBakeAreaSizeXZ) > 1E-06f;
			if ((!NABIMBMIPHN | flag) || !IKDMFKABDGF.IEFAOCEHEED())
			{
				HFPKHJDNLKI(MMONGFBFEKC);
			}
			else if (MBKCLKABGPO(MMONGFBFEKC, ACAACOEALAF) >= staticRebakeDistanceThreshold * staticRebakeDistanceThreshold)
			{
				HFPKHJDNLKI(MMONGFBFEKC);
			}
		}
	}

	private bool MMDFOKHECIO()
	{
		if (runtimeSdfMode != BFFHCHOAKFP.FinalMerged)
		{
			return true;
		}
		if (!BAHDCEPEDIP)
		{
			return true;
		}
		if (CNHNLNJAMGF == null || !CNHNLNJAMGF.IEFAOCEHEED())
		{
			return false;
		}
		int num = CNHNLNJAMGF.NLOBBBBJICN;
		if (num < 0)
		{
			return false;
		}
		if (LGOKCFGDOMI)
		{
			if (KPMJBKPONNK)
			{
				return HLJBPCFAECB == num;
			}
			return false;
		}
		return true;
	}

	private void HFPKHJDNLKI(Vector3 MMONGFBFEKC)
	{
		if (BEADEJOBAMM())
		{
			IKDMFKABDGF.OEJLEDMAKFE(MMONGFBFEKC, staticBakeAreaSizeXZ);
			GMPAOKDMDBE(MMONGFBFEKC);
		}
	}

	private void FHIKAIEBOKM()
	{
		if (IKDMFKABDGF != null)
		{
			IKDMFKABDGF.CHLINNNHAOE();
		}
		if (CNHNLNJAMGF != null)
		{
			CNHNLNJAMGF.CHLINNNHAOE();
		}
		if (FBGEHGHLCEE != null)
		{
			FBGEHGHLCEE.CHLINNNHAOE();
		}
	}

	private void JHAAGGNOAIB()
	{
		IHJPCKFOABP();
		FIPCNPJCJCO.GLKEMCDIAIM(staticSdfSettings);
		JBEMPFLHNEK.GLKEMCDIAIM(dynamicSdfSettings);
		JEPNFKNPONJ.GLKEMCDIAIM(mergeSdfSettings);
	}

	private void GMPAOKDMDBE(Vector3 BPEEOHDBHCJ)
	{
		ACAACOEALAF = BPEEOHDBHCJ;
		BBNEDIPMJCP = staticBakeAreaSizeXZ;
		NABIMBMIPHN = true;
	}

	public void NJNKCBALKCK()
	{
		Vector3 mMONGFBFEKC = IJJNBAADCDK();
		LJIFLEEFOCK(mMONGFBFEKC);
		DKDKBCDAFAD();
		ANNLENOPCCP(mMONGFBFEKC);
		MMKAFPJOPCJ();
	}

	private bool HOCINNKMLKF(out MIIEKALKKGP DMLAAAJAFLL, out LPMMBJPBAOD JIOGAHLDAJJ, out PLNBGKPDHLD GAKGIKHKHOG)
	{
		bool flag = HEIFGCEGEIH(out var DMLAAAJAFLL2);
		bool flag2 = CNAGHPKBDJI(out var DMLAAAJAFLL3);
		bool flag3 = (LGOKCFGDOMI & flag) && IKDMFKABDGF != null && IKDMFKABDGF.OCGIIHIBNEN;
		bool flag4 = (BAHDCEPEDIP & flag2) && CNHNLNJAMGF != null && CNHNLNJAMGF.OCGIIHIBNEN;
		if (flag3 & flag4)
		{
			if (FBGEHGHLCEE != null && FBGEHGHLCEE.CCDHDCKDPDD(out DMLAAAJAFLL))
			{
				JIOGAHLDAJJ = LPMMBJPBAOD.Final;
				GAKGIKHKHOG = PLNBGKPDHLD.MergedFinal;
				return true;
			}
			DMLAAAJAFLL = DMLAAAJAFLL2;
			JIOGAHLDAJJ = LPMMBJPBAOD.Static;
			GAKGIKHKHOG = PLNBGKPDHLD.FinalBypassStatic;
			return true;
		}
		if (flag3)
		{
			DMLAAAJAFLL = DMLAAAJAFLL2;
			JIOGAHLDAJJ = LPMMBJPBAOD.Static;
			GAKGIKHKHOG = PLNBGKPDHLD.FinalBypassStatic;
			return true;
		}
		if (flag4)
		{
			DMLAAAJAFLL = DMLAAAJAFLL3;
			JIOGAHLDAJJ = LPMMBJPBAOD.Dynamic;
			GAKGIKHKHOG = PLNBGKPDHLD.FinalBypassDynamic;
			return true;
		}
		if (flag)
		{
			DMLAAAJAFLL = DMLAAAJAFLL2;
			JIOGAHLDAJJ = LPMMBJPBAOD.Static;
			GAKGIKHKHOG = PLNBGKPDHLD.FinalBypassEmptyStatic;
			return true;
		}
		if (flag2)
		{
			DMLAAAJAFLL = DMLAAAJAFLL3;
			JIOGAHLDAJJ = LPMMBJPBAOD.Dynamic;
			GAKGIKHKHOG = PLNBGKPDHLD.FinalBypassEmptyDynamic;
			return true;
		}
		if (!LGOKCFGDOMI && !BAHDCEPEDIP && FBGEHGHLCEE != null && FBGEHGHLCEE.CCDHDCKDPDD(out DMLAAAJAFLL))
		{
			JIOGAHLDAJJ = LPMMBJPBAOD.Final;
			GAKGIKHKHOG = PLNBGKPDHLD.EmptyFinal;
			return true;
		}
		DMLAAAJAFLL = MIIEKALKKGP.FMGDOJANIPK;
		JIOGAHLDAJJ = LPMMBJPBAOD.None;
		GAKGIKHKHOG = PLNBGKPDHLD.None;
		return false;
	}

	public bool PGHFFIHACLJ(List<OKOIFJCENEH> JNPKKNPHAOK)
	{
		if (JNPKKNPHAOK == null)
		{
			return false;
		}
		JNPKKNPHAOK.Clear();
		MGMNAMEGGHH(null, JNPKKNPHAOK);
		return JNPKKNPHAOK.Count > 0;
	}

	private bool JKAKEOPNDDP(Vector3 BPEEOHDBHCJ, Vector2 GBLAFJHJBNE)
	{
		if (CNHNLNJAMGF != null)
		{
			return CNHNLNJAMGF.AHJAFCHPIOC(BPEEOHDBHCJ, GBLAFJHJBNE);
		}
		return false;
	}

	private bool BGLCBBFIANJ(Vector3 BPEEOHDBHCJ, Vector2 GBLAFJHJBNE)
	{
		if (IKDMFKABDGF != null)
		{
			return IKDMFKABDGF.AHJAFCHPIOC(BPEEOHDBHCJ, GBLAFJHJBNE);
		}
		return false;
	}

	public bool OCMFCAJNBCA(int CBFDFEGPHDG)
	{
		if (CBFDFEGPHDG == 0)
		{
			return false;
		}
		int num = OHJONLJBABM(CBFDFEGPHDG);
		if (num < 0)
		{
			return false;
		}
		GOAANNLFHMG.RemoveAt(num);
		POGJBCCNGHE();
		return true;
	}

	private void AHCCAOKNMCP(Vector3 MMONGFBFEKC)
	{
		Vector3 vector = OBPICCAJAFO(MMONGFBFEKC);
		Vector3 vector2 = OCHBKAJOEFN(MMONGFBFEKC);
		LGOKCFGDOMI = BGLCBBFIANJ(vector, staticBakeAreaSizeXZ);
		LLKHNJCLGHL mJCKAFAFJCH = AHFPCPDOIBL(vector2);
		BAHDCEPEDIP = mJCKAFAFJCH.OCGIIHIBNEN;
		if (LGOKCFGDOMI)
		{
			HHAJCOKBMGO(vector);
		}
		else
		{
			IIHDMOEKPEF(vector);
		}
		if (BAHDCEPEDIP)
		{
			JKDMOJGCFEA(vector2, mJCKAFAFJCH);
		}
		else
		{
			CEGGHNPECHH(vector2, mJCKAFAFJCH);
		}
		if (LGOKCFGDOMI && BAHDCEPEDIP)
		{
			ANNLENOPCCP(MMONGFBFEKC);
		}
		else if (!LGOKCFGDOMI && !BAHDCEPEDIP)
		{
			if (FBGEHGHLCEE != null)
			{
				Vector3 bPEEOHDBHCJ = KEEEECNBHPA(MMONGFBFEKC);
				FBGEHGHLCEE.EFPGIPBKBBE(bPEEOHDBHCJ, finalSdfAreaSizeXZ);
				HDGLKMMPEEH(bPEEOHDBHCJ);
			}
		}
		else
		{
			AMOFDFCLLFJ();
		}
	}
}
