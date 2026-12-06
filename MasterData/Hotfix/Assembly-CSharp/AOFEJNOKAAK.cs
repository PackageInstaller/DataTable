using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

public sealed class AOFEJNOKAAK
{
	public enum KPDCJBDKDJB
	{
		Source = 0,
		_128 = 0x80,
		_256 = 0x100,
		_512 = 0x200,
		_1024 = 0x400,
		_2048 = 0x800
	}

	public enum GMIGOOOPIKD
	{
		StaticSource,
		DynamicSource,
		FirstValidSource
	}

	private const string EGNKKNPAJAG = "Assets/ShaderLab/GF2URP/FogOfWar/VisionSdfMerge.shader";

	private const string LNNGMAKGMLI = "Hidden/VisionSdfMerge";

	private Shader PLNIENAHENJ;

	private Material HLOAMEAOECA;

	public KPDCJBDKDJB LNIEJOPHFEP;

	public GMIGOOOPIKD BNNHKBGIGKO;

	public bool IIPDGOIPNCD;

	private RenderTexture KJEMCNHCMBI;

	private Vector3 JKOHALIAEIG;

	private Vector2 FNHFHNBHAMC;

	private int AEPIMNFKLIM = -1;

	private bool GJKOCDMLLGF;

	private bool MGHOJHGDCID;

	private int PDGAEGCODFG;

	private bool BFLFMNLGJLM;

	private int CCHAEMGPFAK;

	private int JAAJIILGPOM = -1;

	private static readonly int PAJBABPIJJO = Shader.PropertyToID("_StaticSDFTex");

	private static readonly int BJBLFFMEIAP = Shader.PropertyToID("_DynamicSDFTex");

	private static readonly int AFCHBOLJPJG = Shader.PropertyToID("_StaticCenterWS");

	private static readonly int GPBMBHHKEBH = Shader.PropertyToID("_StaticAreaSize");

	private static readonly int HCJNCOFFEJP = Shader.PropertyToID("_DynamicCenterWS");

	private static readonly int HLBONHPIBCN = Shader.PropertyToID("_DynamicAreaSize");

	private static readonly int MDFODBKBCJF = Shader.PropertyToID("_OutputCenterWS");

	private static readonly int EIMPGAGNCIN = Shader.PropertyToID("_OutputAreaSize");

	private static readonly int HNEFAGMOGGN = Shader.PropertyToID("_HasStaticSDF");

	private static readonly int OBKKIBGJMFG = Shader.PropertyToID("_HasDynamicSDF");

	public RenderTexture DECKENFPLDO => KJEMCNHCMBI;

	public Vector3 KPNEDELGMKJ => JKOHALIAEIG;

	public Vector2 AANADJGMJFA => FNHFHNBHAMC;

	public int MNFFJLOAOHK => AEPIMNFKLIM;

	public bool BEELHMPFGNK
	{
		get
		{
			if (GJKOCDMLLGF)
			{
				return KJEMCNHCMBI != null;
			}
			return false;
		}
	}

	public bool OCGIIHIBNEN => MGHOJHGDCID;

	private static bool BOAMJFFEGGF(Vector3 KBCLJFNLAAK, Vector2 BNMBCEKFMEK, Vector3 IMDGIEKDPPF, Vector2 EKAGFAPGLFK)
	{
		if (GCCFHCIBJNK(KBCLJFNLAAK.x, IMDGIEKDPPF.x) && GCCFHCIBJNK(KBCLJFNLAAK.z, IMDGIEKDPPF.z) && GCCFHCIBJNK(BNMBCEKFMEK.x, EKAGFAPGLFK.x))
		{
			return GCCFHCIBJNK(BNMBCEKFMEK.y, EKAGFAPGLFK.y);
		}
		return false;
	}

	public void CHLINNNHAOE()
	{
		IPIDODFEBDD(ref KJEMCNHCMBI);
		HLPBBAHGKHL();
		GGDJHCOLECH();
	}

