using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EAEGOBPPEJE : FNJFJGIKAEC, IMessage<EAEGOBPPEJE>, IMessage, IEquatable<EAEGOBPPEJE>, IDeepCloneable<EAEGOBPPEJE>, OCKHJIPBLAO, PMHKMPOFOHH, IMMGBGDNGKH, ONMBDPMPPGJ
{
	[Flags]
	public enum KACIFEAFKMH
	{
		ActionDoneWithStay = 1
	}

	[Flags]
	public enum PJPBDFMJKLB
	{
		eNone = 0,
		eCanNotMove = 1,
		eCanBeSelect = 2,
		eCanNotDead = 4,
		eCanNotApplyCoverAddition = 8,
		eCanNotControl = 0x10,
		eCanCovered = 0x20,
		eCanNotGetHeal = 0x40,
		eCanNotTranslate = 0x80,
		eCanNotRecoverPotential = 0x100,
		eCanNotInterrupt = 0x200,
		eCanNotRecoverWill = 0x400,
		eCanNotCauseWillDamage = 0x800,
		eRealInvisible = 0x1000,
		eCanNotBeWillDamage = 0x2000
	}

	public enum MLJIMGBBJKK
	{
		eDefault,
		eMaker,
		eTarget,
		eMakerGrid,
		eTargetGrid,
		eMakerPathGrids,
		eSkillChooseGrid,
		eMakerDirection,
		eMakerOppositeDirection,
		eChooseGridDirection,
		eChooseGridOppositeDirection,
		eGridOfBuffOwner,
		eChosenRefind
	}

	[Flags]
	public enum FBJFAJDLNOL
	{
		IgnoreFriendlySupport = 1,
		IgnoreEnemySupport = 2,
		AlwaysTrigger = 4
	}

	private static readonly MessageParser<EAEGOBPPEJE> MMNJJHHIGGP = new MessageParser<EAEGOBPPEJE>(() => new EAEGOBPPEJE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PFGKDOMOMEN = 2;

	private int MJDBFGBGGAJ;

	public const int PDKBINEJGNK = 3;

	private int GLHCBDPHILB;

	public const int GGKFBHKANLA = 4;

	private int ANIGEPFCIAD;

	public const int PLPHHLANONE = 5;

	private ulong HHGPMCPFEOL;

	public const int NFKIKFAHCIK = 6;

	private uint CDPFLNABFAA;

	public const int PMELOIBCIBB = 7;

	private string IBIDIJIADJI = "";

	public const int CALBDMPBPCF = 8;

	private static readonly FieldCodec<int> LBCAOEBDANE = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> NDNCLEMCIPP = new RepeatedField<int>();

	public const int EOFBDDCNGMC = 9;

	private uint NLADPBKOAJL;

	public const int OCDIEGLBKMC = 10;

	private static readonly FieldCodec<int> CLPLKNKBEIP = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> DFKDDPBPBAI = new RepeatedField<int>();

	public const int JGCGHOIDODD = 11;

	private string ALIAICLJDDJ = "";

	public const int NPIDJFCFDLL = 12;

	private uint CIJEDPMIKJH;

	public const int AHPDIMKAKNP = 13;

	private uint LFCCHGPHBNP;

	public const int CBKMKEJKBBC = 14;

	private uint FFMMIJFLOFJ;

	public const int MGACKHIDEIE = 15;

	private int FHJHCCBGKME;

	public const int DMCHEBBAJIA = 16;

	private int FMKFBOAFFIE;

	public const int HLICKAPOFEC = 17;

	private string AMMPDHBIFEP = "";

	public const int NDKDLGLELKK = 18;

	private string BDAKEFINCFC = "";

	public const int MKBKHDPDFFJ = 19;

	private int HJINBDNBFGD;

	public const int ILNLOMOCOEK = 20;

	private uint PAHPIHIENOM;

	public const int LDOGJMFHIDB = 21;

	private string PMBLPFGFAJA = "";

	public const int JEMNPIINIGK = 22;

	private string GEANEDPHHJJ = "";

	public const int OJECHPMHACE = 23;

	private string FAMPOOOOBCJ = "";

	public const int CGDLDPLOLHO = 24;

	private int IPNBDEHHFBG;

	public const int KHKBALCCGOK = 25;

	private uint OJMGIAIHLDM;

	public const int EMMLKCHMCCO = 26;

	private static readonly FieldCodec<int> NIKPKPNBPOH = FieldCodec.ForInt32(210u);

	private readonly RepeatedField<int> FJOGJGODAFJ = new RepeatedField<int>();

	public const int BDAFEEKDPGK = 27;

	private int MMMMJGMNKCL;

	public const int GKIGGJPODPF = 28;

	private int FFDCPJIOKNM;

	public const int AMOBLEIPICH = 29;

	private int HGDFCDGNHHD;

	public const int OHDLDDKACKN = 30;

	private string OHEKKFEFIIN = "";

	public const int MFFGODJAFJK = 31;

	private uint CJKFGDENIMA;

	public const int PANJPNICCKM = 32;

	private string PNBIPPLEPED = "";

	public const int FKHILAGLNHN = 33;

	private string CIBANFJJJOI = "";

	public const int KLKKDEJDHJN = 34;

	private uint PENPNMBMIPM;

	public const int DMNLHNDMPEE = 35;

	private string OBEHFIEPMOH = "";

	public const int IEDJDDGLJFN = 36;

	private uint FEPILKPGOGJ;

	public const int CKKJNFPOIEF = 37;

	private string DEMNKNDBLGH = "";

	public const int JGBKCDDACBN = 38;

	private int IABHDFGEIKK;

	public const int FDHLFFOJBMN = 39;

	private int GALMNEGBJBO;

	public const int CEMCEANEPED = 40;

	private uint OACAHOOAKJJ;

	public const int OMKNGPNKFNG = 41;

	private int AOCLBEAONCA;

	public const int MAEMNCFFLMM = 42;

	private uint MKJMHOBMLJM;

	public const int DEMLFMFHKNM = 43;

	private int EIIFJFPGFAJ;

	public const int LBCICPNABBG = 44;

	private uint DNPOADOGHAI;

	public const int BNMJEAKIAIO = 45;

	private int HLLLNNFJJOI;

	public const int DAFEMPBFOAJ = 46;

	private bool LLBELPANBDC;

	public const int GAONKCEOCFH = 47;

	private static readonly FieldCodec<int> FBPBALKELFB = FieldCodec.ForInt32(378u);

	private readonly RepeatedField<int> MNKPKHPJHMI = new RepeatedField<int>();

	public const int AENICGGAAJN = 48;

	private uint ACCIDEBADKK;

	public const int DICBCJLENOB = 49;

	private uint PHNIMDECEAN;

	public const int GIOBILJBHAJ = 50;

	private uint FMFFLGKJIOF;

	public const int GFGDNIIBBGC = 51;

	private bool AOLAGAMIJOH;

	public const int DINALHLNDOG = 52;

	private int OADAFGOCIJC;

	public const int FNEIJENOEAF = 53;

	private int HAEFPOEGENB;

	public const int GJJFJGFBLFI = 54;

	private bool OICHILHCIGI;

	public const int MKLMFHNIACB = 55;

	private int BJAEBFLHDHF;

	public const int POKPLLGEKFC = 56;

	private int OFJGGCGJPBM;

	public const int MFCNJENPLPJ = 57;

	private bool AJOIAHEGCMG;

	public const int DJFAGNAHJOE = 58;

	private string AJCGIIIGOGC = "";

	public const int POPKLMPJDHG = 59;

	private bool NOFAIGKNLAA;

	public const int OOLNMKLDNJI = 60;

	private int KECKIIBNMHL;

	public const int GHEIJIGGGLM = 61;

	private int DOLEODPJHAG;

	public const int NMEIAJCHKBK = 62;

	private int FPHPPECAJIE;

	public const int CCKGLHPPCNN = 63;

	private string KHDHPOMGKPO = "";

	public const int DABADOHFCID = 64;

	private uint JPMMINPFIFC;

	private Dictionary<HOOKCBGHHLC.EFINDNGGCDC, int> MICANBJELPO;

	private HOOKCBGHHLC.EFINDNGGCDC BLNHDHCGDKA;

	private HOOKCBGHHLC.EFINDNGGCDC IGEALEAICLC;

	private AMOLJFDNBBA OMPNAJFEIJK;

	[CompilerGenerated]
	private BOMJLJFMICM[] IHKFPKKFFPA__BackingField;

	public Dictionary<int, List<CDOCGMCGJEP>> NMJILIPOACC = new Dictionary<int, List<CDOCGMCGJEP>>();

	public List<KeyValuePair<int, List<CDOCGMCGJEP>>> EPCKCHCOFGF = new List<KeyValuePair<int, List<CDOCGMCGJEP>>>();

	public HashSet<int> AFNMGBNGNNM = new HashSet<int>();

	[CompilerGenerated]
	private BOMJLJFMICM[] PCADNCCBICB__BackingField;

	public List<BOMJLJFMICM> AIKADLBDEMB = new List<BOMJLJFMICM>();

	public List<BOMJLJFMICM> IHCNPMFHKMC = new List<BOMJLJFMICM>();

	public List<BOMJLJFMICM> FNNEPEAJNOP = new List<BOMJLJFMICM>();

	[CompilerGenerated]
	private EMLCLLOHEPF CMNBCCJFKCP__BackingField;

	[CompilerGenerated]
	private BOMJLJFMICM[] LNCICLJHPEO__BackingField;

	public MADPBOMAJEK EGAFDJFONOF;

	public ENKDLJHMBKJ AIPGLPMNGOF;

	[CompilerGenerated]
	private int EKIGNOBCEBF__BackingField;

	[CompilerGenerated]
	private int OKCFNHCIDGH__BackingField;

	[CompilerGenerated]
	private int KBMKIAIDAAI__BackingField;

	[CompilerGenerated]
	private int MLHJOMHGNPC__BackingField;

	[CompilerGenerated]
	private int LKHNHGNLDHG__BackingField;

	[CompilerGenerated]
	private ulong ADFPGJGMLGO__BackingField;

	[CompilerGenerated]
	private JBNKMOMENJD NGPEFGKLEMK__BackingField;

	[CompilerGenerated]
	private IReadOnlyList<uint> KLLLJFOOLGF__BackingField = Array.Empty<uint>();

	private bool AFNJEFMEBMJ;

	public DKKCLPNLJGG GNPMGPCICIE;

	public EOCNFEBJHKF EOCNFEBJHKF;

	public bool OBLHHBEDGGB;

	public HashSet<DevelopProperty> HBNDMLJJCOG = new HashSet<DevelopProperty>();

	[DebuggerNonUserCode]
	public static MessageParser<EAEGOBPPEJE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleBuffReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int FIMFMBLMDLD
	{
		get
		{
			return MJDBFGBGGAJ;
		}
		set
		{
			MJDBFGBGGAJ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EFGJAIHBMAI
	{
		get
		{
			return GLHCBDPHILB;
		}
		set
		{
			GLHCBDPHILB = value;
		}
	}

	[DebuggerNonUserCode]
	public int CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong NFFKJPBFJEF
	{
		get
		{
			return HHGPMCPFEOL;
		}
		set
		{
			HHGPMCPFEOL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MBAAPBHIIFN
	{
		get
		{
			return CDPFLNABFAA;
		}
		set
		{
			CDPFLNABFAA = value;
		}
	}

	[DebuggerNonUserCode]
	public string HCIIKMGFMON
	{
		get
		{
			return IBIDIJIADJI;
		}
		set
		{
			IBIDIJIADJI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BKPBFAHEHOI => NDNCLEMCIPP;

	[DebuggerNonUserCode]
	public uint NAABFNGMJBN
	{
		get
		{
			return NLADPBKOAJL;
		}
		set
		{
			NLADPBKOAJL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> GFLMFEEHIIG => DFKDDPBPBAI;

	[DebuggerNonUserCode]
	public string NOOFDBKMOBI
	{
		get
		{
			return ALIAICLJDDJ;
		}
		set
		{
			ALIAICLJDDJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint LHDLJFHBFHA
	{
		get
		{
			return CIJEDPMIKJH;
		}
		set
		{
			CIJEDPMIKJH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CIHOAIMEOJO
	{
		get
		{
			return LFCCHGPHBNP;
		}
		set
		{
			LFCCHGPHBNP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ACOAMLOIPGH
	{
		get
		{
			return FFMMIJFLOFJ;
		}
		set
		{
			FFMMIJFLOFJ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EPAIKAGICJK
	{
		get
		{
			return FHJHCCBGKME;
		}
		set
		{
			FHJHCCBGKME = value;
		}
	}

	[DebuggerNonUserCode]
	public int KJJFEHMFFDA
	{
		get
		{
			return FMKFBOAFFIE;
		}
		set
		{
			FMKFBOAFFIE = value;
		}
	}

	[DebuggerNonUserCode]
	public string BPCNKELEGNA
	{
		get
		{
			return AMMPDHBIFEP;
		}
		set
		{
			AMMPDHBIFEP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GLBOGEBFKAL
	{
		get
		{
			return BDAKEFINCFC;
		}
		set
		{
			BDAKEFINCFC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int DNEMAFNHAFJ
	{
		get
		{
			return HJINBDNBFGD;
		}
		set
		{
			HJINBDNBFGD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MGIENLPDGGH
	{
		get
		{
			return PAHPIHIENOM;
		}
		set
		{
			PAHPIHIENOM = value;
		}
	}

	[DebuggerNonUserCode]
	public string HKIDCMAHFAM
	{
		get
		{
			return PMBLPFGFAJA;
		}
		set
		{
			PMBLPFGFAJA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HOKFNALPNDC
	{
		get
		{
			return GEANEDPHHJJ;
		}
		set
		{
			GEANEDPHHJJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NDMLNFIJCLI
	{
		get
		{
			return FAMPOOOOBCJ;
		}
		set
		{
			FAMPOOOOBCJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int FJLJIGADJOE
	{
		get
		{
			return IPNBDEHHFBG;
		}
		set
		{
			IPNBDEHHFBG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GDEAOCLIDOO
	{
		get
		{
			return OJMGIAIHLDM;
		}
		set
		{
			OJMGIAIHLDM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> LILPAONBNFH => FJOGJGODAFJ;

	[DebuggerNonUserCode]
	public int IDOOKPMKIMG
	{
		get
		{
			return MMMMJGMNKCL;
		}
		set
		{
			MMMMJGMNKCL = value;
		}
	}

	[DebuggerNonUserCode]
	public int GPDDLJMKNEB
	{
		get
		{
			return FFDCPJIOKNM;
		}
		set
		{
			FFDCPJIOKNM = value;
		}
	}

	[DebuggerNonUserCode]
	public int OFPMEHDPJMJ
	{
		get
		{
			return HGDFCDGNHHD;
		}
		set
		{
			HGDFCDGNHHD = value;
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
	public string FINCKKCBJMH
	{
		get
		{
			return PNBIPPLEPED;
		}
		set
		{
			PNBIPPLEPED = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string AMAINBNGKAK
	{
		get
		{
			return DEMNKNDBLGH;
		}
		set
		{
			DEMNKNDBLGH = ProtoPreconditions.CheckNotNull(value, "value");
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
	public int NFNNIPBHKNE
	{
		get
		{
			return GALMNEGBJBO;
		}
		set
		{
			GALMNEGBJBO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint INGIJDFEDDP
	{
		get
		{
			return OACAHOOAKJJ;
		}
		set
		{
			OACAHOOAKJJ = value;
		}
	}

	[DebuggerNonUserCode]
	public int IEDGGEOCMPN
	{
		get
		{
			return AOCLBEAONCA;
		}
		set
		{
			AOCLBEAONCA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AILOOHBNJEM
	{
		get
		{
			return MKJMHOBMLJM;
		}
		set
		{
			MKJMHOBMLJM = value;
		}
	}

	[DebuggerNonUserCode]
	public int AFMOJOPAPAK
	{
		get
		{
			return EIIFJFPGFAJ;
		}
		set
		{
			EIIFJFPGFAJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OOKNFKBILLD
	{
		get
		{
			return DNPOADOGHAI;
		}
		set
		{
			DNPOADOGHAI = value;
		}
	}

	[DebuggerNonUserCode]
	public int NMAKLFOEMFI
	{
		get
		{
			return HLLLNNFJJOI;
		}
		set
		{
			HLLLNNFJJOI = value;
		}
	}

	[DebuggerNonUserCode]
	public bool PHNCGFHNIPL
	{
		get
		{
			return LLBELPANBDC;
		}
		set
		{
			LLBELPANBDC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DCLDGPDODFD => MNKPKHPJHMI;

	[DebuggerNonUserCode]
	public uint PMOJJHLBIDN
	{
		get
		{
			return ACCIDEBADKK;
		}
		set
		{
			ACCIDEBADKK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GINOJGMCAPJ
	{
		get
		{
			return PHNIMDECEAN;
		}
		set
		{
			PHNIMDECEAN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JJKJCGIFNJB
	{
		get
		{
			return FMFFLGKJIOF;
		}
		set
		{
			FMFFLGKJIOF = value;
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
	public int KAOEJIBMOGK
	{
		get
		{
			return OADAFGOCIJC;
		}
		set
		{
			OADAFGOCIJC = value;
		}
	}

	[DebuggerNonUserCode]
	public int GJBFKJANHCI
	{
		get
		{
			return HAEFPOEGENB;
		}
		set
		{
			HAEFPOEGENB = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CPMPBFJBAGM
	{
		get
		{
			return OICHILHCIGI;
		}
		set
		{
			OICHILHCIGI = value;
		}
	}

	[DebuggerNonUserCode]
	public int MCJLLKGMOMD
	{
		get
		{
			return BJAEBFLHDHF;
		}
		set
		{
			BJAEBFLHDHF = value;
		}
	}

	[DebuggerNonUserCode]
	public int PPIPAGBMCGF
	{
		get
		{
			return OFJGGCGJPBM;
		}
		set
		{
			OFJGGCGJPBM = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CGAOFLBEGLD
	{
		get
		{
			return AJOIAHEGCMG;
		}
		set
		{
			AJOIAHEGCMG = value;
		}
	}

	[DebuggerNonUserCode]
	public string NGFGCJCPKCF
	{
		get
		{
			return AJCGIIIGOGC;
		}
		set
		{
			AJCGIIIGOGC = ProtoPreconditions.CheckNotNull(value, "value");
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
	public int DPMLGPHLKBM
	{
		get
		{
			return KECKIIBNMHL;
		}
		set
		{
			KECKIIBNMHL = value;
		}
	}

	[DebuggerNonUserCode]
	public int EBNLEIIKBHO
	{
		get
		{
			return DOLEODPJHAG;
		}
		set
		{
			DOLEODPJHAG = value;
		}
	}

	[DebuggerNonUserCode]
	public int MGFFJLLEFKK
	{
		get
		{
			return FPHPPECAJIE;
		}
		set
		{
			FPHPPECAJIE = value;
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
	public uint CABBJHPJHFH
	{
		get
		{
			return JPMMINPFIFC;
		}
		set
		{
			JPMMINPFIFC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int BCBAIKFNLOK => FIMFMBLMDLD;

	public int HIENFNOODBC => EFGJAIHBMAI;

	public int JJDBINEHHEK => CBLHHMLLKCE;

	public ulong NPHIFIMDPEA => NFFKJPBFJEF;

	public uint BPLPAPOHGPL => MBAAPBHIIFN;

	public string PJNFGDILOBP => HCIIKMGFMON;

	public RepeatedField<int> LGAAHFEPEML => BKPBFAHEHOI;

	public uint KINBENHEMIM => NAABFNGMJBN;

	public RepeatedField<int> KGBIFCPGPFN => GFLMFEEHIIG;

	public string JHJOFGBAFME => NOOFDBKMOBI;

	public uint DOGCJFDKLOB => LHDLJFHBFHA;

	public uint EEGENEAFABN => CIHOAIMEOJO;

	public uint ODIBIBJHDAF => ACOAMLOIPGH;

	public int CKCFEFMBHIM => EPAIKAGICJK;

	public int PEGAOEDGLLN => KJJFEHMFFDA;

	public string INDBPNBFFMP => BPCNKELEGNA;

	public string IEMNMEEHMBI => GLBOGEBFKAL;

	public int NCPMADDGKPK => DNEMAFNHAFJ;

	public uint GNLKOOBFJCH => MGIENLPDGGH;

	public string LKBPOAJHLOP => HKIDCMAHFAM;

	public string BCCGLOFALAF => HOKFNALPNDC;

	public string FNLIGACGNGO => NDMLNFIJCLI;

	public int HMNFDHIGKAM => FJLJIGADJOE;

	public uint GDFGEANOEKM => GDEAOCLIDOO;

	public RepeatedField<int> AAJKFPIHOLH => LILPAONBNFH;

	public int KOLAFPPHABK => IDOOKPMKIMG;

	public int FFACJGNKIGL => GPDDLJMKNEB;

	public int ENLMBJPKAOB => OFPMEHDPJMJ;

	public string PLDNADKNAIA => KMJFHKHIHJC;

	public uint PIDPCOGGPBA => IGPFKLFJLLB;

	public string GGODIEOALDC => FINCKKCBJMH;

	public string DNLKIGKBACJ => NHPIJJBGBCP;

	public uint FJGNLLKNIHD => HFMEINEPBBE;

	public string AKBCMAECIMG => GCMPOAKJKEI;

	public uint ANJJMECMLCM => MNJOIOEHOLD;

	public string FJPEDDJOIPP => AMAINBNGKAK;

	public int ICMBLMOGINJ => OJCCLPHJJGB;

	public int AIPKMHLBKOM => NFNNIPBHKNE;

	public uint OFPBKOOKPJJ => INGIJDFEDDP;

	public int APBCHFHPGBD => IEDGGEOCMPN;

	public uint AABDBNNMOMI => AILOOHBNJEM;

	public int FDBEKOAKPKD => AFMOJOPAPAK;

	public uint NCIFALBCGOL => OOKNFKBILLD;

	public int HJNLGJIMHCC => NMAKLFOEMFI;

	public bool DENFGPMBAND => PHNCGFHNIPL;

	public RepeatedField<int> KENCEOBIEKI => DCLDGPDODFD;

	public uint KBHBNJPOLHD => PMOJJHLBIDN;

	public uint BOBBDCFEGDP => GINOJGMCAPJ;

	public uint PIADPCOEEEO => JJKJCGIFNJB;

	public bool HJAEKOJEJPF => KIOPNCHFKEI;

	public int MHFIHHINAKG => KAOEJIBMOGK;

	public int HJLKEBEIHGI => GJBFKJANHCI;

	public bool IPKDLGDLLNO => CPMPBFJBAGM;

	public int AJKPCAOBNDN => MCJLLKGMOMD;

	public int FFLDMMNDGEG => PPIPAGBMCGF;

	public bool AKNJAOPLMEP => CGAOFLBEGLD;

	public string FGKJPEMPGCG => NGFGCJCPKCF;

	public bool FAAENPPKJJM => HNGKMKAPCAO;

	public int DIOLMGMMAME => DPMLGPHLKBM;

	public int JJOINMDKCGD => EBNLEIIKBHO;

	public int HFOPHFDCOMI => MGFFJLLEFKK;

	public string LNHAGFAKMHN => PBAHJMJLNGB;

	public uint CKNOCGDAEEL => CABBJHPJHFH;

	public AMOLJFDNBBA ADLKICMKFJD
	{
		get
		{
			if (!BLNHDHCGDKA.Equals(IGEALEAICLC) || OMPNAJFEIJK == null)
			{
				BLNHDHCGDKA = IGEALEAICLC;
				int num = AAPEMFNDBCD(BLNHDHCGDKA);
				if (num > 0)
				{
					OMPNAJFEIJK = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById((uint)num);
				}
				else
				{
					OMPNAJFEIJK = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(BJHIGAPDGBP);
				}
			}
			return OMPNAJFEIJK;
		}
	}

	public JPKBLHJDOAI HEAKDELLBPK => JLIFLHHJAEI;

	public JPKBLHJDOAI JLIFLHHJAEI
	{
		get
		{
			if (ADLKICMKFJD == null)
			{
				return null;
			}
			return ADLKICMKFJD.LOFOELMBDBM;
		}
	}

	public JPKBLHJDOAI GHIHLPBMMAM => NMCCBOLMLIB;

	public JPKBLHJDOAI NMCCBOLMLIB
	{
		get
		{
			if (ADLKICMKFJD == null)
			{
				return null;
			}
			return ADLKICMKFJD.JNKJGPLPKNN;
		}
	}

	public string HHGDAAFMFEI => MPBFLGJGPED;

	public string MPBFLGJGPED
	{
		get
		{
			if (ADLKICMKFJD == null)
			{
				return null;
			}
			return ADLKICMKFJD.EKLCJLPPFLD;
		}
	}

	public bool OMNGFADIEGG => (NFFKJPBFJEF & LKPKEOCIFAI.CJBBBNEDPJE.CAIEHNDOCPC) != 0;

	public bool MPFBKNEFNGL => AIPKMHLBKOM == 1;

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

	public BOMJLJFMICM[] LGIKIMGJIHD
	{
		[CompilerGenerated]
		get
		{
			return PCADNCCBICB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PCADNCCBICB__BackingField = value;
		}
	}

	public EMLCLLOHEPF INHGCCGNABO
	{
		[CompilerGenerated]
		get
		{
			return CMNBCCJFKCP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CMNBCCJFKCP__BackingField = value;
		}
	}

	public BOMJLJFMICM[] OFCGGMIFJKN
	{
		[CompilerGenerated]
		get
		{
			return LNCICLJHPEO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LNCICLJHPEO__BackingField = value;
		}
	}

	public int ALLIPFIIJCK
	{
		[CompilerGenerated]
		get
		{
			return EKIGNOBCEBF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EKIGNOBCEBF__BackingField = value;
		}
	}

	public int ICHCBOKGKHF
	{
		[CompilerGenerated]
		get
		{
			return OKCFNHCIDGH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OKCFNHCIDGH__BackingField = value;
		}
	}

	public int EJFFKINAFAA
	{
		[CompilerGenerated]
		get
		{
			return KBMKIAIDAAI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KBMKIAIDAAI__BackingField = value;
		}
	}

	public int PLINNKPPDLN
	{
		[CompilerGenerated]
		get
		{
			return MLHJOMHGNPC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MLHJOMHGNPC__BackingField = value;
		}
	}

	public int LFLCNMLKKPG
	{
		[CompilerGenerated]
		get
		{
			return LKHNHGNLDHG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LKHNHGNLDHG__BackingField = value;
		}
	}

	public ulong LCKFAOPNDBM
	{
		[CompilerGenerated]
		get
		{
			return ADFPGJGMLGO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ADFPGJGMLGO__BackingField = value;
		}
	}

	public FBJFAJDLNOL FIJIJNPCNKC
	{
		get
		{
			if (CABBJHPJHFH != 0)
			{
				return (FBJFAJDLNOL)CABBJHPJHFH;
			}
			return FBJFAJDLNOL.IgnoreFriendlySupport;
		}
	}

	public JBNKMOMENJD AIAKNIDPLPA
	{
		[CompilerGenerated]
		get
		{
			return NGPEFGKLEMK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NGPEFGKLEMK__BackingField = value;
		}
	}

	public IReadOnlyList<uint> FBIHLBAPAJK
	{
		[CompilerGenerated]
		get
		{
			return KLLLJFOOLGF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KLLLJFOOLGF__BackingField = value;
		}
	}

	public bool DGCFKOJEKMJ => FHGMLPIHKEI(PJMGLJMCBAL.InsteadOfBuffDispel);

	public bool HOBPPEBJNFL => DPMLGPHLKBM != 0;

	public bool IIIIEDEGGIB()
	{
		return AFNJEFMEBMJ;
	}

	private int AAPEMFNDBCD(HOOKCBGHHLC.EFINDNGGCDC JJHIEGJDPCP)
	{
		if (MICANBJELPO == null)
		{
			return 0;
		}
		if (MICANBJELPO.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return value;
		}
		foreach (KeyValuePair<HOOKCBGHHLC.EFINDNGGCDC, int> item in MICANBJELPO)
		{
			if ((item.Key.JOFKANPGNHN == JJHIEGJDPCP.JOFKANPGNHN || item.Key.JOFKANPGNHN < 0) && (item.Key.GEHDGIPELJC == JJHIEGJDPCP.GEHDGIPELJC || item.Key.GEHDGIPELJC < 0))
			{
				return item.Value;
			}
		}
		return 0;
	}

	public bool FHGMLPIHKEI(PJMGLJMCBAL DPGPDCIMDHA)
	{
		BOMJLJFMICM[] array = LGIKIMGJIHD;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].NLCEOGLCJCH == DPGPDCIMDHA)
			{
				return true;
			}
		}
		return false;
	}

	public void NEOJDLOGEGD()
	{
		AIAKNIDPLPA = null;
		LFLCNMLKKPG = 0;
		INHGCCGNABO = null;
		if (LGIKIMGJIHD.Length == 0)
		{
			return;
		}
		BOMJLJFMICM[] array = LGIKIMGJIHD;
		foreach (BOMJLJFMICM bOMJLJFMICM in array)
		{
			if (bOMJLJFMICM == null)
			{
				continue;
			}
			if (bOMJLJFMICM.NLCEOGLCJCH == PJMGLJMCBAL.Feature)
			{
				if (ICHCBOKGKHF != 0)
				{
					NKPCJIMOOLG.HCACLDKOOCC(string.Format("battle_buff.xlsx id:{0} {1} 中 {2} 只能配置一个, Buff特性支持多选", BJHIGAPDGBP, "OngoingEffect", bOMJLJFMICM.NLCEOGLCJCH.AOGICOKKCMM()));
				}
				CHIHOKLAMCJ cHIHOKLAMCJ = (CHIHOKLAMCJ)bOMJLJFMICM;
				ICHCBOKGKHF |= cHIHOKLAMCJ.OIFBAKHPBMN;
				ALLIPFIIJCK = cHIHOKLAMCJ.FHAHOBCKCIE;
			}
			if (bOMJLJFMICM.NLCEOGLCJCH == PJMGLJMCBAL.WeakElementTag)
			{
				PJFGEFNDEIA pJFGEFNDEIA = (PJFGEFNDEIA)bOMJLJFMICM;
				if (pJFGEFNDEIA.PGFHGNNBODG == 0)
				{
					EJFFKINAFAA = 0;
				}
				else
				{
					EJFFKINAFAA = pJFGEFNDEIA.PGFHGNNBODG;
				}
			}
			if (bOMJLJFMICM.NLCEOGLCJCH == PJMGLJMCBAL.WeakWeaponTag)
			{
				LIHNLAFBBBC lIHNLAFBBBC = (LIHNLAFBBBC)bOMJLJFMICM;
				if (lIHNLAFBBBC.PEMGFIPJFAB == 0)
				{
					PLINNKPPDLN = 0;
				}
				else
				{
					PLINNKPPDLN = lIHNLAFBBBC.PEMGFIPJFAB;
				}
			}
			if (bOMJLJFMICM.NLCEOGLCJCH == PJMGLJMCBAL.ImmunityBuff)
			{
				HAFHLDCAIKB hAFHLDCAIKB = (HAFHLDCAIKB)bOMJLJFMICM;
				if (hAFHLDCAIKB.GNFCOGGNDKE.NFFKJPBFJEF != 0)
				{
					LCKFAOPNDBM = hAFHLDCAIKB.GNFCOGGNDKE.NFFKJPBFJEF;
				}
			}
			if (bOMJLJFMICM.NLCEOGLCJCH == PJMGLJMCBAL.DelaySuppressRecover && AIAKNIDPLPA == null)
			{
				AIAKNIDPLPA = (JBNKMOMENJD)bOMJLJFMICM;
			}
			if (bOMJLJFMICM.NLCEOGLCJCH == PJMGLJMCBAL.AddEnemyBattleType)
			{
				LFLCNMLKKPG = ((JOIBEOKDHBC)bOMJLJFMICM).FJBAKNMHFBM;
			}
			if (bOMJLJFMICM.NLCEOGLCJCH == PJMGLJMCBAL.BuffPropertyImprove)
			{
				if (INHGCCGNABO != null)
				{
					NKPCJIMOOLG.HCACLDKOOCC(string.Format("battle_buff.xlsx id:{0} {1} 中 {2} 只能配置一个", BJHIGAPDGBP, "OngoingEffect", bOMJLJFMICM.NLCEOGLCJCH.AOGICOKKCMM()));
					continue;
				}
				INHGCCGNABO = (EMLCLLOHEPF)bOMJLJFMICM;
			}
			switch (bOMJLJFMICM.NLCEOGLCJCH)
			{
			case PJMGLJMCBAL.PropModify:
			case PJMGLJMCBAL.Shield:
			case PJMGLJMCBAL.Aura:
			case PJMGLJMCBAL.PropModifyOnce:
			case PJMGLJMCBAL.ModifyAbilityCastCount:
			case PJMGLJMCBAL.SpreadDamage:
			case PJMGLJMCBAL.NegativeDefenseDamage:
			case PJMGLJMCBAL.RangeCheckEntityCount:
			case PJMGLJMCBAL.ProtectAroundCover:
			case PJMGLJMCBAL.InsteadOfBuffDispel:
			case PJMGLJMCBAL.RestrainOrDmgChange:
			case PJMGLJMCBAL.DisplacementChange:
			case PJMGLJMCBAL.OnImmunityNegativeMagicField:
			case PJMGLJMCBAL.EnergyBounce:
				AIKADLBDEMB.Add(bOMJLJFMICM);
				break;
			}
			if (bOMJLJFMICM.NLCEOGLCJCH == PJMGLJMCBAL.PropModify || bOMJLJFMICM.NLCEOGLCJCH == PJMGLJMCBAL.PropModifyOnce)
			{
				IHCNPMFHKMC.Add(bOMJLJFMICM);
			}
			if (bOMJLJFMICM.NLCEOGLCJCH == PJMGLJMCBAL.Shield)
			{
				FNNEPEAJNOP.Add(bOMJLJFMICM);
			}
			if (bOMJLJFMICM.NLCEOGLCJCH == PJMGLJMCBAL.SpecifyUseOnlySkills)
			{
				if (FBIHLBAPAJK.Count > 0)
				{
					NKPCJIMOOLG.HCACLDKOOCC(string.Format("battle_buff.xlsx  id:{0} {1}中{2} 只能配置一个", BJHIGAPDGBP, "OngoingEffect", bOMJLJFMICM.NLCEOGLCJCH.AOGICOKKCMM()));
				}
				FBIHLBAPAJK = ((CIPCGCNHLHF)bOMJLJFMICM).FBIHLBAPAJK;
			}
		}
	}

	public string POGINFGMMNJ(HOOKCBGHHLC.EFINDNGGCDC JJHIEGJDPCP)
	{
		IGEALEAICLC = JJHIEGJDPCP;
		if (ADLKICMKFJD == null)
		{
			return null;
		}
		return ADLKICMKFJD.EKLCJLPPFLD;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EAEGOBPPEJE(EAEGOBPPEJE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MJDBFGBGGAJ = FAGMGGJEEDO.MJDBFGBGGAJ;
		GLHCBDPHILB = FAGMGGJEEDO.GLHCBDPHILB;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		HHGPMCPFEOL = FAGMGGJEEDO.HHGPMCPFEOL;
		CDPFLNABFAA = FAGMGGJEEDO.CDPFLNABFAA;
		IBIDIJIADJI = FAGMGGJEEDO.IBIDIJIADJI;
		NDNCLEMCIPP = FAGMGGJEEDO.NDNCLEMCIPP.Clone();
		NLADPBKOAJL = FAGMGGJEEDO.NLADPBKOAJL;
		DFKDDPBPBAI = FAGMGGJEEDO.DFKDDPBPBAI.Clone();
		ALIAICLJDDJ = FAGMGGJEEDO.ALIAICLJDDJ;
		CIJEDPMIKJH = FAGMGGJEEDO.CIJEDPMIKJH;
		LFCCHGPHBNP = FAGMGGJEEDO.LFCCHGPHBNP;
		FFMMIJFLOFJ = FAGMGGJEEDO.FFMMIJFLOFJ;
		FHJHCCBGKME = FAGMGGJEEDO.FHJHCCBGKME;
		FMKFBOAFFIE = FAGMGGJEEDO.FMKFBOAFFIE;
		AMMPDHBIFEP = FAGMGGJEEDO.AMMPDHBIFEP;
		BDAKEFINCFC = FAGMGGJEEDO.BDAKEFINCFC;
		HJINBDNBFGD = FAGMGGJEEDO.HJINBDNBFGD;
		PAHPIHIENOM = FAGMGGJEEDO.PAHPIHIENOM;
		PMBLPFGFAJA = FAGMGGJEEDO.PMBLPFGFAJA;
		GEANEDPHHJJ = FAGMGGJEEDO.GEANEDPHHJJ;
		FAMPOOOOBCJ = FAGMGGJEEDO.FAMPOOOOBCJ;
		IPNBDEHHFBG = FAGMGGJEEDO.IPNBDEHHFBG;
		OJMGIAIHLDM = FAGMGGJEEDO.OJMGIAIHLDM;
		FJOGJGODAFJ = FAGMGGJEEDO.FJOGJGODAFJ.Clone();
		MMMMJGMNKCL = FAGMGGJEEDO.MMMMJGMNKCL;
		FFDCPJIOKNM = FAGMGGJEEDO.FFDCPJIOKNM;
		HGDFCDGNHHD = FAGMGGJEEDO.HGDFCDGNHHD;
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
		CJKFGDENIMA = FAGMGGJEEDO.CJKFGDENIMA;
		PNBIPPLEPED = FAGMGGJEEDO.PNBIPPLEPED;
		CIBANFJJJOI = FAGMGGJEEDO.CIBANFJJJOI;
		PENPNMBMIPM = FAGMGGJEEDO.PENPNMBMIPM;
		OBEHFIEPMOH = FAGMGGJEEDO.OBEHFIEPMOH;
		FEPILKPGOGJ = FAGMGGJEEDO.FEPILKPGOGJ;
		DEMNKNDBLGH = FAGMGGJEEDO.DEMNKNDBLGH;
		IABHDFGEIKK = FAGMGGJEEDO.IABHDFGEIKK;
		GALMNEGBJBO = FAGMGGJEEDO.GALMNEGBJBO;
		OACAHOOAKJJ = FAGMGGJEEDO.OACAHOOAKJJ;
		AOCLBEAONCA = FAGMGGJEEDO.AOCLBEAONCA;
		MKJMHOBMLJM = FAGMGGJEEDO.MKJMHOBMLJM;
		EIIFJFPGFAJ = FAGMGGJEEDO.EIIFJFPGFAJ;
		DNPOADOGHAI = FAGMGGJEEDO.DNPOADOGHAI;
		HLLLNNFJJOI = FAGMGGJEEDO.HLLLNNFJJOI;
		LLBELPANBDC = FAGMGGJEEDO.LLBELPANBDC;
		MNKPKHPJHMI = FAGMGGJEEDO.MNKPKHPJHMI.Clone();
		ACCIDEBADKK = FAGMGGJEEDO.ACCIDEBADKK;
		PHNIMDECEAN = FAGMGGJEEDO.PHNIMDECEAN;
		FMFFLGKJIOF = FAGMGGJEEDO.FMFFLGKJIOF;
		AOLAGAMIJOH = FAGMGGJEEDO.AOLAGAMIJOH;
		OADAFGOCIJC = FAGMGGJEEDO.OADAFGOCIJC;
		HAEFPOEGENB = FAGMGGJEEDO.HAEFPOEGENB;
		OICHILHCIGI = FAGMGGJEEDO.OICHILHCIGI;
		BJAEBFLHDHF = FAGMGGJEEDO.BJAEBFLHDHF;
		OFJGGCGJPBM = FAGMGGJEEDO.OFJGGCGJPBM;
		AJOIAHEGCMG = FAGMGGJEEDO.AJOIAHEGCMG;
		AJCGIIIGOGC = FAGMGGJEEDO.AJCGIIIGOGC;
		NOFAIGKNLAA = FAGMGGJEEDO.NOFAIGKNLAA;
		KECKIIBNMHL = FAGMGGJEEDO.KECKIIBNMHL;
		DOLEODPJHAG = FAGMGGJEEDO.DOLEODPJHAG;
		FPHPPECAJIE = FAGMGGJEEDO.FPHPPECAJIE;
		KHDHPOMGKPO = FAGMGGJEEDO.KHDHPOMGKPO;
		JPMMINPFIFC = FAGMGGJEEDO.JPMMINPFIFC;
	}

	public static AMOLJFDNBBA BJEJEBJDPHP(uint IHCHOJFOAAJ, HOOKCBGHHLC.EFINDNGGCDC JJHIEGJDPCP)
	{
		EAEGOBPPEJE dataById = LKPKEOCIFAI.IIJJLHEJDJG.GetDataById(IHCHOJFOAAJ, ignoreEmpty: true);
		if (dataById != null)
		{
			return dataById.DLHMFFNJEAJ(JJHIEGJDPCP);
		}
		return LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(IHCHOJFOAAJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (FIMFMBLMDLD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(FIMFMBLMDLD);
		}
		if (EFGJAIHBMAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(EFGJAIHBMAI);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(CBLHHMLLKCE);
		}
		if (NFFKJPBFJEF != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt64(NFFKJPBFJEF);
		}
		if (MBAAPBHIIFN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(MBAAPBHIIFN);
		}
		if (HCIIKMGFMON.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(HCIIKMGFMON);
		}
		NDNCLEMCIPP.WriteTo(PIDKCNDGKEF, LBCAOEBDANE);
		if (NAABFNGMJBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(NAABFNGMJBN);
		}
		DFKDDPBPBAI.WriteTo(PIDKCNDGKEF, CLPLKNKBEIP);
		if (NOOFDBKMOBI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(NOOFDBKMOBI);
		}
		if (LHDLJFHBFHA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(LHDLJFHBFHA);
		}
		if (CIHOAIMEOJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(CIHOAIMEOJO);
		}
		if (ACOAMLOIPGH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(ACOAMLOIPGH);
		}
		if (EPAIKAGICJK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteInt32(EPAIKAGICJK);
		}
		if (KJJFEHMFFDA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteInt32(KJJFEHMFFDA);
		}
		if (BPCNKELEGNA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteString(BPCNKELEGNA);
		}
		if (GLBOGEBFKAL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteString(GLBOGEBFKAL);
		}
		if (DNEMAFNHAFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteInt32(DNEMAFNHAFJ);
		}
		if (MGIENLPDGGH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(MGIENLPDGGH);
		}
		if (HKIDCMAHFAM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteString(HKIDCMAHFAM);
		}
		if (HOKFNALPNDC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(178, 1);
			PIDKCNDGKEF.WriteString(HOKFNALPNDC);
		}
		if (NDMLNFIJCLI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(186, 1);
			PIDKCNDGKEF.WriteString(NDMLNFIJCLI);
		}
		if (FJLJIGADJOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteInt32(FJLJIGADJOE);
		}
		if (GDEAOCLIDOO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(200, 1);
			PIDKCNDGKEF.WriteUInt32(GDEAOCLIDOO);
		}
		FJOGJGODAFJ.WriteTo(PIDKCNDGKEF, NIKPKPNBPOH);
		if (IDOOKPMKIMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(216, 1);
			PIDKCNDGKEF.WriteInt32(IDOOKPMKIMG);
		}
		if (GPDDLJMKNEB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(224, 1);
			PIDKCNDGKEF.WriteInt32(GPDDLJMKNEB);
		}
		if (OFPMEHDPJMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(232, 1);
			PIDKCNDGKEF.WriteInt32(OFPMEHDPJMJ);
		}
		if (KMJFHKHIHJC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(242, 1);
			PIDKCNDGKEF.WriteString(KMJFHKHIHJC);
		}
		if (IGPFKLFJLLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(248, 1);
			PIDKCNDGKEF.WriteUInt32(IGPFKLFJLLB);
		}
		if (FINCKKCBJMH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(130, 2);
			PIDKCNDGKEF.WriteString(FINCKKCBJMH);
		}
		if (NHPIJJBGBCP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(138, 2);
			PIDKCNDGKEF.WriteString(NHPIJJBGBCP);
		}
		if (HFMEINEPBBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 2);
			PIDKCNDGKEF.WriteUInt32(HFMEINEPBBE);
		}
		if (GCMPOAKJKEI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(154, 2);
			PIDKCNDGKEF.WriteString(GCMPOAKJKEI);
		}
		if (MNJOIOEHOLD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 2);
			PIDKCNDGKEF.WriteUInt32(MNJOIOEHOLD);
		}
		if (AMAINBNGKAK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(170, 2);
			PIDKCNDGKEF.WriteString(AMAINBNGKAK);
		}
		if (OJCCLPHJJGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 2);
			PIDKCNDGKEF.WriteInt32(OJCCLPHJJGB);
		}
		if (NFNNIPBHKNE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 2);
			PIDKCNDGKEF.WriteInt32(NFNNIPBHKNE);
		}
		if (INGIJDFEDDP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 2);
			PIDKCNDGKEF.WriteUInt32(INGIJDFEDDP);
		}
		if (IEDGGEOCMPN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(200, 2);
			PIDKCNDGKEF.WriteInt32(IEDGGEOCMPN);
		}
		if (AILOOHBNJEM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(208, 2);
			PIDKCNDGKEF.WriteUInt32(AILOOHBNJEM);
		}
		if (AFMOJOPAPAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(216, 2);
			PIDKCNDGKEF.WriteInt32(AFMOJOPAPAK);
		}
		if (OOKNFKBILLD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(224, 2);
			PIDKCNDGKEF.WriteUInt32(OOKNFKBILLD);
		}
		if (NMAKLFOEMFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(232, 2);
			PIDKCNDGKEF.WriteInt32(NMAKLFOEMFI);
		}
		if (PHNCGFHNIPL)
		{
			PIDKCNDGKEF.WriteRawTag(240, 2);
			PIDKCNDGKEF.WriteBool(PHNCGFHNIPL);
		}
		MNKPKHPJHMI.WriteTo(PIDKCNDGKEF, FBPBALKELFB);
		if (PMOJJHLBIDN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 3);
			PIDKCNDGKEF.WriteUInt32(PMOJJHLBIDN);
		}
		if (GINOJGMCAPJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 3);
			PIDKCNDGKEF.WriteUInt32(GINOJGMCAPJ);
		}
		if (JJKJCGIFNJB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 3);
			PIDKCNDGKEF.WriteUInt32(JJKJCGIFNJB);
		}
		if (KIOPNCHFKEI)
		{
			PIDKCNDGKEF.WriteRawTag(152, 3);
			PIDKCNDGKEF.WriteBool(KIOPNCHFKEI);
		}
		if (KAOEJIBMOGK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 3);
			PIDKCNDGKEF.WriteInt32(KAOEJIBMOGK);
		}
		if (GJBFKJANHCI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 3);
			PIDKCNDGKEF.WriteInt32(GJBFKJANHCI);
		}
		if (CPMPBFJBAGM)
		{
			PIDKCNDGKEF.WriteRawTag(176, 3);
			PIDKCNDGKEF.WriteBool(CPMPBFJBAGM);
		}
		if (MCJLLKGMOMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 3);
			PIDKCNDGKEF.WriteInt32(MCJLLKGMOMD);
		}
		if (PPIPAGBMCGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 3);
			PIDKCNDGKEF.WriteInt32(PPIPAGBMCGF);
		}
		if (CGAOFLBEGLD)
		{
			PIDKCNDGKEF.WriteRawTag(200, 3);
			PIDKCNDGKEF.WriteBool(CGAOFLBEGLD);
		}
		if (NGFGCJCPKCF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(210, 3);
			PIDKCNDGKEF.WriteString(NGFGCJCPKCF);
		}
		if (HNGKMKAPCAO)
		{
			PIDKCNDGKEF.WriteRawTag(216, 3);
			PIDKCNDGKEF.WriteBool(HNGKMKAPCAO);
		}
		if (DPMLGPHLKBM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(224, 3);
			PIDKCNDGKEF.WriteInt32(DPMLGPHLKBM);
		}
		if (EBNLEIIKBHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(232, 3);
			PIDKCNDGKEF.WriteInt32(EBNLEIIKBHO);
		}
		if (MGFFJLLEFKK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(240, 3);
			PIDKCNDGKEF.WriteInt32(MGFFJLLEFKK);
		}
		if (PBAHJMJLNGB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(250, 3);
			PIDKCNDGKEF.WriteString(PBAHJMJLNGB);
		}
		if (CABBJHPJHFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 4);
			PIDKCNDGKEF.WriteUInt32(CABBJHPJHFH);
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
		if (FIMFMBLMDLD != 0)
		{
			num ^= FIMFMBLMDLD.GetHashCode();
		}
		if (EFGJAIHBMAI != 0)
		{
			num ^= EFGJAIHBMAI.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (NFFKJPBFJEF != 0L)
		{
			num ^= NFFKJPBFJEF.GetHashCode();
		}
		if (MBAAPBHIIFN != 0)
		{
			num ^= MBAAPBHIIFN.GetHashCode();
		}
		if (HCIIKMGFMON.Length != 0)
		{
			num ^= HCIIKMGFMON.GetHashCode();
		}
		num ^= NDNCLEMCIPP.GetHashCode();
		if (NAABFNGMJBN != 0)
		{
			num ^= NAABFNGMJBN.GetHashCode();
		}
		num ^= DFKDDPBPBAI.GetHashCode();
		if (NOOFDBKMOBI.Length != 0)
		{
			num ^= NOOFDBKMOBI.GetHashCode();
		}
		if (LHDLJFHBFHA != 0)
		{
			num ^= LHDLJFHBFHA.GetHashCode();
		}
		if (CIHOAIMEOJO != 0)
		{
			num ^= CIHOAIMEOJO.GetHashCode();
		}
		if (ACOAMLOIPGH != 0)
		{
			num ^= ACOAMLOIPGH.GetHashCode();
		}
		if (EPAIKAGICJK != 0)
		{
			num ^= EPAIKAGICJK.GetHashCode();
		}
		if (KJJFEHMFFDA != 0)
		{
			num ^= KJJFEHMFFDA.GetHashCode();
		}
		if (BPCNKELEGNA.Length != 0)
		{
			num ^= BPCNKELEGNA.GetHashCode();
		}
		if (GLBOGEBFKAL.Length != 0)
		{
			num ^= GLBOGEBFKAL.GetHashCode();
		}
		if (DNEMAFNHAFJ != 0)
		{
			num ^= DNEMAFNHAFJ.GetHashCode();
		}
		if (MGIENLPDGGH != 0)
		{
			num ^= MGIENLPDGGH.GetHashCode();
		}
		if (HKIDCMAHFAM.Length != 0)
		{
			num ^= HKIDCMAHFAM.GetHashCode();
		}
		if (HOKFNALPNDC.Length != 0)
		{
			num ^= HOKFNALPNDC.GetHashCode();
		}
		if (NDMLNFIJCLI.Length != 0)
		{
			num ^= NDMLNFIJCLI.GetHashCode();
		}
		if (FJLJIGADJOE != 0)
		{
			num ^= FJLJIGADJOE.GetHashCode();
		}
		if (GDEAOCLIDOO != 0)
		{
			num ^= GDEAOCLIDOO.GetHashCode();
		}
		num ^= FJOGJGODAFJ.GetHashCode();
		if (IDOOKPMKIMG != 0)
		{
			num ^= IDOOKPMKIMG.GetHashCode();
		}
		if (GPDDLJMKNEB != 0)
		{
			num ^= GPDDLJMKNEB.GetHashCode();
		}
		if (OFPMEHDPJMJ != 0)
		{
			num ^= OFPMEHDPJMJ.GetHashCode();
		}
		if (KMJFHKHIHJC.Length != 0)
		{
			num ^= KMJFHKHIHJC.GetHashCode();
		}
		if (IGPFKLFJLLB != 0)
		{
			num ^= IGPFKLFJLLB.GetHashCode();
		}
		if (FINCKKCBJMH.Length != 0)
		{
			num ^= FINCKKCBJMH.GetHashCode();
		}
		if (NHPIJJBGBCP.Length != 0)
		{
			num ^= NHPIJJBGBCP.GetHashCode();
		}
		if (HFMEINEPBBE != 0)
		{
			num ^= HFMEINEPBBE.GetHashCode();
		}
		if (GCMPOAKJKEI.Length != 0)
		{
			num ^= GCMPOAKJKEI.GetHashCode();
		}
		if (MNJOIOEHOLD != 0)
		{
			num ^= MNJOIOEHOLD.GetHashCode();
		}
		if (AMAINBNGKAK.Length != 0)
		{
			num ^= AMAINBNGKAK.GetHashCode();
		}
		if (OJCCLPHJJGB != 0)
		{
			num ^= OJCCLPHJJGB.GetHashCode();
		}
		if (NFNNIPBHKNE != 0)
		{
			num ^= NFNNIPBHKNE.GetHashCode();
		}
		if (INGIJDFEDDP != 0)
		{
			num ^= INGIJDFEDDP.GetHashCode();
		}
		if (IEDGGEOCMPN != 0)
		{
			num ^= IEDGGEOCMPN.GetHashCode();
		}
		if (AILOOHBNJEM != 0)
		{
			num ^= AILOOHBNJEM.GetHashCode();
		}
		if (AFMOJOPAPAK != 0)
		{
			num ^= AFMOJOPAPAK.GetHashCode();
		}
		if (OOKNFKBILLD != 0)
		{
			num ^= OOKNFKBILLD.GetHashCode();
		}
		if (NMAKLFOEMFI != 0)
		{
			num ^= NMAKLFOEMFI.GetHashCode();
		}
		if (PHNCGFHNIPL)
		{
			num ^= PHNCGFHNIPL.GetHashCode();
		}
		num ^= MNKPKHPJHMI.GetHashCode();
		if (PMOJJHLBIDN != 0)
		{
			num ^= PMOJJHLBIDN.GetHashCode();
		}
		if (GINOJGMCAPJ != 0)
		{
			num ^= GINOJGMCAPJ.GetHashCode();
		}
		if (JJKJCGIFNJB != 0)
		{
			num ^= JJKJCGIFNJB.GetHashCode();
		}
		if (KIOPNCHFKEI)
		{
			num ^= KIOPNCHFKEI.GetHashCode();
		}
		if (KAOEJIBMOGK != 0)
		{
			num ^= KAOEJIBMOGK.GetHashCode();
		}
		if (GJBFKJANHCI != 0)
		{
			num ^= GJBFKJANHCI.GetHashCode();
		}
		if (CPMPBFJBAGM)
		{
			num ^= CPMPBFJBAGM.GetHashCode();
		}
		if (MCJLLKGMOMD != 0)
		{
			num ^= MCJLLKGMOMD.GetHashCode();
		}
		if (PPIPAGBMCGF != 0)
		{
			num ^= PPIPAGBMCGF.GetHashCode();
		}
		if (CGAOFLBEGLD)
		{
			num ^= CGAOFLBEGLD.GetHashCode();
		}
		if (NGFGCJCPKCF.Length != 0)
		{
			num ^= NGFGCJCPKCF.GetHashCode();
		}
		if (HNGKMKAPCAO)
		{
			num ^= HNGKMKAPCAO.GetHashCode();
		}
		if (DPMLGPHLKBM != 0)
		{
			num ^= DPMLGPHLKBM.GetHashCode();
		}
		if (EBNLEIIKBHO != 0)
		{
			num ^= EBNLEIIKBHO.GetHashCode();
		}
		if (MGFFJLLEFKK != 0)
		{
			num ^= MGFFJLLEFKK.GetHashCode();
		}
		if (PBAHJMJLNGB.Length != 0)
		{
			num ^= PBAHJMJLNGB.GetHashCode();
		}
		if (CABBJHPJHFH != 0)
		{
			num ^= CABBJHPJHFH.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	public void BJFNDKDDFCO()
	{
		foreach (KeyValuePair<int, List<CDOCGMCGJEP>> item in NMJILIPOACC)
		{
			foreach (CDOCGMCGJEP item2 in item.Value)
			{
				item2?.GCOIBHGFMOC();
			}
			item.Value?.Clear();
		}
		NMJILIPOACC.Clear();
		NMJILIPOACC = null;
		foreach (KeyValuePair<int, List<CDOCGMCGJEP>> item3 in EPCKCHCOFGF)
		{
			foreach (CDOCGMCGJEP item4 in item3.Value)
			{
				item4?.GCOIBHGFMOC();
			}
			item3.Value.Clear();
		}
		EPCKCHCOFGF.Clear();
		EPCKCHCOFGF = null;
		AFNMGBNGNNM.Clear();
		AFNMGBNGNNM = null;
		BOMJLJFMICM[] array = LGIKIMGJIHD;
		for (int i = 0; i < array.Length; i++)
		{
			array[i]?.GCOIBHGFMOC();
		}
		if (LGIKIMGJIHD != null)
		{
			Array.Clear(LGIKIMGJIHD, 0, LGIKIMGJIHD.Length);
			LGIKIMGJIHD = null;
		}
		AIKADLBDEMB.Clear();
		AIKADLBDEMB = null;
		if (OFCGGMIFJKN != null)
		{
			Array.Clear(OFCGGMIFJKN, 0, OFCGGMIFJKN.Length);
			OFCGGMIFJKN = null;
		}
		if (JJJJFNFNCAI != null)
		{
			Array.Clear(JJJJFNFNCAI, 0, JJJJFNFNCAI.Length);
			JJJJFNFNCAI = null;
		}
		AFNJEFMEBMJ = false;
	}

	public AMOLJFDNBBA DLHMFFNJEAJ(HOOKCBGHHLC.EFINDNGGCDC JJHIEGJDPCP)
	{
		IGEALEAICLC = JJHIEGJDPCP;
		return ADLKICMKFJD;
	}

	public JPKBLHJDOAI BNNBEABCPGC(HOOKCBGHHLC.EFINDNGGCDC JJHIEGJDPCP)
	{
		IGEALEAICLC = JJHIEGJDPCP;
		if (ADLKICMKFJD == null)
		{
			return null;
		}
		return ADLKICMKFJD.LOFOELMBDBM;
	}

	public void Init()
	{
		string[] array = KMJFHKHIHJC.DJBJBDBOEHC(FOLNGIKNDAM.BMJKGGMKMKC);
		string[] array2 = HKIDCMAHFAM.DJBJBDBOEHC(FOLNGIKNDAM.BMJKGGMKMKC);
		string[] lNGNHBBKAFI = new string[1] { $"6,2,{BJHIGAPDGBP},-1,0,0,1" };
		JJJJFNFNCAI = new BOMJLJFMICM[array.Length];
		LGIKIMGJIHD = new BOMJLJFMICM[array2.Length];
		OFCGGMIFJKN = new BOMJLJFMICM[1];
		EGAFDJFONOF = new MADPBOMAJEK((byte)FJGNLLKNIHD, AKBCMAECIMG);
		AIPGLPMNGOF = new ENKDLJHMBKJ(NHPIJJBGBCP);
		GNPMGPCICIE = DKKCLPNLJGG.CPHAJOBJLKL(FJPEDDJOIPP);
		LKPKEOCIFAI.GJIEJHPBHKJ(JJJJFNFNCAI, array);
		LKPKEOCIFAI.GJIEJHPBHKJ(LGIKIMGJIHD, array2);
		LKPKEOCIFAI.GJIEJHPBHKJ(OFCGGMIFJKN, lNGNHBBKAFI);
		NEOJDLOGEGD();
		PMCCMLMNMKJ();
		FENKHGFCKKB();
		AFNJEFMEBMJ = true;
		if (NMJILIPOACC.TryGetValue(47, out var value))
		{
			EOCNFEBJHKF = value.get_Item(0) as EOCNFEBJHKF;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EAEGOBPPEJE);
	}

	private void PMCCMLMNMKJ()
	{
		if (!string.IsNullOrEmpty(NDMLNFIJCLI))
		{
			string[] array = NDMLNFIJCLI.DJBJBDBOEHC(FOLNGIKNDAM.BBGAPLBKDPF);
			string[] array2 = ((!string.IsNullOrEmpty(HOKFNALPNDC)) ? HOKFNALPNDC.DJBJBDBOEHC(FOLNGIKNDAM.GLJPJKMCGDD) : Array.Empty<string>());
			for (int i = 0; i < array.Length; i++)
			{
				DKKCLPNLJGG fJPEDDJOIPP = ((i < array2.Length) ? DKKCLPNLJGG.CPHAJOBJLKL(array2[i]) : DKKCLPNLJGG.KCACOICILOO);
				CDOCGMCGJEP cDOCGMCGJEP = NALGPDJGEOG.BIGKCEADFJC(array[i].DJBJBDBOEHC(FOLNGIKNDAM.DLOCGCPIOLD), fJPEDDJOIPP);
				if (!NMJILIPOACC.ContainsKey((int)cDOCGMCGJEP.BHJJHABHLIL))
				{
					List<CDOCGMCGJEP> value = new List<CDOCGMCGJEP> { cDOCGMCGJEP };
					NMJILIPOACC.Add((int)cDOCGMCGJEP.BHJJHABHLIL, value);
					if (cDOCGMCGJEP.BHJJHABHLIL != CEHLJPFLKEE.Unknown)
					{
						AFNMGBNGNNM.Add((int)cDOCGMCGJEP.BHJJHABHLIL);
						if (cDOCGMCGJEP is FIAKFCJLLCG fIAKFCJLLCG)
						{
							HBNDMLJJCOG.Add(fIAKFCJLLCG.MAGEJNCFCBP);
						}
					}
					else
					{
						NKPCJIMOOLG.HCACLDKOOCC("未识别的trigger类型：" + array[i]);
					}
				}
				else
				{
					if (cDOCGMCGJEP is FIAKFCJLLCG fIAKFCJLLCG2)
					{
						HBNDMLJJCOG.Add(fIAKFCJLLCG2.MAGEJNCFCBP);
					}
					NMJILIPOACC.get_Item((int)cDOCGMCGJEP.BHJJHABHLIL).Add(cDOCGMCGJEP);
				}
			}
		}
		if (string.IsNullOrEmpty(GLBOGEBFKAL))
		{
			return;
		}
		string[] array3 = GLBOGEBFKAL.DJBJBDBOEHC(FOLNGIKNDAM.BBGAPLBKDPF);
		string[] array4 = ((!string.IsNullOrEmpty(BPCNKELEGNA)) ? BPCNKELEGNA.DJBJBDBOEHC(FOLNGIKNDAM.GLJPJKMCGDD) : Array.Empty<string>());
		for (int j = 0; j < array3.Length; j++)
		{
			DKKCLPNLJGG fJPEDDJOIPP2 = ((j < array4.Length) ? DKKCLPNLJGG.CPHAJOBJLKL(array4[j]) : DKKCLPNLJGG.KCACOICILOO);
			CDOCGMCGJEP cDOCGMCGJEP2 = NALGPDJGEOG.BIGKCEADFJC(array3[j].DJBJBDBOEHC(FOLNGIKNDAM.DLOCGCPIOLD), fJPEDDJOIPP2);
			int num = (int)cDOCGMCGJEP2.BHJJHABHLIL;
			bool flag = false;
			foreach (KeyValuePair<int, List<CDOCGMCGJEP>> item in EPCKCHCOFGF)
			{
				if (item.Key == num)
				{
					if (cDOCGMCGJEP2 is FIAKFCJLLCG fIAKFCJLLCG3)
					{
						HBNDMLJJCOG.Add(fIAKFCJLLCG3.MAGEJNCFCBP);
					}
					item.Value.Add(cDOCGMCGJEP2);
					flag = true;
				}
			}
			if (!flag)
			{
				List<CDOCGMCGJEP> value2 = new List<CDOCGMCGJEP> { cDOCGMCGJEP2 };
				if (cDOCGMCGJEP2 is FIAKFCJLLCG fIAKFCJLLCG4)
				{
					HBNDMLJJCOG.Add(fIAKFCJLLCG4.MAGEJNCFCBP);
				}
				EPCKCHCOFGF.Add(new KeyValuePair<int, List<CDOCGMCGJEP>>(num, value2));
				if (num != 0)
				{
					AFNMGBNGNNM.Add(num);
				}
				else
				{
					NKPCJIMOOLG.HCACLDKOOCC("未识别的trigger类型：" + array3[j]);
				}
			}
		}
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
			case 16u:
				FIMFMBLMDLD = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				EFGJAIHBMAI = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				NFFKJPBFJEF = NJLELAOLJLP.ReadUInt64();
				break;
			case 48u:
				MBAAPBHIIFN = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				HCIIKMGFMON = NJLELAOLJLP.ReadString();
				break;
			case 64u:
			case 66u:
				NDNCLEMCIPP.AddEntriesFrom(NJLELAOLJLP, LBCAOEBDANE);
				break;
			case 72u:
				NAABFNGMJBN = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
			case 82u:
				DFKDDPBPBAI.AddEntriesFrom(NJLELAOLJLP, CLPLKNKBEIP);
				break;
			case 90u:
				NOOFDBKMOBI = NJLELAOLJLP.ReadString();
				break;
			case 96u:
				LHDLJFHBFHA = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				CIHOAIMEOJO = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				ACOAMLOIPGH = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				EPAIKAGICJK = NJLELAOLJLP.ReadInt32();
				break;
			case 128u:
				KJJFEHMFFDA = NJLELAOLJLP.ReadInt32();
				break;
			case 138u:
				BPCNKELEGNA = NJLELAOLJLP.ReadString();
				break;
			case 146u:
				GLBOGEBFKAL = NJLELAOLJLP.ReadString();
				break;
			case 152u:
				DNEMAFNHAFJ = NJLELAOLJLP.ReadInt32();
				break;
			case 160u:
				MGIENLPDGGH = NJLELAOLJLP.ReadUInt32();
				break;
			case 170u:
				HKIDCMAHFAM = NJLELAOLJLP.ReadString();
				break;
			case 178u:
				HOKFNALPNDC = NJLELAOLJLP.ReadString();
				break;
			case 186u:
				NDMLNFIJCLI = NJLELAOLJLP.ReadString();
				break;
			case 192u:
				FJLJIGADJOE = NJLELAOLJLP.ReadInt32();
				break;
			case 200u:
				GDEAOCLIDOO = NJLELAOLJLP.ReadUInt32();
				break;
			case 208u:
			case 210u:
				FJOGJGODAFJ.AddEntriesFrom(NJLELAOLJLP, NIKPKPNBPOH);
				break;
			case 216u:
				IDOOKPMKIMG = NJLELAOLJLP.ReadInt32();
				break;
			case 224u:
				GPDDLJMKNEB = NJLELAOLJLP.ReadInt32();
				break;
			case 232u:
				OFPMEHDPJMJ = NJLELAOLJLP.ReadInt32();
				break;
			case 242u:
				KMJFHKHIHJC = NJLELAOLJLP.ReadString();
				break;
			case 248u:
				IGPFKLFJLLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 258u:
				FINCKKCBJMH = NJLELAOLJLP.ReadString();
				break;
			case 266u:
				NHPIJJBGBCP = NJLELAOLJLP.ReadString();
				break;
			case 272u:
				HFMEINEPBBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 282u:
				GCMPOAKJKEI = NJLELAOLJLP.ReadString();
				break;
			case 288u:
				MNJOIOEHOLD = NJLELAOLJLP.ReadUInt32();
				break;
			case 298u:
				AMAINBNGKAK = NJLELAOLJLP.ReadString();
				break;
			case 304u:
				OJCCLPHJJGB = NJLELAOLJLP.ReadInt32();
				break;
			case 312u:
				NFNNIPBHKNE = NJLELAOLJLP.ReadInt32();
				break;
			case 320u:
				INGIJDFEDDP = NJLELAOLJLP.ReadUInt32();
				break;
			case 328u:
				IEDGGEOCMPN = NJLELAOLJLP.ReadInt32();
				break;
			case 336u:
				AILOOHBNJEM = NJLELAOLJLP.ReadUInt32();
				break;
			case 344u:
				AFMOJOPAPAK = NJLELAOLJLP.ReadInt32();
				break;
			case 352u:
				OOKNFKBILLD = NJLELAOLJLP.ReadUInt32();
				break;
			case 360u:
				NMAKLFOEMFI = NJLELAOLJLP.ReadInt32();
				break;
			case 368u:
				PHNCGFHNIPL = NJLELAOLJLP.ReadBool();
				break;
			case 376u:
			case 378u:
				MNKPKHPJHMI.AddEntriesFrom(NJLELAOLJLP, FBPBALKELFB);
				break;
			case 384u:
				PMOJJHLBIDN = NJLELAOLJLP.ReadUInt32();
				break;
			case 392u:
				GINOJGMCAPJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 400u:
				JJKJCGIFNJB = NJLELAOLJLP.ReadUInt32();
				break;
			case 408u:
				KIOPNCHFKEI = NJLELAOLJLP.ReadBool();
				break;
			case 416u:
				KAOEJIBMOGK = NJLELAOLJLP.ReadInt32();
				break;
			case 424u:
				GJBFKJANHCI = NJLELAOLJLP.ReadInt32();
				break;
			case 432u:
				CPMPBFJBAGM = NJLELAOLJLP.ReadBool();
				break;
			case 440u:
				MCJLLKGMOMD = NJLELAOLJLP.ReadInt32();
				break;
			case 448u:
				PPIPAGBMCGF = NJLELAOLJLP.ReadInt32();
				break;
			case 456u:
				CGAOFLBEGLD = NJLELAOLJLP.ReadBool();
				break;
			case 466u:
				NGFGCJCPKCF = NJLELAOLJLP.ReadString();
				break;
			case 472u:
				HNGKMKAPCAO = NJLELAOLJLP.ReadBool();
				break;
			case 480u:
				DPMLGPHLKBM = NJLELAOLJLP.ReadInt32();
				break;
			case 488u:
				EBNLEIIKBHO = NJLELAOLJLP.ReadInt32();
				break;
			case 496u:
				MGFFJLLEFKK = NJLELAOLJLP.ReadInt32();
				break;
			case 506u:
				PBAHJMJLNGB = NJLELAOLJLP.ReadString();
				break;
			case 512u:
				CABBJHPJHFH = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
		if (FIMFMBLMDLD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FIMFMBLMDLD);
		}
		if (EFGJAIHBMAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EFGJAIHBMAI);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CBLHHMLLKCE);
		}
		if (NFFKJPBFJEF != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(NFFKJPBFJEF);
		}
		if (MBAAPBHIIFN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBAAPBHIIFN);
		}
		if (HCIIKMGFMON.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HCIIKMGFMON);
		}
		num += NDNCLEMCIPP.CalculateSize(LBCAOEBDANE);
		if (NAABFNGMJBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NAABFNGMJBN);
		}
		num += DFKDDPBPBAI.CalculateSize(CLPLKNKBEIP);
		if (NOOFDBKMOBI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NOOFDBKMOBI);
		}
		if (LHDLJFHBFHA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHDLJFHBFHA);
		}
		if (CIHOAIMEOJO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIHOAIMEOJO);
		}
		if (ACOAMLOIPGH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACOAMLOIPGH);
		}
		if (EPAIKAGICJK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EPAIKAGICJK);
		}
		if (KJJFEHMFFDA != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(KJJFEHMFFDA);
		}
		if (BPCNKELEGNA.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BPCNKELEGNA);
		}
		if (GLBOGEBFKAL.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(GLBOGEBFKAL);
		}
		if (DNEMAFNHAFJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DNEMAFNHAFJ);
		}
		if (MGIENLPDGGH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MGIENLPDGGH);
		}
		if (HKIDCMAHFAM.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(HKIDCMAHFAM);
		}
		if (HOKFNALPNDC.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(HOKFNALPNDC);
		}
		if (NDMLNFIJCLI.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NDMLNFIJCLI);
		}
		if (FJLJIGADJOE != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FJLJIGADJOE);
		}
		if (GDEAOCLIDOO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GDEAOCLIDOO);
		}
		num += FJOGJGODAFJ.CalculateSize(NIKPKPNBPOH);
		if (IDOOKPMKIMG != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(IDOOKPMKIMG);
		}
		if (GPDDLJMKNEB != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GPDDLJMKNEB);
		}
		if (OFPMEHDPJMJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(OFPMEHDPJMJ);
		}
		if (KMJFHKHIHJC.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(KMJFHKHIHJC);
		}
		if (IGPFKLFJLLB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IGPFKLFJLLB);
		}
		if (FINCKKCBJMH.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(FINCKKCBJMH);
		}
		if (NHPIJJBGBCP.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NHPIJJBGBCP);
		}
		if (HFMEINEPBBE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HFMEINEPBBE);
		}
		if (GCMPOAKJKEI.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(GCMPOAKJKEI);
		}
		if (MNJOIOEHOLD != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MNJOIOEHOLD);
		}
		if (AMAINBNGKAK.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(AMAINBNGKAK);
		}
		if (OJCCLPHJJGB != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(OJCCLPHJJGB);
		}
		if (NFNNIPBHKNE != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(NFNNIPBHKNE);
		}
		if (INGIJDFEDDP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(INGIJDFEDDP);
		}
		if (IEDGGEOCMPN != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(IEDGGEOCMPN);
		}
		if (AILOOHBNJEM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(AILOOHBNJEM);
		}
		if (AFMOJOPAPAK != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AFMOJOPAPAK);
		}
		if (OOKNFKBILLD != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(OOKNFKBILLD);
		}
		if (NMAKLFOEMFI != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(NMAKLFOEMFI);
		}
		if (PHNCGFHNIPL)
		{
			num += 3;
		}
		num += MNKPKHPJHMI.CalculateSize(FBPBALKELFB);
		if (PMOJJHLBIDN != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PMOJJHLBIDN);
		}
		if (GINOJGMCAPJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GINOJGMCAPJ);
		}
		if (JJKJCGIFNJB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JJKJCGIFNJB);
		}
		if (KIOPNCHFKEI)
		{
			num += 3;
		}
		if (KAOEJIBMOGK != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(KAOEJIBMOGK);
		}
		if (GJBFKJANHCI != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GJBFKJANHCI);
		}
		if (CPMPBFJBAGM)
		{
			num += 3;
		}
		if (MCJLLKGMOMD != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MCJLLKGMOMD);
		}
		if (PPIPAGBMCGF != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PPIPAGBMCGF);
		}
		if (CGAOFLBEGLD)
		{
			num += 3;
		}
		if (NGFGCJCPKCF.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NGFGCJCPKCF);
		}
		if (HNGKMKAPCAO)
		{
			num += 3;
		}
		if (DPMLGPHLKBM != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DPMLGPHLKBM);
		}
		if (EBNLEIIKBHO != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(EBNLEIIKBHO);
		}
		if (MGFFJLLEFKK != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MGFFJLLEFKK);
		}
		if (PBAHJMJLNGB.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PBAHJMJLNGB);
		}
		if (CABBJHPJHFH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CABBJHPJHFH);
		}
		return num;
	}

	public void AABLNAPFCPN()
	{
		NMJILIPOACC = new Dictionary<int, List<CDOCGMCGJEP>>();
		EPCKCHCOFGF = new List<KeyValuePair<int, List<CDOCGMCGJEP>>>();
		AFNMGBNGNNM = new HashSet<int>();
		AIKADLBDEMB = new List<BOMJLJFMICM>();
		Init();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EAEGOBPPEJE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FIMFMBLMDLD != 0)
			{
				FIMFMBLMDLD = FAGMGGJEEDO.FIMFMBLMDLD;
			}
			if (FAGMGGJEEDO.EFGJAIHBMAI != 0)
			{
				EFGJAIHBMAI = FAGMGGJEEDO.EFGJAIHBMAI;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.NFFKJPBFJEF != 0L)
			{
				NFFKJPBFJEF = FAGMGGJEEDO.NFFKJPBFJEF;
			}
			if (FAGMGGJEEDO.MBAAPBHIIFN != 0)
			{
				MBAAPBHIIFN = FAGMGGJEEDO.MBAAPBHIIFN;
			}
			if (FAGMGGJEEDO.HCIIKMGFMON.Length != 0)
			{
				HCIIKMGFMON = FAGMGGJEEDO.HCIIKMGFMON;
			}
			NDNCLEMCIPP.Add(FAGMGGJEEDO.NDNCLEMCIPP);
			if (FAGMGGJEEDO.NAABFNGMJBN != 0)
			{
				NAABFNGMJBN = FAGMGGJEEDO.NAABFNGMJBN;
			}
			DFKDDPBPBAI.Add(FAGMGGJEEDO.DFKDDPBPBAI);
			if (FAGMGGJEEDO.NOOFDBKMOBI.Length != 0)
			{
				NOOFDBKMOBI = FAGMGGJEEDO.NOOFDBKMOBI;
			}
			if (FAGMGGJEEDO.LHDLJFHBFHA != 0)
			{
				LHDLJFHBFHA = FAGMGGJEEDO.LHDLJFHBFHA;
			}
			if (FAGMGGJEEDO.CIHOAIMEOJO != 0)
			{
				CIHOAIMEOJO = FAGMGGJEEDO.CIHOAIMEOJO;
			}
			if (FAGMGGJEEDO.ACOAMLOIPGH != 0)
			{
				ACOAMLOIPGH = FAGMGGJEEDO.ACOAMLOIPGH;
			}
			if (FAGMGGJEEDO.EPAIKAGICJK != 0)
			{
				EPAIKAGICJK = FAGMGGJEEDO.EPAIKAGICJK;
			}
			if (FAGMGGJEEDO.KJJFEHMFFDA != 0)
			{
				KJJFEHMFFDA = FAGMGGJEEDO.KJJFEHMFFDA;
			}
			if (FAGMGGJEEDO.BPCNKELEGNA.Length != 0)
			{
				BPCNKELEGNA = FAGMGGJEEDO.BPCNKELEGNA;
			}
			if (FAGMGGJEEDO.GLBOGEBFKAL.Length != 0)
			{
				GLBOGEBFKAL = FAGMGGJEEDO.GLBOGEBFKAL;
			}
			if (FAGMGGJEEDO.DNEMAFNHAFJ != 0)
			{
				DNEMAFNHAFJ = FAGMGGJEEDO.DNEMAFNHAFJ;
			}
			if (FAGMGGJEEDO.MGIENLPDGGH != 0)
			{
				MGIENLPDGGH = FAGMGGJEEDO.MGIENLPDGGH;
			}
			if (FAGMGGJEEDO.HKIDCMAHFAM.Length != 0)
			{
				HKIDCMAHFAM = FAGMGGJEEDO.HKIDCMAHFAM;
			}
			if (FAGMGGJEEDO.HOKFNALPNDC.Length != 0)
			{
				HOKFNALPNDC = FAGMGGJEEDO.HOKFNALPNDC;
			}
			if (FAGMGGJEEDO.NDMLNFIJCLI.Length != 0)
			{
				NDMLNFIJCLI = FAGMGGJEEDO.NDMLNFIJCLI;
			}
			if (FAGMGGJEEDO.FJLJIGADJOE != 0)
			{
				FJLJIGADJOE = FAGMGGJEEDO.FJLJIGADJOE;
			}
			if (FAGMGGJEEDO.GDEAOCLIDOO != 0)
			{
				GDEAOCLIDOO = FAGMGGJEEDO.GDEAOCLIDOO;
			}
			FJOGJGODAFJ.Add(FAGMGGJEEDO.FJOGJGODAFJ);
			if (FAGMGGJEEDO.IDOOKPMKIMG != 0)
			{
				IDOOKPMKIMG = FAGMGGJEEDO.IDOOKPMKIMG;
			}
			if (FAGMGGJEEDO.GPDDLJMKNEB != 0)
			{
				GPDDLJMKNEB = FAGMGGJEEDO.GPDDLJMKNEB;
			}
			if (FAGMGGJEEDO.OFPMEHDPJMJ != 0)
			{
				OFPMEHDPJMJ = FAGMGGJEEDO.OFPMEHDPJMJ;
			}
			if (FAGMGGJEEDO.KMJFHKHIHJC.Length != 0)
			{
				KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
			}
			if (FAGMGGJEEDO.IGPFKLFJLLB != 0)
			{
				IGPFKLFJLLB = FAGMGGJEEDO.IGPFKLFJLLB;
			}
			if (FAGMGGJEEDO.FINCKKCBJMH.Length != 0)
			{
				FINCKKCBJMH = FAGMGGJEEDO.FINCKKCBJMH;
			}
			if (FAGMGGJEEDO.NHPIJJBGBCP.Length != 0)
			{
				NHPIJJBGBCP = FAGMGGJEEDO.NHPIJJBGBCP;
			}
			if (FAGMGGJEEDO.HFMEINEPBBE != 0)
			{
				HFMEINEPBBE = FAGMGGJEEDO.HFMEINEPBBE;
			}
			if (FAGMGGJEEDO.GCMPOAKJKEI.Length != 0)
			{
				GCMPOAKJKEI = FAGMGGJEEDO.GCMPOAKJKEI;
			}
			if (FAGMGGJEEDO.MNJOIOEHOLD != 0)
			{
				MNJOIOEHOLD = FAGMGGJEEDO.MNJOIOEHOLD;
			}
			if (FAGMGGJEEDO.AMAINBNGKAK.Length != 0)
			{
				AMAINBNGKAK = FAGMGGJEEDO.AMAINBNGKAK;
			}
			if (FAGMGGJEEDO.OJCCLPHJJGB != 0)
			{
				OJCCLPHJJGB = FAGMGGJEEDO.OJCCLPHJJGB;
			}
			if (FAGMGGJEEDO.NFNNIPBHKNE != 0)
			{
				NFNNIPBHKNE = FAGMGGJEEDO.NFNNIPBHKNE;
			}
			if (FAGMGGJEEDO.INGIJDFEDDP != 0)
			{
				INGIJDFEDDP = FAGMGGJEEDO.INGIJDFEDDP;
			}
			if (FAGMGGJEEDO.IEDGGEOCMPN != 0)
			{
				IEDGGEOCMPN = FAGMGGJEEDO.IEDGGEOCMPN;
			}
			if (FAGMGGJEEDO.AILOOHBNJEM != 0)
			{
				AILOOHBNJEM = FAGMGGJEEDO.AILOOHBNJEM;
			}
			if (FAGMGGJEEDO.AFMOJOPAPAK != 0)
			{
				AFMOJOPAPAK = FAGMGGJEEDO.AFMOJOPAPAK;
			}
			if (FAGMGGJEEDO.OOKNFKBILLD != 0)
			{
				OOKNFKBILLD = FAGMGGJEEDO.OOKNFKBILLD;
			}
			if (FAGMGGJEEDO.NMAKLFOEMFI != 0)
			{
				NMAKLFOEMFI = FAGMGGJEEDO.NMAKLFOEMFI;
			}
			if (FAGMGGJEEDO.PHNCGFHNIPL)
			{
				PHNCGFHNIPL = FAGMGGJEEDO.PHNCGFHNIPL;
			}
			MNKPKHPJHMI.Add(FAGMGGJEEDO.MNKPKHPJHMI);
			if (FAGMGGJEEDO.PMOJJHLBIDN != 0)
			{
				PMOJJHLBIDN = FAGMGGJEEDO.PMOJJHLBIDN;
			}
			if (FAGMGGJEEDO.GINOJGMCAPJ != 0)
			{
				GINOJGMCAPJ = FAGMGGJEEDO.GINOJGMCAPJ;
			}
			if (FAGMGGJEEDO.JJKJCGIFNJB != 0)
			{
				JJKJCGIFNJB = FAGMGGJEEDO.JJKJCGIFNJB;
			}
			if (FAGMGGJEEDO.KIOPNCHFKEI)
			{
				KIOPNCHFKEI = FAGMGGJEEDO.KIOPNCHFKEI;
			}
			if (FAGMGGJEEDO.KAOEJIBMOGK != 0)
			{
				KAOEJIBMOGK = FAGMGGJEEDO.KAOEJIBMOGK;
			}
			if (FAGMGGJEEDO.GJBFKJANHCI != 0)
			{
				GJBFKJANHCI = FAGMGGJEEDO.GJBFKJANHCI;
			}
			if (FAGMGGJEEDO.CPMPBFJBAGM)
			{
				CPMPBFJBAGM = FAGMGGJEEDO.CPMPBFJBAGM;
			}
			if (FAGMGGJEEDO.MCJLLKGMOMD != 0)
			{
				MCJLLKGMOMD = FAGMGGJEEDO.MCJLLKGMOMD;
			}
			if (FAGMGGJEEDO.PPIPAGBMCGF != 0)
			{
				PPIPAGBMCGF = FAGMGGJEEDO.PPIPAGBMCGF;
			}
			if (FAGMGGJEEDO.CGAOFLBEGLD)
			{
				CGAOFLBEGLD = FAGMGGJEEDO.CGAOFLBEGLD;
			}
			if (FAGMGGJEEDO.NGFGCJCPKCF.Length != 0)
			{
				NGFGCJCPKCF = FAGMGGJEEDO.NGFGCJCPKCF;
			}
			if (FAGMGGJEEDO.HNGKMKAPCAO)
			{
				HNGKMKAPCAO = FAGMGGJEEDO.HNGKMKAPCAO;
			}
			if (FAGMGGJEEDO.DPMLGPHLKBM != 0)
			{
				DPMLGPHLKBM = FAGMGGJEEDO.DPMLGPHLKBM;
			}
			if (FAGMGGJEEDO.EBNLEIIKBHO != 0)
			{
				EBNLEIIKBHO = FAGMGGJEEDO.EBNLEIIKBHO;
			}
			if (FAGMGGJEEDO.MGFFJLLEFKK != 0)
			{
				MGFFJLLEFKK = FAGMGGJEEDO.MGFFJLLEFKK;
			}
			if (FAGMGGJEEDO.PBAHJMJLNGB.Length != 0)
			{
				PBAHJMJLNGB = FAGMGGJEEDO.PBAHJMJLNGB;
			}
			if (FAGMGGJEEDO.CABBJHPJHFH != 0)
			{
				CABBJHPJHFH = FAGMGGJEEDO.CABBJHPJHFH;
			}
		}
	}

	private void FENKHGFCKKB()
	{
		MICANBJELPO = new Dictionary<HOOKCBGHHLC.EFINDNGGCDC, int>();
		if (string.IsNullOrEmpty(PBAHJMJLNGB))
		{
			return;
		}
		string[] array = PBAHJMJLNGB.Split(FOLNGIKNDAM.BMJKGGMKMKC);
		foreach (string text in array)
		{
			if (!string.IsNullOrEmpty(text))
			{
				string[] array2 = text.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				if (array2.Length >= 2)
				{
					int fHHHHHIMABG = int.Parse(array2[0]);
					int value = int.Parse(array2[1]);
					int mFEDIPDEJIO = ((array2.Length > 2) ? int.Parse(array2[2]) : (-1));
					MICANBJELPO.set_Item(new HOOKCBGHHLC.EFINDNGGCDC(fHHHHHIMABG, mFEDIPDEJIO), value);
				}
			}
		}
	}

	public JPKBLHJDOAI AHGGEEFMJFN(HOOKCBGHHLC.EFINDNGGCDC JJHIEGJDPCP)
	{
		IGEALEAICLC = JJHIEGJDPCP;
		if (ADLKICMKFJD == null)
		{
			return null;
		}
		return ADLKICMKFJD.JNKJGPLPKNN;
	}

	[DebuggerNonUserCode]
	public EAEGOBPPEJE()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(EAEGOBPPEJE FAGMGGJEEDO)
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
		if (FIMFMBLMDLD != FAGMGGJEEDO.FIMFMBLMDLD)
		{
			return false;
		}
		if (EFGJAIHBMAI != FAGMGGJEEDO.EFGJAIHBMAI)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (NFFKJPBFJEF != FAGMGGJEEDO.NFFKJPBFJEF)
		{
			return false;
		}
		if (MBAAPBHIIFN != FAGMGGJEEDO.MBAAPBHIIFN)
		{
			return false;
		}
		if (HCIIKMGFMON != FAGMGGJEEDO.HCIIKMGFMON)
		{
			return false;
		}
		if (!NDNCLEMCIPP.Equals(FAGMGGJEEDO.NDNCLEMCIPP))
		{
			return false;
		}
		if (NAABFNGMJBN != FAGMGGJEEDO.NAABFNGMJBN)
		{
			return false;
		}
		if (!DFKDDPBPBAI.Equals(FAGMGGJEEDO.DFKDDPBPBAI))
		{
			return false;
		}
		if (NOOFDBKMOBI != FAGMGGJEEDO.NOOFDBKMOBI)
		{
			return false;
		}
		if (LHDLJFHBFHA != FAGMGGJEEDO.LHDLJFHBFHA)
		{
			return false;
		}
		if (CIHOAIMEOJO != FAGMGGJEEDO.CIHOAIMEOJO)
		{
			return false;
		}
		if (ACOAMLOIPGH != FAGMGGJEEDO.ACOAMLOIPGH)
		{
			return false;
		}
		if (EPAIKAGICJK != FAGMGGJEEDO.EPAIKAGICJK)
		{
			return false;
		}
		if (KJJFEHMFFDA != FAGMGGJEEDO.KJJFEHMFFDA)
		{
			return false;
		}
		if (BPCNKELEGNA != FAGMGGJEEDO.BPCNKELEGNA)
		{
			return false;
		}
		if (GLBOGEBFKAL != FAGMGGJEEDO.GLBOGEBFKAL)
		{
			return false;
		}
		if (DNEMAFNHAFJ != FAGMGGJEEDO.DNEMAFNHAFJ)
		{
			return false;
		}
		if (MGIENLPDGGH != FAGMGGJEEDO.MGIENLPDGGH)
		{
			return false;
		}
		if (HKIDCMAHFAM != FAGMGGJEEDO.HKIDCMAHFAM)
		{
			return false;
		}
		if (HOKFNALPNDC != FAGMGGJEEDO.HOKFNALPNDC)
		{
			return false;
		}
		if (NDMLNFIJCLI != FAGMGGJEEDO.NDMLNFIJCLI)
		{
			return false;
		}
		if (FJLJIGADJOE != FAGMGGJEEDO.FJLJIGADJOE)
		{
			return false;
		}
		if (GDEAOCLIDOO != FAGMGGJEEDO.GDEAOCLIDOO)
		{
			return false;
		}
		if (!FJOGJGODAFJ.Equals(FAGMGGJEEDO.FJOGJGODAFJ))
		{
			return false;
		}
		if (IDOOKPMKIMG != FAGMGGJEEDO.IDOOKPMKIMG)
		{
			return false;
		}
		if (GPDDLJMKNEB != FAGMGGJEEDO.GPDDLJMKNEB)
		{
			return false;
		}
		if (OFPMEHDPJMJ != FAGMGGJEEDO.OFPMEHDPJMJ)
		{
			return false;
		}
		if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
		{
			return false;
		}
		if (IGPFKLFJLLB != FAGMGGJEEDO.IGPFKLFJLLB)
		{
			return false;
		}
		if (FINCKKCBJMH != FAGMGGJEEDO.FINCKKCBJMH)
		{
			return false;
		}
		if (NHPIJJBGBCP != FAGMGGJEEDO.NHPIJJBGBCP)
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
		if (MNJOIOEHOLD != FAGMGGJEEDO.MNJOIOEHOLD)
		{
			return false;
		}
		if (AMAINBNGKAK != FAGMGGJEEDO.AMAINBNGKAK)
		{
			return false;
		}
		if (OJCCLPHJJGB != FAGMGGJEEDO.OJCCLPHJJGB)
		{
			return false;
		}
		if (NFNNIPBHKNE != FAGMGGJEEDO.NFNNIPBHKNE)
		{
			return false;
		}
		if (INGIJDFEDDP != FAGMGGJEEDO.INGIJDFEDDP)
		{
			return false;
		}
		if (IEDGGEOCMPN != FAGMGGJEEDO.IEDGGEOCMPN)
		{
			return false;
		}
		if (AILOOHBNJEM != FAGMGGJEEDO.AILOOHBNJEM)
		{
			return false;
		}
		if (AFMOJOPAPAK != FAGMGGJEEDO.AFMOJOPAPAK)
		{
			return false;
		}
		if (OOKNFKBILLD != FAGMGGJEEDO.OOKNFKBILLD)
		{
			return false;
		}
		if (NMAKLFOEMFI != FAGMGGJEEDO.NMAKLFOEMFI)
		{
			return false;
		}
		if (PHNCGFHNIPL != FAGMGGJEEDO.PHNCGFHNIPL)
		{
			return false;
		}
		if (!MNKPKHPJHMI.Equals(FAGMGGJEEDO.MNKPKHPJHMI))
		{
			return false;
		}
		if (PMOJJHLBIDN != FAGMGGJEEDO.PMOJJHLBIDN)
		{
			return false;
		}
		if (GINOJGMCAPJ != FAGMGGJEEDO.GINOJGMCAPJ)
		{
			return false;
		}
		if (JJKJCGIFNJB != FAGMGGJEEDO.JJKJCGIFNJB)
		{
			return false;
		}
		if (KIOPNCHFKEI != FAGMGGJEEDO.KIOPNCHFKEI)
		{
			return false;
		}
		if (KAOEJIBMOGK != FAGMGGJEEDO.KAOEJIBMOGK)
		{
			return false;
		}
		if (GJBFKJANHCI != FAGMGGJEEDO.GJBFKJANHCI)
		{
			return false;
		}
		if (CPMPBFJBAGM != FAGMGGJEEDO.CPMPBFJBAGM)
		{
			return false;
		}
		if (MCJLLKGMOMD != FAGMGGJEEDO.MCJLLKGMOMD)
		{
			return false;
		}
		if (PPIPAGBMCGF != FAGMGGJEEDO.PPIPAGBMCGF)
		{
			return false;
		}
		if (CGAOFLBEGLD != FAGMGGJEEDO.CGAOFLBEGLD)
		{
			return false;
		}
		if (NGFGCJCPKCF != FAGMGGJEEDO.NGFGCJCPKCF)
		{
			return false;
		}
		if (HNGKMKAPCAO != FAGMGGJEEDO.HNGKMKAPCAO)
		{
			return false;
		}
		if (DPMLGPHLKBM != FAGMGGJEEDO.DPMLGPHLKBM)
		{
			return false;
		}
		if (EBNLEIIKBHO != FAGMGGJEEDO.EBNLEIIKBHO)
		{
			return false;
		}
		if (MGFFJLLEFKK != FAGMGGJEEDO.MGFFJLLEFKK)
		{
			return false;
		}
		if (PBAHJMJLNGB != FAGMGGJEEDO.PBAHJMJLNGB)
		{
			return false;
		}
		if (CABBJHPJHFH != FAGMGGJEEDO.CABBJHPJHFH)
		{
			return false;
		}
		return true;
	}

	public bool INLOGAKNKIM(out int AKELDADBPOD)
	{
		if (AIAKNIDPLPA != null && AIAKNIDPLPA.BFCGAHHNGOL > 0)
		{
			AKELDADBPOD = AIAKNIDPLPA.BFCGAHHNGOL;
			return true;
		}
		AKELDADBPOD = 0;
		return false;
	}

	public bool NKBDEGOMBHO()
	{
		return LHDLJFHBFHA == 1;
	}

	public bool KDMBLNAJOAG()
	{
		return LHDLJFHBFHA == 2;
	}

	[DebuggerNonUserCode]
	public EAEGOBPPEJE Clone()
	{
		return new EAEGOBPPEJE(this);
	}
}
