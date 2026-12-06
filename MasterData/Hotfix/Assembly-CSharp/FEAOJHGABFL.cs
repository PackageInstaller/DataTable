using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using GF2.Battle.Meta;
using GF2.Data;
using GF2.FixedMath;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;

public abstract class FEAOJHGABFL : KMCFPLPHIFL, GPKPHAINDJK, JGLEJONPJJG, BGGBEMIHBNH, KIFOODBPGCO, DAABHODALHG, NPPFGNCNFMM, APOACFOBHII
{
	private class BCPAAELJMEJ
	{
		public readonly List<uint> NANGBINHHBN = new List<uint>();
	}

	private class FOKGNLOBDPJ
	{
		public int GPFFDENANMB;

		public bool PKAHOCFDOML = true;

		public readonly Queue<BCPAAELJMEJ> JBPDIDKHCFN = new Queue<BCPAAELJMEJ>();
	}

	[DefaultMember("Item")]
	private class GBIGOCCEEEL : BJDMBPPFJHO
	{
		private Dictionary<DevelopProperty, int> CLOEEMKPGFH;

		private Dictionary<DevelopProperty, int> EFGGNBKLCPF;

		// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
		public int JOKJKBCBJAG(DevelopProperty JJHIEGJDPCP, bool GMBJCDEDILC = false)
		{
			int value2;
			if (GMBJCDEDILC)
			{
				if (EFGGNBKLCPF.TryGetValue(JJHIEGJDPCP, out var value))
				{
					return value;
				}
			}
			else if (CLOEEMKPGFH.TryGetValue(JJHIEGJDPCP, out value2))
			{
				return value2;
			}
			return 0;
		}

		public void HPBNKJPDKIC(DevelopProperty JJHIEGJDPCP, [Optional][DefaultParameterValue(false)] bool GMBJCDEDILC, int IMBDBDFDNLH)
		{
			if (GMBJCDEDILC)
			{
				EFGGNBKLCPF.set_Item(JJHIEGJDPCP, value);
			}
			else
			{
				CLOEEMKPGFH.set_Item(JJHIEGJDPCP, value);
			}
		}

		public GBIGOCCEEEL(int FAEEMNPAEKL, int NKMDFNMKHKF)
		{
			CLOEEMKPGFH = new Dictionary<DevelopProperty, int>(FAEEMNPAEKL);
			EFGGNBKLCPF = new Dictionary<DevelopProperty, int>(NKMDFNMKHKF);
		}
	}

	private Dictionary<int, FOKGNLOBDPJ> HOENGIMIIHA;

	private List<CLLPPPOHJCM> HMHNHAMBNCH;

	[CompilerGenerated]
	private long ILDDJHGFDPC__BackingField;

	[CompilerGenerated]
	private readonly int LPGEIJDKCPP__BackingField;

	[CompilerGenerated]
	private KKKHLGEPPEJ ACNKILDBAPB__BackingField;

	[CompilerGenerated]
	private PNPHCOMDJDL ODIJCCIKHIA__BackingField;

	[CompilerGenerated]
	private PJEKEGFHHOC PGAFHNIMCKN__BackingField;

	[CompilerGenerated]
	private uint EEJBGKLGFDM__BackingField;

	[CompilerGenerated]
	private uint CACCIDBPBPF__BackingField;

	[CompilerGenerated]
	private readonly DLKBPDOIACG NGJAMODJKHA__BackingField;

	[CompilerGenerated]
	private Vector3 CPPHBGHLJKK__BackingField;

	[CompilerGenerated]
	private readonly bool PNMKPFEKMHB__BackingField;

	[CompilerGenerated]
	private readonly BJEOFGHJCEK IOMFANJEAEG__BackingField;

	[CompilerGenerated]
	private int PFBCNPBLCOM__BackingField;

	public int[] ADOPBBLOAFE;

	public long GCLIKLFGELO;

	public HOOKCBGHHLC CBACDKGIAOL;

	public string FBMJKFNDLHH;

	public NLMFOLLAHIC FIFJBHHOPBL;

	[CompilerGenerated]
	private long LACMHJLBJEG__BackingField;

	[CompilerGenerated]
	private bool PADOGMCEDMG__BackingField;

	[CompilerGenerated]
	private readonly int EOCPNJJIOEJ__BackingField;

	[CompilerGenerated]
	private readonly int BGELOICLFGN__BackingField;

	[CompilerGenerated]
	private bool FNNGFOMADNM__BackingField = true;

	[CompilerGenerated]
	private int MIAPDEDEGBN__BackingField;

	[CompilerGenerated]
	private Dictionary<int, int> HKCMPDNKIKL__BackingField;

	[CompilerGenerated]
	private int IANEFGMKAPH__BackingField;

	[CompilerGenerated]
	private int JOHDDPNDPEN__BackingField;

	[CompilerGenerated]
	private Dictionary<int, int> FBLEFFKGHBA__BackingField = new Dictionary<int, int>();

	[CompilerGenerated]
	private Dictionary<int, int> PJCFILKBOIO__BackingField = new Dictionary<int, int>();

	[CompilerGenerated]
	private int EFKMHKJNFLB__BackingField;

	[CompilerGenerated]
	private Dictionary<int, int> KNEMKGNGPHP__BackingField;

	protected Dictionary<uint, List<uint>> FMHINKKGJGC = new Dictionary<uint, List<uint>>();

	public int NLDLNLFGKDK;

	private GBIGOCCEEEL CLOEEMKPGFH;

	protected PLGJGJFGKAP JOMKDNBPKPK;

	[CompilerGenerated]
	private NCNLJOAEJGK HBEBMNAMECG__BackingField;

	[CompilerGenerated]
	private StageSide KAIOMBCPCOL__BackingField;

	[CompilerGenerated]
	private uint OHIAFHGJDJA__BackingField;

	[CompilerGenerated]
	private readonly int BKNPMDJGFKL__BackingField;

	[CompilerGenerated]
	private readonly uint NPHFBHELMOF__BackingField;

	[CompilerGenerated]
	private bool ONBNLPPBDJG__BackingField;

	[CompilerGenerated]
	private GFBBPOKJGNF HPOEBAEOAJI__BackingField;

	[CompilerGenerated]
	private HashSet<uint> IKJLEDOBLBJ__BackingField = new HashSet<uint>();

	[CompilerGenerated]
	private string[] LCDKOKMPEEE__BackingField;

	private Dictionary<BIHDIDKEHCB, int> KAHBPCMJHEM;

	protected bool DNIFHEJHHHP;

	[CompilerGenerated]
	private bool OBEFEAIGDBM__BackingField;

	protected bool CJDCOAAJIHK = true;

	protected bool KBKGHHIPGOO = true;

	[CompilerGenerated]
	private readonly FJJJLNABNJB OMJNEDFADCH__BackingField = new FJJJLNABNJB();

	protected List<FPJOLKOMCBK> BJNELCKPIGI = new List<FPJOLKOMCBK>();

	protected Dictionary<JBIKOJNGKIP, HKGPJAKNMDP> EJLHDLCFCLD;

	protected Dictionary<MEMLGCCABGF, List<HKGPJAKNMDP>> EOHIHKGLJFK;

	protected List<HKGPJAKNMDP> NJLJKLLKIDN;

	protected Dictionary<int, FDPOJLAPBPB> EGFMEIHIBPK = new Dictionary<int, FDPOJLAPBPB>();

	protected Dictionary<int, FDPOJLAPBPB> LGDFGFPKJMF = new Dictionary<int, FDPOJLAPBPB>();

	protected List<FDPOJLAPBPB> GFHLOCANKDE = new List<FDPOJLAPBPB>();

	protected Dictionary<int, DLMHLIPNFLC> ADGIAAFMICO = new Dictionary<int, DLMHLIPNFLC>();

	protected Dictionary<int, ABGCCOOADNP> PGCOAJBJJKK = new Dictionary<int, ABGCCOOADNP>();

	protected CDELIKMFLAN EHDOOKOKCHG;

	private Dictionary<PFFAKNLBFMI, int> HCDCDKLLJEH;

	protected Dictionary<int, FCEDIHDEONO> CDOGLMPIOAO = new Dictionary<int, FCEDIHDEONO>();

	public IReadOnlyList<CLLPPPOHJCM> HHPOKPDNJJO => HMHNHAMBNCH;

	public uint NPIAONBEGOO => BGNGHDPGLFL;

	public Unique LHDLJFHBFHA => Unique.MEKONCAOKFG(GPNEDNDNELJ);

	public uint BMIIGAFHLBN => BHHDFGNPJGE.GPNEDNDNELJ;

	public long HILOBCDLKKF
	{
		[CompilerGenerated]
		get
		{
			return ILDDJHGFDPC__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			ILDDJHGFDPC__BackingField = value;
		}
	}

	public int PMNKNAAFMAO
	{
		[CompilerGenerated]
		get
		{
			return LPGEIJDKCPP__BackingField;
		}
	}

	public KKKHLGEPPEJ JJFJOECBHPM
	{
		[CompilerGenerated]
		get
		{
			return ACNKILDBAPB__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			ACNKILDBAPB__BackingField = value;
		}
	}

	public PNPHCOMDJDL MJKKDIJGFNA
	{
		[CompilerGenerated]
		get
		{
			return ODIJCCIKHIA__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			ODIJCCIKHIA__BackingField = value;
		}
	}

	public PJEKEGFHHOC ILAIDCFCGCI
	{
		[CompilerGenerated]
		get
		{
			return PGAFHNIMCKN__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			PGAFHNIMCKN__BackingField = value;
		}
	}

	public bool CMDCHMKIDID => GFBBPOKJGNF == GFBBPOKJGNF.kWithdraw;

	public bool OEDGKBKECOE => GFBBPOKJGNF == GFBBPOKJGNF.kIncubated;

	public virtual bool IIKLIGKJFEH
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public int KBFDJBKDJDN => MIEPEBJGECJ.LPONIGMCBGN;

	public uint PLELINGNBKM
	{
		[CompilerGenerated]
		get
		{
			return EEJBGKLGFDM__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			EEJBGKLGFDM__BackingField = value;
		}
	}

	public int GHAADHAHHKD
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool ELNGANCCGEM
	{
		get
		{
			if (!IIKLIGKJFEH)
			{
				return (JOMKDNBPKPK & PLGJGJFGKAP.CanNotSelectable) == 0;
			}
			return false;
		}
	}

	public bool AJFCAMKKJAB
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public uint HOEMCOPCBLP
	{
		[CompilerGenerated]
		get
		{
			return CACCIDBPBPF__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			CACCIDBPBPF__BackingField = value;
		}
	}

	public DLKBPDOIACG AGOJPOMBPDK
	{
		[CompilerGenerated]
		get
		{
			return NGJAMODJKHA__BackingField;
		}
	}

	public Vector3 NLNIOFKGBOH
	{
		[CompilerGenerated]
		get
		{
			return CPPHBGHLJKK__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			CPPHBGHLJKK__BackingField = value;
		}
	}

	public bool KHJNDMJFLDB
	{
		[CompilerGenerated]
		get
		{
			return PNMKPFEKMHB__BackingField;
		}
	}

	public BJEOFGHJCEK DBCOPLCNAEJ
	{
		[CompilerGenerated]
		get
		{
			return IOMFANJEAEG__BackingField;
		}
	}

	public int DJBBHPKCIFN
	{
		[CompilerGenerated]
		get
		{
			return PFBCNPBLCOM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PFBCNPBLCOM__BackingField = value;
		}
	}

	public IReadOnlyDictionary<int, FDPOJLAPBPB> NIBJPOFJBKA => EGFMEIHIBPK;

	public IReadOnlyList<FDPOJLAPBPB> DCOIIHMAHLO => GFHLOCANKDE;

	public IReadOnlyDictionary<int, FDPOJLAPBPB> FNKMLCDNOKA => LGDFGFPKJMF;

	public IReadOnlyDictionary<int, DLMHLIPNFLC> PEHDLKDHOLL => ADGIAAFMICO;

	public IReadOnlyDictionary<int, ABGCCOOADNP> IAMKCGMMDEM => PGCOAJBJJKK;

	public bool HDLNAJKJCCN => FIFJBHHOPBL != null;

	public new long MCGAGLHLLPG
	{
		[CompilerGenerated]
		get
		{
			return LACMHJLBJEG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LACMHJLBJEG__BackingField = value;
		}
	}

	public bool OPBFJDLPIAP
	{
		[CompilerGenerated]
		get
		{
			return PADOGMCEDMG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PADOGMCEDMG__BackingField = value;
		}
	}

	public bool HHFGJJLBDGD => NLCEOGLCJCH == FEEBKCEFLHH.eDynamicTrap;

	public int APGNMNKLLGL
	{
		[CompilerGenerated]
		get
		{
			return EOCPNJJIOEJ__BackingField;
		}
	}

	public int GEHDGIPELJC
	{
		[CompilerGenerated]
		get
		{
			return BGELOICLFGN__BackingField;
		}
	}

	public bool JAPMGIGGKDP
	{
		[CompilerGenerated]
		get
		{
			return FNNGFOMADNM__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			FNNGFOMADNM__BackingField = value;
		}
	}

	public int KGBBPAOIJAE
	{
		[CompilerGenerated]
		get
		{
			return MIAPDEDEGBN__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			MIAPDEDEGBN__BackingField = value;
		}
	}

	public Dictionary<int, int> EFHGFDGGNNI
	{
		[CompilerGenerated]
		get
		{
			return HKCMPDNKIKL__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			HKCMPDNKIKL__BackingField = value;
		}
	}

	public int COBJHKGCLJC
	{
		[CompilerGenerated]
		get
		{
			return IANEFGMKAPH__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			IANEFGMKAPH__BackingField = value;
		}
	}

	public int LEGJNCLMJMN
	{
		[CompilerGenerated]
		get
		{
			return JOHDDPNDPEN__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			JOHDDPNDPEN__BackingField = value;
		}
	}

	public Dictionary<int, int> NLNJPIGHAAA
	{
		[CompilerGenerated]
		get
		{
			return FBLEFFKGHBA__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			FBLEFFKGHBA__BackingField = value;
		}
	}

	public Dictionary<int, int> HEJLFIJPLMM
	{
		[CompilerGenerated]
		get
		{
			return PJCFILKBOIO__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			PJCFILKBOIO__BackingField = value;
		}
	}

	public int PGFHGNNBODG
	{
		[CompilerGenerated]
		get
		{
			return EFKMHKJNFLB__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			EFKMHKJNFLB__BackingField = value;
		}
	}

