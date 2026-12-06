using System.Runtime.CompilerServices;
using CommonFrameWork;

public class HKGPJAKNMDP : CLNLAJGKDDA
{
	[CompilerGenerated]
	private readonly uint GFMHJIJKMOC__BackingField;

	[CompilerGenerated]
	private readonly long GNBOCAIGEOA__BackingField;

	[CompilerGenerated]
	private HOOKCBGHHLC KEMFFKKGIDL__BackingField;

	[CompilerGenerated]
	private int DCLFGOACFPK__BackingField;

	[CompilerGenerated]
	private bool IJEHLHNPBDC__BackingField;

	[CompilerGenerated]
	private bool DPNIJEFBNJD__BackingField;

	[CompilerGenerated]
	private readonly JGLEJONPJJG GCIBALJECAF__BackingField;

	public uint IMMLAELBCLA
	{
		[CompilerGenerated]
		get
		{
			return GFMHJIJKMOC__BackingField;
		}
	}

	public long GFOOCHEGJGC
	{
		[CompilerGenerated]
		get
		{
			return GNBOCAIGEOA__BackingField;
		}
	}

	public int ECNCPPGFFAC => (int)OHJJNCNJCCN.MHPOBCKNJDL + GIHKAGKCKEL.NMBOGEPBMHF((int)IMMLAELBCLA);

	public HOOKCBGHHLC OHJJNCNJCCN
	{
		[CompilerGenerated]
		get
		{
			return KEMFFKKGIDL__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			KEMFFKKGIDL__BackingField = value;
		}
	}

	public int GJONFKHDAMJ
	{
		[CompilerGenerated]
		get
		{
			return DCLFGOACFPK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DCLFGOACFPK__BackingField = value;
		}
	}

	public bool IFLCLKNNEHP
	{
		[CompilerGenerated]
		get
		{
			return IJEHLHNPBDC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			IJEHLHNPBDC__BackingField = value;
		}
	}

	public bool KHGGNLAKBJL
	{
		[CompilerGenerated]
		get
		{
			return DPNIJEFBNJD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DPNIJEFBNJD__BackingField = value;
		}
	}

	public JGLEJONPJJG GIHKAGKCKEL
	{
		[CompilerGenerated]
		get
		{
			return GCIBALJECAF__BackingField;
		}
	}

	public bool BOADNEOAFEF()
	{
		return true;
	}

	public bool KHBLCDOGNLL()
	{
		return GJONFKHDAMJ > 0;
	}

	public bool BKCAPDHCHBC()
	{
		DKKCLPNLJGG dKKCLPNLJGG = OHJJNCNJCCN.HNAPKAEDFAG;
		if (dKKCLPNLJGG.PLOJGEPEHHL != 0)
		{
			return HNIJBMEOMAP.APHGJKGJLOM(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM, dKKCLPNLJGG, GIHKAGKCKEL, GIHKAGKCKEL, GIHKAGKCKEL);
		}
		return true;
	}

	public HKGPJAKNMDP(JGLEJONPJJG AGFOOEIJDHF, int JGMDHHKINJM)
	{
		GCIBALJECAF__BackingField = AGFOOEIJDHF;
		GNBOCAIGEOA__BackingField = AGFOOEIJDHF.GPNEDNDNELJ;
		GFMHJIJKMOC__BackingField = (uint)JGMDHHKINJM;
		OHJJNCNJCCN = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(IMMLAELBCLA);
		GJONFKHDAMJ = (int)OHJJNCNJCCN.JPEPGMMLEKA;
	}

	public bool DFIOIAHINGN()
	{
		GCBPHKHPKBE gCBPHKHPKBE = OHJJNCNJCCN.GEGFPOOFMCO;
		if (gCBPHKHPKBE == null)
		{
			return false;
		}
		return gCBPHKHPKBE.OMFMEJFDJAP == 5;
	}

	public HKGPJAKNMDP(int JGMDHHKINJM)
	{
		GFMHJIJKMOC__BackingField = (uint)JGMDHHKINJM;
		OHJJNCNJCCN = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(IMMLAELBCLA);
		GJONFKHDAMJ = (int)OHJJNCNJCCN.JPEPGMMLEKA;
	}

	public bool KHIONMHDIIL()
	{
		return true;
	}

	public bool NACCAODAPJO()
	{
		return KHGGNLAKBJL;
	}
}
