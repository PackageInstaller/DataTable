using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using DarkSpace;
using GF.DarKov;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public sealed class DFBFPIPEODI
{
	private enum MBKHDEHEOKB
	{
		None,
		Character,
		CharacterTransparent,
		CharacterShadow,
		ObjectTransparent,
		Water,
		WaterHole
	}

	private sealed class CMNIGFCOCKC
	{
		public Material FOGGPDJOKBP;

		public Material IEDCOHHHLFK;

		public bool GPGBMOMOGNJ;

		public int OFLKLEBNLLG;

		public MBKHDEHEOKB HPJHGCMDJAB;

		public float LIBICANJCFP;

		public float FAGBFCHPAEH;

		public float BNKLICJONDH;

		public string KJEBPAONBBM;

		public float JFCGMDBDCIN;

		public float APDADPOBBNN;

		public bool IPPEHGFLIEG;

		public float JPFHNFIOBOD;

		public float AHEEOOJDAKB;

		public string ONDBJEECLBL;

		public CMNIGFCOCKC()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private sealed class DAKGAMEPNFA
	{
		public CMNIGFCOCKC[] BPEDPCOJIGI;

		public DAKGAMEPNFA()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private sealed class OJFKFGBGFDF
	{
		public GameObject MEEDMDMIPFM;

		public readonly List<Renderer> KOGDDPLFAPL = new List<Renderer>();

		public float ACHMCLJECNL;

		public bool PBEFNIKNIEC;

		public bool GKJPMNAEEOP;

		public override string ToString()
		{
			return "PrefabHeight: " + ((MEEDMDMIPFM != null) ? MEEDMDMIPFM.name : "<released>");
		}
	}

	public sealed class GGCJKDIOJPN
	{
		public LayerMask GFDENMIGMOJ = 0;

		public int OMLALAAODEJ = -1;

		public int MEMNBOEEDNJ = -1;

		public bool JKMAGDFHKPD;

		public string AJALBADPAKG = "Unspecified";
	}

	public enum GGKLHCKLPOD
	{
		NonRenderableNow,
		Supported,
		Unsupported
	}

	internal struct HBPJILMBODP
	{
		public Renderer AOLFOMDJIEE;

		public float IAKHIFGELJH;

		public int OLCEAJBHLEC;

		public int AAOBCHFABCN;
	}

	internal sealed class IOGMJKPENJG
	{
		public readonly AEPBCEIOEAI.JIILCACAPAD[] BJDAOKGEDCI = new AEPBCEIOEAI.JIILCACAPAD[4];

		public readonly List<HBPJILMBODP> NFKNKDOGBHB = new List<HBPJILMBODP>(16);

		public int JCAJPCFPADE;

		public Camera CHOEKEBCMEL;

		public Rect BFLFAKGJMIP;

		public int NLCOEKOMBIN;

		public int CAJCBBGEAAG;

		public int MGOALGDICIH;

		public int DNOFCDJJNNC;

		public int KPBELBGBEAJ;

		public bool OKBBINBAMIM;

		public int OFEOJMPAIJD;

		public int NEGPGOADMKK;

		public int OKOLOIIHKCN;

		public int NHMLOKOEJLE => MGOALGDICIH + KPBELBGBEAJ;

		public int KMGGNFBLHNC => OFEOJMPAIJD + OKOLOIIHKCN;

		public void GGMBBFPLMHH(int NFOHGCDNEBN, Camera NBKOHMKKJII)
		{
			JCAJPCFPADE = NFOHGCDNEBN;
			CHOEKEBCMEL = NBKOHMKKJII;
			BFLFAKGJMIP = ((NBKOHMKKJII != null) ? NBKOHMKKJII.pixelRect : Rect.zero);
			RenderTexture renderTexture = ((NBKOHMKKJII != null) ? NBKOHMKKJII.targetTexture : null);
			NLCOEKOMBIN = ((renderTexture != null) ? renderTexture.width : 0);
			CAJCBBGEAAG = ((renderTexture != null) ? renderTexture.height : 0);
			MGOALGDICIH = 0;
			DNOFCDJJNNC = 0;
			KPBELBGBEAJ = 0;
			OKBBINBAMIM = false;
			OFEOJMPAIJD = 0;
			NEGPGOADMKK = 0;
			OKOLOIIHKCN = 0;
			NFKNKDOGBHB.Clear();
			for (int i = 0; i < BJDAOKGEDCI.Length; i++)
			{
				BJDAOKGEDCI[i] = default;
			}
		}
	}

	private enum DGHNMINMLAH
	{
		Group01,
		Group23,
		FadeDisabled
	}

	private struct PEGFFLHMAFJ : IEquatable<PEGFFLHMAFJ>
	{
		public int EIDJJIKGNDJ;

		public DGHNMINMLAH BFPDEPBEOAK;

		public bool Equals(PEGFFLHMAFJ FAGMGGJEEDO)
		{
			if (EIDJJIKGNDJ == FAGMGGJEEDO.EIDJJIKGNDJ)
			{
				return BFPDEPBEOAK == FAGMGGJEEDO.BFPDEPBEOAK;
			}
			return false;
		}

		public override bool Equals(object BPNAMLNEDMJ)
		{
			if (BPNAMLNEDMJ is PEGFFLHMAFJ)
			{
				return Equals((PEGFFLHMAFJ)BPNAMLNEDMJ);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (EIDJJIKGNDJ * 397) ^ (int)BFPDEPBEOAK;
		}
	}

	private sealed class BLOGAPDFNKE
	{
		public Material DOMEKLJOAAB;

		public Material GGHMDOLMCIL;

		public int CJFFAAECAPD;

		public BLOGAPDFNKE()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private sealed class KCAPCGOGJCL
	{
		public Material IEDCOHHHLFK;

		public string GIHKAGKCKEL;

		public float OAOPIGDBGAK;

		public float PELLEDFMHLM;

		public float JAOBCLAEENP;

		public KCAPCGOGJCL()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private sealed class ANHELELLBGL
	{
		public bool FIPKAKEMOEG;

		public bool JFFGLAKJEFM;

		public HashSet<object> HHFBMKKDIPA;

		public bool JDPGANANGAP;

		public float IPKDAJPMEDE;

		public DGHNMINMLAH PLMJPNFHDFM;

		public GGKLHCKLPOD LDALDKMFECF;

		public bool LFNCCFLOLDI;

		public Material[] FODIFFNCLCB;

		public Material[] GKIOMJCPENE;

		public KCAPCGOGJCL[] FAAKCHKGPNI;

		public bool OEBPLBMLMJL;

		public DGHNMINMLAH IDOEOHHLGMI;

		public ANHELELLBGL()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private struct MHCAFHGECAA : IEquatable<MHCAFHGECAA>
	{
		public int FKCMEMJJHMN;

		public int DMNFLGOJGPC;

		public bool Equals(MHCAFHGECAA FAGMGGJEEDO)
		{
			if (FKCMEMJJHMN == FAGMGGJEEDO.FKCMEMJJHMN)
			{
				return DMNFLGOJGPC == FAGMGGJEEDO.DMNFLGOJGPC;
			}
			return false;
		}

		public override bool Equals(object BPNAMLNEDMJ)
		{
			if (BPNAMLNEDMJ is MHCAFHGECAA)
			{
				return Equals((MHCAFHGECAA)BPNAMLNEDMJ);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (FKCMEMJJHMN * 397) ^ DMNFLGOJGPC;
		}
	}

	private sealed class DHMODDMLLAL
	{
		public Renderer AOLFOMDJIEE;

		public int DMNFLGOJGPC;

		public Material IEDCOHHHLFK;

		public string GIHKAGKCKEL;

		public bool FHJGDOEPLKD;

		public DHMODDMLLAL()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class DCLNPJLHDNB
	{
		public Scene scene;

		internal bool BCNJEBNGOFN(GameObject root)
		{
			if (!(root == null))
			{
				return root.scene == scene;
			}
			return true;
		}

		public DCLNPJLHDNB()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public const string PPLLMPEFLDG = "DarKovRoleMaterials";

	private const string LLMBNHDNNHM = "DarKovWater";

	private const int DBMCEDEKGKN = 207;

	private readonly Dictionary<Renderer, DAKGAMEPNFA> OEIECAINEJF = new Dictionary<Renderer, DAKGAMEPNFA>();

	private readonly Dictionary<Material, CMNIGFCOCKC> KHMHGPEHJJK = new Dictionary<Material, CMNIGFCOCKC>();

	private readonly Dictionary<Material, CMNIGFCOCKC> OCJINOMEHAI = new Dictionary<Material, CMNIGFCOCKC>();

	private readonly HashSet<GameObject> CPPFGNGBBLE = new HashSet<GameObject>();

	private readonly HashSet<Scene> GLMFECFLMOA = new HashSet<Scene>();

	private readonly Dictionary<GameObject, OJFKFGBGFDF> GAEHLOBOIFI = new Dictionary<GameObject, OJFKFGBGFDF>();

	private readonly Dictionary<Renderer, OJFKFGBGFDF> OHFIDGFDBFD = new Dictionary<Renderer, OJFKFGBGFDF>();

	private readonly HashSet<OJFKFGBGFDF> EIDFJJCMBGG = new HashSet<OJFKFGBGFDF>();

	private bool OINGCIDGFAA;

	private bool BCCOONBJLKJ;

	private float GJFNMGALKAH;

	private float DPLKILLCIBI = 1f;

	private float EEINCIGMEMH = 0.5f;

	[CompilerGenerated]
	private int MFMDJLCDJEB__BackingField;

	private readonly HashSet<Renderer> KDFEPHMPNOG = new HashSet<Renderer>();

	private readonly List<Renderer> GIEKGMOLIKI = new List<Renderer>();

	private readonly Dictionary<int, int> HJDDHJMDMNM = new Dictionary<int, int>();

	private bool DOKEMHOBKBL;

	private const string EPKKGEKBKGE = "Unspecified";

	private const int MBPBFEMOIHK = 16;

	private const int NPFILEPNKPE = 32;

	private const float NKMNCOHDLFL = 0.0001f;

	private static readonly Dictionary<MHCAFHGECAA, DHMODDMLLAL> CDEIGJBDPFD = new Dictionary<MHCAFHGECAA, DHMODDMLLAL>(32);

	[CompilerGenerated]
	private static DFBFPIPEODI DHBKPJJECND__BackingField;

	private readonly LayerMask GKGKGOBCIGF;

	private readonly int CHNCHMHDDDH;

	private readonly int DGLOKHAOFPI;

	private readonly string BLILFMLJBLG;

	private readonly int DFABCHFPCFH = Shader.PropertyToID("_DitherFadeStencilSupported");

	private readonly int BGGDJHPBMDP = Shader.PropertyToID("_DitherFadeStencilRef");

	private readonly int FOFEFNBKMPF = Shader.PropertyToID("_DitherFadeStencilReadMask");

	private readonly int IJLDBNPKKMF = Shader.PropertyToID("_DitherFadeStencilComp");

	private readonly Dictionary<Renderer, ANHELELLBGL> NEKKIPPOBPN = new Dictionary<Renderer, ANHELELLBGL>(256);

	private readonly Dictionary<PEGFFLHMAFJ, BLOGAPDFNKE> FLIKLAMIPBG = new Dictionary<PEGFFLHMAFJ, BLOGAPDFNKE>(64);

	private readonly HashSet<Renderer> FOAFFJKGNNF = new HashSet<Renderer>();

	private readonly HashSet<Renderer> OBEPOIGFDGD = new HashSet<Renderer>();

	private readonly List<Renderer> HEGMPELFKFA = new List<Renderer>(64);

	private readonly List<Renderer> NIPOEEFPPCF = new List<Renderer>(256);

	private readonly List<Renderer> KHIKBMEFNKK = new List<Renderer>(16);

	private readonly HashSet<string> ICHAKEHPCNJ = new HashSet<string>();

	private readonly IOGMJKPENJG PIKEFKEHBHG = new IOGMJKPENJG();

	private bool JEBLEONAPKG;

	private bool OACHFEKENPG = true;

	private bool GDAFGCKECAD = true;

	private string MDIDEGPALEK;

	private string BEJJBMEFMOO;

	private int KMELDEPLMIL;

	private int IEENFJCJACG;

	private int BNFHLHCGJIN;

	private int NFOBLAPPEEK;

	private int OJHJNLFGLEG;

	private int GBJDPJKDGED;

	private int DADNNKGMDMK;

	private int IICMMHOKLAC;

	private DarKovDitherStencilMaskFeature AJDFLNOFEPK;

	private Camera FJJALPDLCOL;

	private string KLOKGMBNHJA = "<unbound>";

	private int DHFHAMBAPBD;

	private int MDPMAENFBAJ = -1;

	private int IFGEHGHHCLH = -1;

	private int OCCKMHJFJCK = -1;

	public int KFLOPBAMPCG => GAEHLOBOIFI.Count;

	public int GLEHOMNCEHN
	{
		get
		{
			int num = 0;
			foreach (KeyValuePair<Renderer, ANHELELLBGL> item in NEKKIPPOBPN)
			{
				if (!OHFIDGFDBFD.ContainsKey(item.Key))
				{
					num++;
				}
			}
			return num;
		}
	}

	public int FHAIHBDHDJC
	{
		[CompilerGenerated]
		get
		{
			return MFMDJLCDJEB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MFMDJLCDJEB__BackingField = value;
		}
	}

	public int AJNGANBGLMG => HJDDHJMDMNM.Count;

	public int LBJKENPONEO => KDFEPHMPNOG.Count;

	public static DFBFPIPEODI IMEHFOJFKKB
	{
		[CompilerGenerated]
		get
		{
			return DHBKPJJECND__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DHBKPJJECND__BackingField = value;
		}
	}

	public static bool IIIIEDEGGIB => IMEHFOJFKKB != null;

	public static bool JMHDJICNNPN
	{
		get
		{
			if (IMEHFOJFKKB != null)
			{
				return IMEHFOJFKKB.OACHFEKENPG;
			}
			return false;
		}
	}

	public static bool FCMAOCEFOGO
	{
		get
		{
			if (IMEHFOJFKKB != null)
			{
				return IMEHFOJFKKB.LJLEJAHLFKB;
			}
			return false;
		}
	}

	public bool NNBAPAEAOOG => JEBLEONAPKG;

	public bool BLCGMBPJMCM => GDAFGCKECAD;

	public bool LJLEJAHLFKB
	{
		get
		{
			if (OACHFEKENPG)
			{
				return JEBLEONAPKG;
			}
			return false;
		}
	}

	public string FJNHOPOHGPP => MDIDEGPALEK;

	public string EBMPCNCKAFI => BEJJBMEFMOO;

	public string AJALBADPAKG => BLILFMLJBLG;

	public int PMIMBEPNOJK => KMELDEPLMIL;

	public Camera KDCNPBEDGBC => FJJALPDLCOL;

	public string OHPEJKMPANP => KLOKGMBNHJA;

	public int FOBICKNNGHF => NEKKIPPOBPN.Count;

	public int KOJCNBBCNBM => IEENFJCJACG;

	public int KJNLJODGPAE => BNFHLHCGJIN;

	public int HABDBIELPBB => NFOBLAPPEEK;

	public int NKEOCKJNFEF => OJHJNLFGLEG;

	public int DPJPKMDBABA => GBJDPJKDGED;

	public int OCKGFFEAGAB => FOAFFJKGNNF.Count + OBEPOIGFDGD.Count;

	public int DOKCENDCALI => FLIKLAMIPBG.Count;

	public int HPHILPIGAMP => DADNNKGMDMK;

	public int CKDKLNAEGFI => IICMMHOKLAC;

	public int GELPDOPGMPI => MDPMAENFBAJ;

	public int NOJGCNLCFEC => IFGEHGHHCLH;

	public int KPPGAJKMGBJ => OCCKMHJFJCK;

	public int OBKJMKCIBBJ => PIKEFKEHBHG.MGOALGDICIH;

	public int DHOENENFIBG => PIKEFKEHBHG.DNOFCDJJNNC;

	public int GCMMNFFKFLG => PIKEFKEHBHG.KPBELBGBEAJ;

	public int NCLJGKBHPOG => PIKEFKEHBHG.NHMLOKOEJLE;

	public int OHKBIJLHLNH => PIKEFKEHBHG.OFEOJMPAIJD;

	public int OHKDIKBAICD => PIKEFKEHBHG.NEGPGOADMKK;

	public int LJMJGNPKBPL => PIKEFKEHBHG.OKOLOIIHKCN;

	public int JLAMICOELKH => PIKEFKEHBHG.KMGGNFBLHNC;

	public int HIBAPMOPNEA
	{
		get
		{
			//IL_0002: Expected Obj, but got I4
			return ((Array)3).Length;
		}
	}

	public int DCPLFHGKNFD => DarKovDitherStencilMaskFeature.LastAreaDebugDrawCount;

	public static bool NECKKMOICNO(float MPJFMBDEHAB, float HNCMBABLJHC)
	{
		if (KHJMECKLPGG(MPJFMBDEHAB) && KHJMECKLPGG(HNCMBABLJHC) && MPJFMBDEHAB > HNCMBABLJHC)
		{
			return HNCMBABLJHC >= 0f;
		}
		return false;
	}

	private void BGENPIPOICB()
	{
		NIPOEEFPPCF.Clear();
		foreach (KeyValuePair<Renderer, ANHELELLBGL> item in NEKKIPPOBPN)
		{
			if (item.Key != null)
			{
				NIPOEEFPPCF.Add(item.Key);
			}
		}
		for (int i = 0; i < NIPOEEFPPCF.Count; i++)
		{
			Renderer renderer = NIPOEEFPPCF.get_Item(i);
			if (NEKKIPPOBPN.TryGetValue(renderer, out var value))
			{
				FLIFEBBDHBP(renderer, value);
			}
		}
		NIPOEEFPPCF.Clear();
	}

	public void PAAJBCFPBFD(IList<Renderer> AJIMMKEHFMD, float LFKGNILBGAH)
	{
		if (AJIMMKEHFMD != null)
		{
			for (int i = 0; i < AJIMMKEHFMD.Count; i++)
			{
				MAKDJKDKDAO(AJIMMKEHFMD.get_Item(i), LFKGNILBGAH);
			}
		}
	}

	public void MAKDJKDKDAO(Renderer PIKMELFJMGI, float LFKGNILBGAH)
	{
		if (!(PIKMELFJMGI == null) && NEKKIPPOBPN.TryGetValue(PIKMELFJMGI, out var value))
		{
			LFKGNILBGAH = Mathf.Clamp01(LFKGNILBGAH);
			if (!Mathf.Approximately(value.IPKDAJPMEDE, LFKGNILBGAH))
			{
				value.IPKDAJPMEDE = LFKGNILBGAH;
				NKHOMBPCCEF(PIKMELFJMGI, value);
			}
		}
	}

	public void ILIMCPADDCG(GameObject IIHMKDNGOAA)
	{
		if (!(IIHMKDNGOAA == null) && GAEHLOBOIFI.TryGetValue(IIHMKDNGOAA, out var value))
		{
			CLHMENHJFDO(value);
			EIDFJJCMBGG.Add(value);
		}
	}

	private void PBEDMONENHM(string MOCNOCHBIGD, string DKMPBDOFJNA, Camera NBKOHMKKJII = null, Renderer PIKMELFJMGI = null, Material GBHHJDCNCLH = null, int HBEALIHDADG = 0, string BGONMOFCPPO = "RuntimeValidation", string FBLHNGMBNDD = null)
	{
		if (OACHFEKENPG)
		{
			KMELDEPLMIL++;
			GDAFGCKECAD = false;
			MDIDEGPALEK = MOCNOCHBIGD;
			string item = MOCNOCHBIGD + ":" + KGGAJGACMBO(NBKOHMKKJII) + ":" + KGGAJGACMBO(PIKMELFJMGI) + ":" + KGGAJGACMBO(GBHHJDCNCLH) + ":" + HBEALIHDADG + ":" + (FBLHNGMBNDD ?? KLOKGMBNHJA);
			if (ICHAKEHPCNJ.Add(item))
			{
				Debug.LogError(NGKOBGCHOOM("Diagnostic", MOCNOCHBIGD, BGONMOFCPPO, DKMPBDOFJNA, NBKOHMKKJII, PIKMELFJMGI, GBHHJDCNCLH, HBEALIHDADG, FBLHNGMBNDD));
			}
		}
	}

	private void BPAOOJFLILB(bool BGMKAILIDKJ = false)
	{
		if (DOKEMHOBKBL || !OACHFEKENPG)
		{
			return;
		}
		DOKEMHOBKBL = true;
		try
		{
			DarKovBuildingOcclusion.EJPFEDIAIMD(BGMKAILIDKJ);
			DarKovOverallDitherFade.EJPFEDIAIMD();
			EGNMKCMJJAD();
		}
		finally
		{
			DOKEMHOBKBL = false;
		}
	}

	private void LAGEBKJIBIE(Material[] BENLCAGKOJI, KCAPCGOGJCL[] JFECKPKINIC)
	{
		if (BENLCAGKOJI == null)
		{
			return;
		}
		for (int i = 0; i < BENLCAGKOJI.Length; i++)
		{
			if ((object)BENLCAGKOJI[i] == null || (JFECKPKINIC != null && i < JFECKPKINIC.Length && JFECKPKINIC[i] != null))
			{
				continue;
			}
			int instanceID = BENLCAGKOJI[i].GetInstanceID();
			if (!HJDDHJMDMNM.TryGetValue(instanceID, out var value))
			{
				continue;
			}
			if (value > 1)
			{
				HJDDHJMDMNM.set_Item(instanceID, value - 1);
				continue;
			}
			HJDDHJMDMNM.Remove(instanceID);
			for (int j = 0; j < 3; j++)
			{
				PEGFFLHMAFJ key = new PEGFFLHMAFJ
				{
					EIDJJIKGNDJ = instanceID,
					BFPDEPBEOAK = (DGHNMINMLAH)j
				};
				if (FLIKLAMIPBG.TryGetValue(key, out var value2))
				{
					if (value2.GGHMDOLMCIL != null)
					{
						UnityEngine.Object.Destroy(value2.GGHMDOLMCIL);
					}
					FLIKLAMIPBG.Remove(key);
				}
			}
		}
	}

	private void FLIFEBBDHBP(Renderer PIKMELFJMGI, ANHELELLBGL DCNCKLOKFJM)
	{
		Material[] array = ((PIKMELFJMGI != null) ? PIKMELFJMGI.sharedMaterials : null);
		Material[] array2 = ((array != null) ? ((Material[])array.Clone()) : new Material[0]);
		bool flag = false;
		int num = ((DCNCKLOKFJM.FODIFFNCLCB != null) ? DCNCKLOKFJM.FODIFFNCLCB.Length : 0);
		for (int i = 0; i < num; i++)
		{
			KCAPCGOGJCL kCAPCGOGJCL = ((DCNCKLOKFJM.FAAKCHKGPNI != null && i < DCNCKLOKFJM.FAAKCHKGPNI.Length) ? DCNCKLOKFJM.FAAKCHKGPNI[i] : null);
			if (kCAPCGOGJCL != null)
			{
				CNDGDPKOFIC(kCAPCGOGJCL);
			}
			else if (DCNCKLOKFJM.OEBPLBMLMJL && i < array2.Length && DCNCKLOKFJM.GKIOMJCPENE != null && i < DCNCKLOKFJM.GKIOMJCPENE.Length && array2[i] == DCNCKLOKFJM.GKIOMJCPENE[i])
			{
				array2[i] = DCNCKLOKFJM.FODIFFNCLCB[i];
				flag = true;
			}
		}
		if ((PIKMELFJMGI != null) & flag)
		{
			PIKMELFJMGI.sharedMaterials = array2;
		}
		int num2 = ICHHNCIKBLE(DCNCKLOKFJM.FAAKCHKGPNI);
		GBJDPJKDGED = Mathf.Max(0, GBJDPJKDGED - num2);
		BGOAAOEGGKC(DCNCKLOKFJM);
		LAGEBKJIBIE(DCNCKLOKFJM.FODIFFNCLCB, DCNCKLOKFJM.FAAKCHKGPNI);
		DCNCKLOKFJM.FODIFFNCLCB = null;
		DCNCKLOKFJM.FAAKCHKGPNI = null;
	}

	private void PFBPNHFAJDH()
	{
		foreach (KeyValuePair<PEGFFLHMAFJ, BLOGAPDFNKE> item in FLIKLAMIPBG)
		{
			BLOGAPDFNKE value = item.Value;
			if (value != null && value.GGHMDOLMCIL != null)
			{
				UnityEngine.Object.Destroy(value.GGHMDOLMCIL);
			}
		}
		FLIKLAMIPBG.Clear();
		HJDDHJMDMNM.Clear();
	}

	public void OHIOPCLJMEF(Renderer PIKMELFJMGI)
	{
		if (!OACHFEKENPG || PIKMELFJMGI == null)
		{
			return;
		}
		Material[] sharedMaterials = PIKMELFJMGI.sharedMaterials;
		OEIECAINEJF.TryGetValue(PIKMELFJMGI, out var value);
		CMNIGFCOCKC[] array = new CMNIGFCOCKC[sharedMaterials.Length];
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < sharedMaterials.Length; i++)
		{
			Material material = sharedMaterials[i];
			CMNIGFCOCKC cMNIGFCOCKC = ((value != null && i < value.BPEDPCOJIGI.Length) ? value.BPEDPCOJIGI[i] : null);
			if (!FFGBKCMOLKN(material))
			{
				continue;
			}
			bool flag3 = JKJMBDINFEA(PIKMELFJMGI, i, material, out var _);
			if (!flag3 && OGJGFBHOGIA(material) == MBKHDEHEOKB.Water)
			{
				WaterSystem componentInParent = PIKMELFJMGI.GetComponentInParent<WaterSystem>();
				if (componentInParent != null && componentInParent.waterMaterial == material)
				{
					CDEIGJBDPFD.set_Item(PNHPMLLGLHE(PIKMELFJMGI, i), new DHMODDMLLAL
					{
						AOLFOMDJIEE = PIKMELFJMGI,
						DMNFLGOJGPC = i,
						IEDCOHHHLFK = material,
						GIHKAGKCKEL = "DarKovWater"
					});
					flag3 = true;
				}
			}
			Material iMJEPJKHLDA = ((cMNIGFCOCKC != null && cMNIGFCOCKC.IEDCOHHHLFK == material && cMNIGFCOCKC.GPGBMOMOGNJ && !flag3) ? cMNIGFCOCKC.FOGGPDJOKBP : material);
			CMNIGFCOCKC cMNIGFCOCKC2 = (array[i] = GDJGHILLDLA(iMJEPJKHLDA, flag3));
			flag = true;
			flag2 |= sharedMaterials[i] != cMNIGFCOCKC2.IEDCOHHHLFK;
			sharedMaterials[i] = cMNIGFCOCKC2.IEDCOHHHLFK;
		}
		if (value != null)
		{
			CMNIGFCOCKC[] bPEDPCOJIGI = value.BPEDPCOJIGI;
			foreach (CMNIGFCOCKC nFOHEPHCHGM in bPEDPCOJIGI)
			{
				LKEMIEPNJFN(nFOHEPHCHGM);
			}
		}
		if (flag)
		{
			OEIECAINEJF.set_Item(PIKMELFJMGI, new DAKGAMEPNFA
			{
				BPEDPCOJIGI = array
			});
		}
		else
		{
			OEIECAINEJF.Remove(PIKMELFJMGI);
		}
		if (flag2)
		{
			PIKMELFJMGI.sharedMaterials = sharedMaterials;
		}
	}

	public void IBFCOIIGPMD(string MOCNOCHBIGD, string DKMPBDOFJNA, Camera NBKOHMKKJII)
	{
		if (OACHFEKENPG)
		{
			PBEDMONENHM(MOCNOCHBIGD, DKMPBDOFJNA, NBKOHMKKJII, null, null, 0, "MaskPass");
		}
	}

	public int CPFAPCLPELN(IEnumerable<Renderer> AJIMMKEHFMD, bool DHLPDGCONAB = true)
	{
		if (AJIMMKEHFMD == null)
		{
			return 0;
		}
		int num = 0;
		foreach (Renderer item in AJIMMKEHFMD)
		{
			if (OJALOFIHCPA(item, DHLPDGCONAB))
			{
				num++;
			}
		}
		return num;
	}

	private void IJIKBACMJPD(Renderer PIKMELFJMGI)
	{
		if (OHFIDGFDBFD.TryGetValue(PIKMELFJMGI, out var value))
		{
			OHFIDGFDBFD.Remove(PIKMELFJMGI);
			value.KOGDDPLFAPL.Remove(PIKMELFJMGI);
			if (value.KOGDDPLFAPL.Count == 0)
			{
				GAEHLOBOIFI.Remove(value.MEEDMDMIPFM);
				EIDFJJCMBGG.Remove(value);
			}
			else
			{
				CLHMENHJFDO(value);
				EIDFJJCMBGG.Add(value);
			}
		}
	}

	internal bool LMFGJOBGGJM(DarKovDitherStencilMaskFeature JCBPLPAGNLE, Camera NBKOHMKKJII, out IOGMJKPENJG MJCKAFAFJCH)
	{
		MJCKAFAFJCH = null;
		if (!CEDHNIFHMFA(JCBPLPAGNLE, NBKOHMKKJII) || PIKEFKEHBHG.CHOEKEBCMEL != NBKOHMKKJII || PIKEFKEHBHG.JCAJPCFPADE != MDPMAENFBAJ || PIKEFKEHBHG.JCAJPCFPADE <= IFGEHGHHCLH)
		{
			return false;
		}
		MJCKAFAFJCH = PIKEFKEHBHG;
		return true;
	}

	public static bool FFGBKCMOLKN(Material GBHHJDCNCLH)
	{
		return OGJGFBHOGIA(GBHHJDCNCLH) != MBKHDEHEOKB.None;
	}

	private void DLJNIBHMAJN(HashSet<Renderer> AJIMMKEHFMD, int KLNMOMLKAIA)
	{
		foreach (Renderer item in AJIMMKEHFMD)
		{
			if (!(item == null) && item.enabled && item.gameObject.activeInHierarchy && NEKKIPPOBPN.TryGetValue(item, out var value) && !LCDOFMDFHFL(value) && !(value.IPKDAJPMEDE <= 0.0001f))
			{
				int num = GAHPBNIIOPA(item);
				if (num > 0)
				{
					PIKEFKEHBHG.NFKNKDOGBHB.Add(new HBPJILMBODP
					{
						AOLFOMDJIEE = item,
						IAKHIFGELJH = value.IPKDAJPMEDE,
						OLCEAJBHLEC = KLNMOMLKAIA,
						AAOBCHFABCN = num
					});
					PIKEFKEHBHG.DNOFCDJJNNC++;
					PIKEFKEHBHG.KPBELBGBEAJ += num;
				}
			}
		}
	}

	private void FHANPDPIOFK(Renderer PIKMELFJMGI, ANHELELLBGL DCNCKLOKFJM)
	{
		FOAFFJKGNNF.Remove(PIKMELFJMGI);
		OBEPOIGFDGD.Remove(PIKMELFJMGI);
	}

	public static void HHLLEKAAJPN(Renderer PIKMELFJMGI)
	{
		if ((object)PIKMELFJMGI == null)
		{
			return;
		}
		List<MHCAFHGECAA> list = new List<MHCAFHGECAA>();
		foreach (KeyValuePair<MHCAFHGECAA, DHMODDMLLAL> item in CDEIGJBDPFD)
		{
			if ((object)item.Value.AOLFOMDJIEE == PIKMELFJMGI && item.Value.GIHKAGKCKEL == "DarKovRoleMaterials")
			{
				list.Add(item.Key);
			}
		}
		foreach (MHCAFHGECAA item2 in list)
		{
			CDEIGJBDPFD.Remove(item2);
		}
		IMEHFOJFKKB?.AKELCNMADKC(PIKMELFJMGI);
	}

	private static void CLHMENHJFDO(OJFKFGBGFDF NLNIODAMACF)
	{
		NLNIODAMACF.PBEFNIKNIEC = false;
		float num = float.NegativeInfinity;
		for (int i = 0; i < NLNIODAMACF.KOGDDPLFAPL.Count; i++)
		{
			Renderer renderer = NLNIODAMACF.KOGDDPLFAPL.get_Item(i);
			if (renderer == null)
			{
				continue;
			}
			Bounds bounds = renderer.bounds;
			if (KHJMECKLPGG(bounds.max.y) && KHJMECKLPGG(bounds.min.y) && bounds.size.sqrMagnitude > 0f)
			{
				num = Mathf.Max(num, bounds.max.y);
				continue;
			}
			SkinnedMeshRenderer skinnedMeshRenderer = renderer as SkinnedMeshRenderer;
			MeshFilter component = renderer.GetComponent<MeshFilter>();
			if (skinnedMeshRenderer != null || (component != null && component.sharedMesh != null))
			{
				Bounds bounds2 = ((skinnedMeshRenderer != null) ? skinnedMeshRenderer.localBounds : component.sharedMesh.bounds);
				Matrix4x4 localToWorldMatrix = renderer.localToWorldMatrix;
				Vector3 extents = bounds2.extents;
				float num2 = Mathf.Abs(localToWorldMatrix.m10) * extents.x + Mathf.Abs(localToWorldMatrix.m11) * extents.y + Mathf.Abs(localToWorldMatrix.m12) * extents.z;
				float num3 = localToWorldMatrix.MultiplyPoint3x4(bounds2.center).y + num2;
				if (!KHJMECKLPGG(num3) || bounds2.size.sqrMagnitude <= 0f)
				{
					return;
				}
				num = Mathf.Max(num, num3);
				continue;
			}
			return;
		}
		NLNIODAMACF.PBEFNIKNIEC = KHJMECKLPGG(num);
		NLNIODAMACF.ACHMCLJECNL = num;
	}

	private void OCAGAGGIKJH(ANHELELLBGL DCNCKLOKFJM, GGKLHCKLPOD IEJNMAFGIKG)
	{
		if (DCNCKLOKFJM.LFNCCFLOLDI)
		{
			LJBGCDMKHDJ(DCNCKLOKFJM.LDALDKMFECF);
		}
		DCNCKLOKFJM.LDALDKMFECF = IEJNMAFGIKG;
		DCNCKLOKFJM.LFNCCFLOLDI = true;
		CIFPNLDFDHP(IEJNMAFGIKG);
	}

	internal bool CEDHNIFHMFA(DarKovDitherStencilMaskFeature JCBPLPAGNLE, Camera NBKOHMKKJII)
	{
		if (OACHFEKENPG && JEBLEONAPKG && JCBPLPAGNLE != null && JCBPLPAGNLE == AJDFLNOFEPK && NBKOHMKKJII != null)
		{
			return NBKOHMKKJII == FJJALPDLCOL;
		}
		return false;
	}

	internal void HMAPHAIBCOJ(int NFOHGCDNEBN, int FJGKKOOOIHJ, int PNBHNFDLNIB, int DAMIHLJNNBK)
	{
		if (NFOHGCDNEBN == PIKEFKEHBHG.JCAJPCFPADE)
		{
			PIKEFKEHBHG.OFEOJMPAIJD = Mathf.Max(0, FJGKKOOOIHJ);
			PIKEFKEHBHG.NEGPGOADMKK = Mathf.Max(0, PNBHNFDLNIB);
			PIKEFKEHBHG.OKOLOIIHKCN = Mathf.Max(0, DAMIHLJNNBK);
		}
	}

	private static bool LCAPEIGEGJP(Material[] MDANKFBCFDK, Material[] KOKKONFAHHP)
	{
		if (MDANKFBCFDK == KOKKONFAHHP)
		{
			return true;
		}
		if (MDANKFBCFDK == null || KOKKONFAHHP == null || MDANKFBCFDK.Length != KOKKONFAHHP.Length)
		{
			return false;
		}
		for (int i = 0; i < MDANKFBCFDK.Length; i++)
		{
			if (MDANKFBCFDK[i] != KOKKONFAHHP[i])
			{
				return false;
			}
		}
		return true;
	}

	private void OIAMHOPFKPB(bool CMLPPHMFEGD)
	{
		CDEEIHBFABG();
		RenderPipelineManager.beginCameraRendering += GIEFDPKGLHC;
		RenderPipelineManager.endCameraRendering += HJGDDEDBMHO;
		if (CHNCHMHDDDH < 0 || DGLOKHAOFPI < 0)
		{
			PBEDMONENHM("TargetLayerMissing", "TinyObjectsCulling or TransparentEnvironment layer is unavailable.", null, null, null, 0, "Initialization");
		}
		CFAELEMFNFD(AEPBCEIOEAI.EIAFEBKMFFJ, AKPMKGEAIKH: true);
		if (CMLPPHMFEGD)
		{
			AKDHKJOKIMO();
			FCKIMNLBJCJ();
		}
	}

	public static void LOFLGAOOICE(Renderer PIKMELFJMGI, int NIBGJDPOPJH, Material GBHHJDCNCLH, string AGFOOEIJDHF)
	{
		if (PIKMELFJMGI == null || NIBGJDPOPJH < 0)
		{
			return;
		}
		MHCAFHGECAA key = PNHPMLLGLHE(PIKMELFJMGI, NIBGJDPOPJH);
		if (CDEIGJBDPFD.TryGetValue(key, out var value) && value != null && (!(GBHHJDCNCLH != null) || !(value.IEDCOHHHLFK != GBHHJDCNCLH)) && (string.IsNullOrEmpty(AGFOOEIJDHF) || !(value.GIHKAGKCKEL != ELOKJJMKMEO(AGFOOEIJDHF))))
		{
			if (IMEHFOJFKKB != null)
			{
				IMEHFOJFKKB.HLHCBFOLOKP(value);
				IMEHFOJFKKB.BDEEHEKINEN(value);
			}
			CDEIGJBDPFD.Remove(key);
		}
	}

	private bool KKINCJAMNBK(Renderer PIKMELFJMGI, bool DHLPDGCONAB, string BGONMOFCPPO)
	{
		if (!OACHFEKENPG || PIKMELFJMGI == null || !JPPBKJKDALJ(PIKMELFJMGI.gameObject.layer))
		{
			return false;
		}
		if (NEKKIPPOBPN.TryGetValue(PIKMELFJMGI, out var value))
		{
			MKBODGMBIHC(PIKMELFJMGI, value, DHLPDGCONAB, PKAEJFJKJCJ: true, JLKNDMDEKIP: false, BGONMOFCPPO);
			return true;
		}
		value = new ANHELELLBGL
		{
			FIPKAKEMOEG = false,
			JFFGLAKJEFM = true,
			IPKDAJPMEDE = 0f,
			PLMJPNFHDFM = ((PIKMELFJMGI.gameObject.layer == DGLOKHAOFPI) ? DGHNMINMLAH.Group23 : DGHNMINMLAH.Group01)
		};
		NEKKIPPOBPN.Add(PIKMELFJMGI, value);
		if (!DHLPDGCONAB)
		{
			KDFEPHMPNOG.Add(PIKMELFJMGI);
		}
		DarKovOverallDitherFade.OKPBJDBIEOP(PIKMELFJMGI);
		DMJJIGAJJDM(PIKMELFJMGI, value);
		MKBODGMBIHC(PIKMELFJMGI, value, DHLPDGCONAB, PKAEJFJKJCJ: false, JLKNDMDEKIP: false, BGONMOFCPPO);
		return true;
	}

	private KCAPCGOGJCL OAECAFDCPCB(Material GBHHJDCNCLH, string AGFOOEIJDHF)
	{
		if (GBHHJDCNCLH == null || !AIKCMONGKOG(GBHHJDCNCLH))
		{
			return null;
		}
		return new KCAPCGOGJCL
		{
			IEDCOHHHLFK = GBHHJDCNCLH,
			GIHKAGKCKEL = ELOKJJMKMEO(AGFOOEIJDHF),
			OAOPIGDBGAK = GBHHJDCNCLH.GetFloat(BGGDJHPBMDP),
			PELLEDFMHLM = GBHHJDCNCLH.GetFloat(FOFEFNBKMPF),
			JAOBCLAEENP = GBHHJDCNCLH.GetFloat(IJLDBNPKKMF)
		};
	}

	private Material FDMOPMMFDDE(Renderer PIKMELFJMGI, int LIIAEDJDEMG, Material JOCLPKEJGPM)
	{
		if (OEIECAINEJF.TryGetValue(PIKMELFJMGI, out var value) && LIIAEDJDEMG < value.BPEDPCOJIGI.Length)
		{
			CMNIGFCOCKC cMNIGFCOCKC = value.BPEDPCOJIGI[LIIAEDJDEMG];
			if (cMNIGFCOCKC != null && cMNIGFCOCKC.GPGBMOMOGNJ && cMNIGFCOCKC.IEDCOHHHLFK == JOCLPKEJGPM)
			{
				return cMNIGFCOCKC.FOGGPDJOKBP;
			}
		}
		return JOCLPKEJGPM;
	}

	private void NKHOMBPCCEF(Renderer PIKMELFJMGI, ANHELELLBGL DCNCKLOKFJM)
	{
		FHANPDPIOFK(PIKMELFJMGI, DCNCKLOKFJM);
		if (!(PIKMELFJMGI == null) && !LCDOFMDFHFL(DCNCKLOKFJM) && !(DCNCKLOKFJM.IPKDAJPMEDE <= 0.0001f))
		{
			if (DCNCKLOKFJM.PLMJPNFHDFM == DGHNMINMLAH.Group23)
			{
				OBEPOIGFDGD.Add(PIKMELFJMGI);
			}
			else
			{
				FOAFFJKGNNF.Add(PIKMELFJMGI);
			}
		}
	}

	private void POOCLLKJMCN(OJFKFGBGFDF NLNIODAMACF)
	{
		FHAIHBDHDJC++;
		bool flag = false;
		if (OINGCIDGFAA && NLNIODAMACF.PBEFNIKNIEC)
		{
			float num = GJFNMGALKAH - NLNIODAMACF.ACHMCLJECNL;
			flag = (NLNIODAMACF.GKJPMNAEEOP ? (num > EEINCIGMEMH) : (num >= DPLKILLCIBI));
		}
		if (flag != NLNIODAMACF.GKJPMNAEEOP)
		{
			NLNIODAMACF.GKJPMNAEEOP = flag;
			for (int i = 0; i < NLNIODAMACF.KOGDDPLFAPL.Count; i++)
			{
				HGFPKJBCKMM(NLNIODAMACF.KOGDDPLFAPL.get_Item(i), NLNIODAMACF, flag);
			}
		}
	}

	public void PFEEELMHKEF(GameObject IIHMKDNGOAA)
	{
		if ((object)IIHMKDNGOAA != null && GAEHLOBOIFI.TryGetValue(IIHMKDNGOAA, out var value))
		{
			for (int i = 0; i < value.KOGDDPLFAPL.Count; i++)
			{
				Renderer renderer = value.KOGDDPLFAPL.get_Item(i);
				HGFPKJBCKMM(renderer, value, EJFIDFBKJKB: false);
				OHFIDGFDBFD.Remove(renderer);
			}
			GAEHLOBOIFI.Remove(IIHMKDNGOAA);
			EIDFJJCMBGG.Remove(value);
		}
	}

	private static int ICHHNCIKBLE(KCAPCGOGJCL[] JFECKPKINIC)
	{
		if (JFECKPKINIC == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < JFECKPKINIC.Length; i++)
		{
			if (JFECKPKINIC[i] != null)
			{
				num++;
			}
		}
		return num;
	}

	public int GJNMIMOMKLH(IList<Renderer> AJIMMKEHFMD, bool EFPCCAOJNKL = false)
	{
		if (AJIMMKEHFMD == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < AJIMMKEHFMD.Count; i++)
		{
			if (OBNJAEFFODM(AJIMMKEHFMD.get_Item(i), EFPCCAOJNKL))
			{
				num++;
			}
		}
		return num;
	}

	private bool ANBAMIHEKHN(Renderer PIKMELFJMGI)
	{
		if (PIKMELFJMGI == null)
		{
			return false;
		}
		if (GLMFECFLMOA.Contains(PIKMELFJMGI.gameObject.scene))
		{
			return true;
		}
		foreach (GameObject item in CPPFGNGBBLE)
		{
			if (item != null && PIKMELFJMGI.transform.IsChildOf(item.transform))
			{
				return true;
			}
		}
		return false;
	}

	public bool EAAOGEBCGMN(Camera NBKOHMKKJII)
	{
		if (!OACHFEKENPG || NBKOHMKKJII == null)
		{
			return false;
		}
		FJJALPDLCOL = NBKOHMKKJII;
		if (NBKOHMKKJII.clearFlags == CameraClearFlags.Nothing)
		{
			PBEDMONENHM("StencilLifecycleInvalid", "The active gameplay Camera does not clear its Depth/Stencil lifecycle before the Dither mask pass.", NBKOHMKKJII, null, null, 0, "GameplayCameraBinding");
		}
		if (AJDFLNOFEPK != null && AJDFLNOFEPK.settings != null && AJDFLNOFEPK.settings.enable)
		{
			return true;
		}
		return CFAELEMFNFD(NBKOHMKKJII, AKPMKGEAIKH: true);
	}

	public void KINKNDIDKDH(IList<Renderer> AJIMMKEHFMD, bool DOPNDNCHIAB)
	{
		if (AJIMMKEHFMD != null)
		{
			for (int i = 0; i < AJIMMKEHFMD.Count; i++)
			{
				JNMCFNMJDOH(AJIMMKEHFMD.get_Item(i), DOPNDNCHIAB);
			}
		}
	}

	private static string NKFLMLALLGK(UnityEngine.Object IMBDBDFDNLH)
	{
		if (!(IMBDBDFDNLH != null))
		{
			return "<null>";
		}
		return IMBDBDFDNLH.name;
	}

	private void JGADFJMJLAI(Scene NKLOIHCAJOG)
	{
		DCLNPJLHDNB CS_0024_003C_003E8__locals4 = new DCLNPJLHDNB();
		CS_0024_003C_003E8__locals4.scene = NKLOIHCAJOG;
		if (!GLMFECFLMOA.Remove(CS_0024_003C_003E8__locals4.scene))
		{
			return;
		}
		foreach (Renderer item in new List<Renderer>(OEIECAINEJF.Keys))
		{
			if (item == null || item.gameObject.scene == CS_0024_003C_003E8__locals4.scene)
			{
				AKELCNMADKC(item);
			}
		}
		CPPFGNGBBLE.RemoveWhere((GameObject root) => root == null || root.scene == CS_0024_003C_003E8__locals4.scene);
		HBEGCPKGKOC();
	}

	private void CNDGDPKOFIC(KCAPCGOGJCL NFOHEPHCHGM)
	{
		if (NFOHEPHCHGM != null && !(NFOHEPHCHGM.IEDCOHHHLFK == null) && AIKCMONGKOG(NFOHEPHCHGM.IEDCOHHHLFK))
		{
			NFOHEPHCHGM.IEDCOHHHLFK.SetFloat(BGGDJHPBMDP, NFOHEPHCHGM.OAOPIGDBGAK);
			NFOHEPHCHGM.IEDCOHHHLFK.SetFloat(FOFEFNBKMPF, NFOHEPHCHGM.PELLEDFMHLM);
			NFOHEPHCHGM.IEDCOHHHLFK.SetFloat(IJLDBNPKKMF, NFOHEPHCHGM.JAOBCLAEENP);
		}
	}

	private static bool KHJMECKLPGG(float IMBDBDFDNLH)
	{
		if (!float.IsNaN(IMBDBDFDNLH))
		{
			return !float.IsInfinity(IMBDBDFDNLH);
		}
		return false;
	}

	private void LABKPEMGKPP(Renderer PIKMELFJMGI, ANHELELLBGL DCNCKLOKFJM, bool CEBICDFACMF = false)
	{
		bool flag = LCDOFMDFHFL(DCNCKLOKFJM);
		if (DCNCKLOKFJM.JDPGANANGAP != flag)
		{
			OJHJNLFGLEG += (flag ? 1 : (-1));
			DCNCKLOKFJM.JDPGANANGAP = flag;
		}
		KDFEPHMPNOG.Remove(PIKMELFJMGI);
		NKHOMBPCCEF(PIKMELFJMGI, DCNCKLOKFJM);
		APBIBMBKNJG(PIKMELFJMGI, DCNCKLOKFJM, !CEBICDFACMF);
	}

	public void AKELCNMADKC(Renderer PIKMELFJMGI)
	{
		if ((object)PIKMELFJMGI == null || !OEIECAINEJF.TryGetValue(PIKMELFJMGI, out var value))
		{
			return;
		}
		Material[] array = ((PIKMELFJMGI != null) ? PIKMELFJMGI.sharedMaterials : null);
		bool flag = false;
		for (int i = 0; i < value.BPEDPCOJIGI.Length; i++)
		{
			CMNIGFCOCKC cMNIGFCOCKC = value.BPEDPCOJIGI[i];
			if (cMNIGFCOCKC != null)
			{
				if (array != null && i < array.Length && cMNIGFCOCKC.GPGBMOMOGNJ && array[i] == cMNIGFCOCKC.IEDCOHHHLFK)
				{
					array[i] = cMNIGFCOCKC.FOGGPDJOKBP;
					flag = true;
				}
				LKEMIEPNJFN(cMNIGFCOCKC);
			}
		}
		if (flag)
		{
			PIKMELFJMGI.sharedMaterials = array;
		}
		OEIECAINEJF.Remove(PIKMELFJMGI);
	}

	private string NGKOBGCHOOM(string HEHGOKEBIPF, string MOCNOCHBIGD, string BGONMOFCPPO, string GLGNFCLLIKL, Camera NBKOHMKKJII = null, Renderer PIKMELFJMGI = null, Material GBHHJDCNCLH = null, int HBEALIHDADG = 0, string FBLHNGMBNDD = null)
	{
		Camera iMBDBDFDNLH = ((NBKOHMKKJII != null) ? NBKOHMKKJII : FJJALPDLCOL);
		bool flag = HEHGOKEBIPF == "Diagnostic";
		return "[DarKovDither]" + (flag ? "[Diagnostic]" : "[State]") + " transition=" + HEHGOKEBIPF + " reason=" + MOCNOCHBIGD + " path=ScreenSpaceStencil initialSource=" + BLILFMLJBLG + " source=" + ELOKJJMKMEO(BGONMOFCPPO) + " camera=" + NKFLMLALLGK(iMBDBDFDNLH) + " rendererData=" + (FBLHNGMBNDD ?? KLOKGMBNHJA) + " global=" + JEBLEONAPKG.ToString() + " renderSequence=" + PIKEFKEHBHG.JCAJPCFPADE + " expectedCircleDraws=" + PIKEFKEHBHG.MGOALGDICIH + " expectedOverallRendererDraws=" + PIKEFKEHBHG.DNOFCDJJNNC + " expectedOverallSubmeshDraws=" + PIKEFKEHBHG.KPBELBGBEAJ + " actualCircleDraws=" + PIKEFKEHBHG.OFEOJMPAIJD + " actualOverallRendererDraws=" + PIKEFKEHBHG.NEGPGOADMKK + " actualOverallSubmeshDraws=" + PIKEFKEHBHG.OKOLOIIHKCN + " lastSuccessfulSequence=" + OCCKMHJFJCK + " optimizationActive=" + LJLEJAHLFKB.ToString() + " optimizationValid=" + BLCGMBPJMCM.ToString() + " area=" + ((HBEALIHDADG > 0) ? HBEALIHDADG.ToString() : "<none>") + " renderer=" + NKFLMLALLGK(PIKMELFJMGI) + " material=" + NKFLMLALLGK(GBHHJDCNCLH) + " detail=" + GLGNFCLLIKL;
	}

	public void ABLNOALCDKO()
	{
		if (!OACHFEKENPG)
		{
			return;
		}
		BPAOOJFLILB(BGMKAILIDKJ: true);
		GIEKGMOLIKI.Clear();
		GIEKGMOLIKI.AddRange(KDFEPHMPNOG);
		KDFEPHMPNOG.Clear();
		for (int i = 0; i < GIEKGMOLIKI.Count; i++)
		{
			Renderer renderer = GIEKGMOLIKI.get_Item(i);
			if (renderer != null && NEKKIPPOBPN.TryGetValue(renderer, out var value))
			{
				LABKPEMGKPP(renderer, value);
			}
		}
		GIEKGMOLIKI.Clear();
	}

	private void BDEEHEKINEN(DHMODDMLLAL HBPIDIGCCAA)
	{
		if (HBPIDIGCCAA != null && !(HBPIDIGCCAA.AOLFOMDJIEE == null) && NEKKIPPOBPN.TryGetValue(HBPIDIGCCAA.AOLFOMDJIEE, out var value))
		{
			MKBODGMBIHC(HBPIDIGCCAA.AOLFOMDJIEE, value, DHLPDGCONAB: true, PKAEJFJKJCJ: false, JLKNDMDEKIP: false, HBPIDIGCCAA.GIHKAGKCKEL + "Release");
		}
	}

	public void EBBEFOFELCI(Scene NKLOIHCAJOG)
	{
		if (NKLOIHCAJOG.IsValid() && NKLOIHCAJOG.isLoaded && GLMFECFLMOA.Add(NKLOIHCAJOG))
		{
			GameObject[] rootGameObjects = NKLOIHCAJOG.GetRootGameObjects();
			foreach (GameObject iIHMKDNGOAA in rootGameObjects)
			{
				NIJKPDDCJOL(iIHMKDNGOAA);
			}
		}
	}

	public bool OBNJAEFFODM(Renderer PIKMELFJMGI, bool EFPCCAOJNKL = false)
	{
		if (PIKMELFJMGI == null)
		{
			return false;
		}
		if (!NEKKIPPOBPN.TryGetValue(PIKMELFJMGI, out var value))
		{
			return false;
		}
		FHANPDPIOFK(PIKMELFJMGI, value);
		FLIFEBBDHBP(PIKMELFJMGI, value);
		GCKHGFJMFMK(value);
		if (value.JDPGANANGAP)
		{
			OJHJNLFGLEG = Mathf.Max(0, OJHJNLFGLEG - 1);
		}
		NEKKIPPOBPN.Remove(PIKMELFJMGI);
		KDFEPHMPNOG.Remove(PIKMELFJMGI);
		IJIKBACMJPD(PIKMELFJMGI);
		return true;
	}

	private static void LHPJPPPLNKI(CMNIGFCOCKC NFOHEPHCHGM, string DKHGBAMAFGN)
	{
		NFOHEPHCHGM.KJEBPAONBBM = ((DKHGBAMAFGN == "fringeuber" || DKHGBAMAFGN == "eyelashuber") ? DKHGBAMAFGN : null);
		NFOHEPHCHGM.JFCGMDBDCIN = NFOHEPHCHGM.IEDCOHHHLFK.GetFloat("_StencilRefC");
		NFOHEPHCHGM.APDADPOBBNN = NFOHEPHCHGM.IEDCOHHHLFK.GetFloat("_StencilComp");
		NFOHEPHCHGM.IPPEHGFLIEG = NFOHEPHCHGM.IEDCOHHHLFK.GetShaderPassEnabled("GFCharHairTransE");
	}

	public static Material JGDDILGAMFH(Renderer PIKMELFJMGI, int NIBGJDPOPJH, Material KNOBCIBIDHO)
	{
		if (IMEHFOJFKKB == null || PIKMELFJMGI == null || NIBGJDPOPJH < 0)
		{
			return KNOBCIBIDHO;
		}
		KNOBCIBIDHO = IMEHFOJFKKB.FDMOPMMFDDE(PIKMELFJMGI, NIBGJDPOPJH, KNOBCIBIDHO);
		return IMEHFOJFKKB.KJCGBGAKNML(PIKMELFJMGI, NIBGJDPOPJH, KNOBCIBIDHO);
	}

	private CMNIGFCOCKC GDJGHILLDLA(Material IMJEPJKHLDA, bool APPLHOJANFH)
	{
		if ((APPLHOJANFH && KHMHGPEHJJK.TryGetValue(IMJEPJKHLDA, out var value)) || (!APPLHOJANFH && OCJINOMEHAI.TryGetValue(IMJEPJKHLDA, out value)))
		{
			value.OFLKLEBNLLG++;
			MJOPEPOCBCG(value);
			return value;
		}
		Material material = (APPLHOJANFH ? IMJEPJKHLDA : new Material(IMJEPJKHLDA)
		{
			name = IMJEPJKHLDA.name + " (DarKov Existing Stencil)",
			hideFlags = HideFlags.HideAndDontSave
		});
		value = new CMNIGFCOCKC
		{
			FOGGPDJOKBP = IMJEPJKHLDA,
			IEDCOHHHLFK = material,
			GPGBMOMOGNJ = !APPLHOJANFH,
			OFLKLEBNLLG = 1,
			HPJHGCMDJAB = OGJGFBHOGIA(material),
			LIBICANJCFP = (material.HasProperty("_StencilReadMask") ? material.GetFloat("_StencilReadMask") : 255f),
			FAGBFCHPAEH = (material.HasProperty("_StencilWriteMask") ? material.GetFloat("_StencilWriteMask") : 255f),
			BNKLICJONDH = (material.HasProperty("_WriteMask") ? material.GetFloat("_WriteMask") : 255f),
			JPFHNFIOBOD = (material.HasProperty("_StencilRef") ? material.GetFloat("_StencilRef") : 0f),
			AHEEOOJDAKB = (material.HasProperty("_WaterStencilComp") ? material.GetFloat("_WaterStencilComp") : 0f)
		};
		KHMHGPEHJJK.Add(material, value);
		if (!APPLHOJANFH)
		{
			OCJINOMEHAI.Add(IMJEPJKHLDA, value);
		}
		if (value.HPJHGCMDJAB == MBKHDEHEOKB.Character)
		{
			string name = material.name;
			string text = name.Substring(name.LastIndexOf('_') + 1).Split(' ')[0];
			float num = material.GetFloat("_StencilRefC");
			if (num != 204f && (!(text == "eyelashuber") || num != 200f))
			{
				text = null;
			}
			LHPJPPPLNKI(value, text);
		}
		MJOPEPOCBCG(value);
		return value;
	}

	private void GBLKNENPGPN()
	{
		if (AJDFLNOFEPK != null)
		{
			AJDFLNOFEPK.ICGIODECPKP(ECACABAAFDJ: false);
		}
		AJDFLNOFEPK = null;
		FJJALPDLCOL = null;
		KLOKGMBNHJA = "<unbound>";
	}

	public static void JNEIGMKMJCL(Material GBHHJDCNCLH, string DKHGBAMAFGN)
	{
		if (IMEHFOJFKKB != null && !(GBHHJDCNCLH == null) && IMEHFOJFKKB.KHMHGPEHJJK.TryGetValue(GBHHJDCNCLH, out var value))
		{
			if (value.HPJHGCMDJAB == MBKHDEHEOKB.Character)
			{
				value.BNKLICJONDH = GBHHJDCNCLH.GetFloat("_WriteMask");
				LHPJPPPLNKI(value, DKHGBAMAFGN);
			}
			IMEHFOJFKKB.MJOPEPOCBCG(value);
		}
	}

	public bool AKDHKJOKIMO()
	{
		if (!OACHFEKENPG)
		{
			return false;
		}
		BGENPIPOICB();
		PFBPNHFAJDH();
		NEKKIPPOBPN.Clear();
		KDFEPHMPNOG.Clear();
		FOAFFJKGNNF.Clear();
		OBEPOIGFDGD.Clear();
		IEENFJCJACG = 0;
		BNFHLHCGJIN = 0;
		NFOBLAPPEEK = 0;
		OJHJNLFGLEG = 0;
		GBJDPJKDGED = 0;
		Renderer[] array = UnityEngine.Object.FindObjectsOfType<Renderer>();
		for (int i = 0; i < array.Length; i++)
		{
			KKINCJAMNBK(array[i], DHLPDGCONAB: false, "SceneCollection");
		}
		return true;
	}

	public static bool BOELDCCLDAD(Renderer PIKMELFJMGI, int LIIAEDJDEMG, Material GBHHJDCNCLH)
	{
		if (PIKMELFJMGI != null && CDEIGJBDPFD.TryGetValue(PNHPMLLGLHE(PIKMELFJMGI, LIIAEDJDEMG), out var value) && value.GIHKAGKCKEL == "DarKovRoleMaterials")
		{
			return value.IEDCOHHHLFK == JGDDILGAMFH(PIKMELFJMGI, LIIAEDJDEMG, GBHHJDCNCLH);
		}
		return false;
	}

	public bool MFDOJCKKBOK(bool DOPNDNCHIAB)
	{
		return MFDOJCKKBOK(DOPNDNCHIAB, "Unspecified");
	}

	public bool OJALOFIHCPA(Renderer PIKMELFJMGI, bool DHLPDGCONAB = true)
	{
		return KKINCJAMNBK(PIKMELFJMGI, DHLPDGCONAB, "RendererRegistration");
	}

	private static string ELOKJJMKMEO(string IMJEPJKHLDA)
	{
		if (!string.IsNullOrEmpty(IMJEPJKHLDA))
		{
			return IMJEPJKHLDA;
		}
		return "Unspecified";
	}

	public int CPFAPCLPELN(IList<Renderer> AJIMMKEHFMD, bool DHLPDGCONAB = true)
	{
		if (AJIMMKEHFMD == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < AJIMMKEHFMD.Count; i++)
		{
			if (OJALOFIHCPA(AJIMMKEHFMD.get_Item(i), DHLPDGCONAB))
			{
				num++;
			}
		}
		return num;
	}

	private static bool LCDOFMDFHFL(ANHELELLBGL DCNCKLOKFJM)
	{
		if (!DCNCKLOKFJM.FIPKAKEMOEG || DCNCKLOKFJM.JFFGLAKJEFM)
		{
			if (DCNCKLOKFJM.HHFBMKKDIPA != null)
			{
				return DCNCKLOKFJM.HHFBMKKDIPA.Count > 0;
			}
			return false;
		}
		return true;
	}

	public static void FKBEHNIDJED(bool EFPCCAOJNKL = false)
	{
		FKBEHNIDJED("Unspecified", EFPCCAOJNKL);
	}

	private static MBKHDEHEOKB OGJGFBHOGIA(Material GBHHJDCNCLH)
	{
		if (GBHHJDCNCLH == null || GBHHJDCNCLH.shader == null)
		{
			return MBKHDEHEOKB.None;
		}
		switch (GBHHJDCNCLH.shader.name)
		{
		case "gf_shader/pbr/character/uber":
			return MBKHDEHEOKB.Character;
		case "gf_shader/pbr/character/ubertrans":
			return MBKHDEHEOKB.CharacterTransparent;
		case "gf_shader/pbr/character/shadowcaster":
			return MBKHDEHEOKB.CharacterShadow;
		case "gf_shader/misc/objecttransparent":
			return MBKHDEHEOKB.ObjectTransparent;
		case "KriptoFX/Water/Water":
		case "KriptoFX/Water/Water(Tesselated)":
			return MBKHDEHEOKB.Water;
		case "KriptoFX/Water/KW_WaterHoleMask":
			return MBKHDEHEOKB.WaterHole;
		default:
			return MBKHDEHEOKB.None;
		}
	}

	private static bool IGACIOIADHI(float IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH >= 0f && IMBDBDFDNLH <= 255f)
		{
			return IMBDBDFDNLH == Mathf.Floor(IMBDBDFDNLH);
		}
		return false;
	}

	private Material KJCGBGAKNML(Renderer PIKMELFJMGI, int NIBGJDPOPJH, Material KNOBCIBIDHO)
	{
		if (!NEKKIPPOBPN.TryGetValue(PIKMELFJMGI, out var value) || !value.OEBPLBMLMJL || value.GKIOMJCPENE == null || value.FODIFFNCLCB == null || NIBGJDPOPJH >= value.GKIOMJCPENE.Length || NIBGJDPOPJH >= value.FODIFFNCLCB.Length || value.GKIOMJCPENE[NIBGJDPOPJH] != KNOBCIBIDHO || (value.FAAKCHKGPNI != null && NIBGJDPOPJH < value.FAAKCHKGPNI.Length && value.FAAKCHKGPNI[NIBGJDPOPJH] != null))
		{
			return KNOBCIBIDHO;
		}
		return value.FODIFFNCLCB[NIBGJDPOPJH];
	}

	private void HLHCBFOLOKP(DHMODDMLLAL HBPIDIGCCAA)
	{
		if (HBPIDIGCCAA != null && !(HBPIDIGCCAA.AOLFOMDJIEE == null) && OEIECAINEJF.TryGetValue(HBPIDIGCCAA.AOLFOMDJIEE, out var value) && HBPIDIGCCAA.DMNFLGOJGPC < value.BPEDPCOJIGI.Length)
		{
			CMNIGFCOCKC cMNIGFCOCKC = value.BPEDPCOJIGI[HBPIDIGCCAA.DMNFLGOJGPC];
			if (cMNIGFCOCKC != null && cMNIGFCOCKC.IEDCOHHHLFK == HBPIDIGCCAA.IEDCOHHHLFK)
			{
				LKEMIEPNJFN(cMNIGFCOCKC);
				value.BPEDPCOJIGI[HBPIDIGCCAA.DMNFLGOJGPC] = null;
			}
		}
	}

	private void PDFIJOJCDML(Material[] BENLCAGKOJI, KCAPCGOGJCL[] JFECKPKINIC)
	{
		if (BENLCAGKOJI == null)
		{
			return;
		}
		for (int i = 0; i < BENLCAGKOJI.Length; i++)
		{
			if (!(BENLCAGKOJI[i] == null) && (JFECKPKINIC == null || i >= JFECKPKINIC.Length || JFECKPKINIC[i] == null))
			{
				int instanceID = BENLCAGKOJI[i].GetInstanceID();
				HJDDHJMDMNM.TryGetValue(instanceID, out var value);
				HJDDHJMDMNM.set_Item(instanceID, value + 1);
			}
		}
	}

	public static void CKDMCFDNHPE(Renderer PIKMELFJMGI, int NIBGJDPOPJH, Material GBHHJDCNCLH, string AGFOOEIJDHF, bool DHLPDGCONAB = true)
	{
		if (!(PIKMELFJMGI == null) && NIBGJDPOPJH >= 0 && !(GBHHJDCNCLH == null))
		{
			MHCAFHGECAA key = PNHPMLLGLHE(PIKMELFJMGI, NIBGJDPOPJH);
			if (CDEIGJBDPFD.TryGetValue(key, out var value) && value != null && value.IEDCOHHHLFK != GBHHJDCNCLH && IMEHFOJFKKB != null)
			{
				IMEHFOJFKKB.HLHCBFOLOKP(value);
				IMEHFOJFKKB.BDEEHEKINEN(value);
			}
			DHMODDMLLAL dHMODDMLLAL = new DHMODDMLLAL
			{
				AOLFOMDJIEE = PIKMELFJMGI,
				DMNFLGOJGPC = NIBGJDPOPJH,
				IEDCOHHHLFK = GBHHJDCNCLH,
				GIHKAGKCKEL = ELOKJJMKMEO(AGFOOEIJDHF)
			};
			CDEIGJBDPFD.set_Item(key, dHMODDMLLAL);
			if ((IMEHFOJFKKB != null) & DHLPDGCONAB)
			{
				IMEHFOJFKKB.MHAOODHENLN(dHMODDMLLAL);
				IMEHFOJFKKB.OBJFBBIKABK(dHMODDMLLAL);
			}
		}
	}

	private void OBJFBBIKABK(DHMODDMLLAL HBPIDIGCCAA)
	{
		if (HBPIDIGCCAA != null && !(HBPIDIGCCAA.AOLFOMDJIEE == null) && NEKKIPPOBPN.TryGetValue(HBPIDIGCCAA.AOLFOMDJIEE, out var value))
		{
			MKBODGMBIHC(HBPIDIGCCAA.AOLFOMDJIEE, value, DHLPDGCONAB: true, PKAEJFJKJCJ: false, JLKNDMDEKIP: false, HBPIDIGCCAA.GIHKAGKCKEL);
		}
	}

	public bool IHCFAMMIIEG(Renderer PIKMELFJMGI)
	{
		if (PIKMELFJMGI != null)
		{
			return NEKKIPPOBPN.ContainsKey(PIKMELFJMGI);
		}
		return false;
	}

	private bool FHOBJPAGHLL(Camera NBKOHMKKJII)
	{
		if (NBKOHMKKJII == null || NBKOHMKKJII != AEPBCEIOEAI.EIAFEBKMFFJ)
		{
			return false;
		}
		UniversalAdditionalCameraData component = NBKOHMKKJII.GetComponent<UniversalAdditionalCameraData>();
		if (!(component == null))
		{
			return component.renderType == CameraRenderType.Base;
		}
		return true;
	}

	internal void PLLCNGODHDL(int NFOHGCDNEBN)
	{
		if (NFOHGCDNEBN == PIKEFKEHBHG.JCAJPCFPADE)
		{
			PIKEFKEHBHG.OKBBINBAMIM = true;
		}
	}

	private void APBIBMBKNJG(Renderer PIKMELFJMGI, ANHELELLBGL DCNCKLOKFJM, bool NOGCFAEHDAM)
	{
		if (PIKMELFJMGI == null || DCNCKLOKFJM.LDALDKMFECF != GGKLHCKLPOD.Supported)
		{
			return;
		}
		if (!NOGCFAEHDAM && DCNCKLOKFJM.OEBPLBMLMJL && !LCAPEIGEGJP(PIKMELFJMGI.sharedMaterials, DCNCKLOKFJM.GKIOMJCPENE))
		{
			MKBODGMBIHC(PIKMELFJMGI, DCNCKLOKFJM, DHLPDGCONAB: true, PKAEJFJKJCJ: true, JLKNDMDEKIP: true, "RoutingStateChange");
			return;
		}
		DGHNMINMLAH dGHNMINMLAH = (LCDOFMDFHFL(DCNCKLOKFJM) ? DGHNMINMLAH.FadeDisabled : DCNCKLOKFJM.PLMJPNFHDFM);
		if (DCNCKLOKFJM.OEBPLBMLMJL && DCNCKLOKFJM.IDOEOHHLGMI == dGHNMINMLAH)
		{
			return;
		}
		Material[] array = new Material[(DCNCKLOKFJM.FODIFFNCLCB != null) ? DCNCKLOKFJM.FODIFFNCLCB.Length : 0];
		for (int i = 0; i < array.Length; i++)
		{
			KCAPCGOGJCL kCAPCGOGJCL = ((DCNCKLOKFJM.FAAKCHKGPNI != null && i < DCNCKLOKFJM.FAAKCHKGPNI.Length) ? DCNCKLOKFJM.FAAKCHKGPNI[i] : null);
			if (kCAPCGOGJCL != null)
			{
				ENPJHGECKHN(kCAPCGOGJCL.IEDCOHHHLFK, dGHNMINMLAH);
				array[i] = kCAPCGOGJCL.IEDCOHHHLFK;
			}
			else
			{
				Material material = DCNCKLOKFJM.FODIFFNCLCB[i];
				array[i] = ((material != null) ? DJHJIKBPCKG(material, dGHNMINMLAH) : null);
			}
		}
		bool oEBPLBMLMJL = DCNCKLOKFJM.OEBPLBMLMJL;
		DGHNMINMLAH iDOEOHHLGMI = DCNCKLOKFJM.IDOEOHHLGMI;
		Material[] gKIOMJCPENE = DCNCKLOKFJM.GKIOMJCPENE;
		PIKMELFJMGI.sharedMaterials = array;
		DCNCKLOKFJM.GKIOMJCPENE = array;
		DCNCKLOKFJM.IDOEOHHLGMI = dGHNMINMLAH;
		DCNCKLOKFJM.OEBPLBMLMJL = true;
		if (oEBPLBMLMJL)
		{
			IILFNAGFOBM(DCNCKLOKFJM.FODIFFNCLCB, DCNCKLOKFJM.FAAKCHKGPNI, iDOEOHHLGMI, gKIOMJCPENE);
		}
	}

	public int PFEIFIGNNGD(GameObject IIHMKDNGOAA, bool DEGIKJNDPNE = true, bool DHLPDGCONAB = true)
	{
		if (IIHMKDNGOAA == null)
		{
			return 0;
		}
		HEGMPELFKFA.Clear();
		IIHMKDNGOAA.GetComponentsInChildren(DEGIKJNDPNE, HEGMPELFKFA);
		int num = 0;
		for (int i = 0; i < HEGMPELFKFA.Count; i++)
		{
			if (KKINCJAMNBK(HEGMPELFKFA.get_Item(i), DHLPDGCONAB, "StreamingRegistration"))
			{
				num++;
			}
		}
		HEGMPELFKFA.Clear();
		return num;
	}

	private void EGNMKCMJJAD()
	{
		FHAIHBDHDJC = 0;
		if (BCCOONBJLKJ)
		{
			foreach (KeyValuePair<GameObject, OJFKFGBGFDF> item in GAEHLOBOIFI)
			{
				POOCLLKJMCN(item.Value);
			}
			BCCOONBJLKJ = false;
		}
		else
		{
			foreach (OJFKFGBGFDF item2 in EIDFJJCMBGG)
			{
				POOCLLKJMCN(item2);
			}
		}
		EIDFJJCMBGG.Clear();
	}

	private void CIFPNLDFDHP(GGKLHCKLPOD DCNCKLOKFJM)
	{
		switch (DCNCKLOKFJM)
		{
		case GGKLHCKLPOD.Supported:
			IEENFJCJACG++;
			break;
		case GGKLHCKLPOD.Unsupported:
			BNFHLHCGJIN++;
			break;
		default:
			NFOBLAPPEEK++;
			break;
		}
	}

	public void BDEIDCJCJFL(GameObject IIHMKDNGOAA, bool DEGIKJNDPNE = true)
	{
		if (!OACHFEKENPG || IIHMKDNGOAA == null || GAEHLOBOIFI.TryGetValue(IIHMKDNGOAA, out var value))
		{
			return;
		}
		value = new OJFKFGBGFDF
		{
			MEEDMDMIPFM = IIHMKDNGOAA
		};
		IIHMKDNGOAA.GetComponentsInChildren(DEGIKJNDPNE, value.KOGDDPLFAPL);
		for (int num = value.KOGDDPLFAPL.Count - 1; num >= 0; num--)
		{
			Renderer renderer = value.KOGDDPLFAPL.get_Item(num);
			if (renderer == null || !JPPBKJKDALJ(renderer.gameObject.layer))
			{
				value.KOGDDPLFAPL.RemoveAt(num);
			}
			else if (OHFIDGFDBFD.ContainsKey(renderer))
			{
				Debug.LogError("[DarKovDither] Overlapping Prefab height groups are not supported.", IIHMKDNGOAA);
				return;
			}
		}
		if (value.KOGDDPLFAPL.Count != 0)
		{
			GAEHLOBOIFI.Add(IIHMKDNGOAA, value);
			for (int i = 0; i < value.KOGDDPLFAPL.Count; i++)
			{
				OHFIDGFDBFD.Add(value.KOGDDPLFAPL.get_Item(i), value);
			}
			CLHMENHJFDO(value);
			POOCLLKJMCN(value);
			CPFAPCLPELN(value.KOGDDPLFAPL, DHLPDGCONAB: false);
			for (int j = 0; j < value.KOGDDPLFAPL.Count; j++)
			{
				Renderer renderer2 = value.KOGDDPLFAPL.get_Item(j);
				HGFPKJBCKMM(renderer2, value, value.GKJPMNAEEOP);
				KDFEPHMPNOG.Add(renderer2);
			}
		}
	}

	private void LJBGCDMKHDJ(GGKLHCKLPOD DCNCKLOKFJM)
	{
		switch (DCNCKLOKFJM)
		{
		case GGKLHCKLPOD.Supported:
			IEENFJCJACG = Mathf.Max(0, IEENFJCJACG - 1);
			break;
		case GGKLHCKLPOD.Unsupported:
			BNFHLHCGJIN = Mathf.Max(0, BNFHLHCGJIN - 1);
			break;
		default:
			NFOBLAPPEEK = Mathf.Max(0, NFOBLAPPEEK - 1);
			break;
		}
	}

	private void MHAOODHENLN(DHMODDMLLAL HBPIDIGCCAA)
	{
		if (HBPIDIGCCAA != null && (OEIECAINEJF.ContainsKey(HBPIDIGCCAA.AOLFOMDJIEE) || (FFGBKCMOLKN(HBPIDIGCCAA.IEDCOHHHLFK) && (HBPIDIGCCAA.GIHKAGKCKEL == "DarKovRoleMaterials" || ANBAMIHEKHN(HBPIDIGCCAA.AOLFOMDJIEE)))))
		{
			OHIOPCLJMEF(HBPIDIGCCAA.AOLFOMDJIEE);
		}
	}

	private static bool CPIJIDEFPLP(DarKovDitherStencilMaskFeature JCBPLPAGNLE, out string FEIMEFLPJGM)
	{
		FEIMEFLPJGM = null;
		if (JCBPLPAGNLE == null || JCBPLPAGNLE.settings == null)
		{
			FEIMEFLPJGM = "The RendererFeature settings are unavailable.";
			return false;
		}
		if (JCBPLPAGNLE.settings.group01StencilBit != 16 || JCBPLPAGNLE.settings.group23StencilBit != 32)
		{
			FEIMEFLPJGM = "The RendererFeature must use Stencil bits 0x10 and 0x20.";
			return false;
		}
		return true;
	}

	public void MFLEBJNCDNJ()
	{
		DFKAMHPBBEL();
		NIPOEEFPPCF.Clear();
		foreach (KeyValuePair<Renderer, ANHELELLBGL> item in NEKKIPPOBPN)
		{
			NIPOEEFPPCF.Add(item.Key);
		}
		for (int i = 0; i < NIPOEEFPPCF.Count; i++)
		{
			PMICDPKDGHP(NIPOEEFPPCF.get_Item(i));
		}
		NIPOEEFPPCF.Clear();
	}

	private DFBFPIPEODI(GGCJKDIOJPN JLGHAFBMMJN)
	{
		GKGKGOBCIGF = JLGHAFBMMJN.GFDENMIGMOJ;
		CHNCHMHDDDH = JLGHAFBMMJN.OMLALAAODEJ;
		DGLOKHAOFPI = JLGHAFBMMJN.MEMNBOEEDNJ;
		BLILFMLJBLG = ELOKJJMKMEO(JLGHAFBMMJN.AJALBADPAKG);
		JEBLEONAPKG = JLGHAFBMMJN.JKMAGDFHKPD;
	}

	private void DFKAMHPBBEL()
	{
		if (NEKKIPPOBPN.Count == 0)
		{
			return;
		}
		KHIKBMEFNKK.Clear();
		foreach (KeyValuePair<Renderer, ANHELELLBGL> item in NEKKIPPOBPN)
		{
			if (item.Key == null)
			{
				KHIKBMEFNKK.Add(item.Key);
			}
		}
		for (int i = 0; i < KHIKBMEFNKK.Count; i++)
		{
			Renderer renderer = KHIKBMEFNKK.get_Item(i);
			if (NEKKIPPOBPN.TryGetValue(renderer, out var value))
			{
				FHANPDPIOFK(renderer, value);
				int num = ICHHNCIKBLE(value.FAAKCHKGPNI);
				GBJDPJKDGED = Mathf.Max(0, GBJDPJKDGED - num);
				GJIBJMAJNOJ(value.FAAKCHKGPNI, null);
				BGOAAOEGGKC(value);
				LAGEBKJIBIE(value.FODIFFNCLCB, value.FAAKCHKGPNI);
				GCKHGFJMFMK(value);
				if (value.JDPGANANGAP)
				{
					OJHJNLFGLEG = Mathf.Max(0, OJHJNLFGLEG - 1);
				}
			}
			NEKKIPPOBPN.Remove(renderer);
			KDFEPHMPNOG.Remove(renderer);
			IJIKBACMJPD(renderer);
		}
		KHIKBMEFNKK.Clear();
	}

	public static void EEJJFDLAEAG(Renderer PIKMELFJMGI, bool FEAKADKGAIF)
	{
		if (PIKMELFJMGI == null)
		{
			return;
		}
		Material[] sharedMaterials = PIKMELFJMGI.sharedMaterials;
		for (int i = 0; i < sharedMaterials.Length; i++)
		{
			if (FFGBKCMOLKN(sharedMaterials[i]) && !JKJMBDINFEA(PIKMELFJMGI, i, sharedMaterials[i], out var _) && FEAKADKGAIF)
			{
				IGENFLEPGAM(PIKMELFJMGI, i, JGDDILGAMFH(PIKMELFJMGI, i, sharedMaterials[i]));
			}
		}
		IMEHFOJFKKB?.OHIOPCLJMEF(PIKMELFJMGI);
	}

	private bool AIKCMONGKOG(Material GBHHJDCNCLH)
	{
		if (GBHHJDCNCLH != null && GBHHJDCNCLH.HasProperty(DFABCHFPCFH) && GBHHJDCNCLH.GetFloat(DFABCHFPCFH) >= 0.5f && GBHHJDCNCLH.HasProperty(BGGDJHPBMDP) && GBHHJDCNCLH.HasProperty(FOFEFNBKMPF))
		{
			return GBHHJDCNCLH.HasProperty(IJLDBNPKKMF);
		}
		return false;
	}

	public static void FKBEHNIDJED(string BGONMOFCPPO, bool EFPCCAOJNKL = false)
	{
		if (IMEHFOJFKKB != null)
		{
			IMEHFOJFKKB.JIFNOJPLOIB(BGONMOFCPPO);
			IMEHFOJFKKB = null;
		}
	}

	private static void HBEGCPKGKOC()
	{
		if (CDEIGJBDPFD.Count == 0)
		{
			return;
		}
		List<MHCAFHGECAA> list = new List<MHCAFHGECAA>();
		foreach (KeyValuePair<MHCAFHGECAA, DHMODDMLLAL> item in CDEIGJBDPFD)
		{
			if (item.Value == null || item.Value.AOLFOMDJIEE == null || item.Value.IEDCOHHHLFK == null)
			{
				list.Add(item.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			CDEIGJBDPFD.Remove(list.get_Item(i));
		}
	}

	public void PMICDPKDGHP(Renderer PIKMELFJMGI)
	{
		BPAOOJFLILB();
		if (PIKMELFJMGI == null || !NEKKIPPOBPN.TryGetValue(PIKMELFJMGI, out var value))
		{
			return;
		}
		if (!value.FIPKAKEMOEG)
		{
			if (KDFEPHMPNOG.Contains(PIKMELFJMGI))
			{
				LABKPEMGKPP(PIKMELFJMGI, value);
			}
		}
		else
		{
			value.FIPKAKEMOEG = false;
			value.JFFGLAKJEFM = true;
			LABKPEMGKPP(PIKMELFJMGI, value, CEBICDFACMF: true);
		}
	}

	public void BILEKOABPBP()
	{
		if (OINGCIDGFAA)
		{
			OINGCIDGFAA = false;
			BCCOONBJLKJ = true;
		}
	}

	private static int KGGAJGACMBO(UnityEngine.Object IMBDBDFDNLH)
	{
		if (!(IMBDBDFDNLH != null))
		{
			return 0;
		}
		return IMBDBDFDNLH.GetInstanceID();
	}

	public static void GHNJDMHHKJG(Renderer PIKMELFJMGI, Material GBHHJDCNCLH)
	{
		if (IMEHFOJFKKB != null && GBHHJDCNCLH != null && IMEHFOJFKKB.ANBAMIHEKHN(PIKMELFJMGI))
		{
			CKDMCFDNHPE(PIKMELFJMGI, 0, GBHHJDCNCLH, "DarKovWater");
		}
	}

	public static void NPDMGKJOMDO(GGCJKDIOJPN JLGHAFBMMJN, bool CMLPPHMFEGD = true)
	{
		if (JLGHAFBMMJN == null)
		{
			Debug.LogError("[DarKovDither] initialization failed reason=InvalidSettings.");
			return;
		}
		if (IMEHFOJFKKB != null)
		{
			Debug.LogWarning("DarKovDitherFadeManager is already initialized with module lifecycle source '" + IMEHFOJFKKB.AJALBADPAKG + "'.");
			return;
		}
		HBEGCPKGKOC();
		IMEHFOJFKKB = new DFBFPIPEODI(JLGHAFBMMJN);
		IMEHFOJFKKB.OIAMHOPFKPB(CMLPPHMFEGD);
	}

	public void KBIODHOOFGE(float LKOGOEDJHOO, float MPJFMBDEHAB, float HNCMBABLJHC)
	{
		if (!KHJMECKLPGG(LKOGOEDJHOO) || !NECKKMOICNO(MPJFMBDEHAB, HNCMBABLJHC))
		{
			BILEKOABPBP();
		}
		else if (!OINGCIDGFAA || GJFNMGALKAH != LKOGOEDJHOO || DPLKILLCIBI != MPJFMBDEHAB || EEINCIGMEMH != HNCMBABLJHC)
		{
			GJFNMGALKAH = LKOGOEDJHOO;
			DPLKILLCIBI = MPJFMBDEHAB;
			EEINCIGMEMH = HNCMBABLJHC;
			OINGCIDGFAA = true;
			BCCOONBJLKJ = true;
		}
	}

	private void GJIBJMAJNOJ(KCAPCGOGJCL[] FLDLIADNOFN, KCAPCGOGJCL[] KPANDLIAAPJ)
	{
		if (FLDLIADNOFN == null)
		{
			return;
		}
		for (int i = 0; i < FLDLIADNOFN.Length; i++)
		{
			KCAPCGOGJCL kCAPCGOGJCL = FLDLIADNOFN[i];
			if (kCAPCGOGJCL != null)
			{
				KCAPCGOGJCL kCAPCGOGJCL2 = ((KPANDLIAAPJ != null && i < KPANDLIAAPJ.Length) ? KPANDLIAAPJ[i] : null);
				if (kCAPCGOGJCL != kCAPCGOGJCL2)
				{
					CNDGDPKOFIC(kCAPCGOGJCL);
				}
			}
		}
	}

	private static int GAHPBNIIOPA(Renderer PIKMELFJMGI)
	{
		Mesh mesh = null;
		SkinnedMeshRenderer skinnedMeshRenderer = PIKMELFJMGI as SkinnedMeshRenderer;
		if (skinnedMeshRenderer != null)
		{
			mesh = skinnedMeshRenderer.sharedMesh;
		}
		else
		{
			MeshRenderer meshRenderer = PIKMELFJMGI as MeshRenderer;
			if (meshRenderer != null)
			{
				MeshFilter component = meshRenderer.GetComponent<MeshFilter>();
				if (component != null)
				{
					mesh = component.sharedMesh;
				}
			}
		}
		if (mesh != null)
		{
			return Mathf.Max(0, mesh.subMeshCount);
		}
		return PIKMELFJMGI.sharedMaterials?.Length ?? 0;
	}

	private void AODOABNJAKD()
	{
		SceneManager.sceneUnloaded -= JGADFJMJLAI;
		foreach (Renderer item in new List<Renderer>(OEIECAINEJF.Keys))
		{
			AKELCNMADKC(item);
		}
		CPPFGNGBBLE.Clear();
		GLMFECFLMOA.Clear();
		List<MHCAFHGECAA> list = new List<MHCAFHGECAA>();
		foreach (KeyValuePair<MHCAFHGECAA, DHMODDMLLAL> item2 in CDEIGJBDPFD)
		{
			if (item2.Value.GIHKAGKCKEL == "DarKovRoleMaterials" || item2.Value.GIHKAGKCKEL == "DarKovWater")
			{
				list.Add(item2.Key);
			}
		}
		foreach (MHCAFHGECAA item3 in list)
		{
			CDEIGJBDPFD.Remove(item3);
		}
	}

	public string NBFJBNDFKMB(Renderer PIKMELFJMGI)
	{
		if (PIKMELFJMGI == null || !NEKKIPPOBPN.TryGetValue(PIKMELFJMGI, out var value))
		{
			return "Unregistered renderer";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("EffectiveDisabled=").Append(LCDOFMDFHFL(value));
		stringBuilder.Append(", LocalDisable=").Append(value.FIPKAKEMOEG && !value.JFFGLAKJEFM);
		stringBuilder.Append(", Support=").Append(value.LDALDKMFECF);
		stringBuilder.Append(", OverallFade=").Append(value.IPKDAJPMEDE);
		if (value.HHFBMKKDIPA != null)
		{
			foreach (object item in value.HHFBMKKDIPA)
			{
				stringBuilder.Append("; DisableSource=").Append(item);
			}
		}
		if (OHFIDGFDBFD.TryGetValue(PIKMELFJMGI, out var value2))
		{
			stringBuilder.Append("; ").Append(value2).Append(", HasBounds=")
				.Append(value2.PBEFNIKNIEC)
				.Append(", TopY=")
				.Append(value2.ACHMCLJECNL)
				.Append(", HeightDisabled=")
				.Append(value2.GKJPMNAEEOP);
		}
		else
		{
			stringBuilder.Append("; No explicit Prefab height group (height filtering not applied)");
		}
		return stringBuilder.ToString();
	}

	private void MJOPEPOCBCG(CMNIGFCOCKC NFOHEPHCHGM)
	{
		Material iEDCOHHHLFK = NFOHEPHCHGM.IEDCOHHHLFK;
		if (iEDCOHHHLFK == null)
		{
			return;
		}
		string text = null;
		if (!IGACIOIADHI(NFOHEPHCHGM.LIBICANJCFP) || !IGACIOIADHI(NFOHEPHCHGM.FAGBFCHPAEH) || !IGACIOIADHI(NFOHEPHCHGM.BNKLICJONDH))
		{
			text = "Masks must be integer values in [0,255].";
		}
		else if (NFOHEPHCHGM.HPJHGCMDJAB == MBKHDEHEOKB.Character || NFOHEPHCHGM.HPJHGCMDJAB == MBKHDEHEOKB.CharacterTransparent)
		{
			if (!MIIEAPBBEGB(iEDCOHHHLFK, "_StencilRefC") || iEDCOHHHLFK.GetFloat("_StencilRefCharStart") != 200f)
			{
				text = "Character reference is outside the verified 200..207 protocol; reserved-bit references such as 209 require a paired reader/writer mapping.";
			}
			else if (NFOHEPHCHGM.HPJHGCMDJAB == MBKHDEHEOKB.Character && (iEDCOHHHLFK.GetFloat("_StencilRefF") != 200f || iEDCOHHHLFK.GetFloat("_StencilRefE") != 204f || !IGACIOIADHI(iEDCOHHHLFK.GetFloat("_StencilComp")) || iEDCOHHHLFK.GetFloat("_StencilComp") > 8f || (iEDCOHHHLFK.GetFloat("_StencilOp") != 0f && iEDCOHHHLFK.GetFloat("_StencilOp") != 2f)))
			{
				text = "Character shadow references or Forward operation do not match the verified protocol.";
			}
		}
		else if (NFOHEPHCHGM.HPJHGCMDJAB == MBKHDEHEOKB.CharacterShadow && iEDCOHHHLFK.GetFloat("_StencilRefCharStart") != 200f)
		{
			text = "UnderBG reference must be 200 for the verified range comparison.";
		}
		else if (NFOHEPHCHGM.HPJHGCMDJAB == MBKHDEHEOKB.Water && (NFOHEPHCHGM.JPFHNFIOBOD != 230f || NFOHEPHCHGM.AHEEOOJDAKB != 5f || NFOHEPHCHGM.LIBICANJCFP != 255f))
		{
			text = "Water reader must start from Ref=230, Comp=Greater, ReadMask=255.";
		}
		else if (NFOHEPHCHGM.HPJHGCMDJAB == MBKHDEHEOKB.WaterHole && (NFOHEPHCHGM.JPFHNFIOBOD != 231f || NFOHEPHCHGM.FAGBFCHPAEH != 255f))
		{
			text = "Water Hole writer must start from Ref=231, WriteMask=255.";
		}
		if (text != null)
		{
			IJBONOGOJKC(NFOHEPHCHGM);
			string text2 = $"kind={NFOHEPHCHGM.HPJHGCMDJAB} shader={iEDCOHHHLFK.shader.name} " + string.Format("refC={0} ", iEDCOHHHLFK.HasProperty("_StencilRefC") ? iEDCOHHHLFK.GetFloat("_StencilRefC") : NFOHEPHCHGM.JPFHNFIOBOD) + string.Format("baseComp={0} ", (NFOHEPHCHGM.HPJHGCMDJAB == MBKHDEHEOKB.Water) ? NFOHEPHCHGM.AHEEOOJDAKB : (iEDCOHHHLFK.HasProperty("_StencilComp") ? iEDCOHHHLFK.GetFloat("_StencilComp") : 0f)) + $"baseReadMask={NFOHEPHCHGM.LIBICANJCFP} baseWriteMask={NFOHEPHCHGM.FAGBFCHPAEH} baseForwardWriteMask={NFOHEPHCHGM.BNKLICJONDH} reason={text}";
			if (NFOHEPHCHGM.ONDBJEECLBL != text2)
			{
				PBEDMONENHM("ExistingStencilConflict", text2, null, null, iEDCOHHHLFK, 0, "ExistingStencilOwner");
				NFOHEPHCHGM.ONDBJEECLBL = text2;
			}
			return;
		}
		NFOHEPHCHGM.ONDBJEECLBL = null;
		if (NFOHEPHCHGM.HPJHGCMDJAB == MBKHDEHEOKB.Character && NFOHEPHCHGM.KJEBPAONBBM != null)
		{
			FAACJNEEKPB.EHDMFLDGGDI(iEDCOHHHLFK, NFOHEPHCHGM.KJEBPAONBBM, HGLDJBJGBHH: true);
		}
		if (iEDCOHHHLFK.HasProperty("_StencilReadMask"))
		{
			iEDCOHHHLFK.SetInt("_StencilReadMask", (int)NFOHEPHCHGM.LIBICANJCFP & 0xCF);
		}
		if (iEDCOHHHLFK.HasProperty("_StencilWriteMask"))
		{
			iEDCOHHHLFK.SetInt("_StencilWriteMask", (int)NFOHEPHCHGM.FAGBFCHPAEH & 0xCF);
		}
		if (NFOHEPHCHGM.HPJHGCMDJAB == MBKHDEHEOKB.Character)
		{
			iEDCOHHHLFK.SetInt("_WriteMask", (int)NFOHEPHCHGM.BNKLICJONDH & 0xCF);
		}
		if (NFOHEPHCHGM.HPJHGCMDJAB == MBKHDEHEOKB.Water)
		{
			iEDCOHHHLFK.SetInt("_StencilRef", 231);
			iEDCOHHHLFK.SetInt("_WaterStencilComp", 6);
		}
	}

	private void DMJJIGAJJDM(Renderer PIKMELFJMGI, ANHELELLBGL DCNCKLOKFJM)
	{
		if (OHFIDGFDBFD.TryGetValue(PIKMELFJMGI, out var value) && value.GKJPMNAEEOP)
		{
			DCNCKLOKFJM.HHFBMKKDIPA = new HashSet<object> { value };
			DCNCKLOKFJM.JDPGANANGAP = true;
			OJHJNLFGLEG++;
		}
	}

	public int NOBEMFBPKKH(GameObject IIHMKDNGOAA, bool EFPCCAOJNKL = false, bool DEGIKJNDPNE = true)
	{
		if (IIHMKDNGOAA == null)
		{
			return 0;
		}
		PFEEELMHKEF(IIHMKDNGOAA);
		HEGMPELFKFA.Clear();
		IIHMKDNGOAA.GetComponentsInChildren(DEGIKJNDPNE, HEGMPELFKFA);
		int result = GJNMIMOMKLH(HEGMPELFKFA, EFPCCAOJNKL);
		HEGMPELFKFA.Clear();
		return result;
	}

	private void ENPJHGECKHN(Material GBHHJDCNCLH, DGHNMINMLAH GDOKHMHOCKH)
	{
		if (!(GBHHJDCNCLH == null) && AIKCMONGKOG(GBHHJDCNCLH))
		{
			int value = GDOKHMHOCKH switch
			{
				DGHNMINMLAH.Group23 => 32, 
				DGHNMINMLAH.Group01 => 16, 
				_ => 0, 
			};
			CompareFunction value2 = ((GDOKHMHOCKH == DGHNMINMLAH.FadeDisabled) ? CompareFunction.Always : CompareFunction.Equal);
			GBHHJDCNCLH.SetInt(BGGDJHPBMDP, 0);
			GBHHJDCNCLH.SetInt(FOFEFNBKMPF, value);
			GBHHJDCNCLH.SetInt(IJLDBNPKKMF, (int)value2);
		}
	}

	private void IILFNAGFOBM(Material[] CEFIBJDPMON, KCAPCGOGJCL[] JCBEMCJPMGM, DGHNMINMLAH GDOKHMHOCKH, Material[] LIIJJIEBKPB)
	{
		if (CEFIBJDPMON == null || LIIJJIEBKPB == null)
		{
			return;
		}
		int num = Mathf.Min(CEFIBJDPMON.Length, LIIJJIEBKPB.Length);
		for (int i = 0; i < num; i++)
		{
			if (JCBEMCJPMGM != null && i < JCBEMCJPMGM.Length && JCBEMCJPMGM[i] != null)
			{
				continue;
			}
			Material material = CEFIBJDPMON[i];
			Material material2 = LIIJJIEBKPB[i];
			if (!(material == null) && !(material2 == null))
			{
				PEGFFLHMAFJ key = new PEGFFLHMAFJ
				{
					EIDJJIKGNDJ = material.GetInstanceID(),
					BFPDEPBEOAK = GDOKHMHOCKH
				};
				if (FLIKLAMIPBG.TryGetValue(key, out var value) && !(value.GGHMDOLMCIL != material2))
				{
					value.CJFFAAECAPD = Mathf.Max(0, value.CJFFAAECAPD - 1);
				}
			}
		}
	}

	private bool CFAELEMFNFD(Camera NBKOHMKKJII, bool AKPMKGEAIKH)
	{
		if (!AKPMKGEAIKH && AJDFLNOFEPK != null)
		{
			return true;
		}
		string FBLHNGMBNDD = "<unbound>";
		bool flag = ((NBKOHMKKJII != null) ? DarKovDitherStencilMaskFeature.HKLJPGLJPKN(NBKOHMKKJII, out var JCBPLPAGNLE, out FBLHNGMBNDD) : DarKovDitherStencilMaskFeature.DMHGNMMOILF(out JCBPLPAGNLE));
		FJJALPDLCOL = NBKOHMKKJII;
		KLOKGMBNHJA = FBLHNGMBNDD;
		if (!flag || JCBPLPAGNLE == null || JCBPLPAGNLE.settings == null)
		{
			if (NBKOHMKKJII != null)
			{
				PBEDMONENHM("ActiveRendererDataChanged", "The active gameplay Camera RendererData does not contain the required DarKov Stencil RendererFeature.", NBKOHMKKJII, null, null, 0, "GameplayCameraBinding", FBLHNGMBNDD);
			}
			return false;
		}
		if (!CPIJIDEFPLP(JCBPLPAGNLE, out var FEIMEFLPJGM))
		{
			PBEDMONENHM("StencilLifecycleInvalid", FEIMEFLPJGM, NBKOHMKKJII, null, null, 0, "GameplayCameraBinding", FBLHNGMBNDD);
		}
		DarKovDitherStencilMaskFeature aJDFLNOFEPK = AJDFLNOFEPK;
		AJDFLNOFEPK = JCBPLPAGNLE;
		AJDFLNOFEPK.ICGIODECPKP(JEBLEONAPKG);
		if (aJDFLNOFEPK != null && aJDFLNOFEPK != JCBPLPAGNLE)
		{
			aJDFLNOFEPK.ICGIODECPKP(ECACABAAFDJ: false);
		}
		return true;
	}

	private void BPAPGCEIJII()
	{
		KDFEPHMPNOG.Clear();
		GIEKGMOLIKI.Clear();
		GAEHLOBOIFI.Clear();
		OHFIDGFDBFD.Clear();
		EIDFJJCMBGG.Clear();
		OINGCIDGFAA = false;
	}

	private void MKBODGMBIHC(Renderer PIKMELFJMGI, ANHELELLBGL DCNCKLOKFJM, bool DHLPDGCONAB, bool PKAEJFJKJCJ, bool JLKNDMDEKIP, string BGONMOFCPPO)
	{
		Material[] array = PIKMELFJMGI.sharedMaterials;
		if (array == null)
		{
			array = new Material[0];
		}
		bool[] array2 = new bool[array.Length];
		bool flag = false;
		Material material = null;
		if (DCNCKLOKFJM.OEBPLBMLMJL && !LCAPEIGEGJP(array, DCNCKLOKFJM.GKIOMJCPENE))
		{
			for (int i = 0; i < array.Length; i++)
			{
				Material material2 = ((DCNCKLOKFJM.GKIOMJCPENE != null && i < DCNCKLOKFJM.GKIOMJCPENE.Length) ? DCNCKLOKFJM.GKIOMJCPENE[i] : null);
				if (!(array[i] == material2) && !JKJMBDINFEA(PIKMELFJMGI, i, array[i], out var _))
				{
					array2[i] = true;
					flag = true;
					if (material == null)
					{
						material = array[i];
					}
				}
			}
		}
		if (PKAEJFJKJCJ & flag)
		{
			PBEDMONENHM("ExternalMaterialReplacement", "Renderer received an unowned sharedMaterials replacement; routing was refreshed from the event boundary.", null, PIKMELFJMGI, material, 0, BGONMOFCPPO);
		}
		Material[] array3 = new Material[array.Length];
		Material[] array4 = new Material[array.Length];
		KCAPCGOGJCL[] array5 = new KCAPCGOGJCL[array.Length];
		int num = ICHHNCIKBLE(DCNCKLOKFJM.FAAKCHKGPNI);
		for (int j = 0; j < array.Length; j++)
		{
			Material material3 = array[j];
			KCAPCGOGJCL kCAPCGOGJCL = null;
			if (JKJMBDINFEA(PIKMELFJMGI, j, material3, out var HBPIDIGCCAA2))
			{
				kCAPCGOGJCL = CCDLJBHMBBB(DCNCKLOKFJM, j, material3, HBPIDIGCCAA2.GIHKAGKCKEL);
			}
			else if (JLKNDMDEKIP && array2[j] && material3 != null)
			{
				kCAPCGOGJCL = OAECAFDCPCB(material3, BGONMOFCPPO);
			}
			if (kCAPCGOGJCL != null)
			{
				array3[j] = material3;
				array4[j] = material3;
				array5[j] = kCAPCGOGJCL;
				continue;
			}
			Material material4 = material3;
			if (DCNCKLOKFJM.OEBPLBMLMJL && DCNCKLOKFJM.GKIOMJCPENE != null && j < DCNCKLOKFJM.GKIOMJCPENE.Length && material3 == DCNCKLOKFJM.GKIOMJCPENE[j] && (DCNCKLOKFJM.FAAKCHKGPNI == null || j >= DCNCKLOKFJM.FAAKCHKGPNI.Length || DCNCKLOKFJM.FAAKCHKGPNI[j] == null) && DCNCKLOKFJM.FODIFFNCLCB != null && j < DCNCKLOKFJM.FODIFFNCLCB.Length)
			{
				material4 = DCNCKLOKFJM.FODIFFNCLCB[j];
			}
			array3[j] = material4;
			array4[j] = material4;
		}
		GJIBJMAJNOJ(DCNCKLOKFJM.FAAKCHKGPNI, array5);
		PDFIJOJCDML(array3, array5);
		BGOAAOEGGKC(DCNCKLOKFJM);
		LAGEBKJIBIE(DCNCKLOKFJM.FODIFFNCLCB, DCNCKLOKFJM.FAAKCHKGPNI);
		GBJDPJKDGED += ICHHNCIKBLE(array5) - num;
		GBJDPJKDGED = Mathf.Max(0, GBJDPJKDGED);
		DCNCKLOKFJM.FODIFFNCLCB = array3;
		DCNCKLOKFJM.FAAKCHKGPNI = array5;
		DCNCKLOKFJM.GKIOMJCPENE = null;
		DCNCKLOKFJM.OEBPLBMLMJL = false;
		if (!LCAPEIGEGJP(array, array4))
		{
			PIKMELFJMGI.sharedMaterials = array4;
		}
		GGKLHCKLPOD gGKLHCKLPOD = NNPCOMIHODD(array4, out var FINEODALCKN);
		OCAGAGGIKJH(DCNCKLOKFJM, gGKLHCKLPOD);
		if (gGKLHCKLPOD == GGKLHCKLPOD.Unsupported)
		{
			PBEDMONENHM("UnsupportedTargetMaterial", "Target renderer has a non-null Material without the DarKov Stencil contract.", null, PIKMELFJMGI, FINEODALCKN, 0, BGONMOFCPPO);
		}
		if (DHLPDGCONAB && gGKLHCKLPOD == GGKLHCKLPOD.Supported)
		{
			APBIBMBKNJG(PIKMELFJMGI, DCNCKLOKFJM, NOGCFAEHDAM: true);
		}
	}

	private void CDEEIHBFABG()
	{
		SceneManager.sceneUnloaded += JGADFJMJLAI;
		foreach (DHMODDMLLAL item in new List<DHMODDMLLAL>(CDEIGJBDPFD.Values))
		{
			MHAOODHENLN(item);
		}
	}

	public void DCHMNJMKJDB(Renderer PIKMELFJMGI, string BGONMOFCPPO = "MaterialChanged")
	{
		if (!(PIKMELFJMGI == null) && NEKKIPPOBPN.TryGetValue(PIKMELFJMGI, out var value))
		{
			MKBODGMBIHC(PIKMELFJMGI, value, DHLPDGCONAB: true, PKAEJFJKJCJ: true, JLKNDMDEKIP: true, BGONMOFCPPO);
		}
	}

	public void BLLBAIBPHLF(IList<Renderer> AJIMMKEHFMD, bool NKEEDMOOAKJ, float LFKGNILBGAH)
	{
		if (AJIMMKEHFMD != null)
		{
			for (int i = 0; i < AJIMMKEHFMD.Count; i++)
			{
				IFPAAEOAOLK(AJIMMKEHFMD.get_Item(i), NKEEDMOOAKJ, LFKGNILBGAH);
			}
		}
	}

	private void JIFNOJPLOIB(string BGONMOFCPPO)
	{
		if (OACHFEKENPG)
		{
			Debug.Log(NGKOBGCHOOM("ActiveToDisabled", "RequestedDispose", BGONMOFCPPO, "The DarKov module lifecycle requested Manager disposal."));
			BEJJBMEFMOO = "RequestedDispose";
			JEBLEONAPKG = false;
			GBLKNENPGPN();
			RenderPipelineManager.beginCameraRendering -= GIEFDPKGLHC;
			RenderPipelineManager.endCameraRendering -= HJGDDEDBMHO;
			BGENPIPOICB();
			PFBPNHFAJDH();
			AODOABNJAKD();
			NEKKIPPOBPN.Clear();
			BPAPGCEIJII();
			FOAFFJKGNNF.Clear();
			OBEPOIGFDGD.Clear();
			HEGMPELFKFA.Clear();
			NIPOEEFPPCF.Clear();
			KHIKBMEFNKK.Clear();
			IEENFJCJACG = 0;
			BNFHLHCGJIN = 0;
			NFOBLAPPEEK = 0;
			OJHJNLFGLEG = 0;
			GBJDPJKDGED = 0;
			PIKEFKEHBHG.GGMBBFPLMHH(0, null);
			OACHFEKENPG = false;
		}
	}

	public void OIPMLJDEFJG(IList<Renderer> AJIMMKEHFMD)
	{
		if (AJIMMKEHFMD != null)
		{
			for (int i = 0; i < AJIMMKEHFMD.Count; i++)
			{
				PMICDPKDGHP(AJIMMKEHFMD.get_Item(i));
			}
		}
	}

	private static MHCAFHGECAA PNHPMLLGLHE(Renderer PIKMELFJMGI, int LIIAEDJDEMG)
	{
		return new MHCAFHGECAA
		{
			FKCMEMJJHMN = PIKMELFJMGI.GetInstanceID(),
			DMNFLGOJGPC = LIIAEDJDEMG
		};
	}

	private void GCKHGFJMFMK(ANHELELLBGL DCNCKLOKFJM)
	{
		if (DCNCKLOKFJM.LFNCCFLOLDI)
		{
			LJBGCDMKHDJ(DCNCKLOKFJM.LDALDKMFECF);
		}
	}

	private static void IJBONOGOJKC(CMNIGFCOCKC NFOHEPHCHGM)
	{
		Material iEDCOHHHLFK = NFOHEPHCHGM.IEDCOHHHLFK;
		if (iEDCOHHHLFK == null)
		{
			return;
		}
		if (iEDCOHHHLFK.HasProperty("_StencilReadMask"))
		{
			iEDCOHHHLFK.SetFloat("_StencilReadMask", NFOHEPHCHGM.LIBICANJCFP);
		}
		if (iEDCOHHHLFK.HasProperty("_StencilWriteMask"))
		{
			iEDCOHHHLFK.SetFloat("_StencilWriteMask", NFOHEPHCHGM.FAGBFCHPAEH);
		}
		if (NFOHEPHCHGM.HPJHGCMDJAB == MBKHDEHEOKB.Character)
		{
			iEDCOHHHLFK.SetFloat("_WriteMask", NFOHEPHCHGM.BNKLICJONDH);
			if (NFOHEPHCHGM.KJEBPAONBBM != null)
			{
				iEDCOHHHLFK.SetFloat("_StencilComp", NFOHEPHCHGM.APDADPOBBNN);
				iEDCOHHHLFK.SetShaderPassEnabled("GFCharHairTransE", NFOHEPHCHGM.IPPEHGFLIEG);
			}
			if (NFOHEPHCHGM.KJEBPAONBBM == "eyelashuber")
			{
				iEDCOHHHLFK.SetFloat("_StencilRefC", NFOHEPHCHGM.JFCGMDBDCIN);
			}
		}
		if (NFOHEPHCHGM.HPJHGCMDJAB == MBKHDEHEOKB.Water || NFOHEPHCHGM.HPJHGCMDJAB == MBKHDEHEOKB.WaterHole)
		{
			iEDCOHHHLFK.SetFloat("_StencilRef", NFOHEPHCHGM.JPFHNFIOBOD);
		}
		if (NFOHEPHCHGM.HPJHGCMDJAB == MBKHDEHEOKB.Water)
		{
			iEDCOHHHLFK.SetFloat("_WaterStencilComp", NFOHEPHCHGM.AHEEOOJDAKB);
		}
	}

	public void IFPAAEOAOLK(Renderer PIKMELFJMGI, bool NKEEDMOOAKJ, float LFKGNILBGAH)
	{
		JNMCFNMJDOH(PIKMELFJMGI, NKEEDMOOAKJ);
		MAKDJKDKDAO(PIKMELFJMGI, LFKGNILBGAH);
	}

	private static bool MIIEAPBBEGB(Material GBHHJDCNCLH, string EFKLPICPEEE)
	{
		float num = GBHHJDCNCLH.GetFloat(EFKLPICPEEE);
		if (IGACIOIADHI(num) && num >= 200f)
		{
			return num <= 207f;
		}
		return false;
	}

	private void BGOAAOEGGKC(ANHELELLBGL DCNCKLOKFJM)
	{
		if (DCNCKLOKFJM.OEBPLBMLMJL)
		{
			IILFNAGFOBM(DCNCKLOKFJM.FODIFFNCLCB, DCNCKLOKFJM.FAAKCHKGPNI, DCNCKLOKFJM.IDOEOHHLGMI, DCNCKLOKFJM.GKIOMJCPENE);
			DCNCKLOKFJM.OEBPLBMLMJL = false;
			DCNCKLOKFJM.GKIOMJCPENE = null;
		}
	}

	private void FCKIMNLBJCJ()
	{
		DFKAMHPBBEL();
		NIPOEEFPPCF.Clear();
		foreach (KeyValuePair<Renderer, ANHELELLBGL> item in NEKKIPPOBPN)
		{
			NIPOEEFPPCF.Add(item.Key);
		}
		for (int i = 0; i < NIPOEEFPPCF.Count; i++)
		{
			Renderer renderer = NIPOEEFPPCF.get_Item(i);
			if (renderer != null && NEKKIPPOBPN.TryGetValue(renderer, out var value))
			{
				APBIBMBKNJG(renderer, value, NOGCFAEHDAM: false);
			}
		}
		NIPOEEFPPCF.Clear();
	}

	public static void JJBAKDIHLCM(Renderer PIKMELFJMGI, Material GBHHJDCNCLH)
	{
		LOFLGAOOICE(PIKMELFJMGI, 0, GBHHJDCNCLH, "DarKovWater");
	}

	private void GIEFDPKGLHC(ScriptableRenderContext LBAGFFMFJLC, Camera NBKOHMKKJII)
	{
		if (!OACHFEKENPG || !JEBLEONAPKG || !FHOBJPAGHLL(NBKOHMKKJII))
		{
			return;
		}
		CFAELEMFNFD(NBKOHMKKJII, AKPMKGEAIKH: true);
		ABLNOALCDKO();
		DFKAMHPBBEL();
		int nFOHGCDNEBN = (MDPMAENFBAJ = ++DHFHAMBAPBD);
		PIKEFKEHBHG.GGMBBFPLMHH(nFOHGCDNEBN, NBKOHMKKJII);
		AEPBCEIOEAI.FMGMCEJGNEJ(NBKOHMKKJII, PIKEFKEHBHG.BJDAOKGEDCI);
		PIKEFKEHBHG.MGOALGDICIH = 0;
		for (int i = 0; i < PIKEFKEHBHG.BJDAOKGEDCI.Length; i++)
		{
			if (PIKEFKEHBHG.BJDAOKGEDCI[i].AFFJPPPMDLD)
			{
				PIKEFKEHBHG.MGOALGDICIH++;
			}
		}
		DLJNIBHMAJN(FOAFFJKGNNF, 16);
		DLJNIBHMAJN(OBEPOIGFDGD, 32);
	}

	private GGKLHCKLPOD NNPCOMIHODD(Material[] BENLCAGKOJI, out Material FINEODALCKN)
	{
		FINEODALCKN = null;
		if (BENLCAGKOJI == null || BENLCAGKOJI.Length == 0)
		{
			return GGKLHCKLPOD.NonRenderableNow;
		}
		bool flag = false;
		foreach (Material material in BENLCAGKOJI)
		{
			if (!(material == null))
			{
				flag = true;
				if (!AIKCMONGKOG(material))
				{
					FINEODALCKN = material;
					return GGKLHCKLPOD.Unsupported;
				}
			}
		}
		if (!flag)
		{
			return GGKLHCKLPOD.NonRenderableNow;
		}
		return GGKLHCKLPOD.Supported;
	}

	private void HJGDDEDBMHO(ScriptableRenderContext LBAGFFMFJLC, Camera NBKOHMKKJII)
	{
		if (OACHFEKENPG && !(NBKOHMKKJII == null) && !(PIKEFKEHBHG.CHOEKEBCMEL != NBKOHMKKJII) && PIKEFKEHBHG.JCAJPCFPADE == MDPMAENFBAJ)
		{
			IFGEHGHHCLH = PIKEFKEHBHG.JCAJPCFPADE;
			bool flag = PIKEFKEHBHG.OFEOJMPAIJD == PIKEFKEHBHG.MGOALGDICIH && PIKEFKEHBHG.NEGPGOADMKK == PIKEFKEHBHG.DNOFCDJJNNC && PIKEFKEHBHG.OKOLOIIHKCN == PIKEFKEHBHG.KPBELBGBEAJ;
			if (PIKEFKEHBHG.OKBBINBAMIM & flag)
			{
				OCCKMHJFJCK = PIKEFKEHBHG.JCAJPCFPADE;
			}
			else if (PIKEFKEHBHG.NHMLOKOEJLE > 0)
			{
				PBEDMONENHM("MaskPassMissing", "Completed render sequence did not enqueue and submit the expected Circle/Overall mask work.", NBKOHMKKJII, null, null, 0, "CompletedRenderSequence");
			}
		}
	}

	public bool MFDOJCKKBOK(bool DOPNDNCHIAB, string BGONMOFCPPO)
	{
		if (!OACHFEKENPG)
		{
			return false;
		}
		if (JEBLEONAPKG == DOPNDNCHIAB)
		{
			return true;
		}
		if (!DOPNDNCHIAB)
		{
			Debug.Log(NGKOBGCHOOM("ActiveToDisabled", "RequestedGlobalDisable", BGONMOFCPPO, "A module teardown operation requested global Dither disable."));
			BEJJBMEFMOO = "RequestedGlobalDisable";
		}
		else
		{
			BEJJBMEFMOO = null;
		}
		JEBLEONAPKG = DOPNDNCHIAB;
		if (AJDFLNOFEPK != null)
		{
			AJDFLNOFEPK.ICGIODECPKP(DOPNDNCHIAB);
		}
		return true;
	}

	public void DFOBGJBLJAF(GameObject IIHMKDNGOAA)
	{
		if (IIHMKDNGOAA == null)
		{
			return;
		}
		CPPFGNGBBLE.Remove(IIHMKDNGOAA);
		List<Renderer> list = new List<Renderer>();
		foreach (Renderer key in OEIECAINEJF.Keys)
		{
			if (key == null || key.transform.IsChildOf(IIHMKDNGOAA.transform))
			{
				list.Add(key);
			}
		}
		foreach (Renderer item in list)
		{
			JJBAKDIHLCM(item, null);
			AKELCNMADKC(item);
		}
	}

	public void HGFPKJBCKMM(Renderer PIKMELFJMGI, object IMJEPJKHLDA, bool EJFIDFBKJKB, bool DHLPDGCONAB = false)
	{
		if (PIKMELFJMGI == null || IMJEPJKHLDA == null || !NEKKIPPOBPN.TryGetValue(PIKMELFJMGI, out var value))
		{
			return;
		}
		if (EJFIDFBKJKB && value.HHFBMKKDIPA == null)
		{
			value.HHFBMKKDIPA = new HashSet<object>();
		}
		bool num;
		if (!EJFIDFBKJKB)
		{
			if (value.HHFBMKKDIPA == null)
			{
				goto IL_006a;
			}
			num = value.HHFBMKKDIPA.Remove(IMJEPJKHLDA);
		}
		else
		{
			num = value.HHFBMKKDIPA.Add(IMJEPJKHLDA);
		}
		if (num)
		{
			KDFEPHMPNOG.Add(PIKMELFJMGI);
		}
		goto IL_006a;
		IL_006a:
		if (DHLPDGCONAB)
		{
			LABKPEMGKPP(PIKMELFJMGI, value);
		}
	}

	public static void IGENFLEPGAM(Renderer PIKMELFJMGI, int LIIAEDJDEMG, Material GBHHJDCNCLH)
	{
		if (!(PIKMELFJMGI == null) && !(GBHHJDCNCLH == null))
		{
			CDEIGJBDPFD.set_Item(PNHPMLLGLHE(PIKMELFJMGI, LIIAEDJDEMG), new DHMODDMLLAL
			{
				AOLFOMDJIEE = PIKMELFJMGI,
				DMNFLGOJGPC = LIIAEDJDEMG,
				IEDCOHHHLFK = GBHHJDCNCLH,
				GIHKAGKCKEL = "DarKovRoleMaterials",
				FHJGDOEPLKD = true
			});
		}
	}

	public void JNMCFNMJDOH(Renderer PIKMELFJMGI, bool DOPNDNCHIAB)
	{
		BPAOOJFLILB();
		if (PIKMELFJMGI == null || !NEKKIPPOBPN.TryGetValue(PIKMELFJMGI, out var value))
		{
			return;
		}
		if (value.FIPKAKEMOEG && value.JFFGLAKJEFM == DOPNDNCHIAB)
		{
			if (KDFEPHMPNOG.Contains(PIKMELFJMGI))
			{
				LABKPEMGKPP(PIKMELFJMGI, value);
			}
		}
		else
		{
			value.FIPKAKEMOEG = true;
			value.JFFGLAKJEFM = DOPNDNCHIAB;
			LABKPEMGKPP(PIKMELFJMGI, value, CEBICDFACMF: true);
		}
	}

	public void NIJKPDDCJOL(GameObject IIHMKDNGOAA)
	{
		if (OACHFEKENPG && !(IIHMKDNGOAA == null))
		{
			CPPFGNGBBLE.Add(IIHMKDNGOAA);
			Renderer[] componentsInChildren = IIHMKDNGOAA.GetComponentsInChildren<Renderer>(includeInactive: true);
			foreach (Renderer pIKMELFJMGI in componentsInChildren)
			{
				OHIOPCLJMEF(pIKMELFJMGI);
			}
		}
	}

	private static bool JKJMBDINFEA(Renderer PIKMELFJMGI, int LIIAEDJDEMG, Material GBHHJDCNCLH, out DHMODDMLLAL HBPIDIGCCAA)
	{
		HBPIDIGCCAA = null;
		if (PIKMELFJMGI == null || LIIAEDJDEMG < 0 || GBHHJDCNCLH == null)
		{
			return false;
		}
		if (CDEIGJBDPFD.TryGetValue(PNHPMLLGLHE(PIKMELFJMGI, LIIAEDJDEMG), out HBPIDIGCCAA) && HBPIDIGCCAA != null && !HBPIDIGCCAA.FHJGDOEPLKD && HBPIDIGCCAA.AOLFOMDJIEE == PIKMELFJMGI)
		{
			return HBPIDIGCCAA.IEDCOHHHLFK == GBHHJDCNCLH;
		}
		return false;
	}

	public void AMBIBGFPJIE(int HBEALIHDADG, string DKMPBDOFJNA)
	{
		if (OACHFEKENPG)
		{
			PBEDMONENHM("RequiredAreaInvalid", DKMPBDOFJNA, null, null, null, HBEALIHDADG, "AreaPublisher");
		}
	}

	private void LKEMIEPNJFN(CMNIGFCOCKC NFOHEPHCHGM)
	{
		if (NFOHEPHCHGM != null && --NFOHEPHCHGM.OFLKLEBNLLG <= 0)
		{
			KHMHGPEHJJK.Remove(NFOHEPHCHGM.IEDCOHHHLFK);
			if (NFOHEPHCHGM.GPGBMOMOGNJ)
			{
				OCJINOMEHAI.Remove(NFOHEPHCHGM.FOGGPDJOKBP);
				UnityEngine.Object.Destroy(NFOHEPHCHGM.IEDCOHHHLFK);
			}
			else
			{
				IJBONOGOJKC(NFOHEPHCHGM);
			}
		}
	}

	private Material DJHJIKBPCKG(Material KOPOILMECKG, DGHNMINMLAH GDOKHMHOCKH)
	{
		PEGFFLHMAFJ key = new PEGFFLHMAFJ
		{
			EIDJJIKGNDJ = KOPOILMECKG.GetInstanceID(),
			BFPDEPBEOAK = GDOKHMHOCKH
		};
		if (FLIKLAMIPBG.TryGetValue(key, out var value) && value.DOMEKLJOAAB == KOPOILMECKG && value.GGHMDOLMCIL != null)
		{
			value.CJFFAAECAPD++;
			return value.GGHMDOLMCIL;
		}
		Material material = new Material(KOPOILMECKG);
		material.name = string.Concat(new object[4] { KOPOILMECKG.name, " (DarKov Stencil ", GDOKHMHOCKH, ")" });
		material.hideFlags = HideFlags.HideAndDontSave;
		Material material2 = material;
		ENPJHGECKHN(material2, GDOKHMHOCKH);
		FLIKLAMIPBG.set_Item(key, new BLOGAPDFNKE
		{
			DOMEKLJOAAB = KOPOILMECKG,
			GGHMDOLMCIL = material2,
			CJFFAAECAPD = 1
		});
		return material2;
	}

	private KCAPCGOGJCL CCDLJBHMBBB(ANHELELLBGL DCNCKLOKFJM, int LIIAEDJDEMG, Material GBHHJDCNCLH, string AGFOOEIJDHF)
	{
		if (DCNCKLOKFJM.FAAKCHKGPNI != null && LIIAEDJDEMG < DCNCKLOKFJM.FAAKCHKGPNI.Length)
		{
			KCAPCGOGJCL kCAPCGOGJCL = DCNCKLOKFJM.FAAKCHKGPNI[LIIAEDJDEMG];
			if (kCAPCGOGJCL != null && kCAPCGOGJCL.IEDCOHHHLFK == GBHHJDCNCLH && kCAPCGOGJCL.GIHKAGKCKEL == AGFOOEIJDHF)
			{
				return kCAPCGOGJCL;
			}
		}
		return OAECAFDCPCB(GBHHJDCNCLH, AGFOOEIJDHF);
	}

	private bool JPPBKJKDALJ(int MOOIAKONNFG)
	{
		if (MOOIAKONNFG >= 0)
		{
			return (GKGKGOBCIGF.value & (1 << MOOIAKONNFG)) != 0;
		}
		return false;
	}
}