	public Dictionary<int, int> PLGGJBHHPDD
	{
		[CompilerGenerated]
		get
		{
			return KNEMKGNGPHP__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			KNEMKGNGPHP__BackingField = value;
		}
	}

	public virtual Vector3 NKANNPFMAFO => AEMIODFJKKJ.BMPKMJAHGJB;

	public NCNLJOAEJGK HCPKAHOHHNO
	{
		[CompilerGenerated]
		get
		{
			return HBEBMNAMECG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HBEBMNAMECG__BackingField = value;
		}
	}

	public StageSide GKIBOEFGHHH
	{
		[CompilerGenerated]
		get
		{
			return KAIOMBCPCOL__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			KAIOMBCPCOL__BackingField = value;
		}
	}

	public uint AENAHKGIEBP
	{
		[CompilerGenerated]
		get
		{
			return OHIAFHGJDJA__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			OHIAFHGJDJA__BackingField = value;
		}
	}

	public int CBLHHMLLKCE
	{
		[CompilerGenerated]
		get
		{
			return BKNPMDJGFKL__BackingField;
		}
	}

	public uint BGNGHDPGLFL
	{
		[CompilerGenerated]
		get
		{
			return NPHFBHELMOF__BackingField;
		}
	}

	public bool ABNKINHJJGO
	{
		[CompilerGenerated]
		get
		{
			return ONBNLPPBDJG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ONBNLPPBDJG__BackingField = value;
		}
	}

	public GFBBPOKJGNF GFBBPOKJGNF
	{
		[CompilerGenerated]
		get
		{
			return HPOEBAEOAJI__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			HPOEBAEOAJI__BackingField = value;
		}
	}

	public HashSet<uint> LEDPODFLKAM
	{
		[CompilerGenerated]
		get
		{
			return IKJLEDOBLBJ__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			IKJLEDOBLBJ__BackingField = value;
		}
	}

	public string[] MDMCEONNHGG
	{
		[CompilerGenerated]
		get
		{
			return LCDKOKMPEEE__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			LCDKOKMPEEE__BackingField = value;
		}
	}

	public virtual BJDMBPPFJHO MDOEPDEILIN => CLOEEMKPGFH;

	public PLGJGJFGKAP BFNMHCFDELN => JOMKDNBPKPK;