	public bool CCDHDCKDPDD(out MIIEKALKKGP DMLAAAJAFLL)
	{
		if (!BEELHMPFGNK)
		{
			DMLAAAJAFLL = MIIEKALKKGP.FMGDOJANIPK;
			return false;
		}
		DMLAAAJAFLL = new MIIEKALKKGP
		{
			AFFJPPPMDLD = true,
			FAFNPIONEHO = KJEMCNHCMBI,
			MIMGLFFHFCK = JKOHALIAEIG,
			APLLBGLKBNN = FNHFHNBHAMC
		};
		return true;
	}

	private static Vector4 ECMHBNOIJLF(MIIEKALKKGP IMJEPJKHLDA)
	{
		return new Vector4(IMJEPJKHLDA.APLLBGLKBNN.x, IMJEPJKHLDA.APLLBGLKBNN.y, 0f, 0f);
	}

	private int KLJAMBHCLBM(Texture JAGJCMFCBOE)
	{
		if (LNIEJOPHFEP != KPDCJBDKDJB.Source)
		{
			return (int)LNIEJOPHFEP;
		}
		if (JAGJCMFCBOE != null)
		{
			return Mathf.Max(1, JAGJCMFCBOE.width);
		}
		return 512;
	}

	private static int IKBBJFBIKOK(MIIEKALKKGP DDLCKBBHGFH, MIIEKALKKGP NNIJFEMHJDP, Vector3 GMJGIENBIJF, Vector2 CJKPFINOPAH, int FGCMPAFPBJP, int KLCPEBDGJAM)
	{
		int num = 17;
		num = num * 31 + FGCMPAFPBJP;
		num = num * 31 + KLCPEBDGJAM;
		num = num * 31 + FDGJJLMHDOC(GMJGIENBIJF.x);
		num = num * 31 + FDGJJLMHDOC(GMJGIENBIJF.y);
		num = num * 31 + FDGJJLMHDOC(GMJGIENBIJF.z);
		num = num * 31 + FDGJJLMHDOC(CJKPFINOPAH.x);
		num = num * 31 + FDGJJLMHDOC(CJKPFINOPAH.y);
		CCIGGAKNCHH(ref num, DDLCKBBHGFH);
		CCIGGAKNCHH(ref num, NNIJFEMHJDP);
		return num;
	}

	public bool ANNLENOPCCP(MIIEKALKKGP DDLCKBBHGFH, MIIEKALKKGP NNIJFEMHJDP, Vector3 GMJGIENBIJF, Vector2 CJKPFINOPAH)
	{
		bool flag = HPKKBOOJDJK(DDLCKBBHGFH);
		bool flag2 = HPKKBOOJDJK(NNIJFEMHJDP);
		if ((!flag && !flag2) || CJKPFINOPAH.x <= 0.001f || CJKPFINOPAH.y <= 0.001f)
		{
			GJKOCDMLLGF = false;
			return false;
		}
		Texture jAGJCMFCBOE = LCGCJHCOCNF(DDLCKBBHGFH, NNIJFEMHJDP);
		int num = KLJAMBHCLBM(jAGJCMFCBOE);
		int kLCPEBDGJAM = num;
		int num2 = IKBBJFBIKOK(DDLCKBBHGFH, NNIJFEMHJDP, GMJGIENBIJF, CJKPFINOPAH, num, kLCPEBDGJAM);
		if (BFLFMNLGJLM && num2 == PDGAEGCODFG && BEELHMPFGNK)
		{
			return false;
		}
		LLLNODHELLJ(ref KJEMCNHCMBI, num, kLCPEBDGJAM, GraphicsFormat.R16G16B16A16_SFloat, 0);
		if (flag && !flag2 && BLLGHHOMFBL(DDLCKBBHGFH, GMJGIENBIJF, CJKPFINOPAH))
		{
			Graphics.Blit(DDLCKBBHGFH.FAFNPIONEHO, KJEMCNHCMBI);
		}
		else if ((!flag & flag2) && BLLGHHOMFBL(NNIJFEMHJDP, GMJGIENBIJF, CJKPFINOPAH))
		{
			Graphics.Blit(NNIJFEMHJDP.FAFNPIONEHO, KJEMCNHCMBI);
		}
		else
		{
			LLDMDAKFJGF();
			if (HLOAMEAOECA == null)
			{
				Debug.LogError("[RuntimeSdfMergeManager] Merge material is null.");
				return false;
			}
			OAPHCBEGKGM(DDLCKBBHGFH, NNIJFEMHJDP, flag, flag2, GMJGIENBIJF, CJKPFINOPAH);
		}
		JKOHALIAEIG = GMJGIENBIJF;
		FNHFHNBHAMC = CJKPFINOPAH;
		AEPIMNFKLIM = Time.frameCount;
		PDGAEGCODFG = num2;
		BFLFMNLGJLM = true;
		GJKOCDMLLGF = true;
		MGHOJHGDCID = flag | flag2;
		JAAJIILGPOM = CCHAEMGPFAK;
		if (IIPDGOIPNCD)
		{
			Debug.LogFormat("[RuntimeSdfMergeManager] Merge updated. HasStatic={0}, HasDynamic={1}, RT={2}, OutputCenter={3}, OutputArea={4}, StaticArea={5}, DynamicArea={6}", flag, flag2, num, JKOHALIAEIG, FNHFHNBHAMC, flag ? DDLCKBBHGFH.APLLBGLKBNN.ToString() : "Invalid", flag2 ? NNIJFEMHJDP.APLLBGLKBNN.ToString() : "Invalid");
		}
		return true;
	}

