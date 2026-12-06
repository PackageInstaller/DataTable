using System;
using System.Text;
using UnityEngine;

namespace GF.DarKov.Guide;

public sealed class DarKovGuideWatchdog : MonoBehaviour
{
	private const string IEHDLJJPKDP = "escapeKey";

	private const string OMNDAGGHEIN = "escapeTouch";

	private const string OBGDIOPMCLF = "escapeTap";

	private const string DCIGNEHJCEJ = "flowTimeout";

	private const string KBKANNHEJDB = "stepTimeout";

	private const string FNKFHHPAOIO = "none";

	private static DarKovGuideWatchdog HIBKCGELMJI;

	private static float CDHCNMDBFKE;

	private static int IIBIDIJEHDG;

	private LLIEDGEAIKA DAKGGOMMBMA;

	private readonly GPOEIGMBKID JGLCHGFPNHL = new GPOEIGMBKID();

	private readonly StringBuilder FIMGJFKPPOO = new StringBuilder(128);

	private bool OJECFOHMMHI;

	private float GGDLPLBEAJF;

	private int PPCEIHFIHFC;

	private float GFMDKJKPION;

	private float LDDKIIDAKIK;

	private NCMMDHBHMBD IIKCGCGEMGN;

	private int FJIKFMBLBNK;

	private float HJLEFJEPEAP;

	private float MMMNLJIGEFG;

	private int GKBHIFJNFDB;

	private bool DIFOEODPHJJ;

	private float PIGFCBOINAL;

	private string ICICNPEHIFB = "none";

	private MJJBIPHHPEK KMPHMMMOKCA;

	private int GDOJOJNDGOJ;

	private int IMPLBFJJKKG;

	private string HFBNCCLHIMA = "none";

	public static float LLKGHCBLHMM
	{
		get
		{
			if (HIBKCGELMJI != null && HIBKCGELMJI.MMMNLJIGEFG > 0f)
			{
				return HIBKCGELMJI.MMMNLJIGEFG;
			}
			return EDGNDLEJJDM(0f);
		}
		set
		{
			CDHCNMDBFKE = value;
			PNOEHCJBAKG();
		}
	}

	public static int IPKJGFNBGIA
	{
		get
		{
			if (HIBKCGELMJI != null && HIBKCGELMJI.GKBHIFJNFDB > 0)
			{
				return HIBKCGELMJI.GKBHIFJNFDB;
			}
			return JOIEMJFDEJH(EDGNDLEJJDM(0f));
		}
		set
		{
			IIBIDIJEHDG = value;
			PNOEHCJBAKG();
		}
	}

	public static bool LILPLCJDLOI
	{
		get
		{
			if (HIBKCGELMJI != null)
			{
				return HIBKCGELMJI.OJECFOHMMHI;
			}
			return false;
		}
	}

	public static bool HMBALHGACIJ
	{
		get
		{
			if (HIBKCGELMJI != null)
			{
				return HIBKCGELMJI.DIFOEODPHJJ;
			}
			return false;
		}
	}

	public static float MHLMCKPOEBN
	{
		get
		{
			if (!(HIBKCGELMJI != null))
			{
				return 0f;
			}
			return HIBKCGELMJI.GGDLPLBEAJF;
		}
	}

	public static int NMPFAJPNNNA
	{
		get
		{
			if (!(HIBKCGELMJI != null))
			{
				return 0;
			}
			return HIBKCGELMJI.PPCEIHFIHFC;
		}
	}

	public static float JODDAOOACPC
	{
		get
		{
			if (!(HIBKCGELMJI != null))
			{
				return 0f;
			}
			return HIBKCGELMJI.GFMDKJKPION;
		}
	}

	public static float MOFMAFOOBHN
	{
		get
		{
			if (!(HIBKCGELMJI != null))
			{
				return 0f;
			}
			return HIBKCGELMJI.LDDKIIDAKIK;
		}
	}

	public static NCMMDHBHMBD DEIMHCIFNON
	{
		get
		{
			if (HIBKCGELMJI == null)
			{
				return NCMMDHBHMBD.SkipStep;
			}
			return HIBKCGELMJI.IIKCGCGEMGN;
		}
	}

	public static int OAODNPPEAHE
	{
		get
		{
			if (!(HIBKCGELMJI != null))
			{
				return 0;
			}
			return HIBKCGELMJI.FJIKFMBLBNK;
		}
	}

	public static string BJMJDOENLFM
	{
		get
		{
			if (HIBKCGELMJI == null)
			{
				return "watchdog 未创建";
			}
			return HIBKCGELMJI.KBDOGMLBANG();
		}
	}