	public int FNLEFMLEHNK => MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.Hp, false);

	public int BOLNHJPCGLC => MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.MaxHp, false);

	public int LBGONFHHELL => MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.Ap, false);

	public int NCNPMJOGNDD => MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.MaxAp, false);

	public int BDILEKECPDO => MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.WillValue, false);

	public int IHJPDFHFHHD => MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.MaxWillValue, false);

	public int KFEFKPKMNBF => MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.Potential, false);

	public int ANALHNPJFKJ => MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.MaxPotential, false);

	public int GDINNFLFIBD => MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.ShieldHp, false);

	public Dictionary<BIHDIDKEHCB, int> LGLBKLAMBEL => KAHBPCMJHEM;

	public int OEOOIJHDHDH
	{
		get
		{
			if (KAHBPCMJHEM.TryGetValue(BIHDIDKEHCB.Virtual, out var value))
			{
				return value;
			}
			return 0;
		}
	}

	public int OAMEGLFEDJK => MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.MaxShieldHp, false);

	public virtual bool CIPDHFAMGLP
	{
		get
		{
			if (!DNIFHEJHHHP)
			{
				return FNLEFMLEHNK <= 0;
			}
			return LADOMFNPHAO;
		}
	}

	public virtual bool LADOMFNPHAO
	{
		[CompilerGenerated]
		get
		{
			return OBEFEAIGDBM__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			OBEFEAIGDBM__BackingField = value;
		}
	}

	public bool KJIDOKAILCC => LADOMFNPHAO;

	public virtual bool OHAAPMNAEPF
	{
		get
		{
			if (KBKGHHIPGOO && CJDCOAAJIHK)
			{
				return ABNKINHJJGO;
			}
			return false;
		}
	}

	protected virtual FJJJLNABNJB MIEPEBJGECJ
	{
		[CompilerGenerated]
		get
		{
			return OMJNEDFADCH__BackingField;
		}
	}

	public OFACCDDOCOO BOJNNPENBGF => MIEPEBJGECJ;

	public IReadOnlyList<FPJOLKOMCBK> DIKIAIPKKEG => BJNELCKPIGI;

	public IReadOnlyDictionary<JBIKOJNGKIP, HKGPJAKNMDP> DBIMOKCMKLN => EJLHDLCFCLD;

	public IReadOnlyDictionary<MEMLGCCABGF, List<HKGPJAKNMDP>> FKNECFABDCI => EOHIHKGLJFK;

	public Vector3 KEDKDBNFCJF => NLNIOFKGBOH;

	public IReadOnlyDictionary<int, FCEDIHDEONO> IOEMFHBGHPE => CDOGLMPIOAO;

	public bool OCHJKPFNNCA => GCHCFOFNLBB(PLGJGJFGKAP.FreezeAndDisableWeakenState);

	private static Vector3 AKFEKPCPOMA(Vector3 FMDDONDECMJ)
	{
		return new Vector3(Random.Range(0f - FMDDONDECMJ.x, FMDDONDECMJ.x), Random.Range(0f - FMDDONDECMJ.y, FMDDONDECMJ.y), Random.Range(0f - FMDDONDECMJ.z, FMDDONDECMJ.z));
	}

	public override void DPFICIBAILK(AEMIODFJKKJ FPGEFLMBLHH)
	{
		base.DPFICIBAILK(FPGEFLMBLHH);
		if (AEMIODFJKKJ != null)
		{
			AEMIODFJKKJ.KEDKDBNFCJF = KEDKDBNFCJF;
		}
	}

	public bool CPLCKJOMBBD(int CCMEMIGMLGK, out FBPPKEPFKDD MODMLADBFEI)
	{
		MODMLADBFEI = default;
		return false;
	}

	public virtual FPJOLKOMCBK LLKMDLBHLIO(int JDIOPLGDMBD, bool KAKPFENDALO, ulong JJPPFNBGMGB, int APPCEEFJMKK)
	{
		FPJOLKOMCBK fPJOLKOMCBK = JLDFADONOKJ(JDIOPLGDMBD);
		if (fPJOLKOMCBK == null)
		{
			Debug.LogWarning($"ID = {new Unique(GPNEDNDNELJ).ToString()} 的单位移除Buff时发现身上不存在此Buff BuffId = {JDIOPLGDMBD}");
			return null;
		}
		fPJOLKOMCBK.BGEOHDGJPOC();
		GNMCKDGMCIP(JDIOPLGDMBD);
		EAHOCDHNLBO(fPJOLKOMCBK);
		if (fPJOLKOMCBK.KGHCBLOMOJM.IGODHGLMPKI != 0 && fPJOLKOMCBK.KGHCBLOMOJM.NPFNJKCPDML != 0)
		{
			PDNFCHDDDBL(JDIOPLGDMBD);
		}
		JFIMGKPEILH(JDIOPLGDMBD, NJHOOKGFIDN: false, KCICHNHNIBB: false);
		HJCHJBOHMNK(JDIOPLGDMBD, NJHOOKGFIDN: false);
		JPNPDDGCPIG(fPJOLKOMCBK, NJHOOKGFIDN: false);
		if (!MFOJJCADFLK.FNGCCMMKDEK(fPJOLKOMCBK.KGHCBLOMOJM.LFNDENNDFLP))
		{
			Singleton<OGNDAJIEOHA>.Instance.NCIIIHOMKHO.NHOCDCDGGPI(fPJOLKOMCBK.MCECGOJNAPA, this);
		}
		return fPJOLKOMCBK;
	}

	public virtual FPJOLKOMCBK MGENFCLAJHM(int JDIOPLGDMBD, long FDNLLFPJDHD, bool DILFBAIEBJG, int OELLPPEOGOG, int EKBAKPPKAOJ, int CBOEPEGJOCH, bool CPLOMACILOK)
	{
		FPJOLKOMCBK fPJOLKOMCBK = JLDFADONOKJ(JDIOPLGDMBD);
		if (fPJOLKOMCBK != null && !fPJOLKOMCBK.LADOMFNPHAO)
		{
			Debug.LogWarning($"ID = {new Unique(GPNEDNDNELJ).ToString()} 的单位新增Buff时发现身上已经存在此Buff BuffId = {fPJOLKOMCBK.MCECGOJNAPA} BuffTier = {fPJOLKOMCBK.NGPABPFGPOL} LifeTime = {fPJOLKOMCBK.ECPHDCOPOIK}");
		}
		if (DILFBAIEBJG)
		{
			AMOLJFDNBBA aMOLJFDNBBA = LKPKEOCIFAI.CICLFFFIHLA(JDIOPLGDMBD);
			if (aMOLJFDNBBA != null && aMOLJFDNBBA.AOJLKMGGJCD)
			{
				GEFHAHGCLFL content = new GEFHAHGCLFL(Vector3.zero);
				Singleton<MessageSystemEx>.Instance.SendMessage(101035u, GPNEDNDNELJ, content);
			}
			return null;
		}
		if (fPJOLKOMCBK == null)
		{
			fPJOLKOMCBK = new FPJOLKOMCBK();
			BJNELCKPIGI.Add(fPJOLKOMCBK);
		}
		fPJOLKOMCBK.LPGHBBNLIFA(JDIOPLGDMBD, FDNLLFPJDHD, NLCEOGLCJCH, OELLPPEOGOG, EKBAKPPKAOJ, CBOEPEGJOCH);
		bool flag = FKMFKJHEBJL.GDHAEMKFFLI(JDIOPLGDMBD, this);
		LOCNNPCMKON(JDIOPLGDMBD, (!CPLOMACILOK) ? DMCBMMMKJEJ.eTriggerBirth : DMCBMMMKJEJ.eTriggerTransfer, NICNIFOGCGH: false, !flag);
		EAHOCDHNLBO(fPJOLKOMCBK);
		if (fPJOLKOMCBK != null && fPJOLKOMCBK.KGHCBLOMOJM.IGODHGLMPKI != 0 && fPJOLKOMCBK.KGHCBLOMOJM.NPFNJKCPDML != 0)
		{
			GKAKGENMOGH(fPJOLKOMCBK.KGHCBLOMOJM.IGODHGLMPKI, (PIMILFHPNJI)fPJOLKOMCBK.KGHCBLOMOJM.NPFNJKCPDML, fPJOLKOMCBK.KGHCBLOMOJM.BNLAIFAMHOE.DABFGEAIMIC(), JDIOPLGDMBD, fPJOLKOMCBK.OLGAMPAGFCE, KCICHNHNIBB: false);
		}
		JFIMGKPEILH(JDIOPLGDMBD, NJHOOKGFIDN: true, KCICHNHNIBB: false);
		HJCHJBOHMNK(JDIOPLGDMBD, NJHOOKGFIDN: true);
		JPNPDDGCPIG(fPJOLKOMCBK, NJHOOKGFIDN: true);
		if (!MFOJJCADFLK.FNGCCMMKDEK(fPJOLKOMCBK.KGHCBLOMOJM.LFNDENNDFLP))
		{
			Singleton<OGNDAJIEOHA>.Instance.NCIIIHOMKHO.ADHIOFHCBHE(fPJOLKOMCBK.MCECGOJNAPA, this, fPJOLKOMCBK.KGHCBLOMOJM.LFNDENNDFLP);
		}
		return fPJOLKOMCBK;
	}

	public int PCDAKFAEODG()
	{
		if (OCHJKPFNNCA)
		{
			return LEGJNCLMJMN;
		}
		return KGBBPAOIJAE;
	}

	public HKGPJAKNMDP PMLGOPCMMLM(JBIKOJNGKIP BDGFOHHAONG, bool EPFPBNPACOM = false)
	{
		if ((LEDPODFLKAM != null) & EPFPBNPACOM)
		{
			foreach (uint item in LEDPODFLKAM)
			{
				HKGPJAKNMDP hKGPJAKNMDP = KOOOJJNOIMJ(item);
				if (hKGPJAKNMDP != null && CNCNIMPHOAM.BLHHOAFKNPB(hKGPJAKNMDP.OHJJNCNJCCN.LCHEENAAGGA) == BDGFOHHAONG)
				{
					return hKGPJAKNMDP;
				}
			}
		}
		if (!EJLHDLCFCLD.TryGetValue(BDGFOHHAONG, out var value))
		{
			return null;
		}
		return value;
	}

	public void AFPKHJEHCPI(uint DEEJEJPAMFE)
	{
		NCNLJOAEJGK nCNLJOAEJGK = NLFNBAOCONH.EFNOKNLJFLE(DEEJEJPAMFE);
		AEMIODFJKKJ.BMPKMJAHGJB = nCNLJOAEJGK.DNDDFBCEICN;
		BEPDNMEENHG(nCNLJOAEJGK);
		DIFFLAMCCHH(nCNLJOAEJGK);
	}

	public bool LGFBNBECLIA(out int MGGLMBMIOLE)
	{
		MGGLMBMIOLE = 0;
		return false;
	}

	public List<HKGPJAKNMDP> LNPJEDHBGEN(ulong LCHEENAAGGA)
	{
		List<HKGPJAKNMDP> list = new List<HKGPJAKNMDP>();
		foreach (HKGPJAKNMDP item in NJLJKLLKIDN)
		{
			if ((item.OHJJNCNJCCN.OBMPCABEPHF & LCHEENAAGGA) != 0L)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public void PJCMGJEDONN(StageSide ECPLMNIMDGH)
	{
		HPMLIOLJFFH = ECPLMNIMDGH;
		PEIMNEINELE.DBKDFKOEEIF.SendMessage(101121u, GPNEDNDNELJ, ECPLMNIMDGH);
	}

	public void KJJPACNHDDO(NDFEHLFMKEE NCKJEFLCKJB, bool JMIBAFKJDJF)
	{
		foreach (CLLPPPOHJCM item in HMHNHAMBNCH)
		{
			if ((item.NDFEHLFMKEE & NCKJEFLCKJB) != NCKJEFLCKJB)
			{
				item.BJEFENMMFLC(JMIBAFKJDJF);
			}
		}
	}

	protected void LHKEGDELKKL(FPJOLKOMCBK OCHPJOOGPJG, DMCBMMMKJEJ GOIBFDHNHKB)
	{
		DLEPKNKCBHG(OCHPJOOGPJG, GOIBFDHNHKB, OIJLMOBCFBF: true);
	}

	public int NMKOJKMNMNJ(uint GBHMDOAKKAI, long FGNENDIPBHM, int LGHOLDFCLEN, int GCDJLFDKKLN)
	{
		int GCIKAONGPHG = 0;
		for (int i = 0; i < BJNELCKPIGI.Count; i++)
		{
			FPJOLKOMCBK fPJOLKOMCBK = BJNELCKPIGI.get_Item(i);
			NBIJMFMOKDC dataById = LKPKEOCIFAI.EHCEKFPMFGO.GetDataById(GBHMDOAKKAI);
			if (!fPJOLKOMCBK.LADOMFNPHAO && dataById.MFDKMONHEBG.Contains((uint)fPJOLKOMCBK.MCECGOJNAPA))
			{
				if (IBLOOECNCAF(fPJOLKOMCBK.OLGAMPAGFCE, FGNENDIPBHM, LGHOLDFCLEN))
				{
					GCIKAONGPHG++;
				}
				else
				{
					LLPGHEMBAEA(fPJOLKOMCBK, FGNENDIPBHM, GCDJLFDKKLN, ref GCIKAONGPHG);
				}
			}
		}
		return GCIKAONGPHG;
	}

	public bool INBCFDPJHFF(int DBCHCFJJJJO, out JBLGOBPAHFH FOKABPCGHLP)
	{
		for (int i = 0; i < BJNELCKPIGI.Count; i++)
		{
			FPJOLKOMCBK fPJOLKOMCBK = BJNELCKPIGI.get_Item(i);
			if (fPJOLKOMCBK.MCECGOJNAPA == DBCHCFJJJJO)
			{
				GEDOJPFMCMG gEDOJPFMCMG = PEIMNEINELE.DKOAFMOOAJI.FCEHIPINJJN(fPJOLKOMCBK.OLGAMPAGFCE);
				bool lFGIOBNFCJH = gEDOJPFMCMG != null && gEDOJPFMCMG.NLCEOGLCJCH == FEEBKCEFLHH.eSummoned;
				FOKABPCGHLP = new JBLGOBPAHFH
				{
					NGPABPFGPOL = fPJOLKOMCBK.NGPABPFGPOL,
					LADOMFNPHAO = fPJOLKOMCBK.LADOMFNPHAO,
					LFGIOBNFCJH = lFGIOBNFCJH,
					GFOOCHEGJGC = fPJOLKOMCBK.OLGAMPAGFCE
				};
				return true;
			}
		}
		FOKABPCGHLP = default;
		return false;
	}

	public int IPPGDILDPGC()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool DJNOJFALOCO()
	{
		for (int i = 0; i < BJNELCKPIGI.Count; i++)
		{
			if (BJNELCKPIGI.get_Item(i).DJNOJFALOCO())
			{
				return true;
			}
		}
		return false;
	}

	public int NEIPNDLJPIC(int JBCELGIHLDJ)
	{
		if (OCHJKPFNNCA)
		{
			foreach (KeyValuePair<int, int> item in HEJLFIJPLMM)
			{
				if (((1 << item.Key) & JBCELGIHLDJ) != 0)
				{
					return item.Value;
				}
			}
		}
		foreach (KeyValuePair<int, int> item2 in EFHGFDGGNNI)
		{
			if (((1 << item2.Key) & JBCELGIHLDJ) != 0)
			{
				return item2.Value;
			}
		}
		return 1;
	}

	public bool CFLKMMAIIJG()
	{
		return (JOMKDNBPKPK & PLGJGJFGKAP.CoveredState) != 0;
	}

	public bool GEIOAFJDADI(int DONIJOKCEHD, out JBLGOBPAHFH FOKABPCGHLP)
	{
		foreach (FPJOLKOMCBK item in BJNELCKPIGI)
		{
			if (!item.LADOMFNPHAO && item.OOFNHKBPKHK.EFGJAIHBMAI == DONIJOKCEHD)
			{
				FOKABPCGHLP = new JBLGOBPAHFH
				{
					NGPABPFGPOL = item.NGPABPFGPOL,
					LADOMFNPHAO = item.LADOMFNPHAO,
					GFOOCHEGJGC = item.OLGAMPAGFCE,
					LFGIOBNFCJH = (item.DCPBMJELJPH == FEEBKCEFLHH.eSummoned)
				};
				return true;
			}
		}
		FOKABPCGHLP = default;
		return false;
	}

	private void GNMCKDGMCIP(int JDIOPLGDMBD)
	{
		FPJOLKOMCBK fPJOLKOMCBK = JLDFADONOKJ(JDIOPLGDMBD);
		if (fPJOLKOMCBK == null || !fPJOLKOMCBK.LADOMFNPHAO)
		{
			return;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(55u, GPNEDNDNELJ, fPJOLKOMCBK);
		if (FMHINKKGJGC.TryGetValue((uint)JDIOPLGDMBD, out var value))
		{
			foreach (uint item in value)
			{
				Singleton<INILNBIPACN>.Instance.DFKJBHBOCMC(GPNEDNDNELJ, item);
			}
		}
		bool flag = FKMFKJHEBJL.GDHAEMKFFLI(JDIOPLGDMBD, this);
		LOCNNPCMKON(JDIOPLGDMBD, DMCBMMMKJEJ.eTriggerDie, NICNIFOGCGH: false, !flag);
	}

	public virtual void DBCBHGDCMNN(PLGJGJFGKAP PAPJDGEPNMB, PLGJGJFGKAP MMOOFMKFLBC)
	{
		JOMKDNBPKPK = MMOOFMKFLBC;
		MIEPEBJGECJ.DNNMGNFMNJB = (MMOOFMKFLBC & PLGJGJFGKAP.RealInvisible) == 0;
		if ((PAPJDGEPNMB & PLGJGJFGKAP.FreezeAndDisableWeakenState) != 0)
		{
			PEIMNEINELE.DBKDFKOEEIF.SendMessage(733u, GPNEDNDNELJ);
		}
	}

	public void LOPHEHLPEEF(uint CMIJCFHPPEM, bool NJHOOKGFIDN)
	{
		if (CMIJCFHPPEM != 0)
		{
			if (NJHOOKGFIDN)
			{
				LEDPODFLKAM.Add(CMIJCFHPPEM);
			}
			else
			{
				LEDPODFLKAM.Remove(CMIJCFHPPEM);
			}
		}
	}

	public bool HHGEONDADCH(out int NBLBGOJDHKI, out int HIDMHKCBMGC, out fix64 GCFBKPMDKJA)
	{
		NBLBGOJDHKI = 0;
		HIDMHKCBMGC = 0;
		GCFBKPMDKJA = default;
		return false;
	}

	public int ECLCBMNPGBC()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool BEHMICGNGBH(int JDIOPLGDMBD, long BPOHPIOMAGP, DMCBMMMKJEJ PLKBGOFFBHJ, bool NICNIFOGCGH = false, bool FJLFIANPFOD = true)
	{
		if (CPBHCKIFHKK)
		{
			return false;
		}
		FPJOLKOMCBK fPJOLKOMCBK = JLDFADONOKJ(JDIOPLGDMBD);
		bool flag = false;
		int index = 0;
		AMOLJFDNBBA aMOLJFDNBBA = null;
		EAEGOBPPEJE eAEGOBPPEJE = null;
		bool flag2 = false;
		if (fPJOLKOMCBK != null)
		{
			flag2 = GPNEDNDNELJ == BPOHPIOMAGP || BPOHPIOMAGP == 0;
			aMOLJFDNBBA = fPJOLKOMCBK.KGHCBLOMOJM;
			eAEGOBPPEJE = fPJOLKOMCBK.OOFNHKBPKHK;
			bool flag3 = false;
			switch (PLKBGOFFBHJ)
			{
			case DMCBMMMKJEJ.eTriggerBirth:
				if ((aMOLJFDNBBA.BJINAFHMLNO & 1) != 0)
				{
					flag3 = true;
				}
				if (NICNIFOGCGH)
				{
					break;
				}
				foreach (HKGPJAKNMDP item in OCJLCBGAEFH())
				{
					if ((item.OHJJNCNJCCN.CJKKIJMKKHP == 20 || item.OHJJNCNJCCN.CJKKIJMKKHP == 30 || item.OHJJNCNJCCN.CJKKIJMKKHP == 40) && KEGKMFKDOFH.IFJABGMAMOB(item.OHJJNCNJCCN.AMEGPEIIJCD, JDIOPLGDMBD))
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(707u, GPNEDNDNELJ, item.OHJJNCNJCCN);
					}
				}
				break;
			case DMCBMMMKJEJ.eTriggerDie:
				if ((aMOLJFDNBBA.BJINAFHMLNO & 2) != 0)
				{
					flag3 = true;
				}
				break;
			case DMCBMMMKJEJ.eTriggerOverlay:
				if ((aMOLJFDNBBA.BJINAFHMLNO & 8) != 0 && fPJOLKOMCBK.NGPABPFGPOL < eAEGOBPPEJE.CIHOAIMEOJO)
				{
					flag3 = true;
				}
				break;
			case DMCBMMMKJEJ.eTriggerResult:
				if ((aMOLJFDNBBA.BJINAFHMLNO & 4) != 0)
				{
					flag3 = true;
				}
				if (NICNIFOGCGH)
				{
					break;
				}
				foreach (HKGPJAKNMDP item2 in OCJLCBGAEFH())
				{
					if ((item2.OHJJNCNJCCN.CJKKIJMKKHP == 20 || item2.OHJJNCNJCCN.CJKKIJMKKHP == 30 || item2.OHJJNCNJCCN.CJKKIJMKKHP == 40) && item2.OHJJNCNJCCN.AMEGPEIIJCD.Length == 0 && KEGKMFKDOFH.IFJABGMAMOB(item2.OHJJNCNJCCN.EFBHPJFJBMC, JDIOPLGDMBD))
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(707u, GPNEDNDNELJ, item2.OHJJNCNJCCN);
					}
				}
				break;
			case DMCBMMMKJEJ.eTriggerTransfer:
				if ((aMOLJFDNBBA.BJINAFHMLNO & 0x10) != 0)
				{
					flag3 = true;
				}
				break;
			}
			if (flag3 && aMOLJFDNBBA.BJINAFHMLNO != 0 && !Singleton<OGNDAJIEOHA>.Instance.GNIMGCPOOOO)
			{
				PEIMNEINELE.DBKDFKOEEIF.SendMessage(45u, GPNEDNDNELJ, fPJOLKOMCBK);
			}
		}
		else
		{
			if (BPOHPIOMAGP == 0L)
			{
				return false;
			}
			aMOLJFDNBBA = LKPKEOCIFAI.CICLFFFIHLA(JDIOPLGDMBD);
			eAEGOBPPEJE = LKPKEOCIFAI.IIJJLHEJDJG.GetDataById(JDIOPLGDMBD);
		}
		if (!FJLFIANPFOD)
		{
			return false;
		}
		List<AMOLJFDNBBA.MAOGKMCLGNL> cKDDHNBDPGN = aMOLJFDNBBA.CKDDHNBDPGN;
		DMCBMMMKJEJ dMCBMMMKJEJ = DMCBMMMKJEJ.eNone;
		for (int i = 0; i < cKDDHNBDPGN.Count; i++)
		{
			dMCBMMMKJEJ = (DMCBMMMKJEJ)cKDDHNBDPGN.get_Item(i).BKPBFAHEHOI;
			if (((PLKBGOFFBHJ == dMCBMMMKJEJ) & flag2) || dMCBMMMKJEJ == DMCBMMMKJEJ.eTriggerForce)
			{
				flag = true;
				index = i;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		AMOLJFDNBBA.MAOGKMCLGNL mAOGKMCLGNL = cKDDHNBDPGN.get_Item(index);
		if (aMOLJFDNBBA.PBAIEIKGDNL && AEMIODFJKKJ is JEMOHMDKCNI { CIENNEBFEHB: { IOFEFLCDKNN: 102 } })
		{
			return false;
		}
		bool result = false;
		bool? FKPMDGPONAE = null;
		bool flag4 = Singleton<OGNDAJIEOHA>.Instance.JJBEPKGGLCI == JEDDCELOEPH.JEEDBIGHHOM.Auto && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.OPGJCNLGGEB.OOMBBOOCGKH == BBBBFBEABIE.TPS;
		foreach (AMOLJFDNBBA.EPPNNPLCEAH item3 in mAOGKMCLGNL.GCIKAEAEKGE)
		{
			if (item3 != null && ((!LADOMFNPHAO && !(fPJOLKOMCBK?.LADOMFNPHAO ?? (dMCBMMMKJEJ != DMCBMMMKJEJ.eTriggerForce))) || PLKBGOFFBHJ == DMCBMMMKJEJ.eTriggerDie) && (item3.IJNCFLMAJLB == 1 || (!NICNIFOGCGH && (!flag4 || item3.IIMKDAIPGMM))) && !HBLDDMIDFBN(fPJOLKOMCBK, dMCBMMMKJEJ, item3, ref FKPMDGPONAE))
			{
				KFKJJLCNHFL(eAEGOBPPEJE.BJHIGAPDGBP, fPJOLKOMCBK.OLGAMPAGFCE, aMOLJFDNBBA, item3, NICNIFOGCGH, flag4, null);
				result = true;
			}
		}
		return result;
	}

	private bool IBLOOECNCAF(long OOODLKDDBIG, long FGNENDIPBHM, int LGHOLDFCLEN)
	{
		return KBFKFKPGNME.IBLOOECNCAF(OOODLKDDBIG, FGNENDIPBHM, LGHOLDFCLEN);
	}

	public bool GBBEGEEJPOA(int DBCHCFJJJJO)
	{
		FPJOLKOMCBK fPJOLKOMCBK = JLDFADONOKJ(DBCHCFJJJJO);
		if (fPJOLKOMCBK != null && !fPJOLKOMCBK.LADOMFNPHAO)
		{
			return true;
		}
		return false;
	}

	public IReadOnlyList<HKGPJAKNMDP> OCJLCBGAEFH()
	{
		return NJLJKLLKIDN;
	}

	protected void HJCHJBOHMNK(int JDIOPLGDMBD, bool NJHOOKGFIDN)
	{
		EAEGOBPPEJE dataById = LKPKEOCIFAI.IIJJLHEJDJG.GetDataById(JDIOPLGDMBD, ignoreEmpty: true);
		if (dataById == null || dataById.FBIHLBAPAJK.Count <= 0)
		{
			return;
		}
		foreach (uint item in dataById.FBIHLBAPAJK)
		{
			LOPHEHLPEEF(item, NJHOOKGFIDN);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(720u, null);
	}

	protected void HEAPENGJPAN()
	{
		HOENGIMIIHA?.Clear();
	}

	public void FDAAEHDEEDP(int KDLOGDNAJHF, bool OCGLOAHAJDP)
	{
		HKGPJAKNMDP hKGPJAKNMDP = KOOOJJNOIMJ((uint)KDLOGDNAJHF);
		if (hKGPJAKNMDP == null)
		{
			Debug.LogWarning($"ID = {new Unique(GPNEDNDNELJ).ToString()} 的单位设置技能禁用状态时发现身上不存在此技能 SkillID = {(uint)KDLOGDNAJHF}");
		}
		else
		{
			hKGPJAKNMDP.IFLCLKNNEHP = OCGLOAHAJDP;
		}
	}

	public void AFKFLNAHFON(bool DCNCKLOKFJM)
	{
		KBKGHHIPGOO = DCNCKLOKFJM;
	}

	public virtual void JFIMGKPEILH(int JDIOPLGDMBD, bool NJHOOKGFIDN, bool KCICHNHNIBB)
	{
	}

	public void FBJEEIIIOHC(int DBCHCFJJJJO)
	{
		if (!PGCOAJBJJKK.Remove(DBCHCFJJJJO))
		{
			Debug.LogError($"ID = {new Unique(GPNEDNDNELJ).ToString()} 的单位移除技能导染消耗修改器时找不到对应的修改器 buffID = {DBCHCFJJJJO}");
		}
	}

	public void CKOIIDKOMCM(BIHDIDKEHCB BHEFEOACDDB, int MMOOFMKFLBC, int LNMBPJHDCHD)
	{
		KAHBPCMJHEM.set_Item(BHEFEOACDDB, MMOOFMKFLBC);
	}

	public virtual void PKCKOPFDILN()
	{
		PEIMNEINELE.DBKDFKOEEIF.SendMessage(682u, this);
	}

	public bool LOCNNPCMKON(int JDIOPLGDMBD, long BPOHPIOMAGP, DMCBMMMKJEJ PLKBGOFFBHJ, bool NICNIFOGCGH = false, bool FJLFIANPFOD = true)
	{
		if (LKPKEOCIFAI.CICLFFFIHLA(JDIOPLGDMBD).APBCHFHPGBD == 2 && AEMIODFJKKJ is BOJFGPGNBNC bOJFGPGNBNC)
		{
			if (PLKBGOFFBHJ == DMCBMMMKJEJ.eTriggerDie)
			{
				bOJFGPGNBNC.HGFIJFACHKA(NMBFAHLNFFF: false);
			}
			else
			{
				bOJFGPGNBNC.HGFIJFACHKA(NMBFAHLNFFF: true);
			}
		}
		return BEHMICGNGBH(JDIOPLGDMBD, BPOHPIOMAGP, PLKBGOFFBHJ, NICNIFOGCGH, FJLFIANPFOD);
	}

	internal static bool OHBKMKCBINN(int JDIOPLGDMBD)
	{
		return LKPKEOCIFAI.CICLFFFIHLA(JDIOPLGDMBD)?.NGJNOHONNKD ?? false;
	}

	public int LDDNGKMFEPF()
	{
		uint? num = CEFCNKCHDGL();
		if (!num.HasValue)
		{
			return 0;
		}
		return (int)num.Value;
	}

	public virtual void FDCHEKJPFDJ(HDMOGEFCEMI MJCKAFAFJCH)
	{
		if (MJCKAFAFJCH.FLCMLPBODFC != null)
		{
			EKEGLAHPHGB(MJCKAFAFJCH.FLCMLPBODFC.JHMIBOOBGDB, MJCKAFAFJCH.FLCMLPBODFC.FCNOILMJIOH, MJCKAFAFJCH.FLCMLPBODFC.OOKJGCHPGAP, BIAMBAMOOMC: true);
		}
		if (MJCKAFAFJCH.DCLAJKEOCMC != null)
		{
			NLNIOFKGBOH = MJCKAFAFJCH.DCLAJKEOCMC.BBIDCLOJABF();
			if (AEMIODFJKKJ != null)
			{
				AEMIODFJKKJ.KEDKDBNFCJF = KEDKDBNFCJF;
			}
		}
		KGBBPAOIJAE = MJCKAFAFJCH.PEMGFIPJFAB;
		JOMKDNBPKPK = (PLGJGJFGKAP)MJCKAFAFJCH.PLGJGJFGKAP;
		MIEPEBJGECJ.DNNMGNFMNJB = (JOMKDNBPKPK & PLGJGJFGKAP.RealInvisible) == 0;
		CJDCOAAJIHK = MJCKAFAFJCH.OHAAPMNAEPF;
		DJBBHPKCIFN = MJCKAFAFJCH.DIBDDOCPDFF;
		foreach (KeyValuePair<int, BOHCIPGCJKD> item in MJCKAFAFJCH.LAIAPLIFKDN)
		{
			FAEEIAKKKHH(item.Key, item.Value);
		}
		foreach (KeyValuePair<int, AABLHDBJCPN> item2 in MJCKAFAFJCH.PLAHLFJCFLH)
		{
			ILBIDKLNMHA(item2.Key, item2.Value);
		}
		foreach (KeyValuePair<int, NDBMJHEGDCP> item3 in MJCKAFAFJCH.DMNOIIOKILB)
		{
			JDHCCBBELIP(item3.Key, item3.Value);
		}
		foreach (KeyValuePair<int, PNOEMGPHEAN> item4 in MJCKAFAFJCH.EKKFOBFIFMC)
		{
			HEMNKFBGNJH(item4.Key, item4.Value);
		}
		foreach (HHKOGPHCAEF item5 in MJCKAFAFJCH.DIKIAIPKKEG)
		{
			FPJOLKOMCBK fPJOLKOMCBK = new FPJOLKOMCBK();
			fPJOLKOMCBK.LPGHBBNLIFA(item5.MCECGOJNAPA, item5.OLGAMPAGFCE, NLCEOGLCJCH, item5.ECPHDCOPOIK, item5.NGPABPFGPOL, item5.PGFHGNNBODG);
			BJNELCKPIGI.Add(fPJOLKOMCBK);
		}
		foreach (KHPMIAGOOLF item6 in MJCKAFAFJCH.LNNJLAEBBNP)
		{
			HKGPJAKNMDP hKGPJAKNMDP = KOOOJJNOIMJ((uint)item6.GPAOPDMHHFH);
			if (hKGPJAKNMDP == null)
			{
				Debug.LogError($"ID = {new Unique(GPNEDNDNELJ).ToString()} 的单位恢复技能CD时发现身上不存在此技能 SkillID = {(uint)item6.GPAOPDMHHFH}");
				continue;
			}
			hKGPJAKNMDP.GJONFKHDAMJ = item6.EFIHLEPGFCE;
			hKGPJAKNMDP.IFLCLKNNEHP = item6.IFLCLKNNEHP;
			hKGPJAKNMDP.KHGGNLAKBJL = item6.KHGGNLAKBJL;
		}
		foreach (KeyValuePair<int, int> item7 in MJCKAFAFJCH.LHEKHBBMGKE)
		{
			NOECNLBLGEE((PFFAKNLBFMI)item7.Key, item7.Value);
		}
		for (int i = 0; i < MJCKAFAFJCH.LBLEOIOAMGM.Count; i++)
		{
			PLGGJBHHPDD.set_Item(i, MJCKAFAFJCH.LBLEOIOAMGM[i]);
		}
		for (int j = 0; j < MJCKAFAFJCH.KFIIIANDLNC.Count; j++)
		{
			EFHGFDGGNNI.set_Item(j, MJCKAFAFJCH.KFIIIANDLNC[j]);
		}
		for (int k = 0; k < MJCKAFAFJCH.NLNJPIGHAAA.Count; k++)
		{
			NLNJPIGHAAA.set_Item(k, MJCKAFAFJCH.NLNJPIGHAAA[k]);
		}
		for (int l = 0; l < MJCKAFAFJCH.HIPIGHDDDIE.Count; l++)
		{
			HEJLFIJPLMM.set_Item(l, MJCKAFAFJCH.HIPIGHDDDIE[l]);
		}
		LEGJNCLMJMN = MJCKAFAFJCH.LEGJNCLMJMN;
		COBJHKGCLJC = MJCKAFAFJCH.COBJHKGCLJC;
		foreach (KeyValuePair<int, int> item8 in MJCKAFAFJCH.OKCICFGCHML)
		{
			NLDLNLFGKDK |= item8.Value;
		}
		KEMBECKOJKE(MJCKAFAFJCH.MHEDDFIOEOM);
		AFKFLNAHFON(MJCKAFAFJCH.AEICEFFJCMP);
	}

	public virtual void EKEGLAHPHGB(int ABCJGHDNICE, bool DBNBOMGBNGH, bool KBJPKJDLBHE, bool BIAMBAMOOMC)
	{
		PEIMNEINELE.DBKDFKOEEIF.SendMessage(101197u, (int)GPNEDNDNELJ, DBNBOMGBNGH | KBJPKJDLBHE);
		if (!CIPDHFAMGLP && ABCJGHDNICE == 1)
		{
			PEIMNEINELE.DBKDFKOEEIF.SendMessage(301011u, (int)GPNEDNDNELJ, HPMLIOLJFFH);
		}
		if (!BIAMBAMOOMC)
		{
			CJNHBNIKHAO cJNHBNIKHAO;
			if (DBNBOMGBNGH | KBJPKJDLBHE)
			{
				string pMJNOBKECCA = ((AENAHKGIEBP > 1) ? LKPKEOCIFAI.CJBBBNEDPJE.OMCKGNBLMHK : LKPKEOCIFAI.CJBBBNEDPJE.OGIFHCJGHCI);
				cJNHBNIKHAO = Singleton<INILNBIPACN>.Instance.IDOCLMMMDFD(pMJNOBKECCA, new HBLOAPNMMHD(GPNEDNDNELJ, KJJGJOKJEMG.eRole), GPNEDNDNELJ);
			}
			else
			{
				string pMJNOBKECCA2 = ((AENAHKGIEBP > 1) ? LKPKEOCIFAI.CJBBBNEDPJE.NHOFMPCFCCL : LKPKEOCIFAI.CJBBBNEDPJE.BGPINODFHGG);
				cJNHBNIKHAO = Singleton<INILNBIPACN>.Instance.IDOCLMMMDFD(pMJNOBKECCA2, new HBLOAPNMMHD(GPNEDNDNELJ, KJJGJOKJEMG.eRole), GPNEDNDNELJ);
			}
			cJNHBNIKHAO.MBCNPHKFDPN(CDOJPCMCFID.eBindTransNoRotate, PIMILFHPNJI.ChestNode);
			cJNHBNIKHAO.PADJHECFOCO();
		}
	}

	public bool OPBBPIPDIIJ(int LIIAEDJDEMG, out int LOKMLJIFKIO)
	{
		LOKMLJIFKIO = 0;
		if (ADOPBBLOAFE == null || LIIAEDJDEMG < 0 || LIIAEDJDEMG >= ADOPBBLOAFE.Length)
		{
			return false;
		}
		LOKMLJIFKIO = ADOPBBLOAFE[LIIAEDJDEMG];
		return true;
	}

	public virtual void GJIKMNDMPHC(OFIPFCGNFJP CBJNHMPKKCN)
	{
		int eMJOODNJKCA = BDILEKECPDO;
		MGAFHOLJMJN(DevelopProperty.WillValue, CBJNHMPKKCN.PNLGLJCACPE, CBJNHMPKKCN.JCCIOMCKNOH);
		DGOMPFDLPNC content = new DGOMPFDLPNC(CBJNHMPKKCN.PNBKGDBELLH.DNKINNAGKKE, CBJNHMPKKCN.PNBKGDBELLH.DNKINNAGKKE > 0, eMJOODNJKCA, CBJNHMPKKCN.PNBKGDBELLH.FCNOILMJIOH, Vector3.zero);
		Singleton<MessageSystemEx>.Instance.SendMessage(101035u, GPNEDNDNELJ, content);
	}

	public List<HKGPJAKNMDP> PGKOIBGBNNC(MEMLGCCABGF PAPJDGEPNMB)
	{
		if (EOHIHKGLJFK.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return value;
		}
		return null;
	}

	private bool HNNPCGGHIAE(FPJOLKOMCBK OCHPJOOGPJG, DMCBMMMKJEJ GOIBFDHNHKB, out AMOLJFDNBBA OHOBGIGFMNL, out List<AMOLJFDNBBA.EPPNNPLCEAH> MFNJJJENIBH)
	{
		MFNJJJENIBH = null;
		OHOBGIGFMNL = OCHPJOOGPJG.KGHCBLOMOJM;
		if (OHOBGIGFMNL == null || !OHOBGIGFMNL.NGJNOHONNKD)
		{
			return false;
		}
		if (OHOBGIGFMNL.EMHBDFIPBAJ == 0 || OHOBGIGFMNL.EMHBDFIPBAJ > int.MaxValue || !EBGGKNEMAEF(OHOBGIGFMNL.LCBMFDMNCOF) || !EBGGKNEMAEF(OHOBGIGFMNL.INDCMAKFGGI))
		{
			Debug.LogError($"无效的 Buff 叠层特效配置: buffId={OCHPJOOGPJG.MCECGOJNAPA}, performId={OHOBGIGFMNL.BJHIGAPDGBP}");
			return false;
		}
		List<AMOLJFDNBBA.MAOGKMCLGNL> cKDDHNBDPGN = OHOBGIGFMNL.CKDDHNBDPGN;
		if (cKDDHNBDPGN != null)
		{
			foreach (AMOLJFDNBBA.MAOGKMCLGNL item in cKDDHNBDPGN)
			{
				if (item != null)
				{
					DMCBMMMKJEJ bKPBFAHEHOI = (DMCBMMMKJEJ)item.BKPBFAHEHOI;
					if (bKPBFAHEHOI == DMCBMMMKJEJ.eTriggerForce)
					{
						break;
					}
					if (bKPBFAHEHOI == GOIBFDHNHKB)
					{
						MFNJJJENIBH = item.GCIKAEAEKGE;
						break;
					}
				}
			}
		}
		int num = 0;
		if (MFNJJJENIBH != null)
		{
			foreach (AMOLJFDNBBA.EPPNNPLCEAH item2 in MFNJJJENIBH)
			{
				if (item2 == null || (item2.IJNCFLMAJLB != 0 && item2.IJNCFLMAJLB != 1))
				{
					Debug.LogError($"buff 叠层特效的loop配置不合理: buffId={OCHPJOOGPJG.MCECGOJNAPA}");
					return false;
				}
				if (item2.IJNCFLMAJLB == 1)
				{
					if (!DEJGFNDKPFF(item2))
					{
						Debug.LogError($"buff 叠层特效的常驻模板配置不合理 (需要路径, group=0 and follow=1/2): buffId={OCHPJOOGPJG.MCECGOJNAPA}");
						return false;
					}
					num++;
				}
			}
		}
		if (num == 0)
		{
			Debug.LogError($"没有buff叠层特效的常驻模板: buffId={OCHPJOOGPJG.MCECGOJNAPA}, timing={GOIBFDHNHKB}");
			return false;
		}
		return true;
	}

	public void EEABDLONLCC(List<int> EJPEBFLLLEB)
	{
		EJPEBFLLLEB.Clear();
		for (int i = 0; i < BJNELCKPIGI.Count; i++)
		{
			EJPEBFLLLEB.Add(BJNELCKPIGI.get_Item(i).MCECGOJNAPA);
		}
	}

	public uint PJLOJHOFNOE()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void DPKCKJPOADD(int FEEFMPNHIOM, int JJDBINEHHEK)
	{
		PLGGJBHHPDD.set_Item(FEEFMPNHIOM, JJDBINEHHEK);
	}

	public bool MPBEKOMNPNF(int NNMDCBMDMAA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool LOCNNPCMKON(int JDIOPLGDMBD, DMCBMMMKJEJ PLKBGOFFBHJ, bool NICNIFOGCGH = false, bool FJLFIANPFOD = true)
	{
		return LOCNNPCMKON(JDIOPLGDMBD, 0L, PLKBGOFFBHJ, NICNIFOGCGH, FJLFIANPFOD);
	}

	public int FLBDOIJNAMG()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool MPLBFNGELEB(uint CPGODOAFLFF, int JFDBEBMJNEE, out int IMBDBDFDNLH)
	{
		IMBDBDFDNLH = 0;
		return false;
	}

	private void JMGCGAOMHFP(FPJOLKOMCBK OCHPJOOGPJG, FOKGNLOBDPJ DCNCKLOKFJM, AMOLJFDNBBA OHOBGIGFMNL, List<AMOLJFDNBBA.EPPNNPLCEAH> MFNJJJENIBH)
	{
		CGONIFLDBCB value = new CGONIFLDBCB
		{
			BMPKMJAHGJB = AKFEKPCPOMA(OHOBGIGFMNL.LCBMFDMNCOF),
			MBBACMGANGM = Quaternion.Euler(AKFEKPCPOMA(OHOBGIGFMNL.INDCMAKFGGI))
		};
		BCPAAELJMEJ bCPAAELJMEJ = new BCPAAELJMEJ();
		bool pIGPDECKPFD = Singleton<OGNDAJIEOHA>.Instance.JJBEPKGGLCI == JEDDCELOEPH.JEEDBIGHHOM.Auto && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.OPGJCNLGGEB.OOMBBOOCGKH == BBBBFBEABIE.TPS;
		foreach (AMOLJFDNBBA.EPPNNPLCEAH item in MFNJJJENIBH)
		{
			if (item.IJNCFLMAJLB == 1)
			{
				BIFHDKAAFEB bIFHDKAAFEB = KFKJJLCNHFL(OCHPJOOGPJG.OOFNHKBPKHK.BJHIGAPDGBP, OCHPJOOGPJG.OLGAMPAGFCE, OCHPJOOGPJG.KGHCBLOMOJM, item, NICNIFOGCGH: false, pIGPDECKPFD, value);
				bCPAAELJMEJ.NANGBINHHBN.Add(bIFHDKAAFEB.HCJPPENCLFB);
			}
		}
		DCNCKLOKFJM.JBPDIDKHCFN.Enqueue(bCPAAELJMEJ);
	}

	private void GIEKIPEFCBE()
	{
		ADOPBBLOAFE = null;
		if (!EOHIHKGLJFK.TryGetValue(MEMLGCCABGF.ExtraActive, out var value) || value.Count == 0)
		{
			return;
		}
		foreach (HKGPJAKNMDP item in value)
		{
			HOOKCBGHHLC hOOKCBGHHLC = item.OHJJNCNJCCN;
			if (PNHDIBOPBEL.KBIEFJDAOAF(hOOKCBGHHLC, out var PLDNADKNAIA))
			{
				CBACDKGIAOL = hOOKCBGHHLC;
				ADOPBBLOAFE = new int[PLDNADKNAIA];
				break;
			}
		}
		if (CBACDKGIAOL != null)
		{
			GCLIKLFGELO = 0L;
			if (PNHDIBOPBEL.FBHPJKMJGOC(CBACDKGIAOL, out var PLDNADKNAIA2))
			{
				FBMJKFNDLHH = PLDNADKNAIA2;
			}
		}
	}

	public bool DDEILBNDHCK(uint CMIJCFHPPEM, out int JFAPFGPBLIB)
	{
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void KBEPAOPPPHP(OFIPFCGNFJP CBJNHMPKKCN)
	{
		if (CBJNHMPKKCN != null && (CBJNHMPKKCN.OFNKJBBOGNO > 0 || CBJNHMPKKCN.OAHDPNMNEPF > 0))
		{
			DNIFHEJHHHP = true;
		}
	}

	private bool HBLDDMIDFBN(FPJOLKOMCBK OCHPJOOGPJG, DMCBMMMKJEJ IDBCGFJMCAJ, AMOLJFDNBBA.EPPNNPLCEAH HKEECEAMPNH, ref bool? FKPMDGPONAE)
	{
		if (OCHPJOOGPJG == null || HKEECEAMPNH.IJNCFLMAJLB != 1 || (IDBCGFJMCAJ != DMCBMMMKJEJ.eTriggerBirth && IDBCGFJMCAJ != DMCBMMMKJEJ.eTriggerTransfer && IDBCGFJMCAJ != DMCBMMMKJEJ.eTriggerOverlay))
		{
			return false;
		}
		if (!FKPMDGPONAE.HasValue)
		{
			FKPMDGPONAE = HNNPCGGHIAE(OCHPJOOGPJG, JPNLLIAFFBM(OCHPJOOGPJG), out var _, out var _);
		}
		if (!FKPMDGPONAE.Value)
		{
			return false;
		}
		if (!DEJGFNDKPFF(HKEECEAMPNH))
		{
			Debug.LogError($"Invalid buff stack event resident template: buffId={OCHPJOOGPJG.MCECGOJNAPA}, timing={IDBCGFJMCAJ}");
			return false;
		}
		return true;
	}

	public bool MHCOMKDCKAI(string LOFOELMBDBM, out int IMBDBDFDNLH)
	{
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void EFAOJAMKGLC(int KDLOGDNAJHF, bool OBAGIIGBOFK)
	{
		HKGPJAKNMDP hKGPJAKNMDP = KOOOJJNOIMJ((uint)KDLOGDNAJHF);
		if (hKGPJAKNMDP != null)
		{
			hKGPJAKNMDP.KHGGNLAKBJL = OBAGIIGBOFK;
		}
	}

	private bool LGLFHNHPJFB(FOKGNLOBDPJ DCNCKLOKFJM)
	{
		if (DCNCKLOKFJM.JBPDIDKHCFN.Count == 0)
		{
			return true;
		}
		HashSet<uint> hashSet = global::CBJBMMNFNCJ<HashSet<uint>>.BPNNBLKPKGL();
		try
		{
			Singleton<INILNBIPACN>.Instance.NDALHOAGOJM(GPNEDNDNELJ, 0u, hashSet);
			foreach (BCPAAELJMEJ item in DCNCKLOKFJM.JBPDIDKHCFN)
			{
				foreach (uint item2 in item.NANGBINHHBN)
				{
					if (!hashSet.Contains(item2))
					{
						return false;
					}
				}
			}
			return true;
		}
		finally
		{
			hashSet.Clear();
			global::CBJBMMNFNCJ<HashSet<uint>>.ReleaseGlobal(hashSet);
		}
	}

	public virtual void DCLAJKEOCMC(Vector3 DLMLEODJMLE, Vector3 FJIPLBGLBBG)
	{
		NLNIOFKGBOH = FJIPLBGLBBG;
	}

	public INNEPKDCCGK EMLACPILNKI()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private uint PFADAHMONML(long FDNLLFPJDHD, uint GHPICBHNHGG)
	{
		uint num = BMMDFPOMILL.FAJJPGMEINL(PEIMNEINELE.DKOAFMOOAJI, FDNLLFPJDHD);
		if (num == 0)
		{
			return GHPICBHNHGG;
		}
		if (KNINDHGECMC.EFBDHIKHHOI(num, GHPICBHNHGG, out var IOKNANODIPN))
		{
			return IOKNANODIPN;
		}
		return GHPICBHNHGG;
	}

	public int ENDLCOGKOPI()
	{
		int num = 0;
		int[] aDOPBBLOAFE = ADOPBBLOAFE;
		for (int i = 0; i < aDOPBBLOAFE.Length; i++)
		{
			if (aDOPBBLOAFE[i] > 0)
			{
				num++;
			}
		}
		return num;
	}

	public int FNGHJIKLKFA(uint CPGODOAFLFF)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	protected void ANDPFNOIKBD()
	{
		foreach (KeyValuePair<uint, List<uint>> item in FMHINKKGJGC)
		{
			foreach (uint item2 in item.Value)
			{
				Singleton<INILNBIPACN>.Instance.DFKJBHBOCMC(GPNEDNDNELJ, item2);
			}
		}
		FMHINKKGJGC.Clear();
		HEAPENGJPAN();
	}

	public virtual void MOLCFNBJAJC(int FEEFMPNHIOM, int JJDBINEHHEK)
	{
		EFHGFDGGNNI.set_Item(FEEFMPNHIOM, JJDBINEHHEK);
	}

	protected DMCBMMMKJEJ JPNLLIAFFBM(FPJOLKOMCBK OCHPJOOGPJG)
	{
		DMCBMMMKJEJ result = DMCBMMMKJEJ.eTriggerBirth;
		if ((NLCEOGLCJCH == FEEBKCEFLHH.eBodyPart || NLCEOGLCJCH == FEEBKCEFLHH.eMultiPartRole) && OCHPJOOGPJG.OOFNHKBPKHK.NMAKLFOEMFI != 0)
		{
			result = DMCBMMMKJEJ.eTriggerTransfer;
		}
		return result;
	}

	public bool GBBEGEEJPOA(int JDIOPLGDMBD, long FGNENDIPBHM, int LGHOLDFCLEN, int GCDJLFDKKLN)
	{
		int GCIKAONGPHG = 0;
		for (int i = 0; i < BJNELCKPIGI.Count; i++)
		{
			FPJOLKOMCBK fPJOLKOMCBK = BJNELCKPIGI.get_Item(i);
			if (!fPJOLKOMCBK.LADOMFNPHAO && fPJOLKOMCBK.OOFNHKBPKHK.IHCHOJFOAAJ == JDIOPLGDMBD)
			{
				if (IBLOOECNCAF(fPJOLKOMCBK.OLGAMPAGFCE, FGNENDIPBHM, LGHOLDFCLEN))
				{
					GCIKAONGPHG++;
				}
				else
				{
					LLPGHEMBAEA(fPJOLKOMCBK, FGNENDIPBHM, GCDJLFDKKLN, ref GCIKAONGPHG);
				}
			}
		}
		return GCIKAONGPHG > 0;
	}

	public void ILBIDKLNMHA(int DBCHCFJJJJO, AABLHDBJCPN LKCOKHIJFPM)
	{
		if (CDOGLMPIOAO.ContainsKey(DBCHCFJJJJO))
		{
			Debug.LogError($"ID = {new Unique(GPNEDNDNELJ).ToString()} 的单位新增技能武器元素修改器时发现已经存在 buffID = {DBCHCFJJJJO}");
			return;
		}
		CDOGLMPIOAO.Add(DBCHCFJJJJO, new FCEDIHDEONO
		{
			GCKKBKIHPHM = LKCOKHIJFPM.LCIMGPJCHCH,
			BOEJKPDMCBH = LKCOKHIJFPM.ODOFLNLEEJO,
			JBIKOJNGKIP = LKCOKHIJFPM.CKANBPFNOLO,
			GJIKBDMDBJE = LKCOKHIJFPM.GKEKLBEPFOE,
			LDGEPCHAAJN = LKCOKHIJFPM.MAJCJPFOAEL
		});
	}

	public HKGPJAKNMDP KOOOJJNOIMJ(uint IHCHOJFOAAJ)
	{
		foreach (HKGPJAKNMDP item in NJLJKLLKIDN)
		{
			if (item.IMMLAELBCLA == IHCHOJFOAAJ)
			{
				return item;
			}
		}
		return null;
	}

	public int BBIOADBKFCA(uint PAPJDGEPNMB)
	{
		return KAHBPCMJHEM.get_Item((BIHDIDKEHCB)PAPJDGEPNMB);
	}

	public void EDEMBMFIBPG(int DBCHCFJJJJO)
	{
		if (!ADGIAAFMICO.Remove(DBCHCFJJJJO))
		{
			Debug.LogError($"ID = {new Unique(GPNEDNDNELJ).ToString()} 的单位移除技能施法范围修改器时找不到对应的修改器 buffID = {DBCHCFJJJJO}");
		}
	}

	public int LMBCPBEHLAE()
	{
		if (OCHJKPFNNCA)
		{
			return COBJHKGCLJC;
		}
		int num = PGFHGNNBODG;
		for (int i = 0; i < BJNELCKPIGI.Count; i++)
		{
			if (!BJNELCKPIGI.get_Item(i).LADOMFNPHAO)
			{
				num |= BJNELCKPIGI.get_Item(i).PGDHOKEJECF();
				if ((BJNELCKPIGI.get_Item(i).OOFNHKBPKHK.ICHCBOKGKHF & 0x8000) != 0)
				{
					break;
				}
			}
		}
		return num | NLDLNLFGKDK;
	}

	public virtual void KGMJDJJFNCP(uint KDLOGDNAJHF, int OEIACHPJMJO, int LNMBPJHDCHD)
	{
		HKGPJAKNMDP hKGPJAKNMDP = KOOOJJNOIMJ(KDLOGDNAJHF);
		if (hKGPJAKNMDP == null)
		{
			Debug.LogWarning($"ID = {new Unique(GPNEDNDNELJ).ToString()} 的单位刷新技能CD时发现身上不存在此技能 SkillID = {KDLOGDNAJHF}");
			return;
		}
		hKGPJAKNMDP.GJONFKHDAMJ += LNMBPJHDCHD;
		if (hKGPJAKNMDP.GJONFKHDAMJ != OEIACHPJMJO)
		{
			Debug.LogWarning($"ID = {new Unique(GPNEDNDNELJ).ToString()} 的单位刷新技能CD时时发现数据不同步！SkillID = {KDLOGDNAJHF}");
			hKGPJAKNMDP.GJONFKHDAMJ = OEIACHPJMJO;
		}
	}

	public virtual void IPJGEMPJICC(int JDIOPLGDMBD, DMCBMMMKJEJ OMDPMFDBGBO)
	{
		switch (OMDPMFDBGBO)
		{
		case DMCBMMMKJEJ.eTriggerOverlay:
			LOCNNPCMKON(JDIOPLGDMBD, DMCBMMMKJEJ.eTriggerOverlay);
			break;
		case DMCBMMMKJEJ.eTriggerResult:
			LOCNNPCMKON(JDIOPLGDMBD, DMCBMMMKJEJ.eTriggerResult);
			break;
		}
	}

	public bool PEPKFOGIFND(StageSide PILJONDDKLE)
	{
		if (FEIGEFKHBMM.KNHLHBEEDKK(HPMLIOLJFFH, PILJONDDKLE))
		{
			return (JOMKDNBPKPK & PLGJGJFGKAP.CanNotTranslateByFriendly) == 0;
		}
		return (JOMKDNBPKPK & PLGJGJFGKAP.CanNotTranslateByHostile) == 0;
	}

	public virtual MEIMFDABNLB CNFCPKNLHAA()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool PHAHKDJDHGO(int PAPJDGEPNMB)
	{
		bool flag = false;
		foreach (KeyValuePair<JBIKOJNGKIP, HKGPJAKNMDP> item in EJLHDLCFCLD)
		{
			HKGPJAKNMDP value = item.Value;
			if (value.OHJJNCNJCCN.CJKKIJMKKHP == PAPJDGEPNMB)
			{
				flag |= value.KHBLCDOGNLL();
			}
		}
		return flag;
	}

	public bool HOPILGHBKGC()
	{
		return true;
	}

	public virtual bool PBOPALFNLKK(out uint LLHOLOLDGHL)
	{
		LLHOLOLDGHL = 0u;
		return false;
	}

	public void EALNEOGIKFD(DevelopProperty EFKLPICPEEE, int MMOOFMKFLBC, int LNMBPJHDCHD)
	{
		CLOEEMKPGFH.JOKJKBCBJAG(EFKLPICPEEE, true) += LNMBPJHDCHD;
		if (CLOEEMKPGFH.JOKJKBCBJAG(EFKLPICPEEE, true) != MMOOFMKFLBC)
		{
			Debug.LogWarning($"ID = {new Unique(GPNEDNDNELJ).ToString()} 的单位变更[基础]属性{EFKLPICPEEE}时发现数据不同步！final = {MMOOFMKFLBC} delta = {LNMBPJHDCHD}, 客户端 final = {CLOEEMKPGFH.JOKJKBCBJAG(EFKLPICPEEE, false)}");
			CLOEEMKPGFH.HPBNKJPDKIC(EFKLPICPEEE, true, MMOOFMKFLBC);
		}
	}

	private void OBKOGNCEMEH(int JDIOPLGDMBD, BCPAAELJMEJ NLNIODAMACF)
	{
		FMHINKKGJGC.TryGetValue((uint)JDIOPLGDMBD, out var value);
		foreach (uint item in NLNIODAMACF.NANGBINHHBN)
		{
			value?.Remove(item);
			Singleton<INILNBIPACN>.Instance.DFKJBHBOCMC(GPNEDNDNELJ, item);
		}
	}

	public bool GCHCFOFNLBB(PLGJGJFGKAP IJDLPMIJKBA)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (double)/*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0009: Unknown opcode: 0xCC*/;
	}

	public int BANPPOOGFCM(uint CMIJCFHPPEM)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void DIFFLAMCCHH(NCNLJOAEJGK JCMPGFFGENB)
	{
		if (JCMPGFFGENB.GPNEDNDNELJ != HCPKAHOHHNO.GPNEDNDNELJ)
		{
			uint num = HCPKAHOHHNO.GPNEDNDNELJ;
			HCPKAHOHHNO = JCMPGFFGENB;
			PEIMNEINELE.DBKDFKOEEIF.SendMessage(77u, this, num);
		}
	}

	private void LLPGHEMBAEA(FPJOLKOMCBK OCHPJOOGPJG, long FGNENDIPBHM, int GCDJLFDKKLN, ref int GCIKAONGPHG)
	{
		GEDOJPFMCMG gEDOJPFMCMG = PEIMNEINELE.DKOAFMOOAJI.FCEHIPINJJN(OCHPJOOGPJG.OLGAMPAGFCE);
		if (gEDOJPFMCMG != null && (gEDOJPFMCMG.NLCEOGLCJCH == FEEBKCEFLHH.eSummoned || gEDOJPFMCMG.NLCEOGLCJCH == FEEBKCEFLHH.eMirage))
		{
			long cHEDONCCDIC = 0L;
			if (gEDOJPFMCMG is BALGKLDJEIK bALGKLDJEIK)
			{
				cHEDONCCDIC = bALGKLDJEIK.CAHMGKCBHIH.GPNEDNDNELJ;
			}
			else if (gEDOJPFMCMG is OIHCGDHOFOO oIHCGDHOFOO)
			{
				cHEDONCCDIC = oIHCGDHOFOO.HILOBCDLKKF;
			}
			if (KBFKFKPGNME.LLPGHEMBAEA(cHEDONCCDIC, FGNENDIPBHM, GCDJLFDKKLN))
			{
				GCIKAONGPHG++;
			}
		}
	}

	private void PGCALLHAHON()
	{
		FIFJBHHOPBL = null;
		foreach (HKGPJAKNMDP item in NJLJKLLKIDN)
		{
			uint num = item.OHJJNCNJCCN.DOBCPFILOAM;
			if (num != 0)
			{
				FIFJBHHOPBL = LKPKEOCIFAI.CFDFFKFKAJB.GetDataById(num);
				break;
			}
		}
	}

	public FPJOLKOMCBK JLDFADONOKJ(int IHCHOJFOAAJ)
	{
		for (int i = 0; i < BJNELCKPIGI.Count; i++)
		{
			if (BJNELCKPIGI.get_Item(i).MCECGOJNAPA == IHCHOJFOAAJ)
			{
				return BJNELCKPIGI.get_Item(i);
			}
		}
		return null;
	}

	public virtual void FJPFDLKGNOA(int JDIOPLGDMBD, int OELLPPEOGOG, int EKBAKPPKAOJ, int CBOEPEGJOCH)
	{
		FPJOLKOMCBK fPJOLKOMCBK = JLDFADONOKJ(JDIOPLGDMBD);
		if (fPJOLKOMCBK == null)
		{
			Debug.LogWarning($"ID = {new Unique(GPNEDNDNELJ).ToString()} 的单位修改Buff时发现身上不存在此Buff BuffId = {JDIOPLGDMBD}");
			return;
		}
		fPJOLKOMCBK.COLDJCAAFOG(OELLPPEOGOG, EKBAKPPKAOJ, CBOEPEGJOCH);
		EAHOCDHNLBO(fPJOLKOMCBK);
	}

	public virtual void EAHOCDHNLBO(FPJOLKOMCBK OCHPJOOGPJG)
	{
		DLEPKNKCBHG(OCHPJOOGPJG);
		PEIMNEINELE.DBKDFKOEEIF.SendMessage(604u, this, OCHPJOOGPJG);
	}

	public abstract void OBCDBHEOIGG(List<uint> CJGGMGEDAPJ);

	public virtual void MGAFHOLJMJN(DevelopProperty EFKLPICPEEE, int MMOOFMKFLBC, int LNMBPJHDCHD)
	{
		CLOEEMKPGFH.JOKJKBCBJAG(EFKLPICPEEE, false) += LNMBPJHDCHD;
		if (CLOEEMKPGFH.JOKJKBCBJAG(EFKLPICPEEE, false) != MMOOFMKFLBC)
		{
			Debug.LogWarning($"ID = {new Unique(GPNEDNDNELJ).ToString()} 的单位变更属性{EFKLPICPEEE}时发现数据不同步！final = {MMOOFMKFLBC} delta = {LNMBPJHDCHD}, 客户端 final = {CLOEEMKPGFH.JOKJKBCBJAG(EFKLPICPEEE, false)}");
			CLOEEMKPGFH.HPBNKJPDKIC(EFKLPICPEEE, false, MMOOFMKFLBC);
		}
		PEIMNEINELE.DBKDFKOEEIF.SendMessage(95u, GPNEDNDNELJ);
	}

	public unsafe virtual void JICEAOBFNLG(OFIPFCGNFJP CBJNHMPKKCN)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Read out of bounds.*/;
	}

	public int BBHMDMJKHFB(ulong PAPJDGEPNMB, long FGNENDIPBHM, int LGHOLDFCLEN, int GCDJLFDKKLN)
	{
		int GCIKAONGPHG = 0;
		for (int i = 0; i < BJNELCKPIGI.Count; i++)
		{
			FPJOLKOMCBK fPJOLKOMCBK = BJNELCKPIGI.get_Item(i);
			if (!fPJOLKOMCBK.LADOMFNPHAO && (fPJOLKOMCBK.OOFNHKBPKHK.NPHIFIMDPEA & PAPJDGEPNMB) != 0L && (fPJOLKOMCBK.OOFNHKBPKHK.NPHIFIMDPEA & PAPJDGEPNMB) == PAPJDGEPNMB)
			{
				if (IBLOOECNCAF(fPJOLKOMCBK.OLGAMPAGFCE, FGNENDIPBHM, LGHOLDFCLEN))
				{
					GCIKAONGPHG++;
				}
				else
				{
					LLPGHEMBAEA(fPJOLKOMCBK, FGNENDIPBHM, GCDJLFDKKLN, ref GCIKAONGPHG);
				}
			}
		}
		return GCIKAONGPHG;
	}

	public uint? CEFCNKCHDGL()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public virtual uint? KAHLKONKPNO()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected void JIECDBCCKME()
	{
		for (int num = HMHNHAMBNCH.Count - 1; num >= 0; num--)
		{
			CLLPPPOHJCM cLLPPPOHJCM = HMHNHAMBNCH.get_Item(num);
			HMHNHAMBNCH.RemoveAt(num);
			cLLPPPOHJCM.DHBMJMFFEKP();
		}
	}

	protected void HOMNJIDFPHP(int JDIOPLGDMBD, ulong GBMIMKLCJNI)
	{
		AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(JDIOPLGDMBD, ignoreEmpty: true);
		if ((GBMIMKLCJNI & 8) != 0L && dataById != null && dataById.AOJLKMGGJCD)
		{
			MOIKGAAGOKP content = new MOIKGAAGOKP(Vector3.zero);
			Singleton<MessageSystemEx>.Instance.SendMessage(101035u, GPNEDNDNELJ, content);
		}
	}

	public bool HPPEODIJOLE(int IHCHOJFOAAJ, out FPJOLKOMCBK OCHPJOOGPJG)
	{
		for (int i = 0; i < BJNELCKPIGI.Count; i++)
		{
			if (BJNELCKPIGI.get_Item(i).MCECGOJNAPA == IHCHOJFOAAJ)
			{
				OCHPJOOGPJG = BJNELCKPIGI.get_Item(i);
				return true;
			}
		}
		OCHPJOOGPJG = null;
		return false;
	}

	public void MCEKEMLFNOH(PFFAKNLBFMI PAPJDGEPNMB)
	{
		HCDCDKLLJEH.Remove(PAPJDGEPNMB);
		PEIMNEINELE.DBKDFKOEEIF.SendMessage(95u, GPNEDNDNELJ);
	}

	public virtual void AGIELGHAIEM()
	{
		if (MDMCEONNHGG != null && MDMCEONNHGG.Length > 3 && AEMIODFJKKJ is BOJFGPGNBNC { PPLFOJFOEFD: { } dFGCIEMFOOG })
		{
			dFGCIEMFOOG.BHGGEMEDICB(MDMCEONNHGG[3]);
		}
	}

	public void IGPLDJJHABO(int MDJONAIGAHC)
	{
		int iMBDBDFDNLH = NLDLNLFGKDK ^ MDJONAIGAHC;
		NLDLNLFGKDK = MDJONAIGAHC;
		List<int> list = global::CBJBMMNFNCJ<List<int>>.BPNNBLKPKGL();
		list.Clear();
		CICBDNJLIBA.LCKBDCGFPHC(iMBDBDFDNLH, list);
		foreach (int item in list)
		{
			if (PLGGJBHHPDD.ContainsKey(item))
			{
				PLGGJBHHPDD.set_Item(item, 1);
			}
		}
		global::CBJBMMNFNCJ<List<int>>.ReleaseGlobal(list);
	}

	public virtual bool BPKGAGADLNF(JGLEJONPJJG BHKDNMIMMFI)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void KEMBECKOJKE(LCPAEHNOAIH MJCKAFAFJCH)
	{
		if (MJCKAFAFJCH == null)
		{
			return;
		}
		RepeatedField<DHANCALJHHC> repeatedField = MJCKAFAFJCH.CGEIPFNNNGC;
		if (repeatedField.Count > 0)
		{
			foreach (DHANCALJHHC item in repeatedField)
			{
				uint num = item.DMNFLGOJGPC;
				ADOPBBLOAFE[num] = item.DNKINNAGKKE;
			}
		}
		long gCLIKLFGELO = MJCKAFAFJCH.KNJNPBAADPA;
		GCLIKLFGELO = gCLIKLFGELO;
	}

	public bool KGNMDMMFAED(PLGJGJFGKAP BHOPBHFMHPI)
	{
		return GCHCFOFNLBB(BHOPBHFMHPI);
	}

	private static bool DEJGFNDKPFF(AMOLJFDNBBA.EPPNNPLCEAH HKEECEAMPNH)
	{
		if (HKEECEAMPNH.IENENFHEJMN == 0 && !string.IsNullOrEmpty(HKEECEAMPNH.OPGMMCKPDLJ) && (HKEECEAMPNH.KINCBKADCEN == 1 || HKEECEAMPNH.KINCBKADCEN == 2) && HKEECEAMPNH.OAKKGDJKKLC != 9998)
		{
			return HKEECEAMPNH.OAKKGDJKKLC != 9999;
		}
		return false;
	}

	public void HEMNKFBGNJH(int DBCHCFJJJJO, PNOEMGPHEAN LKCOKHIJFPM)
	{
		if (ADGIAAFMICO.ContainsKey(DBCHCFJJJJO))
		{
			Debug.LogError($"ID = {new Unique(GPNEDNDNELJ).ToString()} 的单位新增技能施法范围修改器时发现已经存在 buffID = {DBCHCFJJJJO}");
			return;
		}
		ADGIAAFMICO.Add(DBCHCFJJJJO, new DLMHLIPNFLC
		{
			ODOFLNLEEJO = LKCOKHIJFPM.ODOFLNLEEJO,
			CKANBPFNOLO = LKCOKHIJFPM.CKANBPFNOLO,
			GKEKLBEPFOE = LKCOKHIJFPM.GKEKLBEPFOE,
			HIKHCJAHPLN = LKCOKHIJFPM.HIKHCJAHPLN,
			EDPMNHMFJKE = LKCOKHIJFPM.EDPMNHMFJKE
		});
	}

	public int BLHBMMEGEDA(int JBCELGIHLDJ)
	{
		if (OCHJKPFNNCA)
		{
			if (!NLNJPIGHAAA.TryGetValue(JBCELGIHLDJ, out var value))
			{
				return 1;
			}
			return value;
		}
		if (!PLGGJBHHPDD.TryGetValue(JBCELGIHLDJ, out var value2))
		{
			return 1;
		}
		return value2;
	}

	public virtual bool EBFKGAAALJG(JGLEJONPJJG EBMBKEMFICN)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public int BHJKOAIFIJF(uint CMIJCFHPPEM)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void AMHABNBMOKA()
	{
		ICNEAHCIBDP();
	}

	protected virtual void JPNPDDGCPIG(FPJOLKOMCBK OKMABFADNIH, bool NJHOOKGFIDN)
	{
		if (OKMABFADNIH.KGHCBLOMOJM.ENOKHCMGNGE != null && AEMIODFJKKJ is BOJFGPGNBNC bOJFGPGNBNC)
		{
			if (NJHOOKGFIDN)
			{
				MDMCEONNHGG = OKMABFADNIH.KGHCBLOMOJM.ENOKHCMGNGE;
				bOJFGPGNBNC.PPLFOJFOEFD.CIAEDPEJOJI(OKMABFADNIH.KGHCBLOMOJM.ENOKHCMGNGE[0]);
			}
			else
			{
				MDMCEONNHGG = null;
				bOJFGPGNBNC.PPLFOJFOEFD.CIAEDPEJOJI(OKMABFADNIH.KGHCBLOMOJM.ENOKHCMGNGE[1]);
			}
		}
	}

	public void KBODANDCEBG(int JNFEHNKMKEF, int PCKKBKHADMD, IReadOnlyList<int> KFENOLDOHHO, IReadOnlyList<int> FIMCBMFBPLL)
	{
		COBJHKGCLJC = JNFEHNKMKEF;
		LEGJNCLMJMN = PCKKBKHADMD;
		NLNJPIGHAAA.Clear();
		HEJLFIJPLMM.Clear();
		if (KFENOLDOHHO != null)
		{
			for (int i = 0; i < KFENOLDOHHO.Count; i++)
			{
				NLNJPIGHAAA.set_Item(i, KFENOLDOHHO.get_Item(i));
			}
		}
		if (FIMCBMFBPLL != null)
		{
			for (int j = 0; j < FIMCBMFBPLL.Count; j++)
			{
				HEJLFIJPLMM.set_Item(j, FIMCBMFBPLL.get_Item(j));
			}
		}
		PEIMNEINELE.DBKDFKOEEIF.SendMessage(692u, GPNEDNDNELJ, COBJHKGCLJC);
	}

	public virtual void HMBGHIEDIDC(bool MLOMIAGCOBH, bool BCMDMLKPFCB, bool LNDAIEALFLD)
	{
		ABNKINHJJGO = MLOMIAGCOBH;
		JAPMGIGGKDP = BCMDMLKPFCB;
	}

	private void DLEPKNKCBHG(FPJOLKOMCBK OCHPJOOGPJG)
	{
		if (OCHPJOOGPJG != null)
		{
			DMCBMMMKJEJ gOIBFDHNHKB = JPNLLIAFFBM(OCHPJOOGPJG);
			DLEPKNKCBHG(OCHPJOOGPJG, gOIBFDHNHKB, OIJLMOBCFBF: false);
		}
	}

	public int JMJGDAGECHD(DevelopProperty EFKLPICPEEE, bool GMBJCDEDILC = false)
	{
		return MDOEPDEILIN.JOKJKBCBJAG(EFKLPICPEEE, GMBJCDEDILC);
	}

	public bool BIOGELCGAHA(ulong COMOPPJNCBP, List<JBLGOBPAHFH> KGNMBIOBCLO)
	{
		KGNMBIOBCLO.Clear();
		foreach (FPJOLKOMCBK item2 in BJNELCKPIGI)
		{
			if (!item2.LADOMFNPHAO && (item2.OOFNHKBPKHK.NFFKJPBFJEF & COMOPPJNCBP) == COMOPPJNCBP)
			{
				JBLGOBPAHFH item = new JBLGOBPAHFH
				{
					NGPABPFGPOL = item2.NGPABPFGPOL,
					LADOMFNPHAO = item2.LADOMFNPHAO,
					GFOOCHEGJGC = item2.OLGAMPAGFCE,
					LFGIOBNFCJH = (item2.DCPBMJELJPH == FEEBKCEFLHH.eSummoned)
				};
				KGNMBIOBCLO.Add(item);
			}
		}
		return KGNMBIOBCLO.Count > 0;
	}

	protected virtual ENFNPEFHEFF GKAKGENMOGH(uint KOKKEMABOMA, PIMILFHPNJI NGKCHBJGEJN, Vector3 FOBCGNPMMCF, int JDIOPLGDMBD, long FDNLLFPJDHD, bool KCICHNHNIBB)
	{
		uint num = PFADAHMONML(FDNLLFPJDHD, KOKKEMABOMA);
		ENFNPEFHEFF eNFNPEFHEFF = new ENFNPEFHEFF(PEIMNEINELE, num, KOKKEMABOMA, this, FDNLLFPJDHD, JDIOPLGDMBD);
		HMHNHAMBNCH.Add(eNFNPEFHEFF);
		OMHLKPAOINB fPGEFLMBLHH = PEIMNEINELE.DKOAFMOOAJI.GOONLDHDCPM(num, AEMIODFJKKJ as BOJFGPGNBNC, AENAHKGIEBP, NGKCHBJGEJN, FOBCGNPMMCF, KCICHNHNIBB);
		eNFNPEFHEFF.DPFICIBAILK(fPGEFLMBLHH);
		return eNFNPEFHEFF;
	}

	public virtual CLLPPPOHJCM HECIANNKDEB(uint KOKKEMABOMA, int KHHMKPDJKPG, bool EJFEMFMGODJ = true, bool BBJMOBPCKLB = false)
	{
		foreach (CLLPPPOHJCM item in HMHNHAMBNCH)
		{
			if (!BBJMOBPCKLB && item.MCGAGLHLLPG != KOKKEMABOMA && item.GKJNNOMCFBD != KOKKEMABOMA)
			{
				continue;
			}
			if (item.FOJAPDMNOAP == KHHMKPDJKPG)
			{
				return item;
			}
			AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(KHHMKPDJKPG, ignoreEmpty: true);
			if (dataById != null && dataById.KBOGEFAKMDB.Contains((uint)item.FOJAPDMNOAP))
			{
				return item;
			}
			EAEGOBPPEJE dataById2 = LKPKEOCIFAI.IIJJLHEJDJG.GetDataById(item.FOJAPDMNOAP);
			if (dataById2 == null || dataById2.DCLDGPDODFD.Count <= 0)
			{
				continue;
			}
			foreach (int item2 in dataById2.DCLDGPDODFD)
			{
				if (item2 == KHHMKPDJKPG)
				{
					return item;
				}
			}
		}
		if (EJFEMFMGODJ)
		{
			Debug.LogError("物件获取失败 id : " + KOKKEMABOMA + " buffId " + KHHMKPDJKPG);
		}
		return null;
	}

	public bool KADDAPMABNK()
	{
		foreach (FPJOLKOMCBK item in BJNELCKPIGI)
		{
			if (!item.LADOMFNPHAO && item.OOFNHKBPKHK.INGIJDFEDDP == 4)
			{
				return true;
			}
		}
		return false;
	}

	private BIFHDKAAFEB KFKJJLCNHFL(uint JDIOPLGDMBD, long FDNLLFPJDHD, AMOLJFDNBBA MHEDAJBKIAG, AMOLJFDNBBA.EPPNNPLCEAH MCGBBLELIIK, bool NICNIFOGCGH, bool PIGPDECKPFD, CGONIFLDBCB? FOPIKBCBFBK)
	{
		uint oDKEBGEKBCO = 0u;
		if (FDNLLFPJDHD > 0)
		{
			HCMEGELGGDA hCMEGELGGDA = PEIMNEINELE.DKOAFMOOAJI.EPNMLFLMPJF(FDNLLFPJDHD);
			if (hCMEGELGGDA != null)
			{
				oDKEBGEKBCO = hCMEGELGGDA.FHLLOFEAJDN;
			}
		}
		BIFHDKAAFEB bIFHDKAAFEB = Singleton<INILNBIPACN>.Instance.BFPFIDBDMMO(JDIOPLGDMBD, oDKEBGEKBCO, MHEDAJBKIAG, MCGBBLELIIK, new HBLOAPNMMHD(GPNEDNDNELJ, KJJGJOKJEMG.eRole), FDNLLFPJDHD, EHPPJJJHBAO.eNormal, FOPIKBCBFBK);
		if (NICNIFOGCGH)
		{
			Singleton<INILNBIPACN>.Instance.HJIKGLHPDDH(GPNEDNDNELJ);
		}
		if (PIGPDECKPFD && MCGBBLELIIK.IJNCFLMAJLB == 1 && !MCGBBLELIIK.IIMKDAIPGMM)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(501u, GPNEDNDNELJ, bIFHDKAAFEB);
		}
		if (!FMHINKKGJGC.TryGetValue(JDIOPLGDMBD, out var value))
		{
			value = new List<uint>();
			FMHINKKGJGC.Add(JDIOPLGDMBD, value);
		}
		value.Add(bIFHDKAAFEB.HCJPPENCLFB);
		return bIFHDKAAFEB;
	}

	public void EAEDGGCKMJA(int DBCHCFJJJJO)
	{
		if (!EGFMEIHIBPK.Remove(DBCHCFJJJJO))
		{
			Debug.LogError($"ID = {new Unique(GPNEDNDNELJ).ToString()} 的单位移除技能元素修改器时找不到对应的修改器 buffID = {DBCHCFJJJJO}");
		}
	}

	private static bool EBGGKNEMAEF(Vector3 FMDDONDECMJ)
	{
		if (FMDDONDECMJ.x >= 0f && FMDDONDECMJ.y >= 0f && FMDDONDECMJ.z >= 0f && !float.IsInfinity(FMDDONDECMJ.x) && !float.IsInfinity(FMDDONDECMJ.y))
		{
			return !float.IsInfinity(FMDDONDECMJ.z);
		}
		return false;
	}

	public virtual void KOECJDJELEH()
	{
		PEIMNEINELE.DBKDFKOEEIF.SendMessage(5001209u, this);
	}

	private void DLEPKNKCBHG(FPJOLKOMCBK OCHPJOOGPJG, DMCBMMMKJEJ GOIBFDHNHKB, bool OIJLMOBCFBF)
	{
		FOKGNLOBDPJ value = null;
		HOENGIMIIHA?.TryGetValue(OCHPJOOGPJG.MCECGOJNAPA, out value);
		if (OCHPJOOGPJG.LADOMFNPHAO)
		{
			if (value != null)
			{
				LHLKGKNNEJJ(OCHPJOOGPJG.MCECGOJNAPA, value);
				HOENGIMIIHA.Remove(OCHPJOOGPJG.MCECGOJNAPA);
			}
		}
		else
		{
			if (!HNNPCGGHIAE(OCHPJOOGPJG, GOIBFDHNHKB, out var OHOBGIGFMNL, out var MFNJJJENIBH))
			{
				return;
			}
			if (value == null)
			{
				if (HOENGIMIIHA == null)
				{
					HOENGIMIIHA = new Dictionary<int, FOKGNLOBDPJ>();
				}
				value = new FOKGNLOBDPJ();
				HOENGIMIIHA.Add(OCHPJOOGPJG.MCECGOJNAPA, value);
			}
			if (LADOMFNPHAO || CPBHCKIFHKK || AEMIODFJKKJ == null || FKMFKJHEBJL.GDHAEMKFFLI(OCHPJOOGPJG.MCECGOJNAPA, this) || (OCHPJOOGPJG.KGHCBLOMOJM.PBAIEIKGDNL && AEMIODFJKKJ is JEMOHMDKCNI { CIENNEBFEHB: { IOFEFLCDKNN: 102 } }))
			{
				LHLKGKNNEJJ(OCHPJOOGPJG.MCECGOJNAPA, value);
				value.PKAHOCFDOML = true;
				return;
			}
			int num = OCHPJOOGPJG.NGPABPFGPOL - value.GPFFDENANMB;
			value.GPFFDENANMB = OCHPJOOGPJG.NGPABPFGPOL;
			int num2 = (int)OHOBGIGFMNL.EMHBDFIPBAJ;
			int num3 = Mathf.Min(OCHPJOOGPJG.NGPABPFGPOL, num2);
			if (value.PKAHOCFDOML || !LGLFHNHPJFB(value) || (OIJLMOBCFBF && value.JBPDIDKHCFN.Count != num3))
			{
				LHLKGKNNEJJ(OCHPJOOGPJG.MCECGOJNAPA, value);
				for (int i = 0; i < num3; i++)
				{
					JMGCGAOMHFP(OCHPJOOGPJG, value, OHOBGIGFMNL, MFNJJJENIBH);
				}
				if (OIJLMOBCFBF && num3 > 0)
				{
					Singleton<INILNBIPACN>.Instance.HJIKGLHPDDH(GPNEDNDNELJ);
				}
				value.PKAHOCFDOML = false;
				return;
			}
			if (!OIJLMOBCFBF && num > 0)
			{
				for (int j = 0; j < num; j++)
				{
					if (value.JBPDIDKHCFN.Count >= num2)
					{
						OBKOGNCEMEH(OCHPJOOGPJG.MCECGOJNAPA, value.JBPDIDKHCFN.Dequeue());
					}
					JMGCGAOMHFP(OCHPJOOGPJG, value, OHOBGIGFMNL, MFNJJJENIBH);
				}
			}
			while (value.JBPDIDKHCFN.Count > num3)
			{
				OBKOGNCEMEH(OCHPJOOGPJG.MCECGOJNAPA, value.JBPDIDKHCFN.Dequeue());
			}
		}
	}

	public void FAEEIAKKKHH(int DBCHCFJJJJO, BOHCIPGCJKD LKCOKHIJFPM)
	{
		if (EGFMEIHIBPK.ContainsKey(DBCHCFJJJJO))
		{
			Debug.LogError($"ID = {new Unique(GPNEDNDNELJ).ToString()} 的单位新增技能元素修改器时发现已经存在 buffID = {DBCHCFJJJJO}");
			return;
		}
		EGFMEIHIBPK.Add(DBCHCFJJJJO, new FDPOJLAPBPB
		{
			FIILNHCNBKF = LKCOKHIJFPM.FIILNHCNBKF,
			ODOFLNLEEJO = LKCOKHIJFPM.ODOFLNLEEJO,
			CKANBPFNOLO = LKCOKHIJFPM.CKANBPFNOLO,
			GKEKLBEPFOE = LKCOKHIJFPM.GKEKLBEPFOE
		});
	}

	protected void PDNFCHDDDBL(int JDIOPLGDMBD)
	{
		for (int num = HMHNHAMBNCH.Count - 1; num >= 0; num--)
		{
			if (HMHNHAMBNCH.get_Item(num).FOJAPDMNOAP == JDIOPLGDMBD)
			{
				CLLPPPOHJCM cLLPPPOHJCM = HMHNHAMBNCH.get_Item(num);
				_ = cLLPPPOHJCM.AEMIODFJKKJ;
				cLLPPPOHJCM.DHBMJMFFEKP();
				HMHNHAMBNCH.RemoveAt(num);
			}
		}
	}

	protected FEAOJHGABFL(MLGCBFDMNPA LBAGFFMFJLC, NJMGPBBOCHA AELKCIIBIFL, FEEBKCEFLHH EIGDNKPHKAF)
		: base(LBAGFFMFJLC, AELKCIIBIFL.GPNEDNDNELJ, AELKCIIBIFL.JEPIDDBKLIN, EIGDNKPHKAF)
	{
		HPMLIOLJFFH = (StageSide)AELKCIIBIFL.HPMLIOLJFFH;
		GKIBOEFGHHH = (StageSide)AELKCIIBIFL.HPMLIOLJFFH;
		BKNPMDJGFKL__BackingField = AELKCIIBIFL.CBLHHMLLKCE;
		NPHFBHELMOF__BackingField = AELKCIIBIFL.BGNGHDPGLFL;
		ABNKINHJJGO = AELKCIIBIFL.ABNKINHJJGO;
		KGBBPAOIJAE = AELKCIIBIFL.KGBBPAOIJAE;
		HCPKAHOHHNO = NLFNBAOCONH.EFNOKNLJFLE(AELKCIIBIFL.JEPIDDBKLIN);
		EJLHDLCFCLD = new Dictionary<JBIKOJNGKIP, HKGPJAKNMDP>(AELKCIIBIFL.DBIMOKCMKLN.Count);
		EOHIHKGLJFK = new Dictionary<MEMLGCCABGF, List<HKGPJAKNMDP>>(AELKCIIBIFL.CFHEFFFFADK.Count);
		NJLJKLLKIDN = new List<HKGPJAKNMDP>(AELKCIIBIFL.DBIMOKCMKLN.Count + AELKCIIBIFL.CFHEFFFFADK.Count);
		foreach (KeyValuePair<int, int> item2 in AELKCIIBIFL.DBIMOKCMKLN)
		{
			if (item2.Value == 0)
			{
				Debug.LogError($"{GetType()} ID = {AELKCIIBIFL.GPNEDNDNELJ} MainSkills技能ID == 0");
				continue;
			}
			HKGPJAKNMDP hKGPJAKNMDP = new HKGPJAKNMDP(this, item2.Value);
			EJLHDLCFCLD.Add((JBIKOJNGKIP)item2.Key, hKGPJAKNMDP);
			NJLJKLLKIDN.Add(hKGPJAKNMDP);
		}
		foreach (LIMLDNFCIPA item3 in AELKCIIBIFL.CFHEFFFFADK)
		{
			if (item3.JBIKOJNGKIP == 0 || item3.JBIKOJNGKIP >= 14)
			{
				Debug.LogError($"{GetType()} ID = {AELKCIIBIFL.GPNEDNDNELJ} ExtraSkills技能Type == skillSpawnData.SkillType");
				continue;
			}
			EOHIHKGLJFK.set_Item((MEMLGCCABGF)item3.JBIKOJNGKIP, new List<HKGPJAKNMDP>());
			foreach (int item4 in item3.JPPLBGJJGFP)
			{
				if (item4 == 0)
				{
					Debug.LogError($"{GetType()} ID = {AELKCIIBIFL.GPNEDNDNELJ} ExtraSkills技能Id == 0");
					continue;
				}
				HKGPJAKNMDP item = new HKGPJAKNMDP(this, item4);
				EOHIHKGLJFK.get_Item((MEMLGCCABGF)item3.JBIKOJNGKIP).Add(item);
				NJLJKLLKIDN.Add(item);
			}
		}
		if (AELKCIIBIFL.POBKJLPPEFL.Count != AELKCIIBIFL.NNFMABEJNEC.Count)
		{
			Debug.LogError($"{GetType()} ID = {AELKCIIBIFL.GPNEDNDNELJ} 属性参数错误");
		}
		CLOEEMKPGFH = new GBIGOCCEEEL(AELKCIIBIFL.POBKJLPPEFL.Count, AELKCIIBIFL.NNFMABEJNEC.Count);
		foreach (KeyValuePair<int, int> item5 in AELKCIIBIFL.NNFMABEJNEC)
		{
			CLOEEMKPGFH.HPBNKJPDKIC((DevelopProperty)item5.Key, true, item5.Value);
		}
		foreach (KeyValuePair<int, int> item6 in AELKCIIBIFL.POBKJLPPEFL)
		{
			CLOEEMKPGFH.HPBNKJPDKIC((DevelopProperty)item6.Key, false, item6.Value);
		}
		GFBBPOKJGNF = (CIPDHFAMGLP ? GFBBPOKJGNF.kDead : GFBBPOKJGNF.kAlive);
		HMHNHAMBNCH = new List<CLLPPPOHJCM>();
		EHDOOKOKCHG = new CDELIKMFLAN();
		KAHBPCMJHEM = new Dictionary<BIHDIDKEHCB, int>();
		foreach (KeyValuePair<int, int> item7 in AELKCIIBIFL.LNBAKJLCIDE)
		{
			KAHBPCMJHEM.set_Item((BIHDIDKEHCB)item7.Key, item7.Value);
		}
		HCDCDKLLJEH = new Dictionary<PFFAKNLBFMI, int>();
		EFHGFDGGNNI = new Dictionary<int, int>();
		PLGGJBHHPDD = new Dictionary<int, int>();
		GIEKIPEFCBE();
		PGCALLHAHON();
	}

	public bool JPNMMGALPHB()
	{
		return (JOMKDNBPKPK & PLGJGJFGKAP.DoNotApplyCoverAddition) == 0;
	}

	public List<HKGPJAKNMDP> BKAMOCCGNEL(int PAPJDGEPNMB)
	{
		List<HKGPJAKNMDP> list = new List<HKGPJAKNMDP>();
		foreach (HKGPJAKNMDP item in NJLJKLLKIDN)
		{
			if (item.OHJJNCNJCCN.JBIKOJNGKIP == PAPJDGEPNMB)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private void LHLKGKNNEJJ(int JDIOPLGDMBD, FOKGNLOBDPJ DCNCKLOKFJM)
	{
		while (DCNCKLOKFJM.JBPDIDKHCFN.Count > 0)
		{
			OBKOGNCEMEH(JDIOPLGDMBD, DCNCKLOKFJM.JBPDIDKHCFN.Dequeue());
		}
	}

	public bool NMMLAHOMANF(uint KDLOGDNAJHF)
	{
		return MFNFFOEPFAN(KDLOGDNAJHF)?.KHBLCDOGNLL() ?? false;
	}

	public void HOCMGEHCNAI(int DBCHCFJJJJO)
	{
		if (!CDOGLMPIOAO.Remove(DBCHCFJJJJO))
		{
			Debug.LogError($"ID = {new Unique(GPNEDNDNELJ).ToString()} 的单位移除技能武器元素修改器时找不到对应的修改器 buffID = {DBCHCFJJJJO}");
		}
	}

	public bool KIMAEBLBCFD(out HKGPJAKNMDP PLDNADKNAIA)
	{
		PLDNADKNAIA = null;
		if (LEDPODFLKAM.Count <= 0)
		{
			return false;
		}
		foreach (uint item in LEDPODFLKAM)
		{
			HKGPJAKNMDP hKGPJAKNMDP = KOOOJJNOIMJ(item);
			if (hKGPJAKNMDP != null && hKGPJAKNMDP.OHJJNCNJCCN.IJIKJPIEEGG == BNHJPKNHGOC.OTS14NormalCharge)
			{
				PLDNADKNAIA = hKGPJAKNMDP;
				break;
			}
		}
		return PLDNADKNAIA != null;
	}

	public void JDHCCBBELIP(int DBCHCFJJJJO, NDBMJHEGDCP LKCOKHIJFPM)
	{
		if (PGCOAJBJJKK.ContainsKey(DBCHCFJJJJO))
		{
			Debug.LogError($"ID = {new Unique(GPNEDNDNELJ).ToString()} 的单位新增技能导染消耗修改器时发现已经存在 buffID = {DBCHCFJJJJO}");
			return;
		}
		PGCOAJBJJKK.Add(DBCHCFJJJJO, new ABGCCOOADNP
		{
			IPACEDILHLL = LKCOKHIJFPM.ODOFLNLEEJO,
			ANCMKCFDOPD = LKCOKHIJFPM.CKANBPFNOLO,
			BCECNIBKGNH = LKCOKHIJFPM.GKEKLBEPFOE,
			KJNNBHNBIJF = LKCOKHIJFPM.KJNNBHNBIJF
		});
	}

	public CLNLAJGKDDA MFNFFOEPFAN(ulong KDLOGDNAJHF)
	{
		foreach (KeyValuePair<JBIKOJNGKIP, HKGPJAKNMDP> item in EJLHDLCFCLD)
		{
			if (item.Value.OHJJNCNJCCN.IHCHOJFOAAJ == KDLOGDNAJHF)
			{
				return item.Value;
			}
		}
		foreach (KeyValuePair<MEMLGCCABGF, List<HKGPJAKNMDP>> item2 in EOHIHKGLJFK)
		{
			if (item2.Value == null)
			{
				continue;
			}
			foreach (HKGPJAKNMDP item3 in item2.Value)
			{
				if (item3.IMMLAELBCLA == KDLOGDNAJHF)
				{
					return item3;
				}
			}
		}
		Debug.LogWarning($"角色{GPNEDNDNELJ}身上找不到技能{KDLOGDNAJHF}");
		return null;
	}

	public void NOECNLBLGEE(PFFAKNLBFMI PAPJDGEPNMB, int IMBDBDFDNLH)
	{
		HCDCDKLLJEH.set_Item(PAPJDGEPNMB, IMBDBDFDNLH);
		PEIMNEINELE.DBKDFKOEEIF.SendMessage(95u, GPNEDNDNELJ);
	}

	public unsafe virtual void KCIDAMLCIHB(OFIPFCGNFJP CBJNHMPKKCN)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Read out of bounds.*/;
	}

	public void OKJGCNGAKJN(int PELEEHEBLJH)
	{
		NLDLNLFGKDK = PELEEHEBLJH;
	}

	public virtual void ICNEAHCIBDP()
	{
		ANDPFNOIKBD();
		PEIMNEINELE.DBKDFKOEEIF.SendMessage(7u, this);
	}

	public bool GPJCCEENAEL(PFFAKNLBFMI PAOHFLALJNF, out int IMBDBDFDNLH, Unique JNCIMFFNFFI, Unique BMIODOCHPJF)
	{
		HCDCDKLLJEH.TryGetValue(PAOHFLALJNF, out IMBDBDFDNLH);
		return false;
	}

	public virtual void DHBMJMFFEKP(long DLDIHLOHMLM, KIHEDADEILK DBIMMPGALOB, bool LGCCGBOKBIM)
	{
		LADOMFNPHAO = true;
		HCMEGELGGDA hCMEGELGGDA = PEIMNEINELE.DKOAFMOOAJI.EPNMLFLMPJF(DLDIHLOHMLM);
		if (hCMEGELGGDA != null && hCMEGELGGDA.HPMLIOLJFFH == StageSide.Player1 && this is HPHKNEEAIHA { HHKDFLPHHAJ: not null } hPHKNEEAIHA && hPHKNEEAIHA.HHKDFLPHHAJ.IILPPJKCLIO >= 2)
		{
			switch (DBIMMPGALOB)
			{
			case KIHEDADEILK.Type_Normal:
				hCMEGELGGDA.AMKNLFKIFDO(PEJCAMCAJGM.eNormalKill);
				break;
			case KIHEDADEILK.Type_Cri:
				hCMEGELGGDA.AMKNLFKIFDO(PEJCAMCAJGM.eCritKill);
				break;
			}
		}
		JIECDBCCKME();
	}

	public void BKBJJNAKAGO(bool IMBDBDFDNLH)
	{
		CJDCOAAJIHK = IMBDBDFDNLH;
	}

	public bool CEOFEPLGJKH(uint KDLOGDNAJHF)
	{
		HKGPJAKNMDP hKGPJAKNMDP = KOOOJJNOIMJ(KDLOGDNAJHF);
		if (hKGPJAKNMDP == null)
		{
			Debug.LogError($"ID = {GPNEDNDNELJ} 的单位判断技能禁用状态时发现身上不存在此技能 SkillID = {KDLOGDNAJHF}");
			return false;
		}
		return hKGPJAKNMDP.IFLCLKNNEHP;
	}

	public void GFPKKLILNPG(int LJIIFBFGGDJ)
	{
		KGBBPAOIJAE = LJIIFBFGGDJ;
		PEIMNEINELE.DBKDFKOEEIF.SendMessage(692u, GPNEDNDNELJ, KGBBPAOIJAE);
	}
}
