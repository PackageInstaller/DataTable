using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HOOKCBGHHLC : FNJFJGIKAEC, IMessage<HOOKCBGHHLC>, IMessage, IEquatable<HOOKCBGHHLC>, IDeepCloneable<HOOKCBGHHLC>, OCKHJIPBLAO, IMMGBGDNGKH, ONMBDPMPPGJ
{
	public struct EFINDNGGCDC : IEquatable<EFINDNGGCDC>
	{
		public readonly int JOFKANPGNHN;

		public readonly int GEHDGIPELJC;

		public readonly (int BuffId, int Layer)[] DIKIAIPKKEG;

		public override int GetHashCode()
		{
			return (JOFKANPGNHN * 397) ^ GEHDGIPELJC;
		}

		private static bool AFFKJIEFGCI((int, int)[] ACCGGGPIHAM, (int, int)[] FMDHHEJLPML)
		{
			if (ACCGGGPIHAM == FMDHHEJLPML)
			{
				return true;
			}
			if (ACCGGGPIHAM == null || FMDHHEJLPML == null)
			{
				return false;
			}
			if (ACCGGGPIHAM.Length != FMDHHEJLPML.Length)
			{
				return false;
			}
			for (int i = 0; i < ACCGGGPIHAM.Length; i++)
			{
				if (ACCGGGPIHAM[i].Item1 != FMDHHEJLPML[i].Item1 || ACCGGGPIHAM[i].Item2 != FMDHHEJLPML[i].Item2)
				{
					return false;
				}
			}
			return true;
		}

		public bool Equals(EFINDNGGCDC FAGMGGJEEDO)
		{
			if (JOFKANPGNHN != FAGMGGJEEDO.JOFKANPGNHN || GEHDGIPELJC != FAGMGGJEEDO.GEHDGIPELJC)
			{
				return false;
			}
			return AFFKJIEFGCI(DIKIAIPKKEG, FAGMGGJEEDO.DIKIAIPKKEG);
		}

		public EFINDNGGCDC(int FHHHHHIMABG, int MFEDIPDEJIO, (int, int)[] EJPEBFLLLEB = null)
		{
			JOFKANPGNHN = FHHHHHIMABG;
			GEHDGIPELJC = MFEDIPDEJIO;
			DIKIAIPKKEG = EJPEBFLLLEB;
		}

		public override bool Equals(object BPNAMLNEDMJ)
		{
			if (BPNAMLNEDMJ is EFINDNGGCDC fAGMGGJEEDO)
			{
				return Equals(fAGMGGJEEDO);
			}
			return false;
		}
	}

	private enum IJOGIBMCJPE
	{
		None,
		AnyPositive,
		NoBuff,
		Exact,
		List
	}

	private struct INEPHCGMCGK
	{
		public readonly int JOFKANPGNHN;

		public readonly int GEHDGIPELJC;

		public readonly int DFMDEHALIPB;

		public readonly IJOGIBMCJPE FCJMMGDMNCC;

		public readonly int HJCNLPJBDDI;

		public readonly int[] MKFEHHPFAPG;

		public readonly int HPABHDCNFIK;

		public bool IFFPPDILBLP(EFINDNGGCDC JJHIEGJDPCP, Dictionary<int, int> FDFAEAAMFJK)
		{
			if (JOFKANPGNHN >= 0 && JOFKANPGNHN != JJHIEGJDPCP.JOFKANPGNHN)
			{
				return false;
			}
			if (GEHDGIPELJC >= 0 && GEHDGIPELJC != JJHIEGJDPCP.GEHDGIPELJC)
			{
				return false;
			}
			if (DFMDEHALIPB <= 0 || FCJMMGDMNCC == IJOGIBMCJPE.None)
			{
				return true;
			}
			if (FDFAEAAMFJK == null)
			{
				return false;
			}
			if (FDFAEAAMFJK.TryGetValue(DFMDEHALIPB, out var value))
			{
				return GIMFNIOBEAL(value);
			}
			return GIMFNIOBEAL(0);
		}

		private bool GIMFNIOBEAL(int LCHHGMCGIJH)
		{
			bool flag = LCHHGMCGIJH > 0;
			switch (FCJMMGDMNCC)
			{
			case IJOGIBMCJPE.AnyPositive:
				return flag;
			case IJOGIBMCJPE.NoBuff:
				return !flag;
			case IJOGIBMCJPE.Exact:
				return LCHHGMCGIJH == HJCNLPJBDDI;
			case IJOGIBMCJPE.List:
			{
				int[] mKFEHHPFAPG = MKFEHHPFAPG;
				for (int i = 0; i < mKFEHHPFAPG.Length; i++)
				{
					if (mKFEHHPFAPG[i] == LCHHGMCGIJH)
					{
						return true;
					}
				}
				return false;
			}
			default:
				return false;
			}
		}

		public INEPHCGMCGK(int FHHHHHIMABG, int MFEDIPDEJIO, int IMHPJDJPFNC, string DDGCBOLCCHP, int DPAHHABNHMB)
		{
			JOFKANPGNHN = FHHHHHIMABG;
			GEHDGIPELJC = MFEDIPDEJIO;
			DFMDEHALIPB = IMHPJDJPFNC;
			HPABHDCNFIK = DPAHHABNHMB;
			if (string.IsNullOrEmpty(DDGCBOLCCHP))
			{
				FCJMMGDMNCC = IJOGIBMCJPE.None;
				HJCNLPJBDDI = 0;
				MKFEHHPFAPG = null;
			}
			else if (DDGCBOLCCHP == "-1")
			{
				FCJMMGDMNCC = IJOGIBMCJPE.AnyPositive;
				HJCNLPJBDDI = 0;
				MKFEHHPFAPG = null;
			}
			else if (DDGCBOLCCHP == "0")
			{
				FCJMMGDMNCC = IJOGIBMCJPE.NoBuff;
				HJCNLPJBDDI = 0;
				MKFEHHPFAPG = null;
			}
			else if (DDGCBOLCCHP.Contains("-"))
			{
				FCJMMGDMNCC = IJOGIBMCJPE.List;
				HJCNLPJBDDI = 0;
				string[] array = DDGCBOLCCHP.Split('-');
				MKFEHHPFAPG = new int[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					int.TryParse(array[i], out MKFEHHPFAPG[i]);
				}
			}
			else
			{
				FCJMMGDMNCC = IJOGIBMCJPE.Exact;
				int.TryParse(DDGCBOLCCHP, out HJCNLPJBDDI);
				MKFEHHPFAPG = null;
			}
		}
	}

	[Flags]
	public enum MBGFNIEAKDI
	{
		eNone = 0,
		eNoTrajectory = 1,
		eParabola = 2,
		eHighStaightline = 4,
		eLowMelee = 8,
		eHighMelee = 0x10,
		eLowStaightline = 0x20
	}

	public enum INELGKMGCHB
	{
		eNone,
		eReplace,
		eCombine,
		eSeparate,
		[Description("当主技能释放失败，现在只处理无点位")]
		ActiveWhenMainFailed
	}

	public class NEJIHNOMHJB
	{
		public INELGKMGCHB GBIDLLLDJGL;

		private HOOKCBGHHLC KMCDFOIACMJ;

		[CompilerGenerated]
		private readonly uint KPLPFNAMMNB__BackingField;

		[CompilerGenerated]
		private DKKCLPNLJGG FBDGELNAKPA__BackingField;

		public HOOKCBGHHLC HNOBDDMAMNP => KMCDFOIACMJ;

		public uint GPAOPDMHHFH
		{
			[CompilerGenerated]
			get
			{
				return KPLPFNAMMNB__BackingField;
			}
		}

		public DKKCLPNLJGG HIEBLBNAMPN
		{
			[CompilerGenerated]
			get
			{
				return FBDGELNAKPA__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				FBDGELNAKPA__BackingField = value;
			}
		}

		public BOMJLJFMICM[] NGPFAPGFDPM => KMCDFOIACMJ.JJJJFNFNCAI;

		public NEJIHNOMHJB(uint GHOANJEJADK, string FJPEDDJOIPP)
		{
			KPLPFNAMMNB__BackingField = GHOANJEJADK;
			KMCDFOIACMJ = LKPKEOCIFAI.FHDAGNCLMFK(GHOANJEJADK);
			HIEBLBNAMPN = DKKCLPNLJGG.CPHAJOBJLKL(FJPEDDJOIPP);
		}

		public void GCOIBHGFMOC()
		{
		}
	}

	public struct LCKCJBJFGJD
	{
		public DKKCLPNLJGG MLGAODMLFIH;

		public uint GPAOPDMHHFH;

		public EGMKKKPPMHD KAHDJAMOPAL;

		public LNPAGILKPIN MKIGJMODNKC;
	}

	private static readonly MessageParser<HOOKCBGHHLC> MMNJJHHIGGP = new MessageParser<HOOKCBGHHLC>(() => new HOOKCBGHHLC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PAONLOOIACA = 2;

	private string FKDALLMDMKH = "";

	public const int AJPEJKFMHBP = 3;

	private string GGEIIFPDDLO = "";

	public const int PJDPHKPAECF = 4;

	private bool BEDPBJJGCEI;

	public const int NCPNFIPGNKH = 5;

	private int GBOPPIAIPMP;

	public const int CFHNKGLIMKB = 6;

	private int AOHHOLBEGMC;

	public const int FHBDOBOGIGN = 7;

	private uint KKHBNGGJKPC;

	public const int MPPMBIONDOA = 8;

	private string OFFDNOBANGM = "";

	public const int KKJHBHBHHGC = 9;

	private ulong EJANLFAKBLK;

	public const int CPMLGPOPMJB = 10;

	private int LFCCAOJFICH;

	public const int NANKHOLNCPA = 11;

	private string PFGKLGAANEN = "";

	public const int KNHLKANCDME = 12;

	private JPKBLHJDOAI PABLBJKJNAH;

	public const int LOPDMNNDBPK = 13;

	private uint GFAOKILDIDP;

	public const int ANIIJGBGGLP = 14;

	private uint GMMODNNPGEP;

	public const int MFFGODJAFJK = 15;

	private uint CJKFGDENIMA;

	public const int JGBKCDDACBN = 16;

	private int IABHDFGEIKK;

	public const int OHDLDDKACKN = 17;

	private string OHEKKFEFIIN = "";

	public const int PJBCDNJAGPA = 18;

	private uint CFGPCAAIBAE;

	public const int PHCFALHOJAJ = 19;

	private uint LENMEFLPPPO;

	public const int BELOAJEKJNF = 20;

	private uint ODEGFAHDPNF;

	public const int IEDJDDGLJFN = 21;

	private uint FEPILKPGOGJ;

	public const int PMFPIOCDFJN = 22;

	private uint APDJHFNAKIE;

	public const int IJIICOBDGMC = 23;

	private string EOOFAHPOHKH = "";

	public const int KLKKDEJDHJN = 24;

	private uint PENPNMBMIPM;

	public const int DMNLHNDMPEE = 25;

	private string OBEHFIEPMOH = "";

	public const int FPFAMMGFECD = 26;

	private string DGCFLAINEPE = "";

	public const int FKHILAGLNHN = 27;

	private string CIBANFJJJOI = "";

	public const int IBMABHLKJCE = 28;

	private string LAANMFJECLK = "";

	public const int BHKBNECFGAM = 29;

	private string DONOBGCMGDD = "";

	public const int BDAFFCHIEEE = 30;

	private uint MDKACLEIMAN;

	public const int CGJDLECFNMG = 31;

	private uint JAJJDGPKCFK;

	public const int IKCKHJKOPMJ = 32;

	private uint LKBLFNNENHL;

	public const int HDIBKINLGMM = 33;

	private string CJECPALAAGE = "";

	public const int HGHGLHJHHBJ = 34;

	private uint JJHMNHJCNKL;

	public const int DHCJELLEMHM = 35;

	private static readonly FieldCodec<int> KCCJHLLJLNB = FieldCodec.ForInt32(282u);

	private readonly RepeatedField<int> NFJAEKBOFHB = new RepeatedField<int>();

	public const int EPJOEKICHKB = 36;

	private int JGHHPIEKOFN;

	public const int NMLHAMEGFGA = 37;

	private int LMAJBILOKDK;

	public const int PHIDKMJKBMK = 38;

	private bool OFHDAGOCPJC;

	public const int MDDPHCAJPJE = 39;

	private int NDPAJECPPKF;

	public const int DKDLAPBIOBL = 40;

	private int DPNGFAJMDFE;

	public const int KFGIOEDAODN = 41;

	private string FLIFCNPKPFP = "";

	public const int MBJNDBLKAPO = 42;

	private bool IIFHPAKGPFI;

	public const int IGECHAKIJNF = 43;

	private bool BJAIHONAONJ;

	public const int CCKGLHPPCNN = 44;

	private string KHDHPOMGKPO = "";

	public const int PHJEFGINNLA = 45;

	private int CBJCCELOPIJ;

	public const int CCCBHJCMKNG = 46;

	private uint AHEGBKLHPDJ;

	public const int IIFCONPAAGF = 47;

	private uint PPJOOPGGECA;

	public const int LACCOILNFHG = 48;

	private uint NFGCAGDHMID;

	public const int JIILGJJLIFI = 49;

	private uint CCEMGNLHABE;

	public const int CEPCPOEGHBD = 50;

	private uint ABAPMMCENCA;

	public const int JNBOHOFGHLD = 51;

	private bool GDDHBNPBCEN;

	public const int GFGDNIIBBGC = 52;

	private bool AOLAGAMIJOH;

	public const int GCLAANGPEII = 53;

	private uint HCGCPJABCCC;

	public const int DBDBGDBDMGL = 54;

	private uint OBNFIDGFOGJ;

	public const int CPLOOACFABP = 55;

	private uint PDDBNGDIKIB;

	public const int AAIHHFPOCAO = 56;

	private string PCEADNAGBNH = "";

	public const int LCMKAFAOFCK = 57;

	private bool AHLOCLBCBHB;

	public const int JCAADNONKKF = 58;

	private uint DPBDLNBPIMC;

	public const int KANJDPBHCOG = 59;

	private string LPOKMNDFEBM = "";

	public const int PKEDBBFPEIL = 60;

	private uint KPHHHEMGLIC;

	public const int NBECBELDKFP = 61;

	private uint KCDDOLGGOEG;

	public const int KNAOABEDLKE = 62;

	private int MMLGKAICAME;

	public const int KHDNPLJOFGM = 63;

	private bool PAPBIMMNKFH;

	public const int OECONBNPBFI = 64;

	private int FNHBFIOCNLA;

	public const int POPKLMPJDHG = 65;

	private bool NOFAIGKNLAA;

	public const int FOIBMNIOLAE = 66;

	private uint KMIEJBECDKF;

	public const int DNCIEKLJIBE = 67;

	private int MKFKCBJIJLC;

	public const int CJJMAOAKOBG = 68;

	private bool CAJLMEOIJIH;

	public const int KIPOIMOLOGF = 69;

	private string IHDCDBFEILG = "";

	public const int FGNEJCEIDCP = 70;

	private string IGFMPJPGJBB = "";

	public const int GCLOKNFKHLL = 71;

	private bool MHPJLEOKLIK;

	public const int CJEDHKBCKEG = 72;

	private string NGOHGDIKJBL = "";

	public const int ANENIILLKLM = 73;

	private string DABAMEPOOEM = "";

	public const int DGLHOLINMAO = 74;

	private string GHMEGJMJNKP = "";

	public const int MBLOMFCELGE = 75;

	private string CGMMDMOKPNL = "";

	public const int BOOFOPPAADH = 76;

	private int LKKLDAFFEKJ;

	public const int DHJBKNGMAIA = 77;

	private string AJDKLGHMPNA = "";

	public const int JNJFKNKGHDK = 78;

	private uint JODLAOAPANH;

	public const int PFDAEIHPABG = 79;

	private string ACHCOPIGHJA = "";

	public const int GHJIPPMHCCK = 80;

	private int BLMOAMBKAMD;

	public const int PMBGHLMJELO = 81;

	private int JHJNJHANHGD;

	public DJNKOKAJJMF BHOANNJHGPA;

	private List<INEPHCGMCGK> BBPOOHDJAIB;

	private EFINDNGGCDC OHCGBAMFCOI;

	private EFINDNGGCDC FOJOKDMPKFG;

	private GCBPHKHPKBE BKAIMFNJGDF;

	public MADPBOMAJEK IPFFOPENHFI;

	public MADPBOMAJEK CNFFIKLENGI;

	private int[] LGIELCMEODN;

	private bool MMDOBHPPDEP;

	public MADPBOMAJEK EFCKECFGBJO;

	public MADPBOMAJEK HALKACEDFEP;

	public MADPBOMAJEK PFHJFKCBPHG;

	public List<uint> GFNLOHAAFDH;

	public ENKDLJHMBKJ AIPGLPMNGOF;

	public GDIDJEPPIEM FNGNHJPJPJA;

	public BNHJPKNHGOC IJIKJPIEEGG;

	public ALGDNACNAHL? CHAIHIMEKDB;

	[CompilerGenerated]
	private BOMJLJFMICM[] KNPJEIFMJCC__BackingField;

	[CompilerGenerated]
	private bool EILOMCONLHN__BackingField;

	[CompilerGenerated]
	private bool POGJGDDHPEH__BackingField;

	[CompilerGenerated]
	private bool HDPNBBOJBEF__BackingField;

	[CompilerGenerated]
	private BOMJLJFMICM[] IHKFPKKFFPA__BackingField;

	[CompilerGenerated]
	private Dictionary<uint, NEJIHNOMHJB> MCALAHPPLBP__BackingField;

	[CompilerGenerated]
	private Dictionary<INELGKMGCHB, List<NEJIHNOMHJB>> GHHPHBEHLOC__BackingField;

	[CompilerGenerated]
	private int[] OPJLKMNHGPF__BackingField;

	[CompilerGenerated]
	private int[] LBNAHPHDKON__BackingField;

	private bool AFNJEFMEBMJ;

	public ABDIOCCAKBK AJEBCHOEHBH = ABDIOCCAKBK.KCACOICILOO;

	public DKKCLPNLJGG FKOGEMNIPBN;

	private DKKCLPNLJGG PEPDNKHGJAK;

	private DKKCLPNLJGG AKEIFDGMCFF;

	private DKKCLPNLJGG HCCKAJIACLH;

	private DKKCLPNLJGG DFCKMJGIHFI;

	private IReadOnlyList<LCKCJBJFGJD> BAICBMKAPIL;

	private bool BGNBEOMDLLH;

	[DebuggerNonUserCode]
	public static MessageParser<HOOKCBGHHLC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleSkillReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public string BJHEFOOAEGM
	{
		get
		{
			return FKDALLMDMKH;
		}
		set
		{
			FKDALLMDMKH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KMNFDHDCCIN
	{
		get
		{
			return GGEIIFPDDLO;
		}
		set
		{
			GGEIIFPDDLO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool CGAOMKMPNCE
	{
		get
		{
			return BEDPBJJGCEI;
		}
		set
		{
			BEDPBJJGCEI = value;
		}
	}

	[DebuggerNonUserCode]
	public int JBIKOJNGKIP
	{
		get
		{
			return GBOPPIAIPMP;
		}
		set
		{
			GBOPPIAIPMP = value;
		}
	}

	[DebuggerNonUserCode]
	public int JMPIFFCAGBG
	{
		get
		{
			return AOHHOLBEGMC;
		}
		set
		{
			AOHHOLBEGMC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JBAJNACBLMM
	{
		get
		{
			return KKHBNGGJKPC;
		}
		set
		{
			KKHBNGGJKPC = value;
		}
	}

	[DebuggerNonUserCode]
	public string MANLGMOADAL
	{
		get
		{
			return OFFDNOBANGM;
		}
		set
		{
			OFFDNOBANGM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ulong OBMPCABEPHF
	{
		get
		{
			return EJANLFAKBLK;
		}
		set
		{
			EJANLFAKBLK = value;
		}
	}

	[DebuggerNonUserCode]
	public int NDGCIJLPDHM
	{
		get
		{
			return LFCCAOJFICH;
		}
		set
		{
			LFCCAOJFICH = value;
		}
	}

	[DebuggerNonUserCode]
	public string CNJEPDOLGPO
	{
		get
		{
			return PFGKLGAANEN;
		}
		set
		{
			PFGKLGAANEN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LNFNAJOAEBH
	{
		get
		{
			return PABLBJKJNAH;
		}
		set
		{
			PABLBJKJNAH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NHMNPKLFLLM
	{
		get
		{
			return GFAOKILDIDP;
		}
		set
		{
			GFAOKILDIDP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PMLNPMOKBCA
	{
		get
		{
			return GMMODNNPGEP;
		}
		set
		{
			GMMODNNPGEP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IGPFKLFJLLB
	{
		get
		{
			return CJKFGDENIMA;
		}
		set
		{
			CJKFGDENIMA = value;
		}
	}

	[DebuggerNonUserCode]
	public int OJCCLPHJJGB
	{
		get
		{
			return IABHDFGEIKK;
		}
		set
		{
			IABHDFGEIKK = value;
		}
	}

	[DebuggerNonUserCode]
	public string KMJFHKHIHJC
	{
		get
		{
			return OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint EENKFNCBIMA
	{
		get
		{
			return CFGPCAAIBAE;
		}
		set
		{
			CFGPCAAIBAE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JMKJBPHBFJO
	{
		get
		{
			return LENMEFLPPPO;
		}
		set
		{
			LENMEFLPPPO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LIPANHMCNAN
	{
		get
		{
			return ODEGFAHDPNF;
		}
		set
		{
			ODEGFAHDPNF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MNJOIOEHOLD
	{
		get
		{
			return FEPILKPGOGJ;
		}
		set
		{
			FEPILKPGOGJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ACOOEENMFPF
	{
		get
		{
			return APDJHFNAKIE;
		}
		set
		{
			APDJHFNAKIE = value;
		}
	}

	[DebuggerNonUserCode]
	public string AOEMDNHICCL
	{
		get
		{
			return EOOFAHPOHKH;
		}
		set
		{
			EOOFAHPOHKH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint HFMEINEPBBE
	{
		get
		{
			return PENPNMBMIPM;
		}
		set
		{
			PENPNMBMIPM = value;
		}
	}

	[DebuggerNonUserCode]
	public string GCMPOAKJKEI
	{
		get
		{
			return OBEHFIEPMOH;
		}
		set
		{
			OBEHFIEPMOH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DLNHNEEPNMM
	{
		get
		{
			return DGCFLAINEPE;
		}
		set
		{
			DGCFLAINEPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NHPIJJBGBCP
	{
		get
		{
			return CIBANFJJJOI;
		}
		set
		{
			CIBANFJJJOI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GJOLJHALJAN
	{
		get
		{
			return LAANMFJECLK;
		}
		set
		{
			LAANMFJECLK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MDOPBIHCFDL
	{
		get
		{
			return DONOBGCMGDD;
		}
		set
		{
			DONOBGCMGDD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint ONJDAEOMKNA
	{
		get
		{
			return MDKACLEIMAN;
		}
		set
		{
			MDKACLEIMAN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LMFMNLLOOPJ
	{
		get
		{
			return JAJJDGPKCFK;
		}
		set
		{
			JAJJDGPKCFK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JPEPGMMLEKA
	{
		get
		{
			return LKBLFNNENHL;
		}
		set
		{
			LKBLFNNENHL = value;
		}
	}

	[DebuggerNonUserCode]
	public string MNGEJIMBNBF
	{
		get
		{
			return CJECPALAAGE;
		}
		set
		{
			CJECPALAAGE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint MHPOBCKNJDL
	{
		get
		{
			return JJHMNHJCNKL;
		}
		set
		{
			JJHMNHJCNKL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> KCJGOBPKAEP => NFJAEKBOFHB;

	[DebuggerNonUserCode]
	public int COEBAHCEDBJ
	{
		get
		{
			return JGHHPIEKOFN;
		}
		set
		{
			JGHHPIEKOFN = value;
		}
	}

	[DebuggerNonUserCode]
	public int DACPAJNOGCA
	{
		get
		{
			return LMAJBILOKDK;
		}
		set
		{
			LMAJBILOKDK = value;
		}
	}

	[DebuggerNonUserCode]
	public bool FJGAOLCFJBE
	{
		get
		{
			return OFHDAGOCPJC;
		}
		set
		{
			OFHDAGOCPJC = value;
		}
	}

	[DebuggerNonUserCode]
	public int PEHEBPCNJFG
	{
		get
		{
			return NDPAJECPPKF;
		}
		set
		{
			NDPAJECPPKF = value;
		}
	}

	[DebuggerNonUserCode]
	public int MGIOKPGNOCN
	{
		get
		{
			return DPNGFAJMDFE;
		}
		set
		{
			DPNGFAJMDFE = value;
		}
	}

	[DebuggerNonUserCode]
	public string CNDPJJGDNFF
	{
		get
		{
			return FLIFCNPKPFP;
		}
		set
		{
			FLIFCNPKPFP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool BCEJGFOOLPH
	{
		get
		{
			return IIFHPAKGPFI;
		}
		set
		{
			IIFHPAKGPFI = value;
		}
	}

	[DebuggerNonUserCode]
	public bool OJMGHMENBJF
	{
		get
		{
			return BJAIHONAONJ;
		}
		set
		{
			BJAIHONAONJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string PBAHJMJLNGB
	{
		get
		{
			return KHDHPOMGKPO;
		}
		set
		{
			KHDHPOMGKPO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int GCKKBKIHPHM
	{
		get
		{
			return CBJCCELOPIJ;
		}
		set
		{
			CBJCCELOPIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CLGIDMJCPFC
	{
		get
		{
			return AHEGBKLHPDJ;
		}
		set
		{
			AHEGBKLHPDJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JCLFHNHKGHO
	{
		get
		{
			return PPJOOPGGECA;
		}
		set
		{
			PPJOOPGGECA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AFIIFFHGAHJ
	{
		get
		{
			return NFGCAGDHMID;
		}
		set
		{
			NFGCAGDHMID = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IEDAMFHPGFC
	{
		get
		{
			return CCEMGNLHABE;
		}
		set
		{
			CCEMGNLHABE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IKFCDGBAJMM
	{
		get
		{
			return ABAPMMCENCA;
		}
		set
		{
			ABAPMMCENCA = value;
		}
	}

	[DebuggerNonUserCode]
	public bool PAJHPABFPKB
	{
		get
		{
			return GDDHBNPBCEN;
		}
		set
		{
			GDDHBNPBCEN = value;
		}
	}

	[DebuggerNonUserCode]
	public bool KIOPNCHFKEI
	{
		get
		{
			return AOLAGAMIJOH;
		}
		set
		{
			AOLAGAMIJOH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GECKMFMBGMB
	{
		get
		{
			return HCGCPJABCCC;
		}
		set
		{
			HCGCPJABCCC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint INGDKCPGBKH
	{
		get
		{
			return OBNFIDGFOGJ;
		}
		set
		{
			OBNFIDGFOGJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BIEANDNMDHD
	{
		get
		{
			return PDDBNGDIKIB;
		}
		set
		{
			PDDBNGDIKIB = value;
		}
	}

	[DebuggerNonUserCode]
	public string JAFBHFKADPH
	{
		get
		{
			return PCEADNAGBNH;
		}
		set
		{
			PCEADNAGBNH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool BKPMNKONGAH
	{
		get
		{
			return AHLOCLBCBHB;
		}
		set
		{
			AHLOCLBCBHB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AJJMJILCEEH
	{
		get
		{
			return DPBDLNBPIMC;
		}
		set
		{
			DPBDLNBPIMC = value;
		}
	}

	[DebuggerNonUserCode]
	public string CIONHBIOJKI
	{
		get
		{
			return LPOKMNDFEBM;
		}
		set
		{
			LPOKMNDFEBM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint MKDCKCMOIBK
	{
		get
		{
			return KPHHHEMGLIC;
		}
		set
		{
			KPHHHEMGLIC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KFMCGMKEKBO
	{
		get
		{
			return KCDDOLGGOEG;
		}
		set
		{
			KCDDOLGGOEG = value;
		}
	}

	[DebuggerNonUserCode]
	public int OMLOJEJEKCJ
	{
		get
		{
			return MMLGKAICAME;
		}
		set
		{
			MMLGKAICAME = value;
		}
	}

	[DebuggerNonUserCode]
	public bool POPPMJGCPPO
	{
		get
		{
			return PAPBIMMNKFH;
		}
		set
		{
			PAPBIMMNKFH = value;
		}
	}

	[DebuggerNonUserCode]
	public int GGEHIPPHMCM
	{
		get
		{
			return FNHBFIOCNLA;
		}
		set
		{
			FNHBFIOCNLA = value;
		}
	}

	[DebuggerNonUserCode]
	public bool HNGKMKAPCAO
	{
		get
		{
			return NOFAIGKNLAA;
		}
		set
		{
			NOFAIGKNLAA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JLEALJAPCDD
	{
		get
		{
			return KMIEJBECDKF;
		}
		set
		{
			KMIEJBECDKF = value;
		}
	}

	[DebuggerNonUserCode]
	public int LIFCHOJGGLN
	{
		get
		{
			return MKFKCBJIJLC;
		}
		set
		{
			MKFKCBJIJLC = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CGKADJFCMNF
	{
		get
		{
			return CAJLMEOIJIH;
		}
		set
		{
			CAJLMEOIJIH = value;
		}
	}

	[DebuggerNonUserCode]
	public string FDCGGBBONOA
	{
		get
		{
			return IHDCDBFEILG;
		}
		set
		{
			IHDCDBFEILG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MEJOFNCHJJB
	{
		get
		{
			return IGFMPJPGJBB;
		}
		set
		{
			IGFMPJPGJBB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool NAAHAAALNHI
	{
		get
		{
			return MHPJLEOKLIK;
		}
		set
		{
			MHPJLEOKLIK = value;
		}
	}

	[DebuggerNonUserCode]
	public string GNPIOGIHOPB
	{
		get
		{
			return NGOHGDIKJBL;
		}
		set
		{
			NGOHGDIKJBL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GKABMMGAJFA
	{
		get
		{
			return DABAMEPOOEM;
		}
		set
		{
			DABAMEPOOEM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BELNBKJMMMA
	{
		get
		{
			return GHMEGJMJNKP;
		}
		set
		{
			GHMEGJMJNKP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PHPECHHKDKH
	{
		get
		{
			return CGMMDMOKPNL;
		}
		set
		{
			CGMMDMOKPNL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int ODLGMEOFKCP
	{
		get
		{
			return LKKLDAFFEKJ;
		}
		set
		{
			LKKLDAFFEKJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string HOPHBMDEMLO
	{
		get
		{
			return AJDKLGHMPNA;
		}
		set
		{
			AJDKLGHMPNA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IJCHFLDNJBL
	{
		get
		{
			return JODLAOAPANH;
		}
		set
		{
			JODLAOAPANH = value;
		}
	}

	[DebuggerNonUserCode]
	public string NEFACFECHAD
	{
		get
		{
			return ACHCOPIGHJA;
		}
		set
		{
			ACHCOPIGHJA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int GNJALFFJDMC
	{
		get
		{
			return BLMOAMBKAMD;
		}
		set
		{
			BLMOAMBKAMD = value;
		}
	}

	[DebuggerNonUserCode]
	public int HCMIEDODAEM
	{
		get
		{
			return JHJNJHANHGD;
		}
		set
		{
			JHJNJHANHGD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string OJHGLEKGMBH => BJHEFOOAEGM;

	public string FFFJKFJHHNM => KMNFDHDCCIN;

	public bool GEBCCBHPEGG => CGAOMKMPNCE;

	public int CJKKIJMKKHP => JBIKOJNGKIP;

	public int FHIAKEBHKHK => JMPIFFCAGBG;

	public uint FPJJLKIGCFP => JBAJNACBLMM;

	public string KBDONAPALDD => MANLGMOADAL;

	public ulong LCHEENAAGGA => OBMPCABEPHF;

	public int IMLFBPKEKBA => NDGCIJLPDHM;

	public string JDGGPKGCGLP => CNJEPDOLGPO;

	public JPKBLHJDOAI AEFCDAOLMNB => LNFNAJOAEBH;

	public uint BDEOAKEOHGH => NHMNPKLFLLM;

	public uint LNPMLBNMPAJ => PMLNPMOKBCA;

	public uint PIDPCOGGPBA => IGPFKLFJLLB;

	public int ICMBLMOGINJ => OJCCLPHJJGB;

	public string PLDNADKNAIA => KMJFHKHIHJC;

	public uint FEODOHHPKMC => EENKFNCBIMA;

	public uint DMEJNMGAJAG => JMKJBPHBFJO;

	public uint OIHAHKCDJMG => LIPANHMCNAN;

	public uint ANJJMECMLCM => MNJOIOEHOLD;

	public uint IGBJAGHOKMM => ACOOEENMFPF;

	public string DCJAIDFJCGB => AOEMDNHICCL;

	public uint FJGNLLKNIHD => HFMEINEPBBE;

	public string AKBCMAECIMG => GCMPOAKJKEI;

	public string LOAHMCHNFJN => DLNHNEEPNMM;

	public string DNLKIGKBACJ => NHPIJJBGBCP;

	public string LACNOBPCKDP => GJOLJHALJAN;

	public string KMOOIECFIIH => MDOPBIHCFDL;

	public uint HMBKFOKLGIP => ONJDAEOMKNA;

	public uint FNCNCBJOBGL => LMFMNLLOOPJ;

	public uint OAIJOHLLKAF => JPEPGMMLEKA;

	public string BODFFHBGOKO => MNGEJIMBNBF;

	public uint OIANFKMHNNL => MHPOBCKNJDL;

	public RepeatedField<int> FJIJKFHEKBM => KCJGOBPKAEP;

	public int KDBOAMOBOAE => COEBAHCEDBJ;

	public int FBEDMAPNHJP => DACPAJNOGCA;

	public bool CGNNAOKCKDE => FJGAOLCFJBE;

	public int IMEBBOMLAKD => PEHEBPCNJFG;

	public int LCCBMPACPNB => MGIOKPGNOCN;

	public string LCDPGOLLDHA => CNDPJJGDNFF;

	public bool CAIJCMGKEEC => BCEJGFOOLPH;

	public bool EBLHDHPLOAN => OJMGHMENBJF;

	public string LNHAGFAKMHN => PBAHJMJLNGB;

	public int JBKELCOFPOO => GCKKBKIHPHM;

	public uint IHKIIPCLLKM => CLGIDMJCPFC;

	public uint KICADGKLMMI => JCLFHNHKGHO;

	public uint OAJMOPCBFPF => AFIIFFHGAHJ;

	public uint DEPNHMODDPD => IEDAMFHPGFC;

	public uint HJKHENBIENA => IKFCDGBAJMM;

	public bool IIBOMNEHJBF => PAJHPABFPKB;

	public bool HJAEKOJEJPF => KIOPNCHFKEI;

	public uint MLLFNJBPIPG => GECKMFMBGMB;

	public uint AMIEDHIKNPD => INGDKCPGBKH;

	public uint MFBLBOMGNHL => BIEANDNMDHD;

	public string IIKCOCHEDKM => JAFBHFKADPH;

	public bool GLIDOHHBBPO => BKPMNKONGAH;

	public uint LEAJBMAEGOM => AJJMJILCEEH;

	public string CCEOGCADOLO => CIONHBIOJKI;

	public uint MEGJMOOCLBB => MKDCKCMOIBK;

	public uint JDHEMFEOCDN => KFMCGMKEKBO;

	public int APENKHGEBHG => OMLOJEJEKCJ;

	public bool DDBOCCAJKBG => POPPMJGCPPO;

	public int OAALCIPIHFF => GGEHIPPHMCM;

	public bool FAAENPPKJJM => HNGKMKAPCAO;

	public uint KGCKHCNDMEL => JLEALJAPCDD;

	public int KOGJLAMFION => LIFCHOJGGLN;

	public bool OAPIFFAHNFF => CGKADJFCMNF;

	public string FADLPEALPHA => FDCGGBBONOA;

	public string JMLGFFGAOFA => MEJOFNCHJJB;

	public bool PNBJABBJELI => NAAHAAALNHI;

	public string BHPDHCNKLLN => GNPIOGIHOPB;

	public string MLLAIABOMGB => GKABMMGAJFA;

	public string OFOLPANFNPP => BELNBKJMMMA;

	public string OAEMPGKCANP => PHPECHHKDKH;

	public int JAEKCOFDCHM => ODLGMEOFKCP;

	public string DGHKFPHJEND => HOPHBMDEMLO;

	public uint DOBCPFILOAM => IJCHFLDNJBL;

	public string IIBOECIAJMN => NEFACFECHAD;

	public int JNLKMGFJKDD => GNJALFFJDMC;

	public int NOFNBLGAKIJ => HCMIEDODAEM;

	public int[] AMEGPEIIJCD
	{
		get
		{
			if (LGIELCMEODN != null)
			{
				return LGIELCMEODN;
			}
			if (GEGFPOOFMCO.BNBNDEMJHBP == string.Empty)
			{
				LGIELCMEODN = Array.Empty<int>();
				return LGIELCMEODN;
			}
			string[] array = GEGFPOOFMCO.BNBNDEMJHBP.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			LGIELCMEODN = new int[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				OGMHDLJIGCH.PDLDPGJKMDJ aCCGGGPIHAM = array[i].BBIDCLOJABF();
				if (OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(aCCGGGPIHAM) > 0)
				{
					LGIELCMEODN[i] = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(aCCGGGPIHAM);
				}
			}
			return LGIELCMEODN;
		}
	}

	public GCBPHKHPKBE GEGFPOOFMCO
	{
		get
		{
			if (!OHCGBAMFCOI.Equals(FOJOKDMPKFG) || BKAIMFNJGDF == null)
			{
				OHCGBAMFCOI = FOJOKDMPKFG;
				BKAIMFNJGDF = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(LKCNBCBGFCA(OHCGBAMFCOI), ignoreEmpty: true);
				if (BKAIMFNJGDF == null)
				{
					BKAIMFNJGDF = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(10000L);
					IPFFOPENHFI = HALKACEDFEP;
					CNFFIKLENGI = EFCKECFGBJO;
				}
				else
				{
					if (BKAIMFNJGDF.BOHCDIIMOKC != 0)
					{
						IPFFOPENHFI = new MADPBOMAJEK((byte)BKAIMFNJGDF.BOHCDIIMOKC, BKAIMFNJGDF.GJFGIAIOLKJ);
					}
					else
					{
						IPFFOPENHFI = HALKACEDFEP;
					}
					if (BKAIMFNJGDF.CGAOMKMPNCE != 0)
					{
						CNFFIKLENGI = new MADPBOMAJEK((byte)BKAIMFNJGDF.CGAOMKMPNCE, BKAIMFNJGDF.DEIINNJKLLM);
					}
					else
					{
						CNFFIKLENGI = EFCKECFGBJO;
					}
				}
			}
			return BKAIMFNJGDF;
		}
	}

	public JPKBLHJDOAI MOLMKCBPIAH => LOFOELMBDBM;

	public JPKBLHJDOAI LOFOELMBDBM => GEGFPOOFMCO.MOLMKCBPIAH;

	public JPKBLHJDOAI GJIKBDMDBJE => ODOBCCGIBNF;

	public JPKBLHJDOAI ODOBCCGIBNF => GEGFPOOFMCO.GJIKBDMDBJE;

	public JPKBLHJDOAI CBKAMNBKFLA => JNKJGPLPKNN;

	public JPKBLHJDOAI JNKJGPLPKNN => GEGFPOOFMCO.CBKAMNBKFLA;

	public string EKLCJLPPFLD => BJOBIPGAPOE;

	public string BJOBIPGAPOE => GEGFPOOFMCO.EKLCJLPPFLD;

	public JPKBLHJDOAI HPIGAGAJMOG => OLCEPMPOFGP;

	public JPKBLHJDOAI OLCEPMPOFGP => GEGFPOOFMCO.HPIGAGAJMOG;

	public uint CBLHHMLLKCE => JJDBINEHHEK;

	public uint JJDBINEHHEK => GEGFPOOFMCO.CBLHHMLLKCE;

	public string GPCAEFFCAME => HJANMMINPGN;

	public string HJANMMINPGN => GEGFPOOFMCO.GPCAEFFCAME;

	public bool MPKBOCMHDFK => AEGDNCGFHCD;

	public bool AEGDNCGFHCD => GEGFPOOFMCO.MPKBOCMHDFK;

	public bool FKMENEFHHNM
	{
		get
		{
			if (FNBMEADLJEF)
			{
				return IDICMKIKCGB == 99;
			}
			return false;
		}
	}

	public bool FNBMEADLJEF => LFPJDEMLLCC;

	public bool LFPJDEMLLCC => GEGFPOOFMCO.FNBMEADLJEF;

	public uint HAFCLKBFAPJ => INPBCOFFDBE;

	public uint INPBCOFFDBE => GEGFPOOFMCO.HAFCLKBFAPJ;

	public int PMKMABBPHLP => LCHHGFLLBGO;

	public int LCHHGFLLBGO => GEGFPOOFMCO.PMKMABBPHLP;

	public JPKBLHJDOAI NOGKAAPIKFP => JPINLMMEIFF;

	public JPKBLHJDOAI JPINLMMEIFF => GEGFPOOFMCO.JPINLMMEIFF;

	public int IDICMKIKCGB => OMFMEJFDJAP;

	public int OMFMEJFDJAP => GEGFPOOFMCO.IDICMKIKCGB;

	public bool PHOIOIIFILL => BHOANNJHGPA.PHOIOIIFILL;

	public bool KFCKABAFKBK => BHOANNJHGPA.KFCKABAFKBK;

	public bool IIJDDKLAGPB => BHOANNJHGPA.IIJDDKLAGPB;

	public bool LIIKCLJGIPC => BHOANNJHGPA.LIIKCLJGIPC;

	public bool JNJFMMKFJDK => BHOANNJHGPA.JNJFMMKFJDK;

	public bool GEGBBEHOGAB => BHOANNJHGPA.GEGBBEHOGAB;

	public bool LEEALAMCMKJ => BHOANNJHGPA.LEEALAMCMKJ;

	public bool BHKGCCIHBCB => BHOANNJHGPA.BHKGCCIHBCB;

	public bool LEIBJPICGCB => BHOANNJHGPA.LEIBJPICGCB;

	public bool LKCGJIDKNHG => BHOANNJHGPA.LKCGJIDKNHG;

	public bool FCFKNNINBFJ => BHOANNJHGPA.FCFKNNINBFJ;

	public bool HIIGFLOAKBP => BHOANNJHGPA.HIIGFLOAKBP;

	public bool FAHFKGGGCDK => BHOANNJHGPA.FAHFKGGGCDK;

	public bool AHMOMJHBDLN => BHOANNJHGPA.AHMOMJHBDLN;

	public bool MCFMKKCDEAN => BHOANNJHGPA.MCFMKKCDEAN;

	public bool IMOIABNBOED => BHOANNJHGPA.IMOIABNBOED;

	public bool EPICLGCBHEC => BHOANNJHGPA.EPICLGCBHEC;

	public bool JHPFJALHPFC => BHOANNJHGPA.JHPFJALHPFC;

	public bool KIHOKGOCNKK => (OJCCLPHJJGB & 4) != 0;

	public bool JCDANKGLFGO => (OJCCLPHJJGB & 8) != 0;

	public bool LBDFNPGMHDP => (OJCCLPHJJGB & 2) != 0;

	public bool IMGLOMBBKPB => (OJCCLPHJJGB & 1) != 0;

	public bool GLHKCKDKLBA => (OJCCLPHJJGB & 0x10) != 0;

	public bool EFPLBPNHJGG => (OJCCLPHJJGB & 0x20) != 0;

	public bool LGFDPAOGCJG => (OJCCLPHJJGB & 0x40) != 0;

	public bool CHNHMJAEIFP => (OJCCLPHJJGB & 0x100) != 0;

	public bool LPDKENDEJAO => (OJCCLPHJJGB & 0x200) != 0;

	public bool NMEHPIPMAIK => (OJCCLPHJJGB & 0x4000) != 0;

	public bool HBAABMLKOPM => (OJCCLPHJJGB & 0x8000) != 0;

	public BOMJLJFMICM[] ONDEHPNLJNA
	{
		[CompilerGenerated]
		get
		{
			return KNPJEIFMJCC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KNPJEIFMJCC__BackingField = value;
		}
	}

	public bool CCDPDKEJCNB
	{
		[CompilerGenerated]
		get
		{
			return EILOMCONLHN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EILOMCONLHN__BackingField = value;
		}
	}

	public bool EBDCHBBIBIG
	{
		[CompilerGenerated]
		get
		{
			return POGJGDDHPEH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			POGJGDDHPEH__BackingField = value;
		}
	}

	public bool MIGCFPLDOCP
	{
		[CompilerGenerated]
		get
		{
			return HDPNBBOJBEF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HDPNBBOJBEF__BackingField = value;
		}
	}

	public BOMJLJFMICM[] JJJJFNFNCAI
	{
		[CompilerGenerated]
		get
		{
			return IHKFPKKFFPA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IHKFPKKFFPA__BackingField = value;
		}
	}

	public Dictionary<uint, NEJIHNOMHJB> LNLMNCEIODF
	{
		[CompilerGenerated]
		get
		{
			return MCALAHPPLBP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MCALAHPPLBP__BackingField = value;
		}
	}

	public Dictionary<INELGKMGCHB, List<NEJIHNOMHJB>> IBMDJBHLJBM
	{
		[CompilerGenerated]
		get
		{
			return GHHPHBEHLOC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GHHPHBEHLOC__BackingField = value;
		}
	}

	public int[] EFBHPJFJBMC
	{
		[CompilerGenerated]
		get
		{
			return OPJLKMNHGPF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OPJLKMNHGPF__BackingField = value;
		}
	}

	public int[] LHAGANMAHNH
	{
		[CompilerGenerated]
		get
		{
			return LBNAHPHDKON__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LBNAHPHDKON__BackingField = value;
		}
	}

	public bool JAPKOCBDLLH
	{
		get
		{
			if (JLEALJAPCDD == 0)
			{
				return IJIKJPIEEGG == BNHJPKNHGOC.Ricochet;
			}
			return true;
		}
	}

	public DKKCLPNLJGG PBLHODKLDEK => FKOGEMNIPBN;

	public bool MIPELPHMBBM
	{
		get
		{
			if (FNGNHJPJPJA != GDIDJEPPIEM.PassiveAccessories && FNGNHJPJPJA != GDIDJEPPIEM.PassiveGift && FNGNHJPJPJA != GDIDJEPPIEM.PassiveSelf && FNGNHJPJPJA != GDIDJEPPIEM.PassiveSelfOnly && FNGNHJPJPJA != GDIDJEPPIEM.PassiveWeapon)
			{
				return FNGNHJPJPJA == GDIDJEPPIEM.SpecialPassiveSkill;
			}
			return true;
		}
	}

	public bool GAMDLJPOOFN
	{
		get
		{
			if (FNGNHJPJPJA != GDIDJEPPIEM.Manual && FNGNHJPJPJA != GDIDJEPPIEM.Fire && FNGNHJPJPJA != GDIDJEPPIEM.ActiveOne && FNGNHJPJPJA != GDIDJEPPIEM.ActiveTwo && FNGNHJPJPJA != GDIDJEPPIEM.ActiveThree && FNGNHJPJPJA != GDIDJEPPIEM.ActiveFour && FNGNHJPJPJA != GDIDJEPPIEM.ActiveFive && FNGNHJPJPJA != GDIDJEPPIEM.ActiveSix)
			{
				return FNGNHJPJPJA == GDIDJEPPIEM.ActiveSeven;
			}
			return true;
		}
	}

	public bool PPILGABAILJ => BHOANNJHGPA.PPILGABAILJ;

	public bool NCJLPKGJHED => NDGCIJLPDHM == 10000;

	public DKKCLPNLJGG HNAPKAEDFAG
	{
		get
		{
			if (PEPDNKHGJAK == null)
			{
				PEPDNKHGJAK = DKKCLPNLJGG.CPHAJOBJLKL(CNJEPDOLGPO);
			}
			return PEPDNKHGJAK;
		}
	}

	public DKKCLPNLJGG KKADEPCIHFH
	{
		get
		{
			if (AKEIFDGMCFF == null)
			{
				AKEIFDGMCFF = DKKCLPNLJGG.CPHAJOBJLKL(DLNHNEEPNMM);
			}
			return AKEIFDGMCFF;
		}
	}

	public DKKCLPNLJGG COAFIINBAPH
	{
		get
		{
			if (HCCKAJIACLH == null)
			{
				HCCKAJIACLH = DKKCLPNLJGG.CPHAJOBJLKL(CNDPJJGDNFF);
			}
			return HCCKAJIACLH;
		}
	}

	public DKKCLPNLJGG KBBLIDEILMJ
	{
		get
		{
			if (DFCKMJGIHFI == null)
			{
				DFCKMJGIHFI = DKKCLPNLJGG.CPHAJOBJLKL(NEFACFECHAD);
			}
			return DFCKMJGIHFI;
		}
	}

	public bool FNHCHAGGACE
	{
		get
		{
			if (NLAEOOEAOAH.Count > 0)
			{
				return !CHAIHIMEKDB.HasValue;
			}
			return false;
		}
	}

	public IReadOnlyList<LCKCJBJFGJD> NLAEOOEAOAH
	{
		get
		{
			if (!BGNBEOMDLLH)
			{
				BLDJFBMHDDI();
			}
			return BAICBMKAPIL;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HOOKCBGHHLC);
	}

	public uint DKDMNLFOMAN(EFINDNGGCDC JJHIEGJDPCP)
	{
		FOJOKDMPKFG = JJHIEGJDPCP;
		return GEGFPOOFMCO.HAFCLKBFAPJ;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				BJHEFOOAEGM = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				KMNFDHDCCIN = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				CGAOMKMPNCE = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				JBIKOJNGKIP = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				JMPIFFCAGBG = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				JBAJNACBLMM = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				MANLGMOADAL = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				OBMPCABEPHF = NJLELAOLJLP.ReadUInt64();
				break;
			case 80u:
				NDGCIJLPDHM = NJLELAOLJLP.ReadInt32();
				break;
			case 90u:
				CNJEPDOLGPO = NJLELAOLJLP.ReadString();
				break;
			case 98u:
				if (PABLBJKJNAH == null)
				{
					PABLBJKJNAH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PABLBJKJNAH);
				break;
			case 104u:
				NHMNPKLFLLM = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				PMLNPMOKBCA = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				IGPFKLFJLLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				OJCCLPHJJGB = NJLELAOLJLP.ReadInt32();
				break;
			case 138u:
				KMJFHKHIHJC = NJLELAOLJLP.ReadString();
				break;
			case 144u:
				EENKFNCBIMA = NJLELAOLJLP.ReadUInt32();
				break;
			case 152u:
				JMKJBPHBFJO = NJLELAOLJLP.ReadUInt32();
				break;
			case 160u:
				LIPANHMCNAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 168u:
				MNJOIOEHOLD = NJLELAOLJLP.ReadUInt32();
				break;
			case 176u:
				ACOOEENMFPF = NJLELAOLJLP.ReadUInt32();
				break;
			case 186u:
				AOEMDNHICCL = NJLELAOLJLP.ReadString();
				break;
			case 192u:
				HFMEINEPBBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 202u:
				GCMPOAKJKEI = NJLELAOLJLP.ReadString();
				break;
			case 210u:
				DLNHNEEPNMM = NJLELAOLJLP.ReadString();
				break;
			case 218u:
				NHPIJJBGBCP = NJLELAOLJLP.ReadString();
				break;
			case 226u:
				GJOLJHALJAN = NJLELAOLJLP.ReadString();
				break;
			case 234u:
				MDOPBIHCFDL = NJLELAOLJLP.ReadString();
				break;
			case 240u:
				ONJDAEOMKNA = NJLELAOLJLP.ReadUInt32();
				break;
			case 248u:
				LMFMNLLOOPJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 256u:
				JPEPGMMLEKA = NJLELAOLJLP.ReadUInt32();
				break;
			case 266u:
				MNGEJIMBNBF = NJLELAOLJLP.ReadString();
				break;
			case 272u:
				MHPOBCKNJDL = NJLELAOLJLP.ReadUInt32();
				break;
			case 280u:
			case 282u:
				NFJAEKBOFHB.AddEntriesFrom(NJLELAOLJLP, KCCJHLLJLNB);
				break;
			case 288u:
				COEBAHCEDBJ = NJLELAOLJLP.ReadInt32();
				break;
			case 296u:
				DACPAJNOGCA = NJLELAOLJLP.ReadInt32();
				break;
			case 304u:
				FJGAOLCFJBE = NJLELAOLJLP.ReadBool();
				break;
			case 312u:
				PEHEBPCNJFG = NJLELAOLJLP.ReadInt32();
				break;
			case 320u:
				MGIOKPGNOCN = NJLELAOLJLP.ReadInt32();
				break;
			case 330u:
				CNDPJJGDNFF = NJLELAOLJLP.ReadString();
				break;
			case 336u:
				BCEJGFOOLPH = NJLELAOLJLP.ReadBool();
				break;
			case 344u:
				OJMGHMENBJF = NJLELAOLJLP.ReadBool();
				break;
			case 354u:
				PBAHJMJLNGB = NJLELAOLJLP.ReadString();
				break;
			case 360u:
				GCKKBKIHPHM = NJLELAOLJLP.ReadInt32();
				break;
			case 368u:
				CLGIDMJCPFC = NJLELAOLJLP.ReadUInt32();
				break;
			case 376u:
				JCLFHNHKGHO = NJLELAOLJLP.ReadUInt32();
				break;
			case 384u:
				AFIIFFHGAHJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 392u:
				IEDAMFHPGFC = NJLELAOLJLP.ReadUInt32();
				break;
			case 400u:
				IKFCDGBAJMM = NJLELAOLJLP.ReadUInt32();
				break;
			case 408u:
				PAJHPABFPKB = NJLELAOLJLP.ReadBool();
				break;
			case 416u:
				KIOPNCHFKEI = NJLELAOLJLP.ReadBool();
				break;
			case 424u:
				GECKMFMBGMB = NJLELAOLJLP.ReadUInt32();
				break;
			case 432u:
				INGDKCPGBKH = NJLELAOLJLP.ReadUInt32();
				break;
			case 440u:
				BIEANDNMDHD = NJLELAOLJLP.ReadUInt32();
				break;
			case 450u:
				JAFBHFKADPH = NJLELAOLJLP.ReadString();
				break;
			case 456u:
				BKPMNKONGAH = NJLELAOLJLP.ReadBool();
				break;
			case 464u:
				AJJMJILCEEH = NJLELAOLJLP.ReadUInt32();
				break;
			case 474u:
				CIONHBIOJKI = NJLELAOLJLP.ReadString();
				break;
			case 480u:
				MKDCKCMOIBK = NJLELAOLJLP.ReadUInt32();
				break;
			case 488u:
				KFMCGMKEKBO = NJLELAOLJLP.ReadUInt32();
				break;
			case 496u:
				OMLOJEJEKCJ = NJLELAOLJLP.ReadInt32();
				break;
			case 504u:
				POPPMJGCPPO = NJLELAOLJLP.ReadBool();
				break;
			case 512u:
				GGEHIPPHMCM = NJLELAOLJLP.ReadInt32();
				break;
			case 520u:
				HNGKMKAPCAO = NJLELAOLJLP.ReadBool();
				break;
			case 528u:
				JLEALJAPCDD = NJLELAOLJLP.ReadUInt32();
				break;
			case 536u:
				LIFCHOJGGLN = NJLELAOLJLP.ReadInt32();
				break;
			case 544u:
				CGKADJFCMNF = NJLELAOLJLP.ReadBool();
				break;
			case 554u:
				FDCGGBBONOA = NJLELAOLJLP.ReadString();
				break;
			case 562u:
				MEJOFNCHJJB = NJLELAOLJLP.ReadString();
				break;
			case 568u:
				NAAHAAALNHI = NJLELAOLJLP.ReadBool();
				break;
			case 578u:
				GNPIOGIHOPB = NJLELAOLJLP.ReadString();
				break;
			case 586u:
				GKABMMGAJFA = NJLELAOLJLP.ReadString();
				break;
			case 594u:
				BELNBKJMMMA = NJLELAOLJLP.ReadString();
				break;
			case 602u:
				PHPECHHKDKH = NJLELAOLJLP.ReadString();
				break;
			case 608u:
				ODLGMEOFKCP = NJLELAOLJLP.ReadInt32();
				break;
			case 618u:
				HOPHBMDEMLO = NJLELAOLJLP.ReadString();
				break;
			case 624u:
				IJCHFLDNJBL = NJLELAOLJLP.ReadUInt32();
				break;
			case 634u:
				NEFACFECHAD = NJLELAOLJLP.ReadString();
				break;
			case 640u:
				GNJALFFJDMC = NJLELAOLJLP.ReadInt32();
				break;
			case 648u:
				HCMIEDODAEM = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public HOOKCBGHHLC()
	{
	}

	[DebuggerNonUserCode]
	public HOOKCBGHHLC(HOOKCBGHHLC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FKDALLMDMKH = FAGMGGJEEDO.FKDALLMDMKH;
		GGEIIFPDDLO = FAGMGGJEEDO.GGEIIFPDDLO;
		BEDPBJJGCEI = FAGMGGJEEDO.BEDPBJJGCEI;
		GBOPPIAIPMP = FAGMGGJEEDO.GBOPPIAIPMP;
		AOHHOLBEGMC = FAGMGGJEEDO.AOHHOLBEGMC;
		KKHBNGGJKPC = FAGMGGJEEDO.KKHBNGGJKPC;
		OFFDNOBANGM = FAGMGGJEEDO.OFFDNOBANGM;
		EJANLFAKBLK = FAGMGGJEEDO.EJANLFAKBLK;
		LFCCAOJFICH = FAGMGGJEEDO.LFCCAOJFICH;
		PFGKLGAANEN = FAGMGGJEEDO.PFGKLGAANEN;
		LNFNAJOAEBH = ((FAGMGGJEEDO.PABLBJKJNAH != null) ? FAGMGGJEEDO.LNFNAJOAEBH.Clone() : null);
		GFAOKILDIDP = FAGMGGJEEDO.GFAOKILDIDP;
		GMMODNNPGEP = FAGMGGJEEDO.GMMODNNPGEP;
		CJKFGDENIMA = FAGMGGJEEDO.CJKFGDENIMA;
		IABHDFGEIKK = FAGMGGJEEDO.IABHDFGEIKK;
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
		CFGPCAAIBAE = FAGMGGJEEDO.CFGPCAAIBAE;
		LENMEFLPPPO = FAGMGGJEEDO.LENMEFLPPPO;
		ODEGFAHDPNF = FAGMGGJEEDO.ODEGFAHDPNF;
		FEPILKPGOGJ = FAGMGGJEEDO.FEPILKPGOGJ;
		APDJHFNAKIE = FAGMGGJEEDO.APDJHFNAKIE;
		EOOFAHPOHKH = FAGMGGJEEDO.EOOFAHPOHKH;
		PENPNMBMIPM = FAGMGGJEEDO.PENPNMBMIPM;
		OBEHFIEPMOH = FAGMGGJEEDO.OBEHFIEPMOH;
		DGCFLAINEPE = FAGMGGJEEDO.DGCFLAINEPE;
		CIBANFJJJOI = FAGMGGJEEDO.CIBANFJJJOI;
		LAANMFJECLK = FAGMGGJEEDO.LAANMFJECLK;
		DONOBGCMGDD = FAGMGGJEEDO.DONOBGCMGDD;
		MDKACLEIMAN = FAGMGGJEEDO.MDKACLEIMAN;
		JAJJDGPKCFK = FAGMGGJEEDO.JAJJDGPKCFK;
		LKBLFNNENHL = FAGMGGJEEDO.LKBLFNNENHL;
		CJECPALAAGE = FAGMGGJEEDO.CJECPALAAGE;
		JJHMNHJCNKL = FAGMGGJEEDO.JJHMNHJCNKL;
		NFJAEKBOFHB = FAGMGGJEEDO.NFJAEKBOFHB.Clone();
		JGHHPIEKOFN = FAGMGGJEEDO.JGHHPIEKOFN;
		LMAJBILOKDK = FAGMGGJEEDO.LMAJBILOKDK;
		OFHDAGOCPJC = FAGMGGJEEDO.OFHDAGOCPJC;
		NDPAJECPPKF = FAGMGGJEEDO.NDPAJECPPKF;
		DPNGFAJMDFE = FAGMGGJEEDO.DPNGFAJMDFE;
		FLIFCNPKPFP = FAGMGGJEEDO.FLIFCNPKPFP;
		IIFHPAKGPFI = FAGMGGJEEDO.IIFHPAKGPFI;
		BJAIHONAONJ = FAGMGGJEEDO.BJAIHONAONJ;
		KHDHPOMGKPO = FAGMGGJEEDO.KHDHPOMGKPO;
		CBJCCELOPIJ = FAGMGGJEEDO.CBJCCELOPIJ;
		AHEGBKLHPDJ = FAGMGGJEEDO.AHEGBKLHPDJ;
		PPJOOPGGECA = FAGMGGJEEDO.PPJOOPGGECA;
		NFGCAGDHMID = FAGMGGJEEDO.NFGCAGDHMID;
		CCEMGNLHABE = FAGMGGJEEDO.CCEMGNLHABE;
		ABAPMMCENCA = FAGMGGJEEDO.ABAPMMCENCA;
		GDDHBNPBCEN = FAGMGGJEEDO.GDDHBNPBCEN;
		AOLAGAMIJOH = FAGMGGJEEDO.AOLAGAMIJOH;
		HCGCPJABCCC = FAGMGGJEEDO.HCGCPJABCCC;
		OBNFIDGFOGJ = FAGMGGJEEDO.OBNFIDGFOGJ;
		PDDBNGDIKIB = FAGMGGJEEDO.PDDBNGDIKIB;
		PCEADNAGBNH = FAGMGGJEEDO.PCEADNAGBNH;
		AHLOCLBCBHB = FAGMGGJEEDO.AHLOCLBCBHB;
		DPBDLNBPIMC = FAGMGGJEEDO.DPBDLNBPIMC;
		LPOKMNDFEBM = FAGMGGJEEDO.LPOKMNDFEBM;
		KPHHHEMGLIC = FAGMGGJEEDO.KPHHHEMGLIC;
		KCDDOLGGOEG = FAGMGGJEEDO.KCDDOLGGOEG;
		MMLGKAICAME = FAGMGGJEEDO.MMLGKAICAME;
		PAPBIMMNKFH = FAGMGGJEEDO.PAPBIMMNKFH;
		FNHBFIOCNLA = FAGMGGJEEDO.FNHBFIOCNLA;
		NOFAIGKNLAA = FAGMGGJEEDO.NOFAIGKNLAA;
		KMIEJBECDKF = FAGMGGJEEDO.KMIEJBECDKF;
		MKFKCBJIJLC = FAGMGGJEEDO.MKFKCBJIJLC;
		CAJLMEOIJIH = FAGMGGJEEDO.CAJLMEOIJIH;
		IHDCDBFEILG = FAGMGGJEEDO.IHDCDBFEILG;
		IGFMPJPGJBB = FAGMGGJEEDO.IGFMPJPGJBB;
		MHPJLEOKLIK = FAGMGGJEEDO.MHPJLEOKLIK;
		NGOHGDIKJBL = FAGMGGJEEDO.NGOHGDIKJBL;
		DABAMEPOOEM = FAGMGGJEEDO.DABAMEPOOEM;
		GHMEGJMJNKP = FAGMGGJEEDO.GHMEGJMJNKP;
		CGMMDMOKPNL = FAGMGGJEEDO.CGMMDMOKPNL;
		LKKLDAFFEKJ = FAGMGGJEEDO.LKKLDAFFEKJ;
		AJDKLGHMPNA = FAGMGGJEEDO.AJDKLGHMPNA;
		JODLAOAPANH = FAGMGGJEEDO.JODLAOAPANH;
		ACHCOPIGHJA = FAGMGGJEEDO.ACHCOPIGHJA;
		BLMOAMBKAMD = FAGMGGJEEDO.BLMOAMBKAMD;
		JHJNJHANHGD = FAGMGGJEEDO.JHJNJHANHGD;
	}

	public JPKBLHJDOAI CPMAFHKJNGC(EFINDNGGCDC JJHIEGJDPCP)
	{
		FOJOKDMPKFG = JJHIEGJDPCP;
		return GEGFPOOFMCO.GJIKBDMDBJE;
	}

	private void NBNJPFLNIII()
	{
		BOMJLJFMICM[] array = JJJJFNFNCAI;
		foreach (BOMJLJFMICM bOMJLJFMICM in array)
		{
			if (bOMJLJFMICM.NLCEOGLCJCH == PJMGLJMCBAL.TeleportOther)
			{
				KBIFHFAKGBE kBIFHFAKGBE = (KBIFHFAKGBE)bOMJLJFMICM;
				if (!kBIFHFAKGBE.CLALJNHHMCA)
				{
					CHAIHIMEKDB = new ALGDNACNAHL
					{
						FCAIJKDEKHF = 
						{
							IGPFKLFJLLB = (HLPFMODOINK)kBIFHFAKGBE.OJCCLPHJJGB,
							HALKACEDFEP = new MADPBOMAJEK((byte)kBIFHFAKGBE.AKMIHLBIKOH, kBIFHFAKGBE.ACOOEENMFPF, FOLNGIKNDAM.GLJPJKMCGDD[0])
						},
						GDMLLGDPGJO = kBIFHFAKGBE.GDMLLGDPGJO,
						EHKEKDPHHIF = kBIFHFAKGBE.EHKEKDPHHIF,
						ALFNCBELBMB = kBIFHFAKGBE.ALFNCBELBMB,
						FODFFADPLDA = kBIFHFAKGBE.FODFFADPLDA
					};
				}
				break;
			}
		}
	}

	private void JMAPMKLCHMF()
	{
		string[] gGHJJLHEDNI = PLDNADKNAIA.DJBJBDBOEHC(FOLNGIKNDAM.BMJKGGMKMKC);
		gGHJJLHEDNI = FLEFOIMCGJC(gGHJJLHEDNI);
		if (JJJJFNFNCAI == null)
		{
			JJJJFNFNCAI = new BOMJLJFMICM[gGHJJLHEDNI.Length];
			LKPKEOCIFAI.GJIEJHPBHKJ(JJJJFNFNCAI, gGHJJLHEDNI);
		}
	}

	public void Init()
	{
		FNGNHJPJPJA = (GDIDJEPPIEM)JBIKOJNGKIP;
		IJIKJPIEEGG = (BNHJPKNHGOC)PMLNPMOKBCA;
		CCDPDKEJCNB = (OBMPCABEPHF & 0x40) != 0;
		EBDCHBBIBIG = (FNGNHJPJPJA == GDIDJEPPIEM.SpecialActiveSkill) | (FNGNHJPJPJA == GDIDJEPPIEM.SpecialPassiveSkill);
		JMAPMKLCHMF();
		FEAHFPEHFJJ();
		if (string.IsNullOrEmpty(KBDONAPALDD))
		{
			EFBHPJFJBMC = Array.Empty<int>();
		}
		else
		{
			string[] array = KBDONAPALDD.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			EFBHPJFJBMC = new int[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				EFBHPJFJBMC[i] = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array[i].BBIDCLOJABF());
			}
		}
		EFCKECFGBJO = new MADPBOMAJEK((byte)HFMEINEPBBE, GCMPOAKJKEI);
		HALKACEDFEP = new MADPBOMAJEK((byte)ACOOEENMFPF, AOEMDNHICCL);
		PFHJFKCBPHG = new MADPBOMAJEK((byte)LEAJBMAEGOM, CCEOGCADOLO);
		MGPGKOKPPAN();
		AIPGLPMNGOF = new ENKDLJHMBKJ(NHPIJJBGBCP);
		LHAGANMAHNH = KCJGOBPKAEP.ToArray();
		AFNJEFMEBMJ = true;
		FKOGEMNIPBN = DKKCLPNLJGG.CPHAJOBJLKL(HOPHBMDEMLO);
		NBNJPFLNIII();
		NDKEEJIFIFI();
		JDGPFNHMGBI();
		AJEBCHOEHBH = ABDIOCCAKBK.FEFCMDCNIAL(this);
	}

	public string OOIALDOLBOF(EFINDNGGCDC JJHIEGJDPCP)
	{
		FOJOKDMPKFG = JJHIEGJDPCP;
		return GEGFPOOFMCO.GPCAEFFCAME;
	}

	public bool IIIIEDEGGIB()
	{
		return AFNJEFMEBMJ;
	}

	public bool IBOOOGNJKIJ()
	{
		BOMJLJFMICM[] array = JJJJFNFNCAI;
		foreach (BOMJLJFMICM bOMJLJFMICM in array)
		{
			if (bOMJLJFMICM.NLCEOGLCJCH == PJMGLJMCBAL.BatchResult)
			{
				BOMJLJFMICM[] fDAHKFEJPBI = ((LIFFJBHMKBK)bOMJLJFMICM).FDAHKFEJPBI;
				for (int j = 0; j < fDAHKFEJPBI.Length; j++)
				{
					if (fDAHKFEJPBI[j].NLCEOGLCJCH == PJMGLJMCBAL.Hurt)
					{
						return true;
					}
				}
			}
			if (bOMJLJFMICM.NLCEOGLCJCH == PJMGLJMCBAL.Hurt)
			{
				return true;
			}
		}
		return false;
	}

	public JPKBLHJDOAI BNILPHEBHJE(EFINDNGGCDC JJHIEGJDPCP)
	{
		FOJOKDMPKFG = JJHIEGJDPCP;
		return GEGFPOOFMCO.NOGKAAPIKFP;
	}

	private long LKCNBCBGFCA(EFINDNGGCDC JJHIEGJDPCP)
	{
		Dictionary<int, int> dictionary = null;
		if (JJHIEGJDPCP.DIKIAIPKKEG != null && JJHIEGJDPCP.DIKIAIPKKEG.Length != 0)
		{
			dictionary = global::CBJBMMNFNCJ<Dictionary<int, int>>.BPNNBLKPKGL();
			dictionary.Clear();
			for (int i = 0; i < JJHIEGJDPCP.DIKIAIPKKEG.Length; i++)
			{
				dictionary.set_Item(JJHIEGJDPCP.DIKIAIPKKEG[i].BuffId, JJHIEGJDPCP.DIKIAIPKKEG[i].Layer);
			}
		}
		foreach (INEPHCGMCGK item in BBPOOHDJAIB)
		{
			if (item.IFFPPDILBLP(JJHIEGJDPCP, dictionary))
			{
				if (dictionary != null)
				{
					global::CBJBMMNFNCJ<Dictionary<int, int>>.ReleaseGlobal(dictionary);
				}
				return item.HPABHDCNFIK;
			}
		}
		if (dictionary != null)
		{
			global::CBJBMMNFNCJ<Dictionary<int, int>>.ReleaseGlobal(dictionary);
		}
		return GetID();
	}

	public void NDKEEJIFIFI()
	{
		BHOANNJHGPA.IGPFKLFJLLB = (HLPFMODOINK)IGPFKLFJLLB;
		BHOANNJHGPA.HALKACEDFEP = HALKACEDFEP;
	}

	public int PHGJMIAGGCA(EFINDNGGCDC JJHIEGJDPCP)
	{
		FOJOKDMPKFG = JJHIEGJDPCP;
		return GEGFPOOFMCO.PMKMABBPHLP;
	}

	public bool BDJGFLNLPCJ(EFINDNGGCDC JJHIEGJDPCP)
	{
		FOJOKDMPKFG = JJHIEGJDPCP;
		return GEGFPOOFMCO.MPKBOCMHDFK;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BJHEFOOAEGM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(BJHEFOOAEGM);
		}
		if (KMNFDHDCCIN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(KMNFDHDCCIN);
		}
		if (CGAOMKMPNCE)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(CGAOMKMPNCE);
		}
		if (JBIKOJNGKIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(JBIKOJNGKIP);
		}
		if (JMPIFFCAGBG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(JMPIFFCAGBG);
		}
		if (JBAJNACBLMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JBAJNACBLMM);
		}
		if (MANLGMOADAL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(MANLGMOADAL);
		}
		if (OBMPCABEPHF != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt64(OBMPCABEPHF);
		}
		if (NDGCIJLPDHM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(NDGCIJLPDHM);
		}
		if (CNJEPDOLGPO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(CNJEPDOLGPO);
		}
		if (PABLBJKJNAH != null)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(LNFNAJOAEBH);
		}
		if (NHMNPKLFLLM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(NHMNPKLFLLM);
		}
		if (PMLNPMOKBCA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(PMLNPMOKBCA);
		}
		if (IGPFKLFJLLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(IGPFKLFJLLB);
		}
		if (OJCCLPHJJGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteInt32(OJCCLPHJJGB);
		}
		if (KMJFHKHIHJC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteString(KMJFHKHIHJC);
		}
		if (EENKFNCBIMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(EENKFNCBIMA);
		}
		if (JMKJBPHBFJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(JMKJBPHBFJO);
		}
		if (LIPANHMCNAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(LIPANHMCNAN);
		}
		if (MNJOIOEHOLD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt32(MNJOIOEHOLD);
		}
		if (ACOOEENMFPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteUInt32(ACOOEENMFPF);
		}
		if (AOEMDNHICCL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(186, 1);
			PIDKCNDGKEF.WriteString(AOEMDNHICCL);
		}
		if (HFMEINEPBBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteUInt32(HFMEINEPBBE);
		}
		if (GCMPOAKJKEI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(202, 1);
			PIDKCNDGKEF.WriteString(GCMPOAKJKEI);
		}
		if (DLNHNEEPNMM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(210, 1);
			PIDKCNDGKEF.WriteString(DLNHNEEPNMM);
		}
		if (NHPIJJBGBCP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(218, 1);
			PIDKCNDGKEF.WriteString(NHPIJJBGBCP);
		}
		if (GJOLJHALJAN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(226, 1);
			PIDKCNDGKEF.WriteString(GJOLJHALJAN);
		}
		if (MDOPBIHCFDL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(234, 1);
			PIDKCNDGKEF.WriteString(MDOPBIHCFDL);
		}
		if (ONJDAEOMKNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(240, 1);
			PIDKCNDGKEF.WriteUInt32(ONJDAEOMKNA);
		}
		if (LMFMNLLOOPJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(248, 1);
			PIDKCNDGKEF.WriteUInt32(LMFMNLLOOPJ);
		}
		if (JPEPGMMLEKA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 2);
			PIDKCNDGKEF.WriteUInt32(JPEPGMMLEKA);
		}
		if (MNGEJIMBNBF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(138, 2);
			PIDKCNDGKEF.WriteString(MNGEJIMBNBF);
		}
		if (MHPOBCKNJDL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 2);
			PIDKCNDGKEF.WriteUInt32(MHPOBCKNJDL);
		}
		NFJAEKBOFHB.WriteTo(PIDKCNDGKEF, KCCJHLLJLNB);
		if (COEBAHCEDBJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 2);
			PIDKCNDGKEF.WriteInt32(COEBAHCEDBJ);
		}
		if (DACPAJNOGCA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 2);
			PIDKCNDGKEF.WriteInt32(DACPAJNOGCA);
		}
		if (FJGAOLCFJBE)
		{
			PIDKCNDGKEF.WriteRawTag(176, 2);
			PIDKCNDGKEF.WriteBool(FJGAOLCFJBE);
		}
		if (PEHEBPCNJFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 2);
			PIDKCNDGKEF.WriteInt32(PEHEBPCNJFG);
		}
		if (MGIOKPGNOCN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 2);
			PIDKCNDGKEF.WriteInt32(MGIOKPGNOCN);
		}
		if (CNDPJJGDNFF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(202, 2);
			PIDKCNDGKEF.WriteString(CNDPJJGDNFF);
		}
		if (BCEJGFOOLPH)
		{
			PIDKCNDGKEF.WriteRawTag(208, 2);
			PIDKCNDGKEF.WriteBool(BCEJGFOOLPH);
		}
		if (OJMGHMENBJF)
		{
			PIDKCNDGKEF.WriteRawTag(216, 2);
			PIDKCNDGKEF.WriteBool(OJMGHMENBJF);
		}
		if (PBAHJMJLNGB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(226, 2);
			PIDKCNDGKEF.WriteString(PBAHJMJLNGB);
		}
		if (GCKKBKIHPHM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(232, 2);
			PIDKCNDGKEF.WriteInt32(GCKKBKIHPHM);
		}
		if (CLGIDMJCPFC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(240, 2);
			PIDKCNDGKEF.WriteUInt32(CLGIDMJCPFC);
		}
		if (JCLFHNHKGHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(248, 2);
			PIDKCNDGKEF.WriteUInt32(JCLFHNHKGHO);
		}
		if (AFIIFFHGAHJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 3);
			PIDKCNDGKEF.WriteUInt32(AFIIFFHGAHJ);
		}
		if (IEDAMFHPGFC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 3);
			PIDKCNDGKEF.WriteUInt32(IEDAMFHPGFC);
		}
		if (IKFCDGBAJMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 3);
			PIDKCNDGKEF.WriteUInt32(IKFCDGBAJMM);
		}
		if (PAJHPABFPKB)
		{
			PIDKCNDGKEF.WriteRawTag(152, 3);
			PIDKCNDGKEF.WriteBool(PAJHPABFPKB);
		}
		if (KIOPNCHFKEI)
		{
			PIDKCNDGKEF.WriteRawTag(160, 3);
			PIDKCNDGKEF.WriteBool(KIOPNCHFKEI);
		}
		if (GECKMFMBGMB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 3);
			PIDKCNDGKEF.WriteUInt32(GECKMFMBGMB);
		}
		if (INGDKCPGBKH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 3);
			PIDKCNDGKEF.WriteUInt32(INGDKCPGBKH);
		}
		if (BIEANDNMDHD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 3);
			PIDKCNDGKEF.WriteUInt32(BIEANDNMDHD);
		}
		if (JAFBHFKADPH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(194, 3);
			PIDKCNDGKEF.WriteString(JAFBHFKADPH);
		}
		if (BKPMNKONGAH)
		{
			PIDKCNDGKEF.WriteRawTag(200, 3);
			PIDKCNDGKEF.WriteBool(BKPMNKONGAH);
		}
		if (AJJMJILCEEH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(208, 3);
			PIDKCNDGKEF.WriteUInt32(AJJMJILCEEH);
		}
		if (CIONHBIOJKI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(218, 3);
			PIDKCNDGKEF.WriteString(CIONHBIOJKI);
		}
		if (MKDCKCMOIBK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(224, 3);
			PIDKCNDGKEF.WriteUInt32(MKDCKCMOIBK);
		}
		if (KFMCGMKEKBO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(232, 3);
			PIDKCNDGKEF.WriteUInt32(KFMCGMKEKBO);
		}
		if (OMLOJEJEKCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(240, 3);
			PIDKCNDGKEF.WriteInt32(OMLOJEJEKCJ);
		}
		if (POPPMJGCPPO)
		{
			PIDKCNDGKEF.WriteRawTag(248, 3);
			PIDKCNDGKEF.WriteBool(POPPMJGCPPO);
		}
		if (GGEHIPPHMCM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 4);
			PIDKCNDGKEF.WriteInt32(GGEHIPPHMCM);
		}
		if (HNGKMKAPCAO)
		{
			PIDKCNDGKEF.WriteRawTag(136, 4);
			PIDKCNDGKEF.WriteBool(HNGKMKAPCAO);
		}
		if (JLEALJAPCDD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 4);
			PIDKCNDGKEF.WriteUInt32(JLEALJAPCDD);
		}
		if (LIFCHOJGGLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 4);
			PIDKCNDGKEF.WriteInt32(LIFCHOJGGLN);
		}
		if (CGKADJFCMNF)
		{
			PIDKCNDGKEF.WriteRawTag(160, 4);
			PIDKCNDGKEF.WriteBool(CGKADJFCMNF);
		}
		if (FDCGGBBONOA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(170, 4);
			PIDKCNDGKEF.WriteString(FDCGGBBONOA);
		}
		if (MEJOFNCHJJB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(178, 4);
			PIDKCNDGKEF.WriteString(MEJOFNCHJJB);
		}
		if (NAAHAAALNHI)
		{
			PIDKCNDGKEF.WriteRawTag(184, 4);
			PIDKCNDGKEF.WriteBool(NAAHAAALNHI);
		}
		if (GNPIOGIHOPB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(194, 4);
			PIDKCNDGKEF.WriteString(GNPIOGIHOPB);
		}
		if (GKABMMGAJFA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(202, 4);
			PIDKCNDGKEF.WriteString(GKABMMGAJFA);
		}
		if (BELNBKJMMMA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(210, 4);
			PIDKCNDGKEF.WriteString(BELNBKJMMMA);
		}
		if (PHPECHHKDKH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(218, 4);
			PIDKCNDGKEF.WriteString(PHPECHHKDKH);
		}
		if (ODLGMEOFKCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(224, 4);
			PIDKCNDGKEF.WriteInt32(ODLGMEOFKCP);
		}
		if (HOPHBMDEMLO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(234, 4);
			PIDKCNDGKEF.WriteString(HOPHBMDEMLO);
		}
		if (IJCHFLDNJBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(240, 4);
			PIDKCNDGKEF.WriteUInt32(IJCHFLDNJBL);
		}
		if (NEFACFECHAD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(250, 4);
			PIDKCNDGKEF.WriteString(NEFACFECHAD);
		}
		if (GNJALFFJDMC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 5);
			PIDKCNDGKEF.WriteInt32(GNJALFFJDMC);
		}
		if (HCMIEDODAEM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 5);
			PIDKCNDGKEF.WriteInt32(HCMIEDODAEM);
		}
	}

	private void JCHHJGBNAPE(string BAHKJJBLDNB, List<LCKCJBJFGJD> FBALCCPOKGO)
	{
		string[] array = BAHKJJBLDNB.Split(FOLNGIKNDAM.DLOCGCPIOLD);
		int num = array.Length;
		if (num == 0)
		{
			return;
		}
		DKKCLPNLJGG mLGAODMLFIH = null;
		uint result = 0u;
		EGMKKKPPMHD eGMKKKPPMHD = EGMKKKPPMHD.MakerPoint;
		LNPAGILKPIN mKIGJMODNKC = LNPAGILKPIN.Default;
		if (num == 3)
		{
			uint.TryParse(array[0], out result);
			eGMKKKPPMHD = (EGMKKKPPMHD)int.Parse(array[1]);
			if (array.Length > 2 && int.TryParse(array[2], out var result2))
			{
				mKIGJMODNKC = (LNPAGILKPIN)result2;
			}
		}
		else
		{
			mLGAODMLFIH = DKKCLPNLJGG.CPHAJOBJLKL(array[0]);
			uint.TryParse(array[1], out result);
			eGMKKKPPMHD = (EGMKKKPPMHD)int.Parse(array[2]);
			if (array.Length > 3 && int.TryParse(array[3], out var result3))
			{
				mKIGJMODNKC = (LNPAGILKPIN)result3;
			}
		}
		if (result == 0)
		{
			NKPCJIMOOLG.HCACLDKOOCC(string.Format("BattleSkill表 {0}, {1} 配置错误。有配置值，但是没有配置skillId", GetID(), "TargetCondition"));
			return;
		}
		FBALCCPOKGO.Add(new LCKCJBJFGJD
		{
			MLGAODMLFIH = mLGAODMLFIH,
			GPAOPDMHHFH = result,
			KAHDJAMOPAL = eGMKKKPPMHD,
			MKIGJMODNKC = mKIGJMODNKC
		});
	}

	public int PGGDBBBFAOJ(EFINDNGGCDC JJHIEGJDPCP)
	{
		FOJOKDMPKFG = JJHIEGJDPCP;
		return GEGFPOOFMCO.IDICMKIKCGB;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HOOKCBGHHLC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BJHEFOOAEGM.Length != 0)
		{
			BJHEFOOAEGM = FAGMGGJEEDO.BJHEFOOAEGM;
		}
		if (FAGMGGJEEDO.KMNFDHDCCIN.Length != 0)
		{
			KMNFDHDCCIN = FAGMGGJEEDO.KMNFDHDCCIN;
		}
		if (FAGMGGJEEDO.CGAOMKMPNCE)
		{
			CGAOMKMPNCE = FAGMGGJEEDO.CGAOMKMPNCE;
		}
		if (FAGMGGJEEDO.JBIKOJNGKIP != 0)
		{
			JBIKOJNGKIP = FAGMGGJEEDO.JBIKOJNGKIP;
		}
		if (FAGMGGJEEDO.JMPIFFCAGBG != 0)
		{
			JMPIFFCAGBG = FAGMGGJEEDO.JMPIFFCAGBG;
		}
		if (FAGMGGJEEDO.JBAJNACBLMM != 0)
		{
			JBAJNACBLMM = FAGMGGJEEDO.JBAJNACBLMM;
		}
		if (FAGMGGJEEDO.MANLGMOADAL.Length != 0)
		{
			MANLGMOADAL = FAGMGGJEEDO.MANLGMOADAL;
		}
		if (FAGMGGJEEDO.OBMPCABEPHF != 0L)
		{
			OBMPCABEPHF = FAGMGGJEEDO.OBMPCABEPHF;
		}
		if (FAGMGGJEEDO.NDGCIJLPDHM != 0)
		{
			NDGCIJLPDHM = FAGMGGJEEDO.NDGCIJLPDHM;
		}
		if (FAGMGGJEEDO.CNJEPDOLGPO.Length != 0)
		{
			CNJEPDOLGPO = FAGMGGJEEDO.CNJEPDOLGPO;
		}
		if (FAGMGGJEEDO.PABLBJKJNAH != null)
		{
			if (PABLBJKJNAH == null)
			{
				PABLBJKJNAH = new JPKBLHJDOAI();
			}
			LNFNAJOAEBH.MergeFrom(FAGMGGJEEDO.LNFNAJOAEBH);
		}
		if (FAGMGGJEEDO.NHMNPKLFLLM != 0)
		{
			NHMNPKLFLLM = FAGMGGJEEDO.NHMNPKLFLLM;
		}
		if (FAGMGGJEEDO.PMLNPMOKBCA != 0)
		{
			PMLNPMOKBCA = FAGMGGJEEDO.PMLNPMOKBCA;
		}
		if (FAGMGGJEEDO.IGPFKLFJLLB != 0)
		{
			IGPFKLFJLLB = FAGMGGJEEDO.IGPFKLFJLLB;
		}
		if (FAGMGGJEEDO.OJCCLPHJJGB != 0)
		{
			OJCCLPHJJGB = FAGMGGJEEDO.OJCCLPHJJGB;
		}
		if (FAGMGGJEEDO.KMJFHKHIHJC.Length != 0)
		{
			KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
		}
		if (FAGMGGJEEDO.EENKFNCBIMA != 0)
		{
			EENKFNCBIMA = FAGMGGJEEDO.EENKFNCBIMA;
		}
		if (FAGMGGJEEDO.JMKJBPHBFJO != 0)
		{
			JMKJBPHBFJO = FAGMGGJEEDO.JMKJBPHBFJO;
		}
		if (FAGMGGJEEDO.LIPANHMCNAN != 0)
		{
			LIPANHMCNAN = FAGMGGJEEDO.LIPANHMCNAN;
		}
		if (FAGMGGJEEDO.MNJOIOEHOLD != 0)
		{
			MNJOIOEHOLD = FAGMGGJEEDO.MNJOIOEHOLD;
		}
		if (FAGMGGJEEDO.ACOOEENMFPF != 0)
		{
			ACOOEENMFPF = FAGMGGJEEDO.ACOOEENMFPF;
		}
		if (FAGMGGJEEDO.AOEMDNHICCL.Length != 0)
		{
			AOEMDNHICCL = FAGMGGJEEDO.AOEMDNHICCL;
		}
		if (FAGMGGJEEDO.HFMEINEPBBE != 0)
		{
			HFMEINEPBBE = FAGMGGJEEDO.HFMEINEPBBE;
		}
		if (FAGMGGJEEDO.GCMPOAKJKEI.Length != 0)
		{
			GCMPOAKJKEI = FAGMGGJEEDO.GCMPOAKJKEI;
		}
		if (FAGMGGJEEDO.DLNHNEEPNMM.Length != 0)
		{
			DLNHNEEPNMM = FAGMGGJEEDO.DLNHNEEPNMM;
		}
		if (FAGMGGJEEDO.NHPIJJBGBCP.Length != 0)
		{
			NHPIJJBGBCP = FAGMGGJEEDO.NHPIJJBGBCP;
		}
		if (FAGMGGJEEDO.GJOLJHALJAN.Length != 0)
		{
			GJOLJHALJAN = FAGMGGJEEDO.GJOLJHALJAN;
		}
		if (FAGMGGJEEDO.MDOPBIHCFDL.Length != 0)
		{
			MDOPBIHCFDL = FAGMGGJEEDO.MDOPBIHCFDL;
		}
		if (FAGMGGJEEDO.ONJDAEOMKNA != 0)
		{
			ONJDAEOMKNA = FAGMGGJEEDO.ONJDAEOMKNA;
		}
		if (FAGMGGJEEDO.LMFMNLLOOPJ != 0)
		{
			LMFMNLLOOPJ = FAGMGGJEEDO.LMFMNLLOOPJ;
		}
		if (FAGMGGJEEDO.JPEPGMMLEKA != 0)
		{
			JPEPGMMLEKA = FAGMGGJEEDO.JPEPGMMLEKA;
		}
		if (FAGMGGJEEDO.MNGEJIMBNBF.Length != 0)
		{
			MNGEJIMBNBF = FAGMGGJEEDO.MNGEJIMBNBF;
		}
		if (FAGMGGJEEDO.MHPOBCKNJDL != 0)
		{
			MHPOBCKNJDL = FAGMGGJEEDO.MHPOBCKNJDL;
		}
		NFJAEKBOFHB.Add(FAGMGGJEEDO.NFJAEKBOFHB);
		if (FAGMGGJEEDO.COEBAHCEDBJ != 0)
		{
			COEBAHCEDBJ = FAGMGGJEEDO.COEBAHCEDBJ;
		}
		if (FAGMGGJEEDO.DACPAJNOGCA != 0)
		{
			DACPAJNOGCA = FAGMGGJEEDO.DACPAJNOGCA;
		}
		if (FAGMGGJEEDO.FJGAOLCFJBE)
		{
			FJGAOLCFJBE = FAGMGGJEEDO.FJGAOLCFJBE;
		}
		if (FAGMGGJEEDO.PEHEBPCNJFG != 0)
		{
			PEHEBPCNJFG = FAGMGGJEEDO.PEHEBPCNJFG;
		}
		if (FAGMGGJEEDO.MGIOKPGNOCN != 0)
		{
			MGIOKPGNOCN = FAGMGGJEEDO.MGIOKPGNOCN;
		}
		if (FAGMGGJEEDO.CNDPJJGDNFF.Length != 0)
		{
			CNDPJJGDNFF = FAGMGGJEEDO.CNDPJJGDNFF;
		}
		if (FAGMGGJEEDO.BCEJGFOOLPH)
		{
			BCEJGFOOLPH = FAGMGGJEEDO.BCEJGFOOLPH;
		}
		if (FAGMGGJEEDO.OJMGHMENBJF)
		{
			OJMGHMENBJF = FAGMGGJEEDO.OJMGHMENBJF;
		}
		if (FAGMGGJEEDO.PBAHJMJLNGB.Length != 0)
		{
			PBAHJMJLNGB = FAGMGGJEEDO.PBAHJMJLNGB;
		}
		if (FAGMGGJEEDO.GCKKBKIHPHM != 0)
		{
			GCKKBKIHPHM = FAGMGGJEEDO.GCKKBKIHPHM;
		}
		if (FAGMGGJEEDO.CLGIDMJCPFC != 0)
		{
			CLGIDMJCPFC = FAGMGGJEEDO.CLGIDMJCPFC;
		}
		if (FAGMGGJEEDO.JCLFHNHKGHO != 0)
		{
			JCLFHNHKGHO = FAGMGGJEEDO.JCLFHNHKGHO;
		}
		if (FAGMGGJEEDO.AFIIFFHGAHJ != 0)
		{
			AFIIFFHGAHJ = FAGMGGJEEDO.AFIIFFHGAHJ;
		}
		if (FAGMGGJEEDO.IEDAMFHPGFC != 0)
		{
			IEDAMFHPGFC = FAGMGGJEEDO.IEDAMFHPGFC;
		}
		if (FAGMGGJEEDO.IKFCDGBAJMM != 0)
		{
			IKFCDGBAJMM = FAGMGGJEEDO.IKFCDGBAJMM;
		}
		if (FAGMGGJEEDO.PAJHPABFPKB)
		{
			PAJHPABFPKB = FAGMGGJEEDO.PAJHPABFPKB;
		}
		if (FAGMGGJEEDO.KIOPNCHFKEI)
		{
			KIOPNCHFKEI = FAGMGGJEEDO.KIOPNCHFKEI;
		}
		if (FAGMGGJEEDO.GECKMFMBGMB != 0)
		{
			GECKMFMBGMB = FAGMGGJEEDO.GECKMFMBGMB;
		}
		if (FAGMGGJEEDO.INGDKCPGBKH != 0)
		{
			INGDKCPGBKH = FAGMGGJEEDO.INGDKCPGBKH;
		}
		if (FAGMGGJEEDO.BIEANDNMDHD != 0)
		{
			BIEANDNMDHD = FAGMGGJEEDO.BIEANDNMDHD;
		}
		if (FAGMGGJEEDO.JAFBHFKADPH.Length != 0)
		{
			JAFBHFKADPH = FAGMGGJEEDO.JAFBHFKADPH;
		}
		if (FAGMGGJEEDO.BKPMNKONGAH)
		{
			BKPMNKONGAH = FAGMGGJEEDO.BKPMNKONGAH;
		}
		if (FAGMGGJEEDO.AJJMJILCEEH != 0)
		{
			AJJMJILCEEH = FAGMGGJEEDO.AJJMJILCEEH;
		}
		if (FAGMGGJEEDO.CIONHBIOJKI.Length != 0)
		{
			CIONHBIOJKI = FAGMGGJEEDO.CIONHBIOJKI;
		}
		if (FAGMGGJEEDO.MKDCKCMOIBK != 0)
		{
			MKDCKCMOIBK = FAGMGGJEEDO.MKDCKCMOIBK;
		}
		if (FAGMGGJEEDO.KFMCGMKEKBO != 0)
		{
			KFMCGMKEKBO = FAGMGGJEEDO.KFMCGMKEKBO;
		}
		if (FAGMGGJEEDO.OMLOJEJEKCJ != 0)
		{
			OMLOJEJEKCJ = FAGMGGJEEDO.OMLOJEJEKCJ;
		}
		if (FAGMGGJEEDO.POPPMJGCPPO)
		{
			POPPMJGCPPO = FAGMGGJEEDO.POPPMJGCPPO;
		}
		if (FAGMGGJEEDO.GGEHIPPHMCM != 0)
		{
			GGEHIPPHMCM = FAGMGGJEEDO.GGEHIPPHMCM;
		}
		if (FAGMGGJEEDO.HNGKMKAPCAO)
		{
			HNGKMKAPCAO = FAGMGGJEEDO.HNGKMKAPCAO;
		}
		if (FAGMGGJEEDO.JLEALJAPCDD != 0)
		{
			JLEALJAPCDD = FAGMGGJEEDO.JLEALJAPCDD;
		}
		if (FAGMGGJEEDO.LIFCHOJGGLN != 0)
		{
			LIFCHOJGGLN = FAGMGGJEEDO.LIFCHOJGGLN;
		}
		if (FAGMGGJEEDO.CGKADJFCMNF)
		{
			CGKADJFCMNF = FAGMGGJEEDO.CGKADJFCMNF;
		}
		if (FAGMGGJEEDO.FDCGGBBONOA.Length != 0)
		{
			FDCGGBBONOA = FAGMGGJEEDO.FDCGGBBONOA;
		}
		if (FAGMGGJEEDO.MEJOFNCHJJB.Length != 0)
		{
			MEJOFNCHJJB = FAGMGGJEEDO.MEJOFNCHJJB;
		}
		if (FAGMGGJEEDO.NAAHAAALNHI)
		{
			NAAHAAALNHI = FAGMGGJEEDO.NAAHAAALNHI;
		}
		if (FAGMGGJEEDO.GNPIOGIHOPB.Length != 0)
		{
			GNPIOGIHOPB = FAGMGGJEEDO.GNPIOGIHOPB;
		}
		if (FAGMGGJEEDO.GKABMMGAJFA.Length != 0)
		{
			GKABMMGAJFA = FAGMGGJEEDO.GKABMMGAJFA;
		}
		if (FAGMGGJEEDO.BELNBKJMMMA.Length != 0)
		{
			BELNBKJMMMA = FAGMGGJEEDO.BELNBKJMMMA;
		}
		if (FAGMGGJEEDO.PHPECHHKDKH.Length != 0)
		{
			PHPECHHKDKH = FAGMGGJEEDO.PHPECHHKDKH;
		}
		if (FAGMGGJEEDO.ODLGMEOFKCP != 0)
		{
			ODLGMEOFKCP = FAGMGGJEEDO.ODLGMEOFKCP;
		}
		if (FAGMGGJEEDO.HOPHBMDEMLO.Length != 0)
		{
			HOPHBMDEMLO = FAGMGGJEEDO.HOPHBMDEMLO;
		}
		if (FAGMGGJEEDO.IJCHFLDNJBL != 0)
		{
			IJCHFLDNJBL = FAGMGGJEEDO.IJCHFLDNJBL;
		}
		if (FAGMGGJEEDO.NEFACFECHAD.Length != 0)
		{
			NEFACFECHAD = FAGMGGJEEDO.NEFACFECHAD;
		}
		if (FAGMGGJEEDO.GNJALFFJDMC != 0)
		{
			GNJALFFJDMC = FAGMGGJEEDO.GNJALFFJDMC;
		}
		if (FAGMGGJEEDO.HCMIEDODAEM != 0)
		{
			HCMIEDODAEM = FAGMGGJEEDO.HCMIEDODAEM;
		}
	}

	private static int HAOPACOHJNK(string ILNNHDBMNMF, int ILCDJPJKMIA)
	{
		if (!string.IsNullOrEmpty(ILNNHDBMNMF) && int.TryParse(ILNNHDBMNMF, out var result))
		{
			return result;
		}
		return ILCDJPJKMIA;
	}

	public GCBPHKHPKBE IICKLJABBIB(EFINDNGGCDC JJHIEGJDPCP)
	{
		FOJOKDMPKFG = JJHIEGJDPCP;
		return GEGFPOOFMCO;
	}

	private void BLDJFBMHDDI()
	{
		BGNBEOMDLLH = true;
		BAICBMKAPIL = Array.Empty<LCKCJBJFGJD>();
		if (string.IsNullOrEmpty(GKABMMGAJFA))
		{
			return;
		}
		string[] array = GKABMMGAJFA.Split(FOLNGIKNDAM.GLJPJKMCGDD);
		int num = array.Length;
		if (num != 0)
		{
			List<LCKCJBJFGJD> list = new List<LCKCJBJFGJD>(num);
			for (int i = 0; i < num; i++)
			{
				JCHHJGBNAPE(array[i], list);
			}
			BAICBMKAPIL = list;
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BJHEFOOAEGM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BJHEFOOAEGM);
		}
		if (KMNFDHDCCIN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KMNFDHDCCIN);
		}
		if (CGAOMKMPNCE)
		{
			num += 2;
		}
		if (JBIKOJNGKIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JBIKOJNGKIP);
		}
		if (JMPIFFCAGBG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JMPIFFCAGBG);
		}
		if (JBAJNACBLMM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JBAJNACBLMM);
		}
		if (MANLGMOADAL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MANLGMOADAL);
		}
		if (OBMPCABEPHF != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(OBMPCABEPHF);
		}
		if (NDGCIJLPDHM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NDGCIJLPDHM);
		}
		if (CNJEPDOLGPO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CNJEPDOLGPO);
		}
		if (PABLBJKJNAH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LNFNAJOAEBH);
		}
		if (NHMNPKLFLLM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHMNPKLFLLM);
		}
		if (PMLNPMOKBCA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMLNPMOKBCA);
		}
		if (IGPFKLFJLLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGPFKLFJLLB);
		}
		if (OJCCLPHJJGB != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(OJCCLPHJJGB);
		}
		if (KMJFHKHIHJC.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(KMJFHKHIHJC);
		}
		if (EENKFNCBIMA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(EENKFNCBIMA);
		}
		if (JMKJBPHBFJO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JMKJBPHBFJO);
		}
		if (LIPANHMCNAN != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LIPANHMCNAN);
		}
		if (MNJOIOEHOLD != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MNJOIOEHOLD);
		}
		if (ACOOEENMFPF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(ACOOEENMFPF);
		}
		if (AOEMDNHICCL.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(AOEMDNHICCL);
		}
		if (HFMEINEPBBE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HFMEINEPBBE);
		}
		if (GCMPOAKJKEI.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(GCMPOAKJKEI);
		}
		if (DLNHNEEPNMM.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DLNHNEEPNMM);
		}
		if (NHPIJJBGBCP.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NHPIJJBGBCP);
		}
		if (GJOLJHALJAN.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(GJOLJHALJAN);
		}
		if (MDOPBIHCFDL.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(MDOPBIHCFDL);
		}
		if (ONJDAEOMKNA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(ONJDAEOMKNA);
		}
		if (LMFMNLLOOPJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LMFMNLLOOPJ);
		}
		if (JPEPGMMLEKA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JPEPGMMLEKA);
		}
		if (MNGEJIMBNBF.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(MNGEJIMBNBF);
		}
		if (MHPOBCKNJDL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MHPOBCKNJDL);
		}
		num += NFJAEKBOFHB.CalculateSize(KCCJHLLJLNB);
		if (COEBAHCEDBJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(COEBAHCEDBJ);
		}
		if (DACPAJNOGCA != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DACPAJNOGCA);
		}
		if (FJGAOLCFJBE)
		{
			num += 3;
		}
		if (PEHEBPCNJFG != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PEHEBPCNJFG);
		}
		if (MGIOKPGNOCN != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MGIOKPGNOCN);
		}
		if (CNDPJJGDNFF.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(CNDPJJGDNFF);
		}
		if (BCEJGFOOLPH)
		{
			num += 3;
		}
		if (OJMGHMENBJF)
		{
			num += 3;
		}
		if (PBAHJMJLNGB.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PBAHJMJLNGB);
		}
		if (GCKKBKIHPHM != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GCKKBKIHPHM);
		}
		if (CLGIDMJCPFC != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CLGIDMJCPFC);
		}
		if (JCLFHNHKGHO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JCLFHNHKGHO);
		}
		if (AFIIFFHGAHJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(AFIIFFHGAHJ);
		}
		if (IEDAMFHPGFC != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IEDAMFHPGFC);
		}
		if (IKFCDGBAJMM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IKFCDGBAJMM);
		}
		if (PAJHPABFPKB)
		{
			num += 3;
		}
		if (KIOPNCHFKEI)
		{
			num += 3;
		}
		if (GECKMFMBGMB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GECKMFMBGMB);
		}
		if (INGDKCPGBKH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(INGDKCPGBKH);
		}
		if (BIEANDNMDHD != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BIEANDNMDHD);
		}
		if (JAFBHFKADPH.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(JAFBHFKADPH);
		}
		if (BKPMNKONGAH)
		{
			num += 3;
		}
		if (AJJMJILCEEH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(AJJMJILCEEH);
		}
		if (CIONHBIOJKI.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(CIONHBIOJKI);
		}
		if (MKDCKCMOIBK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MKDCKCMOIBK);
		}
		if (KFMCGMKEKBO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KFMCGMKEKBO);
		}
		if (OMLOJEJEKCJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(OMLOJEJEKCJ);
		}
		if (POPPMJGCPPO)
		{
			num += 3;
		}
		if (GGEHIPPHMCM != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GGEHIPPHMCM);
		}
		if (HNGKMKAPCAO)
		{
			num += 3;
		}
		if (JLEALJAPCDD != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JLEALJAPCDD);
		}
		if (LIFCHOJGGLN != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LIFCHOJGGLN);
		}
		if (CGKADJFCMNF)
		{
			num += 3;
		}
		if (FDCGGBBONOA.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(FDCGGBBONOA);
		}
		if (MEJOFNCHJJB.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(MEJOFNCHJJB);
		}
		if (NAAHAAALNHI)
		{
			num += 3;
		}
		if (GNPIOGIHOPB.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(GNPIOGIHOPB);
		}
		if (GKABMMGAJFA.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(GKABMMGAJFA);
		}
		if (BELNBKJMMMA.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BELNBKJMMMA);
		}
		if (PHPECHHKDKH.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PHPECHHKDKH);
		}
		if (ODLGMEOFKCP != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ODLGMEOFKCP);
		}
		if (HOPHBMDEMLO.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(HOPHBMDEMLO);
		}
		if (IJCHFLDNJBL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IJCHFLDNJBL);
		}
		if (NEFACFECHAD.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NEFACFECHAD);
		}
		if (GNJALFFJDMC != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GNJALFFJDMC);
		}
		if (HCMIEDODAEM != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(HCMIEDODAEM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(HOOKCBGHHLC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (BJHEFOOAEGM != FAGMGGJEEDO.BJHEFOOAEGM)
		{
			return false;
		}
		if (KMNFDHDCCIN != FAGMGGJEEDO.KMNFDHDCCIN)
		{
			return false;
		}
		if (CGAOMKMPNCE != FAGMGGJEEDO.CGAOMKMPNCE)
		{
			return false;
		}
		if (JBIKOJNGKIP != FAGMGGJEEDO.JBIKOJNGKIP)
		{
			return false;
		}
		if (JMPIFFCAGBG != FAGMGGJEEDO.JMPIFFCAGBG)
		{
			return false;
		}
		if (JBAJNACBLMM != FAGMGGJEEDO.JBAJNACBLMM)
		{
			return false;
		}
		if (MANLGMOADAL != FAGMGGJEEDO.MANLGMOADAL)
		{
			return false;
		}
		if (OBMPCABEPHF != FAGMGGJEEDO.OBMPCABEPHF)
		{
			return false;
		}
		if (NDGCIJLPDHM != FAGMGGJEEDO.NDGCIJLPDHM)
		{
			return false;
		}
		if (CNJEPDOLGPO != FAGMGGJEEDO.CNJEPDOLGPO)
		{
			return false;
		}
		if (!object.Equals(LNFNAJOAEBH, FAGMGGJEEDO.LNFNAJOAEBH))
		{
			return false;
		}
		if (NHMNPKLFLLM != FAGMGGJEEDO.NHMNPKLFLLM)
		{
			return false;
		}
		if (PMLNPMOKBCA != FAGMGGJEEDO.PMLNPMOKBCA)
		{
			return false;
		}
		if (IGPFKLFJLLB != FAGMGGJEEDO.IGPFKLFJLLB)
		{
			return false;
		}
		if (OJCCLPHJJGB != FAGMGGJEEDO.OJCCLPHJJGB)
		{
			return false;
		}
		if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
		{
			return false;
		}
		if (EENKFNCBIMA != FAGMGGJEEDO.EENKFNCBIMA)
		{
			return false;
		}
		if (JMKJBPHBFJO != FAGMGGJEEDO.JMKJBPHBFJO)
		{
			return false;
		}
		if (LIPANHMCNAN != FAGMGGJEEDO.LIPANHMCNAN)
		{
			return false;
		}
		if (MNJOIOEHOLD != FAGMGGJEEDO.MNJOIOEHOLD)
		{
			return false;
		}
		if (ACOOEENMFPF != FAGMGGJEEDO.ACOOEENMFPF)
		{
			return false;
		}
		if (AOEMDNHICCL != FAGMGGJEEDO.AOEMDNHICCL)
		{
			return false;
		}
		if (HFMEINEPBBE != FAGMGGJEEDO.HFMEINEPBBE)
		{
			return false;
		}
		if (GCMPOAKJKEI != FAGMGGJEEDO.GCMPOAKJKEI)
		{
			return false;
		}
		if (DLNHNEEPNMM != FAGMGGJEEDO.DLNHNEEPNMM)
		{
			return false;
		}
		if (NHPIJJBGBCP != FAGMGGJEEDO.NHPIJJBGBCP)
		{
			return false;
		}
		if (GJOLJHALJAN != FAGMGGJEEDO.GJOLJHALJAN)
		{
			return false;
		}
		if (MDOPBIHCFDL != FAGMGGJEEDO.MDOPBIHCFDL)
		{
			return false;
		}
		if (ONJDAEOMKNA != FAGMGGJEEDO.ONJDAEOMKNA)
		{
			return false;
		}
		if (LMFMNLLOOPJ != FAGMGGJEEDO.LMFMNLLOOPJ)
		{
			return false;
		}
		if (JPEPGMMLEKA != FAGMGGJEEDO.JPEPGMMLEKA)
		{
			return false;
		}
		if (MNGEJIMBNBF != FAGMGGJEEDO.MNGEJIMBNBF)
		{
			return false;
		}
		if (MHPOBCKNJDL != FAGMGGJEEDO.MHPOBCKNJDL)
		{
			return false;
		}
		if (!NFJAEKBOFHB.Equals(FAGMGGJEEDO.NFJAEKBOFHB))
		{
			return false;
		}
		if (COEBAHCEDBJ != FAGMGGJEEDO.COEBAHCEDBJ)
		{
			return false;
		}
		if (DACPAJNOGCA != FAGMGGJEEDO.DACPAJNOGCA)
		{
			return false;
		}
		if (FJGAOLCFJBE != FAGMGGJEEDO.FJGAOLCFJBE)
		{
			return false;
		}
		if (PEHEBPCNJFG != FAGMGGJEEDO.PEHEBPCNJFG)
		{
			return false;
		}
		if (MGIOKPGNOCN != FAGMGGJEEDO.MGIOKPGNOCN)
		{
			return false;
		}
		if (CNDPJJGDNFF != FAGMGGJEEDO.CNDPJJGDNFF)
		{
			return false;
		}
		if (BCEJGFOOLPH != FAGMGGJEEDO.BCEJGFOOLPH)
		{
			return false;
		}
		if (OJMGHMENBJF != FAGMGGJEEDO.OJMGHMENBJF)
		{
			return false;
		}
		if (PBAHJMJLNGB != FAGMGGJEEDO.PBAHJMJLNGB)
		{
			return false;
		}
		if (GCKKBKIHPHM != FAGMGGJEEDO.GCKKBKIHPHM)
		{
			return false;
		}
		if (CLGIDMJCPFC != FAGMGGJEEDO.CLGIDMJCPFC)
		{
			return false;
		}
		if (JCLFHNHKGHO != FAGMGGJEEDO.JCLFHNHKGHO)
		{
			return false;
		}
		if (AFIIFFHGAHJ != FAGMGGJEEDO.AFIIFFHGAHJ)
		{
			return false;
		}
		if (IEDAMFHPGFC != FAGMGGJEEDO.IEDAMFHPGFC)
		{
			return false;
		}
		if (IKFCDGBAJMM != FAGMGGJEEDO.IKFCDGBAJMM)
		{
			return false;
		}
		if (PAJHPABFPKB != FAGMGGJEEDO.PAJHPABFPKB)
		{
			return false;
		}
		if (KIOPNCHFKEI != FAGMGGJEEDO.KIOPNCHFKEI)
		{
			return false;
		}
		if (GECKMFMBGMB != FAGMGGJEEDO.GECKMFMBGMB)
		{
			return false;
		}
		if (INGDKCPGBKH != FAGMGGJEEDO.INGDKCPGBKH)
		{
			return false;
		}
		if (BIEANDNMDHD != FAGMGGJEEDO.BIEANDNMDHD)
		{
			return false;
		}
		if (JAFBHFKADPH != FAGMGGJEEDO.JAFBHFKADPH)
		{
			return false;
		}
		if (BKPMNKONGAH != FAGMGGJEEDO.BKPMNKONGAH)
		{
			return false;
		}
		if (AJJMJILCEEH != FAGMGGJEEDO.AJJMJILCEEH)
		{
			return false;
		}
		if (CIONHBIOJKI != FAGMGGJEEDO.CIONHBIOJKI)
		{
			return false;
		}
		if (MKDCKCMOIBK != FAGMGGJEEDO.MKDCKCMOIBK)
		{
			return false;
		}
		if (KFMCGMKEKBO != FAGMGGJEEDO.KFMCGMKEKBO)
		{
			return false;
		}
		if (OMLOJEJEKCJ != FAGMGGJEEDO.OMLOJEJEKCJ)
		{
			return false;
		}
		if (POPPMJGCPPO != FAGMGGJEEDO.POPPMJGCPPO)
		{
			return false;
		}
		if (GGEHIPPHMCM != FAGMGGJEEDO.GGEHIPPHMCM)
		{
			return false;
		}
		if (HNGKMKAPCAO != FAGMGGJEEDO.HNGKMKAPCAO)
		{
			return false;
		}
		if (JLEALJAPCDD != FAGMGGJEEDO.JLEALJAPCDD)
		{
			return false;
		}
		if (LIFCHOJGGLN != FAGMGGJEEDO.LIFCHOJGGLN)
		{
			return false;
		}
		if (CGKADJFCMNF != FAGMGGJEEDO.CGKADJFCMNF)
		{
			return false;
		}
		if (FDCGGBBONOA != FAGMGGJEEDO.FDCGGBBONOA)
		{
			return false;
		}
		if (MEJOFNCHJJB != FAGMGGJEEDO.MEJOFNCHJJB)
		{
			return false;
		}
		if (NAAHAAALNHI != FAGMGGJEEDO.NAAHAAALNHI)
		{
			return false;
		}
		if (GNPIOGIHOPB != FAGMGGJEEDO.GNPIOGIHOPB)
		{
			return false;
		}
		if (GKABMMGAJFA != FAGMGGJEEDO.GKABMMGAJFA)
		{
			return false;
		}
		if (BELNBKJMMMA != FAGMGGJEEDO.BELNBKJMMMA)
		{
			return false;
		}
		if (PHPECHHKDKH != FAGMGGJEEDO.PHPECHHKDKH)
		{
			return false;
		}
		if (ODLGMEOFKCP != FAGMGGJEEDO.ODLGMEOFKCP)
		{
			return false;
		}
		if (HOPHBMDEMLO != FAGMGGJEEDO.HOPHBMDEMLO)
		{
			return false;
		}
		if (IJCHFLDNJBL != FAGMGGJEEDO.IJCHFLDNJBL)
		{
			return false;
		}
		if (NEFACFECHAD != FAGMGGJEEDO.NEFACFECHAD)
		{
			return false;
		}
		if (GNJALFFJDMC != FAGMGGJEEDO.GNJALFFJDMC)
		{
			return false;
		}
		if (HCMIEDODAEM != FAGMGGJEEDO.HCMIEDODAEM)
		{
			return false;
		}
		return true;
	}

	private void JDGPFNHMGBI()
	{
		string text = GNPIOGIHOPB;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		KJODILHPHNG value = new KJODILHPHNG
		{
			FGIHGMPLHCM = Array.Empty<int>(),
			HFJDGJKAABE = Array.Empty<uint>()
		};
		List<int> list = global::CBJBMMNFNCJ<List<int>>.BPNNBLKPKGL();
		List<uint> list2 = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		string[] array = text.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
			if (array2.Length < 2)
			{
				NKPCJIMOOLG.HCACLDKOOCC(string.Format("BattleSkill表 {0}, {1} 配置错误", GetID(), "TargetRelectMagaifield"));
				continue;
			}
			int.TryParse(array2[0], out var result);
			int result2;
			if (1 == result)
			{
				string text2 = array2[1];
				uint num = 0u;
				if (text2.Contains(FOLNGIKNDAM.BMBICLNFCJL[0]))
				{
					string[] array3 = text2.Split(FOLNGIKNDAM.BMBICLNFCJL);
					foreach (string lMPGHKAMAFO in array3)
					{
						num |= BOAFLGMDKOF(lMPGHKAMAFO);
					}
				}
				else
				{
					num = BOAFLGMDKOF(text2);
				}
				if (num != 0)
				{
					list2.Add(num);
				}
			}
			else if (2 == result && int.TryParse(array2[1], out result2))
			{
				list.Add(result2);
			}
		}
		if (list.Count > 0)
		{
			value.FGIHGMPLHCM = list;
		}
		else
		{
			JNIOMFNJBID.EJCOJJOOHFG(list);
		}
		if (list2.Count > 0)
		{
			value.HFJDGJKAABE = list2;
		}
		else
		{
			JNIOMFNJBID.EJCOJJOOHFG(list2);
		}
		BHOANNJHGPA.MCIPCMNMFCA = value;
	}

	private void FEAHFPEHFJJ()
	{
		BBPOOHDJAIB = global::CBJBMMNFNCJ<List<INEPHCGMCGK>>.BPNNBLKPKGL();
		BBPOOHDJAIB.Clear();
		string[] array = PBAHJMJLNGB.DJBJBDBOEHC(FOLNGIKNDAM.BMJKGGMKMKC);
		foreach (string text in array)
		{
			if (!string.IsNullOrEmpty(text))
			{
				string[] array2 = text.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				if (array2.Length >= 2)
				{
					int fHHHHHIMABG = HAOPACOHJNK(array2[0], -1);
					int dPAHHABNHMB = HAOPACOHJNK(array2[1], 0);
					int mFEDIPDEJIO = ((array2.Length > 2) ? HAOPACOHJNK(array2[2], -1) : (-1));
					int iMHPJDJPFNC = ((array2.Length > 3) ? HAOPACOHJNK(array2[3], -1) : (-1));
					string dDGCBOLCCHP = ((array2.Length > 4 && !string.IsNullOrEmpty(array2[4])) ? array2[4] : null);
					BBPOOHDJAIB.Add(new INEPHCGMCGK(fHHHHHIMABG, mFEDIPDEJIO, iMHPJDJPFNC, dDGCBOLCCHP, dPAHHABNHMB));
				}
			}
		}
	}

	public void BJFNDKDDFCO()
	{
		if (JJJJFNFNCAI != null)
		{
			Array.Clear(JJJJFNFNCAI, 0, JJJJFNFNCAI.Length);
			JJJJFNFNCAI = null;
		}
		if (LNLMNCEIODF != null)
		{
			foreach (KeyValuePair<uint, NEJIHNOMHJB> item in LNLMNCEIODF)
			{
				item.Value.GCOIBHGFMOC();
			}
			LNLMNCEIODF.Clear();
			LNLMNCEIODF = null;
		}
		AFNJEFMEBMJ = false;
	}

	public JPKBLHJDOAI NFOHNMBCPAM(EFINDNGGCDC JJHIEGJDPCP)
	{
		FOJOKDMPKFG = JJHIEGJDPCP;
		return GEGFPOOFMCO.MOLMKCBPIAH;
	}

	[CompilerGenerated]
	internal static uint BOAFLGMDKOF(string LMPGHKAMAFO)
	{
		if (uint.TryParse(LMPGHKAMAFO, out var result) && result != 0 && result < 32)
		{
			return (uint)(1 << (int)(result - 1));
		}
		return 0u;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	public void AABLNAPFCPN()
	{
		JMAPMKLCHMF();
		DGIOELOBLKK();
	}

	public string BLIKAPHDBMJ(EFINDNGGCDC JJHIEGJDPCP)
	{
		FOJOKDMPKFG = JJHIEGJDPCP;
		return GEGFPOOFMCO.EKLCJLPPFLD;
	}

	public JPKBLHJDOAI AOGICOKKCMM(EFINDNGGCDC JJHIEGJDPCP)
	{
		FOJOKDMPKFG = JJHIEGJDPCP;
		return GEGFPOOFMCO.CBKAMNBKFLA;
	}

	private string[] FLEFOIMCGJC(string[] GGHJJLHEDNI)
	{
		if (GGHJJLHEDNI != null && GGHJJLHEDNI.Length != 0)
		{
			string[] array = GGHJJLHEDNI[0].DJBJBDBOEHC(FOLNGIKNDAM.DLOCGCPIOLD);
			if (string.IsNullOrEmpty(array[0]))
			{
				return GGHJJLHEDNI;
			}
			if (IJIKJPIEEGG == BNHJPKNHGOC.Roll)
			{
				PJMGLJMCBAL pJMGLJMCBAL = array[0].CDDOOMEOCPC<PJMGLJMCBAL>();
				if (pJMGLJMCBAL == PJMGLJMCBAL.Roll || pJMGLJMCBAL == PJMGLJMCBAL.SelfTransmit || pJMGLJMCBAL == PJMGLJMCBAL.Charge)
				{
					string[] array2 = new string[GGHJJLHEDNI.Length - 1];
					for (int i = 1; i < GGHJJLHEDNI.Length; i++)
					{
						array2[i - 1] = GGHJJLHEDNI[i];
					}
					ONDEHPNLJNA = new BOMJLJFMICM[1];
					LKPKEOCIFAI.GJIEJHPBHKJ(ONDEHPNLJNA, GGHJJLHEDNI[0]);
					return array2;
				}
			}
		}
		return GGHJJLHEDNI;
	}

	public uint ELDHIKJAECJ(EFINDNGGCDC JJHIEGJDPCP)
	{
		FOJOKDMPKFG = JJHIEGJDPCP;
		return GEGFPOOFMCO.CBLHHMLLKCE;
	}

	[DebuggerNonUserCode]
	public HOOKCBGHHLC Clone()
	{
		return new HOOKCBGHHLC(this);
	}

	public JPKBLHJDOAI CJAIFCIACCH(EFINDNGGCDC JJHIEGJDPCP)
	{
		FOJOKDMPKFG = JJHIEGJDPCP;
		return GEGFPOOFMCO.HPIGAGAJMOG;
	}

	public void DGIOELOBLKK()
	{
		try
		{
			MMDOBHPPDEP = true;
			if (KMNFDHDCCIN.Length <= 0)
			{
				return;
			}
			LNLMNCEIODF = new Dictionary<uint, NEJIHNOMHJB>();
			IBMDJBHLJBM = new Dictionary<INELGKMGCHB, List<NEJIHNOMHJB>>();
			string[] array = KMNFDHDCCIN.Split(FOLNGIKNDAM.BMJKGGMKMKC);
			string[] array2 = BJHEFOOAEGM.Split(FOLNGIKNDAM.BMJKGGMKMKC);
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].Length > 0)
				{
					string[] array3 = array[i].Split(FOLNGIKNDAM.DLOCGCPIOLD);
					INELGKMGCHB iNELGKMGCHB = array3[0].CDDOOMEOCPC<INELGKMGCHB>();
					NEJIHNOMHJB nEJIHNOMHJB = new NEJIHNOMHJB(uint.Parse(array3[1]), (i < array2.Length) ? array2[i] : string.Empty);
					nEJIHNOMHJB.GBIDLLLDJGL = iNELGKMGCHB;
					LNLMNCEIODF.Add(nEJIHNOMHJB.GPAOPDMHHFH, nEJIHNOMHJB);
					if (IBMDJBHLJBM.ContainsKey(iNELGKMGCHB))
					{
						IBMDJBHLJBM.get_Item(iNELGKMGCHB).Add(nEJIHNOMHJB);
						continue;
					}
					IBMDJBHLJBM.Add(iNELGKMGCHB, new List<NEJIHNOMHJB> { nEJIHNOMHJB });
				}
			}
		}
		catch (Exception arg)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"技能:{BJHIGAPDGBP} 子技能解析失败, 逻辑无法正确 {Environment.NewLine} 异常信息{arg}");
		}
	}

	public bool FHHIMNODLFF(EFINDNGGCDC JJHIEGJDPCP)
	{
		FOJOKDMPKFG = JJHIEGJDPCP;
		return GEGFPOOFMCO.FNBMEADLJEF;
	}

	private void MGPGKOKPPAN()
	{
		GFNLOHAAFDH = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		GFNLOHAAFDH.Clear();
		if (string.IsNullOrEmpty(IIKCOCHEDKM))
		{
			return;
		}
		string[] array = IIKCOCHEDKM.Split(FOLNGIKNDAM.DLOCGCPIOLD);
		for (int i = 0; i < array.Length; i++)
		{
			uint num = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array[i].BBIDCLOJABF());
			if (num != 0)
			{
				GFNLOHAAFDH.Add(num);
			}
		}
	}

	public bool DBLGJEGIIDD(int JDIOPLGDMBD = -1)
	{
		if (FNBMEADLJEF)
		{
			if (GEGFPOOFMCO.KJJBJIMBILB != 0 && (GEGFPOOFMCO.KJJBJIMBILB >= 0 || JDIOPLGDMBD > 0))
			{
				if (JDIOPLGDMBD > 0)
				{
					return JDIOPLGDMBD == GEGFPOOFMCO.KJJBJIMBILB;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public void COMNJODKHHH()
	{
		if (!MMDOBHPPDEP)
		{
			DGIOELOBLKK();
			MIGCFPLDOCP = false;
			if (CCDPDKEJCNB)
			{
				GCBPHKHPKBE dataById = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(BJHIGAPDGBP, ignoreEmpty: true);
				MIGCFPLDOCP = dataById != null && dataById.IDICMKIKCGB == 3;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BJHEFOOAEGM.Length != 0)
		{
			num ^= BJHEFOOAEGM.GetHashCode();
		}
		if (KMNFDHDCCIN.Length != 0)
		{
			num ^= KMNFDHDCCIN.GetHashCode();
		}
		if (CGAOMKMPNCE)
		{
			num ^= CGAOMKMPNCE.GetHashCode();
		}
		if (JBIKOJNGKIP != 0)
		{
			num ^= JBIKOJNGKIP.GetHashCode();
		}
		if (JMPIFFCAGBG != 0)
		{
			num ^= JMPIFFCAGBG.GetHashCode();
		}
		if (JBAJNACBLMM != 0)
		{
			num ^= JBAJNACBLMM.GetHashCode();
		}
		if (MANLGMOADAL.Length != 0)
		{
			num ^= MANLGMOADAL.GetHashCode();
		}
		if (OBMPCABEPHF != 0L)
		{
			num ^= OBMPCABEPHF.GetHashCode();
		}
		if (NDGCIJLPDHM != 0)
		{
			num ^= NDGCIJLPDHM.GetHashCode();
		}
		if (CNJEPDOLGPO.Length != 0)
		{
			num ^= CNJEPDOLGPO.GetHashCode();
		}
		if (PABLBJKJNAH != null)
		{
			num ^= LNFNAJOAEBH.GetHashCode();
		}
		if (NHMNPKLFLLM != 0)
		{
			num ^= NHMNPKLFLLM.GetHashCode();
		}
		if (PMLNPMOKBCA != 0)
		{
			num ^= PMLNPMOKBCA.GetHashCode();
		}
		if (IGPFKLFJLLB != 0)
		{
			num ^= IGPFKLFJLLB.GetHashCode();
		}
		if (OJCCLPHJJGB != 0)
		{
			num ^= OJCCLPHJJGB.GetHashCode();
		}
		if (KMJFHKHIHJC.Length != 0)
		{
			num ^= KMJFHKHIHJC.GetHashCode();
		}
		if (EENKFNCBIMA != 0)
		{
			num ^= EENKFNCBIMA.GetHashCode();
		}
		if (JMKJBPHBFJO != 0)
		{
			num ^= JMKJBPHBFJO.GetHashCode();
		}
		if (LIPANHMCNAN != 0)
		{
			num ^= LIPANHMCNAN.GetHashCode();
		}
		if (MNJOIOEHOLD != 0)
		{
			num ^= MNJOIOEHOLD.GetHashCode();
		}
		if (ACOOEENMFPF != 0)
		{
			num ^= ACOOEENMFPF.GetHashCode();
		}
		if (AOEMDNHICCL.Length != 0)
		{
			num ^= AOEMDNHICCL.GetHashCode();
		}
		if (HFMEINEPBBE != 0)
		{
			num ^= HFMEINEPBBE.GetHashCode();
		}
		if (GCMPOAKJKEI.Length != 0)
		{
			num ^= GCMPOAKJKEI.GetHashCode();
		}
		if (DLNHNEEPNMM.Length != 0)
		{
			num ^= DLNHNEEPNMM.GetHashCode();
		}
		if (NHPIJJBGBCP.Length != 0)
		{
			num ^= NHPIJJBGBCP.GetHashCode();
		}
		if (GJOLJHALJAN.Length != 0)
		{
			num ^= GJOLJHALJAN.GetHashCode();
		}
		if (MDOPBIHCFDL.Length != 0)
		{
			num ^= MDOPBIHCFDL.GetHashCode();
		}
		if (ONJDAEOMKNA != 0)
		{
			num ^= ONJDAEOMKNA.GetHashCode();
		}
		if (LMFMNLLOOPJ != 0)
		{
			num ^= LMFMNLLOOPJ.GetHashCode();
		}
		if (JPEPGMMLEKA != 0)
		{
			num ^= JPEPGMMLEKA.GetHashCode();
		}
		if (MNGEJIMBNBF.Length != 0)
		{
			num ^= MNGEJIMBNBF.GetHashCode();
		}
		if (MHPOBCKNJDL != 0)
		{
			num ^= MHPOBCKNJDL.GetHashCode();
		}
		num ^= NFJAEKBOFHB.GetHashCode();
		if (COEBAHCEDBJ != 0)
		{
			num ^= COEBAHCEDBJ.GetHashCode();
		}
		if (DACPAJNOGCA != 0)
		{
			num ^= DACPAJNOGCA.GetHashCode();
		}
		if (FJGAOLCFJBE)
		{
			num ^= FJGAOLCFJBE.GetHashCode();
		}
		if (PEHEBPCNJFG != 0)
		{
			num ^= PEHEBPCNJFG.GetHashCode();
		}
		if (MGIOKPGNOCN != 0)
		{
			num ^= MGIOKPGNOCN.GetHashCode();
		}
		if (CNDPJJGDNFF.Length != 0)
		{
			num ^= CNDPJJGDNFF.GetHashCode();
		}
		if (BCEJGFOOLPH)
		{
			num ^= BCEJGFOOLPH.GetHashCode();
		}
		if (OJMGHMENBJF)
		{
			num ^= OJMGHMENBJF.GetHashCode();
		}
		if (PBAHJMJLNGB.Length != 0)
		{
			num ^= PBAHJMJLNGB.GetHashCode();
		}
		if (GCKKBKIHPHM != 0)
		{
			num ^= GCKKBKIHPHM.GetHashCode();
		}
		if (CLGIDMJCPFC != 0)
		{
			num ^= CLGIDMJCPFC.GetHashCode();
		}
		if (JCLFHNHKGHO != 0)
		{
			num ^= JCLFHNHKGHO.GetHashCode();
		}
		if (AFIIFFHGAHJ != 0)
		{
			num ^= AFIIFFHGAHJ.GetHashCode();
		}
		if (IEDAMFHPGFC != 0)
		{
			num ^= IEDAMFHPGFC.GetHashCode();
		}
		if (IKFCDGBAJMM != 0)
		{
			num ^= IKFCDGBAJMM.GetHashCode();
		}
		if (PAJHPABFPKB)
		{
			num ^= PAJHPABFPKB.GetHashCode();
		}
		if (KIOPNCHFKEI)
		{
			num ^= KIOPNCHFKEI.GetHashCode();
		}
		if (GECKMFMBGMB != 0)
		{
			num ^= GECKMFMBGMB.GetHashCode();
		}
		if (INGDKCPGBKH != 0)
		{
			num ^= INGDKCPGBKH.GetHashCode();
		}
		if (BIEANDNMDHD != 0)
		{
			num ^= BIEANDNMDHD.GetHashCode();
		}
		if (JAFBHFKADPH.Length != 0)
		{
			num ^= JAFBHFKADPH.GetHashCode();
		}
		if (BKPMNKONGAH)
		{
			num ^= BKPMNKONGAH.GetHashCode();
		}
		if (AJJMJILCEEH != 0)
		{
			num ^= AJJMJILCEEH.GetHashCode();
		}
		if (CIONHBIOJKI.Length != 0)
		{
			num ^= CIONHBIOJKI.GetHashCode();
		}
		if (MKDCKCMOIBK != 0)
		{
			num ^= MKDCKCMOIBK.GetHashCode();
		}
		if (KFMCGMKEKBO != 0)
		{
			num ^= KFMCGMKEKBO.GetHashCode();
		}
		if (OMLOJEJEKCJ != 0)
		{
			num ^= OMLOJEJEKCJ.GetHashCode();
		}
		if (POPPMJGCPPO)
		{
			num ^= POPPMJGCPPO.GetHashCode();
		}
		if (GGEHIPPHMCM != 0)
		{
			num ^= GGEHIPPHMCM.GetHashCode();
		}
		if (HNGKMKAPCAO)
		{
			num ^= HNGKMKAPCAO.GetHashCode();
		}
		if (JLEALJAPCDD != 0)
		{
			num ^= JLEALJAPCDD.GetHashCode();
		}
		if (LIFCHOJGGLN != 0)
		{
			num ^= LIFCHOJGGLN.GetHashCode();
		}
		if (CGKADJFCMNF)
		{
			num ^= CGKADJFCMNF.GetHashCode();
		}
		if (FDCGGBBONOA.Length != 0)
		{
			num ^= FDCGGBBONOA.GetHashCode();
		}
		if (MEJOFNCHJJB.Length != 0)
		{
			num ^= MEJOFNCHJJB.GetHashCode();
		}
		if (NAAHAAALNHI)
		{
			num ^= NAAHAAALNHI.GetHashCode();
		}
		if (GNPIOGIHOPB.Length != 0)
		{
			num ^= GNPIOGIHOPB.GetHashCode();
		}
		if (GKABMMGAJFA.Length != 0)
		{
			num ^= GKABMMGAJFA.GetHashCode();
		}
		if (BELNBKJMMMA.Length != 0)
		{
			num ^= BELNBKJMMMA.GetHashCode();
		}
		if (PHPECHHKDKH.Length != 0)
		{
			num ^= PHPECHHKDKH.GetHashCode();
		}
		if (ODLGMEOFKCP != 0)
		{
			num ^= ODLGMEOFKCP.GetHashCode();
		}
		if (HOPHBMDEMLO.Length != 0)
		{
			num ^= HOPHBMDEMLO.GetHashCode();
		}
		if (IJCHFLDNJBL != 0)
		{
			num ^= IJCHFLDNJBL.GetHashCode();
		}
		if (NEFACFECHAD.Length != 0)
		{
			num ^= NEFACFECHAD.GetHashCode();
		}
		if (GNJALFFJDMC != 0)
		{
			num ^= GNJALFFJDMC.GetHashCode();
		}
		if (HCMIEDODAEM != 0)
		{
			num ^= HCMIEDODAEM.GetHashCode();
		}
		return num;
	}
}