	public void HLPBBAHGKHL()
	{
		GJKOCDMLLGF = false;
		MGHOJHGDCID = false;
		BFLFMNLGJLM = false;
		PDGAEGCODFG = 0;
		AEPIMNFKLIM = -1;
		JAAJIILGPOM = -1;
	}

	private static void IPIDODFEBDD(ref RenderTexture APGDOBGPBLP)
	{
		if (!(APGDOBGPBLP == null))
		{
			APGDOBGPBLP.Release();
			IGCJAKDKJNG(APGDOBGPBLP);
			APGDOBGPBLP = null;
		}
	}

	public void LLDMDAKFJGF()
	{
		if (!(HLOAMEAOECA != null) || !(HLOAMEAOECA.shader != null) || !(HLOAMEAOECA.shader.name != "Hidden/InternalErrorShader"))
		{
			if (HLOAMEAOECA != null)
			{
				IGCJAKDKJNG(HLOAMEAOECA);
				HLOAMEAOECA = null;
			}
			if (PLNIENAHENJ == null)
			{
				PLNIENAHENJ = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>("Assets/ShaderLab/GF2URP/FogOfWar/VisionSdfMerge.shader");
			}
			if (PLNIENAHENJ == null)
			{
				LoggerHelper.Error("[Vision SDF] Shader asset not found: Assets/ShaderLab/GF2URP/FogOfWar/VisionSdfMerge.shader (Hidden/VisionSdfMerge)");
			}
			else
			{
				HLOAMEAOECA = new Material(PLNIENAHENJ);
			}
		}
	}

	private static int FDGJJLMHDOC(float NECKPKCEBJM)
	{
		return Mathf.RoundToInt(NECKPKCEBJM * 1000f);
	}