	public static void PMJNPJGJCDN(float FOMJOBCBAPN, NCMMDHBHMBD EKKHGACDHMG)
	{
		if (!(HIBKCGELMJI == null) && HIBKCGELMJI.OJECFOHMMHI)
		{
			HIBKCGELMJI.GFMDKJKPION = 0f;
			HIBKCGELMJI.LDDKIIDAKIK = FOMJOBCBAPN;
			HIBKCGELMJI.IIKCGCGEMGN = EKKHGACDHMG;
		}
	}

	private static DarKovGuideWatchdog NGHCOKBEAEJ()
	{
		if (HIBKCGELMJI != null)
		{
			return HIBKCGELMJI;
		}
		GameObject gameObject = new GameObject("DarKovGuideWatchdog");
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		HIBKCGELMJI = gameObject.AddComponent<DarKovGuideWatchdog>();
		return HIBKCGELMJI;
	}

	private bool PFJLHNPCMPF()
	{
		GFMDKJKPION = 0f;
		bool flag = false;
		try
		{
			flag = GPIJIHNFMFL.MEJENOIBGCN();
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} watchdog skip step failed: {1}", "[DarKovGuide]", arg));
		}
		if (!flag)
		{
			return false;
		}
		FJIKFMBLBNK++;
		return true;
	}

	private LLIEDGEAIKA ACOGKOLFNEC()
	{
		if (DAKGGOMMBMA != null)
		{
			return DAKGGOMMBMA;
		}
		return GPIJIHNFMFL.DKLPJMNLBPA;
	}

	public static void BKKIOOPFPOI(LLIEDGEAIKA DHINELOHBCG)
	{
		BKKIOOPFPOI(DHINELOHBCG, 0f);
	}

	private static float EDGNDLEJJDM(float GCPILMKDGIM)
	{
		if (CDHCNMDBFKE > 0f)
		{
			return CDHCNMDBFKE;
		}
		if (GCPILMKDGIM > 0f)
		{
			return GCPILMKDGIM;
		}
		return 60f;
	}

	public static void BLBFMJFKNFE()
	{
		CDHCNMDBFKE = 0f;
		IIBIDIJEHDG = 0;
		PNOEHCJBAKG();
	}

	private static bool CLJDFJKCFLK()
	{
		DarKovGuideCanvas darKovGuideCanvas = GPIJIHNFMFL.ANHADEMGJGE;
		if (darKovGuideCanvas != null)
		{
			return darKovGuideCanvas.NDCNPBCFODN;
		}
		return false;
	}

	private static float ODCIKIFMMEN()
	{
		float num = EBCJIPKAPGO.OIGNLOMJACA();
		if (num < 120f)
		{
			return 120f;
		}
		return num;
	}

	public static void PMJNPJGJCDN(float FOMJOBCBAPN)
	{
		PMJNPJGJCDN(FOMJOBCBAPN, NCMMDHBHMBD.SkipStep);
	}

	private static void PNOEHCJBAKG()
	{
		if (!(HIBKCGELMJI == null))
		{
			HIBKCGELMJI.MMMNLJIGEFG = EDGNDLEJJDM(HIBKCGELMJI.HJLEFJEPEAP);
			HIBKCGELMJI.GKBHIFJNFDB = JOIEMJFDEJH(HIBKCGELMJI.MMMNLJIGEFG);
		}
	}

	private void Update()
	{
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		if (GPIJIHNFMFL.PHOGFANKFOF)
		{
			IBGFNPCIFKD iBGFNPCIFKD = JGLCHGFPNHL.EHGMILFHLOA(unscaledDeltaTime, GJCCHKGJJJK());
			if (iBGFNPCIFKD != IBGFNPCIFKD.None)
			{
				JPKPLHHILCC(GIEMONGBBHA(iBGFNPCIFKD), MJJBIPHHPEK.Aborted);
				return;
			}
		}
		if (!OJECFOHMMHI)
		{
			return;
		}
		if (DIFOEODPHJJ)
		{
			PIGFCBOINAL -= unscaledDeltaTime;
			if (PIGFCBOINAL <= 0f)
			{
				PIGFCBOINAL = 1f;
				JPKPLHHILCC(ICICNPEHIFB, KMPHMMMOKCA);
			}
			return;
		}
		GGDLPLBEAJF += unscaledDeltaTime;
		PPCEIHFIHFC++;
		GFMDKJKPION += unscaledDeltaTime;
		if (GGDLPLBEAJF >= MMMNLJIGEFG || GKGKIJDCEOP())
		{
			JPKPLHHILCC("flowTimeout", MJJBIPHHPEK.Timeout);
		}
		else if (LDDKIIDAKIK > 0f && GFMDKJKPION >= LDDKIIDAKIK && (IIKCGCGEMGN != NCMMDHBHMBD.SkipStep || !PFJLHNPCMPF()))
		{
			JPKPLHHILCC("stepTimeout", MJJBIPHHPEK.Timeout);
		}
	}

	private bool BHEIDOFOJJL()
	{
		if (GPIJIHNFMFL.PKDGPAJBEAC)
		{
			return false;
		}
		LLIEDGEAIKA lLIEDGEAIKA = ACOGKOLFNEC();
		if (lLIEDGEAIKA != null && lLIEDGEAIKA.JABMCOHBCGC)
		{
			return false;
		}
		DarKovGuideCanvas darKovGuideCanvas = GPIJIHNFMFL.ANHADEMGJGE;
		if (!(darKovGuideCanvas == null))
		{
			return !darKovGuideCanvas.MBFHEPEDGGM;
		}
		return true;
	}

	private static int JOIEMJFDEJH(float GBCDHGCNHLD)
	{
		if (IIBIDIJEHDG > 0)
		{
			return IIBIDIJEHDG;
		}
		float num = GBCDHGCNHLD * ODCIKIFMMEN() * 2f;
		if (num >= 2.1474836E+09f)
		{
			return int.MaxValue;
		}
		return Mathf.CeilToInt(num);
	}

	private string KBDOGMLBANG()
	{
		FIMGJFKPPOO.Clear();
		FIMGJFKPPOO.Append("armed=").Append(OJECFOHMMHI);
		FIMGJFKPPOO.Append(" flowSec=").Append(GGDLPLBEAJF.ToString("F1"));
		FIMGJFKPPOO.Append(" flowFrame=").Append(PPCEIHFIHFC);
		FIMGJFKPPOO.Append(" stepSec=").Append(GFMDKJKPION.ToString("F1"));
		FIMGJFKPPOO.Append(" stepBudget=").Append(LDDKIIDAKIK.ToString("F1"));
		FIMGJFKPPOO.Append(" stepTimeout=").Append((IIKCGCGEMGN == NCMMDHBHMBD.SkipStep) ? "跳过本步" : "收场");
		FIMGJFKPPOO.Append(" stepSkip=").Append(FJIKFMBLBNK);
		FIMGJFKPPOO.Append(" fired=").Append(GDOJOJNDGOJ);
		FIMGJFKPPOO.Append(" last=").Append(HFBNCCLHIMA);
		FIMGJFKPPOO.Append(" unresolved=").Append(IMPLBFJJKKG);
		FIMGJFKPPOO.Append(" escape=").Append(JGLCHGFPNHL.CIBBNOEGKFJ);
		FIMGJFKPPOO.Append(" tap=").Append(JGLCHGFPNHL.IFBPONLCFLK);
		FIMGJFKPPOO.Append(" budgetSec=").Append(MMMNLJIGEFG.ToString("F1"));
		FIMGJFKPPOO.Append(" budgetFrame=").Append(GKBHIFJNFDB);
		return FIMGJFKPPOO.ToString();
	}

	private static string GIEMONGBBHA(IBGFNPCIFKD KAAFGNGLFGL)
	{
		return KAAFGNGLFGL switch
		{
			IBGFNPCIFKD.KeyCombo => "escapeKey", 
			IBGFNPCIFKD.MultiTouch => "escapeTouch", 
			IBGFNPCIFKD.RageTap => "escapeTap", 
			_ => "none", 
		};
	}

	public static void GCCMABMJBBD()
	{
		CDHCNMDBFKE = 0f;
		IIBIDIJEHDG = 0;
		if (!(HIBKCGELMJI == null))
		{
			GameObject obj = HIBKCGELMJI.gameObject;
			HIBKCGELMJI.OJECFOHMMHI = false;
			HIBKCGELMJI.DAKGGOMMBMA = null;
			HIBKCGELMJI.DIFOEODPHJJ = false;
			HIBKCGELMJI = null;
			UnityEngine.Object.Destroy(obj);
		}
	}

	private void KANKJGMMHCL()
	{
		try
		{
			GPIJIHNFMFL.KANKJGMMHCL();
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} watchdog hard clear failed: {1}", "[DarKovGuide]", arg));
		}
		LLIEDGEAIKA lLIEDGEAIKA = ACOGKOLFNEC();
		try
		{
			lLIEDGEAIKA?.CLGIGBJFFBF();
		}
		catch (Exception arg2)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} watchdog force release failed: {1}", "[DarKovGuide]", arg2));
		}
	}

	private float GJCCHKGJJJK()
	{
		if (!OJECFOHMMHI || GFMDKJKPION < 10f)
		{
			return 0f;
		}
		if (!GPIJIHNFMFL.PKDGPAJBEAC)
		{
			return 0f;
		}
		if (CLJDFJKCFLK() || LDDKIIDAKIK <= 0f)
		{
			return GFMDKJKPION;
		}
		return 0f;
	}

	public static void BKKIOOPFPOI(LLIEDGEAIKA DHINELOHBCG, float GCPILMKDGIM)
	{
		DarKovGuideWatchdog darKovGuideWatchdog = NGHCOKBEAEJ();
		if (!(darKovGuideWatchdog == null))
		{
			darKovGuideWatchdog.DAKGGOMMBMA = DHINELOHBCG;
			darKovGuideWatchdog.OJECFOHMMHI = true;
			darKovGuideWatchdog.GGDLPLBEAJF = 0f;
			darKovGuideWatchdog.PPCEIHFIHFC = 0;
			darKovGuideWatchdog.GFMDKJKPION = 0f;
			darKovGuideWatchdog.LDDKIIDAKIK = 0f;
			darKovGuideWatchdog.IIKCGCGEMGN = NCMMDHBHMBD.SkipStep;
			darKovGuideWatchdog.FJIKFMBLBNK = 0;
			darKovGuideWatchdog.DIFOEODPHJJ = false;
			darKovGuideWatchdog.PIGFCBOINAL = 0f;
			darKovGuideWatchdog.ICICNPEHIFB = "none";
			darKovGuideWatchdog.HJLEFJEPEAP = GCPILMKDGIM;
			darKovGuideWatchdog.MMMNLJIGEFG = EDGNDLEJJDM(GCPILMKDGIM);
			darKovGuideWatchdog.GKBHIFJNFDB = JOIEMJFDEJH(darKovGuideWatchdog.MMMNLJIGEFG);
			darKovGuideWatchdog.JGLCHGFPNHL.GGMBBFPLMHH();
		}
	}

	private bool GKGKIJDCEOP()
	{
		if (PPCEIHFIHFC < GKBHIFJNFDB)
		{
			return false;
		}
		GKBHIFJNFDB = JOIEMJFDEJH(MMMNLJIGEFG);
		return PPCEIHFIHFC >= GKBHIFJNFDB;
	}

	private bool JPKPLHHILCC(string LJGELPJMBIE, MJJBIPHHPEK MOCNOCHBIGD)
	{
		if (BHEIDOFOJJL())
		{
			OJECFOHMMHI = false;
			DAKGGOMMBMA = null;
			DIFOEODPHJJ = false;
			return true;
		}
		bool flag = !DIFOEODPHJJ;
		GDOJOJNDGOJ++;
		HFBNCCLHIMA = LJGELPJMBIE;
		try
		{
			GPIJIHNFMFL.CJGKDPGPFCD(MOCNOCHBIGD);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} watchdog notify host failed: {1}", "[DarKovGuide]", arg));
		}
		if (!BHEIDOFOJJL())
		{
			KANKJGMMHCL();
		}
		bool flag2 = BHEIDOFOJJL();
		if (flag)
		{
			ICGIBJMKKJL.JDBICMFCDPD(string.Format("{0} watchdog fired note={1} reason={2} clear={3}", "[DarKovGuide]", LJGELPJMBIE, MOCNOCHBIGD, flag2));
		}
		if (flag2)
		{
			if (!flag)
			{
				ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] watchdog fire resolved note=" + LJGELPJMBIE);
			}
			OJECFOHMMHI = false;
			DAKGGOMMBMA = null;
			DIFOEODPHJJ = false;
			return true;
		}
		if (flag)
		{
			IMPLBFJJKKG++;
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} watchdog fire unresolved note={1} reason={2}", "[DarKovGuide]", LJGELPJMBIE, MOCNOCHBIGD) + "(收场没清干净,保持武装并按间隔重试)");
		}
		OJECFOHMMHI = true;
		DIFOEODPHJJ = true;
		ICICNPEHIFB = LJGELPJMBIE;
		KMPHMMMOKCA = MOCNOCHBIGD;
		PIGFCBOINAL = 1f;
		return false;
	}

	public static void DANNJKEKLGK()
	{
		if (!(HIBKCGELMJI == null))
		{
			HIBKCGELMJI.OJECFOHMMHI = false;
			HIBKCGELMJI.DAKGGOMMBMA = null;
			HIBKCGELMJI.DIFOEODPHJJ = false;
			HIBKCGELMJI.JGLCHGFPNHL.GGMBBFPLMHH();
		}
	}
}