	public void EFPGIPBKBBE(Vector3 BPEEOHDBHCJ, Vector2 GBLAFJHJBNE)
	{
		if (GBLAFJHJBNE.x <= 0.001f || GBLAFJHJBNE.y <= 0.001f)
		{
			return;
		}
		int num = KLJAMBHCLBM(null);
		bool flag = KJEMCNHCMBI != null && KJEMCNHCMBI.width == num && KJEMCNHCMBI.height == num && KJEMCNHCMBI.graphicsFormat == GraphicsFormat.R16G16B16A16_SFloat;
		if (!flag || JAAJIILGPOM != CCHAEMGPFAK || !GJKOCDMLLGF || MGHOJHGDCID || !BOAMJFFEGGF(JKOHALIAEIG, FNHFHNBHAMC, BPEEOHDBHCJ, GBLAFJHJBNE))
		{
			LLLNODHELLJ(ref KJEMCNHCMBI, num, num, GraphicsFormat.R16G16B16A16_SFloat, 0);
			if (!flag || MGHOJHGDCID || JAAJIILGPOM != CCHAEMGPFAK || !BOAMJFFEGGF(JKOHALIAEIG, FNHFHNBHAMC, BPEEOHDBHCJ, GBLAFJHJBNE))
			{
				HDEIEJNDPOB(KJEMCNHCMBI);
			}
			JKOHALIAEIG = BPEEOHDBHCJ;
			FNHFHNBHAMC = GBLAFJHJBNE;
			AEPIMNFKLIM = Time.frameCount;
			PDGAEGCODFG = 0;
			BFLFMNLGJLM = false;
			GJKOCDMLLGF = true;
			MGHOJHGDCID = false;
			JAAJIILGPOM = CCHAEMGPFAK;
		}
	}

	private static bool BLLGHHOMFBL(MIIEKALKKGP IMJEPJKHLDA, Vector3 BPEEOHDBHCJ, Vector2 EKHGOMIKJMD)
	{
		if (!HPKKBOOJDJK(IMJEPJKHLDA))
		{
			return false;
		}
		if (GCCFHCIBJNK(IMJEPJKHLDA.MIMGLFFHFCK.x, BPEEOHDBHCJ.x) && GCCFHCIBJNK(IMJEPJKHLDA.MIMGLFFHFCK.z, BPEEOHDBHCJ.z) && GCCFHCIBJNK(IMJEPJKHLDA.APLLBGLKBNN.x, EKHGOMIKJMD.x))
		{
			return GCCFHCIBJNK(IMJEPJKHLDA.APLLBGLKBNN.y, EKHGOMIKJMD.y);
		}
		return false;
	}

	private static void LLLNODHELLJ(ref RenderTexture APGDOBGPBLP, int FGCMPAFPBJP, int KLCPEBDGJAM, GraphicsFormat BBKGLKJHKAJ, int KABDNJFGKME)
	{
		if (!(APGDOBGPBLP != null) || APGDOBGPBLP.width != FGCMPAFPBJP || APGDOBGPBLP.height != KLCPEBDGJAM || APGDOBGPBLP.graphicsFormat != BBKGLKJHKAJ)
		{
			IPIDODFEBDD(ref APGDOBGPBLP);
			RenderTextureDescriptor desc = new RenderTextureDescriptor(FGCMPAFPBJP, KLCPEBDGJAM, BBKGLKJHKAJ, KABDNJFGKME);
			desc.sRGB = false;
			desc.msaaSamples = 1;
			desc.useMipMap = false;
			desc.autoGenerateMips = false;
			APGDOBGPBLP = new RenderTexture(desc);
			APGDOBGPBLP.filterMode = FilterMode.Point;
			APGDOBGPBLP.wrapMode = TextureWrapMode.Clamp;
			APGDOBGPBLP.Create();
		}
	}

	private static void CCIGGAKNCHH(ref int KMIPOIEIBOB, MIIEKALKKGP IMJEPJKHLDA)
	{
		KMIPOIEIBOB = KMIPOIEIBOB * 31 + (IMJEPJKHLDA.AFFJPPPMDLD ? 1 : 0);
		KMIPOIEIBOB = KMIPOIEIBOB * 31 + ((IMJEPJKHLDA.FAFNPIONEHO != null) ? IMJEPJKHLDA.FAFNPIONEHO.GetInstanceID() : 0);
		KMIPOIEIBOB = KMIPOIEIBOB * 31 + FDGJJLMHDOC(IMJEPJKHLDA.MIMGLFFHFCK.x);
		KMIPOIEIBOB = KMIPOIEIBOB * 31 + FDGJJLMHDOC(IMJEPJKHLDA.MIMGLFFHFCK.y);
		KMIPOIEIBOB = KMIPOIEIBOB * 31 + FDGJJLMHDOC(IMJEPJKHLDA.MIMGLFFHFCK.z);
		KMIPOIEIBOB = KMIPOIEIBOB * 31 + FDGJJLMHDOC(IMJEPJKHLDA.APLLBGLKBNN.x);
		KMIPOIEIBOB = KMIPOIEIBOB * 31 + FDGJJLMHDOC(IMJEPJKHLDA.APLLBGLKBNN.y);
	}

	private Texture LCGCJHCOCNF(MIIEKALKKGP DDLCKBBHGFH, MIIEKALKKGP NNIJFEMHJDP)
	{
		if (LNIEJOPHFEP != KPDCJBDKDJB.Source)
		{
			return null;
		}
		GMIGOOOPIKD bNNHKBGIGKO = BNNHKBGIGKO;
		if (bNNHKBGIGKO == GMIGOOOPIKD.DynamicSource)
		{
			if (HPKKBOOJDJK(NNIJFEMHJDP))
			{
				return NNIJFEMHJDP.FAFNPIONEHO;
			}
			if (HPKKBOOJDJK(DDLCKBBHGFH))
			{
				return DDLCKBBHGFH.FAFNPIONEHO;
			}
		}
		else
		{
			if (HPKKBOOJDJK(DDLCKBBHGFH))
			{
				return DDLCKBBHGFH.FAFNPIONEHO;
			}
			if (HPKKBOOJDJK(NNIJFEMHJDP))
			{
				return NNIJFEMHJDP.FAFNPIONEHO;
			}
		}
		return null;
	}

	private static bool GCCFHCIBJNK(float ACCGGGPIHAM, float FMDHHEJLPML)
	{
		return Mathf.Abs(ACCGGGPIHAM - FMDHHEJLPML) <= 0.001f;
	}

	private static Vector4 LJMJJANDDKF(MIIEKALKKGP IMJEPJKHLDA)
	{
		return new Vector4(IMJEPJKHLDA.MIMGLFFHFCK.x, IMJEPJKHLDA.MIMGLFFHFCK.y, IMJEPJKHLDA.MIMGLFFHFCK.z, 0f);
	}

	private static bool HPKKBOOJDJK(MIIEKALKKGP DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.AFFJPPPMDLD && DMLAAAJAFLL.FAFNPIONEHO != null && DMLAAAJAFLL.APLLBGLKBNN.x > 0.001f)
		{
			return DMLAAAJAFLL.APLLBGLKBNN.y > 0.001f;
		}
		return false;
	}

	private void GGDJHCOLECH()
	{
		if (HLOAMEAOECA != null)
		{
			IGCJAKDKJNG(HLOAMEAOECA);
			HLOAMEAOECA = null;
		}
		if (PLNIENAHENJ != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(PLNIENAHENJ);
			PLNIENAHENJ = null;
		}
	}

	public void GLKEMCDIAIM(RuntimeSdfMergeSettings JLGHAFBMMJN)
	{
		if (JLGHAFBMMJN != null)
		{
			bool num = LNIEJOPHFEP != JLGHAFBMMJN.outputResolution || BNNHKBGIGKO != JLGHAFBMMJN.defaultOutputLayout;
			LNIEJOPHFEP = JLGHAFBMMJN.outputResolution;
			BNNHKBGIGKO = JLGHAFBMMJN.defaultOutputLayout;
			IIPDGOIPNCD = JLGHAFBMMJN.logMerge;
			if (num)
			{
				CCHAEMGPFAK++;
				HAEOFKFOMGJ();
			}
		}
	}

	private void OAPHCBEGKGM(MIIEKALKKGP DDLCKBBHGFH, MIIEKALKKGP NNIJFEMHJDP, bool MMDEPPNMIEA, bool BOIKAPHIFLM, Vector3 GMJGIENBIJF, Vector2 CJKPFINOPAH)
	{
		HLOAMEAOECA.SetTexture(PAJBABPIJJO, MMDEPPNMIEA ? DDLCKBBHGFH.FAFNPIONEHO : Texture2D.blackTexture);
		HLOAMEAOECA.SetTexture(BJBLFFMEIAP, BOIKAPHIFLM ? NNIJFEMHJDP.FAFNPIONEHO : Texture2D.blackTexture);
		HLOAMEAOECA.SetVector(AFCHBOLJPJG, LJMJJANDDKF(DDLCKBBHGFH));
		HLOAMEAOECA.SetVector(GPBMBHHKEBH, ECMHBNOIJLF(DDLCKBBHGFH));
		HLOAMEAOECA.SetVector(HCJNCOFFEJP, LJMJJANDDKF(NNIJFEMHJDP));
		HLOAMEAOECA.SetVector(HLBONHPIBCN, ECMHBNOIJLF(NNIJFEMHJDP));
		HLOAMEAOECA.SetVector(MDFODBKBCJF, new Vector4(GMJGIENBIJF.x, GMJGIENBIJF.y, GMJGIENBIJF.z, 0f));
		HLOAMEAOECA.SetVector(EIMPGAGNCIN, new Vector4(CJKPFINOPAH.x, CJKPFINOPAH.y, 0f, 0f));
		HLOAMEAOECA.SetFloat(HNEFAGMOGGN, MMDEPPNMIEA ? 1f : 0f);
		HLOAMEAOECA.SetFloat(OBKKIBGJMFG, BOIKAPHIFLM ? 1f : 0f);
		Graphics.Blit(null, KJEMCNHCMBI, HLOAMEAOECA, 0);
	}

	public bool ANNLENOPCCP(MIIEKALKKGP DDLCKBBHGFH, MIIEKALKKGP NNIJFEMHJDP)
	{
		if (!HEOEOFGEIJJ(DDLCKBBHGFH, NNIJFEMHJDP, out var CEOAHOBPJIK))
		{
			GJKOCDMLLGF = false;
			return false;
		}
		return ANNLENOPCCP(DDLCKBBHGFH, NNIJFEMHJDP, CEOAHOBPJIK.MIMGLFFHFCK, CEOAHOBPJIK.APLLBGLKBNN);
	}

	private bool HEOEOFGEIJJ(MIIEKALKKGP DDLCKBBHGFH, MIIEKALKKGP NNIJFEMHJDP, out MIIEKALKKGP CEOAHOBPJIK)
	{
		bool flag = HPKKBOOJDJK(DDLCKBBHGFH);
		bool flag2 = HPKKBOOJDJK(NNIJFEMHJDP);
		switch (BNNHKBGIGKO)
		{
		case GMIGOOOPIKD.StaticSource:
			if (flag)
			{
				CEOAHOBPJIK = DDLCKBBHGFH;
				return true;
			}
			if (flag2)
			{
				CEOAHOBPJIK = NNIJFEMHJDP;
				return true;
			}
			break;
		case GMIGOOOPIKD.DynamicSource:
			if (flag2)
			{
				CEOAHOBPJIK = NNIJFEMHJDP;
				return true;
			}
			if (flag)
			{
				CEOAHOBPJIK = DDLCKBBHGFH;
				return true;
			}
			break;
		default:
			if (flag)
			{
				CEOAHOBPJIK = DDLCKBBHGFH;
				return true;
			}
			if (flag2)
			{
				CEOAHOBPJIK = NNIJFEMHJDP;
				return true;
			}
			break;
		}
		CEOAHOBPJIK = MIIEKALKKGP.FMGDOJANIPK;
		return false;
	}

	public void NPDMGKJOMDO()
	{
		LLDMDAKFJGF();
	}

	private static void HDEIEJNDPOB(RenderTexture APGDOBGPBLP)
	{
		if (!(APGDOBGPBLP == null))
		{
			RenderTexture active = RenderTexture.active;
			RenderTexture.active = APGDOBGPBLP;
			GL.Clear(clearDepth: false, clearColor: true, new Color(1f, 0f, 0f, 1f));
			RenderTexture.active = active;
		}
	}

	public void HAEOFKFOMGJ()
	{
		IPIDODFEBDD(ref KJEMCNHCMBI);
		HLPBBAHGKHL();
	}

	private static void IGCJAKDKJNG(Object BPNAMLNEDMJ)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ >= 4)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ > /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)8 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}
}
