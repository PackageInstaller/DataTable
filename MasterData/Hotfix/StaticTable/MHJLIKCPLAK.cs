using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MHJLIKCPLAK : FNJFJGIKAEC, IMessage<MHJLIKCPLAK>, IMessage, IEquatable<MHJLIKCPLAK>, IDeepCloneable<MHJLIKCPLAK>
{
	private static readonly MessageParser<MHJLIKCPLAK> MMNJJHHIGGP = new MessageParser<MHJLIKCPLAK>(() => new MHJLIKCPLAK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int GNFLJAELPGM = 3;

	private static readonly FieldCodec<uint> EEMHAMIOHBG = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> IIFLEIINOHL = new RepeatedField<uint>();

	public const int HFCAFIHCDOJ = 4;

	private uint BEPPKHGOMLB;

	public const int PDPBKKLPJCD = 5;

	private uint IHHBOMIHHKH;

	public const int CCBNAFCODNB = 6;

	private uint EAGHOAJIIFB;

	public const int JCOLIIKHJLK = 7;

	private uint DEHFCCFDBCK;

	public const int LIJPCCEBKOM = 8;

	private uint FNALDIDKLLB;

	public const int NEKLOIHNPHF = 9;

	private uint NBPMOPFLCAI;

	public const int CGMCCOPFOCD = 10;

	private string LEHKPLLNBFO = "";

	public const int MOKGAFPPCHO = 11;

	private ulong CMOFMLNEPPP;

	public const int IKMHJEPPILD = 12;

	private uint AMIEMMHDOJK;

	public const int PPEJFBPFHPL = 13;

	private static readonly MapField<uint, uint>.Codec NICHLLKBPAI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 106u);

	private readonly MapField<uint, uint> FJFEACJMADG = new MapField<uint, uint>();

	public const int BLCGONLFCON = 14;

	private uint ONPODFPJJMP;

	public const int OLBEDEDHCIF = 15;

	private uint IBFPLDGNJDA;

	public const int CEPMBJAFGDG = 16;

	private double IBHDOCBEKMF;

	public const int DIMBAINIFNG = 17;

	private double OLHFBDGEEFJ;

	public const int LIMMINDFHDL = 18;

	private uint BCMPBHBMDOJ;

	public const int BNKLADBABBJ = 19;

	private uint CFGFKMAFJNC;

	public const int NGPAJKKGMKN = 20;

	private uint PAAAFDCHCJJ;

	public const int IAOFLLPJAMF = 21;

	private uint HDIDJGAKPKE;

	public const int AFHBCHGGLGG = 22;

	private uint CIIBABLAMKG;

	public const int IBNOKHCCLEB = 23;

	private uint BJFKBFOKDLA;

	public const int LBGFPCHNDID = 24;

	private uint MAELEIHGECH;

	public const int IMMDAGOAELB = 25;

	private uint LLFOOAMDAHF;

	public const int NCJJGJDFAAO = 26;

	private uint CGJHJAHLIFM;

	public const int GKJELBFJLIF = 27;

	private static readonly MapField<uint, uint>.Codec MEGFIAHCIGE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 218u);

	private readonly MapField<uint, uint> AEMOGJFOCPF = new MapField<uint, uint>();

	public const int ELAOKKLOAOL = 28;

	private uint CNEDLFPCEJA;

	public const int DENMDFAAIOP = 29;

	private string EJIGAEHIIEA = "";

	public const int CFAAIIKOJEH = 30;

	private string PPOLGBNKAKJ = "";

	public const int OCMIDOLJJOO = 31;

	private JPKBLHJDOAI OHGHBPDONFA;

	public const int GHBBAJGPJEL = 32;

	private JPKBLHJDOAI OFLFCEMCAMD;

	public const int ONNMJGEINKG = 33;

	private JPKBLHJDOAI OAPKILIMFDP;

	public const int JLHOGIBAPJF = 34;

	private JPKBLHJDOAI FDKIMDIPBOP;

	public const int GIINBLHNODP = 35;

	private JPKBLHJDOAI CCKEIHFBCEB;

	public const int IFPPPKPOGOF = 36;

	private JPKBLHJDOAI GGOBJLFBFPK;

	public const int HBDMJDLJEPH = 37;

	private uint INBKBENNFAD;

	public const int GIFPPMGDCOI = 38;

	private double LLEFKFEKGHF;

	public const int OHDIFBDKBAH = 39;

	private double PFPFBGOJGOC;

	public const int FGOINAPHJOC = 40;

	private uint EOIFKNFPPLF;

	public const int ODLFDFOJGNB = 41;

	private uint ENIJACOHJLI;

	public const int MBLJGNCIANH = 42;

	private static readonly MapField<uint, uint>.Codec DMDEDGHKCJF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 338u);

	private readonly MapField<uint, uint> HOJPKBANCAE = new MapField<uint, uint>();

	public const int JEFOEAFEFNC = 43;

	private string OPKAAPGCKLD = "";

	public const int AELOKLOGAPE = 44;

	private string BPGPMLLMIPI = "";

	public const int HHKIMBAPACG = 45;

	private string CHCONMNAIGN = "";

	public const int MENAPOJMMPP = 46;

	private string DCHNLOOCNBH = "";

	public const int KOJKIPELPKA = 47;

	private string DGOLKFHLADD = "";

	public const int HKGKAECIINN = 48;

	private string JPMMHBMHMEH = "";

	[DebuggerNonUserCode]
	public static MessageParser<MHJLIKCPLAK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventWorldbossBaseReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MBMBPFEPGAD => IIFLEIINOHL;

	[DebuggerNonUserCode]
	public uint LDDGNPHGBCJ
	{
		get
		{
			return BEPPKHGOMLB;
		}
		set
		{
			BEPPKHGOMLB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JLKHCGPDGII
	{
		get
		{
			return IHHBOMIHHKH;
		}
		set
		{
			IHHBOMIHHKH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ACHCCCDNPPM
	{
		get
		{
			return EAGHOAJIIFB;
		}
		set
		{
			EAGHOAJIIFB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JCMAKFJKNOJ
	{
		get
		{
			return DEHFCCFDBCK;
		}
		set
		{
			DEHFCCFDBCK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KGBMPGMDOHP
	{
		get
		{
			return FNALDIDKLLB;
		}
		set
		{
			FNALDIDKLLB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JKDDEPBGDLK
	{
		get
		{
			return NBPMOPFLCAI;
		}
		set
		{
			NBPMOPFLCAI = value;
		}
	}

	[DebuggerNonUserCode]
	public string EABCGMNIBLB
	{
		get
		{
			return LEHKPLLNBFO;
		}
		set
		{
			LEHKPLLNBFO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ulong BCHMLIFGHKA
	{
		get
		{
			return CMOFMLNEPPP;
		}
		set
		{
			CMOFMLNEPPP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PJHEFEKPGBO
	{
		get
		{
			return AMIEMMHDOJK;
		}
		set
		{
			AMIEMMHDOJK = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> GEKCDAPALHE => FJFEACJMADG;

	[DebuggerNonUserCode]
	public uint EBKMPANBMHN
	{
		get
		{
			return ONPODFPJJMP;
		}
		set
		{
			ONPODFPJJMP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HFFBECEDPED
	{
		get
		{
			return IBFPLDGNJDA;
		}
		set
		{
			IBFPLDGNJDA = value;
		}
	}

	[DebuggerNonUserCode]
	public double NKJMANAELFI
	{
		get
		{
			return IBHDOCBEKMF;
		}
		set
		{
			IBHDOCBEKMF = value;
		}
	}

	[DebuggerNonUserCode]
	public double FMIOFMADJME
	{
		get
		{
			return OLHFBDGEEFJ;
		}
		set
		{
			OLHFBDGEEFJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PJNEHDNBLOL
	{
		get
		{
			return BCMPBHBMDOJ;
		}
		set
		{
			BCMPBHBMDOJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CJBFOMICCDN
	{
		get
		{
			return CFGFKMAFJNC;
		}
		set
		{
			CFGFKMAFJNC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FKFPPADFNOP
	{
		get
		{
			return PAAAFDCHCJJ;
		}
		set
		{
			PAAAFDCHCJJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JMNACLGKKMM
	{
		get
		{
			return HDIDJGAKPKE;
		}
		set
		{
			HDIDJGAKPKE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint INMCLHFMOMD
	{
		get
		{
			return CIIBABLAMKG;
		}
		set
		{
			CIIBABLAMKG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BOGGEPHIHOB
	{
		get
		{
			return BJFKBFOKDLA;
		}
		set
		{
			BJFKBFOKDLA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EHKBLDEPAEC
	{
		get
		{
			return MAELEIHGECH;
		}
		set
		{
			MAELEIHGECH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NPCAFKLDAPI
	{
		get
		{
			return LLFOOAMDAHF;
		}
		set
		{
			LLFOOAMDAHF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MDJKNICIMDG
	{
		get
		{
			return CGJHJAHLIFM;
		}
		set
		{
			CGJHJAHLIFM = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> HCOJGIIJHFM => AEMOGJFOCPF;

	[DebuggerNonUserCode]
	public uint HKPKHODEFBH
	{
		get
		{
			return CNEDLFPCEJA;
		}
		set
		{
			CNEDLFPCEJA = value;
		}
	}

	[DebuggerNonUserCode]
	public string BOGEJNHEPIK
	{
		get
		{
			return EJIGAEHIIEA;
		}
		set
		{
			EJIGAEHIIEA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FCKAPIGBOJE
	{
		get
		{
			return PPOLGBNKAKJ;
		}
		set
		{
			PPOLGBNKAKJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI AGPLMNMAPKE
	{
		get
		{
			return OHGHBPDONFA;
		}
		set
		{
			OHGHBPDONFA = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CELNGLBHHBK
	{
		get
		{
			return OFLFCEMCAMD;
		}
		set
		{
			OFLFCEMCAMD = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NCJIGMJFHNA
	{
		get
		{
			return OAPKILIMFDP;
		}
		set
		{
			OAPKILIMFDP = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI PKKHNLLBGCM
	{
		get
		{
			return FDKIMDIPBOP;
		}
		set
		{
			FDKIMDIPBOP = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI HLDAOADPJJH
	{
		get
		{
			return CCKEIHFBCEB;
		}
		set
		{
			CCKEIHFBCEB = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI AMLIKNCPKHC
	{
		get
		{
			return GGOBJLFBFPK;
		}
		set
		{
			GGOBJLFBFPK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LLAHOBJOHDM
	{
		get
		{
			return INBKBENNFAD;
		}
		set
		{
			INBKBENNFAD = value;
		}
	}

	[DebuggerNonUserCode]
	public double CNOJJOGAKIM
	{
		get
		{
			return LLEFKFEKGHF;
		}
		set
		{
			LLEFKFEKGHF = value;
		}
	}

	[DebuggerNonUserCode]
	public double PMEIGJDEHKI
	{
		get
		{
			return PFPFBGOJGOC;
		}
		set
		{
			PFPFBGOJGOC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BIMKOPMICCF
	{
		get
		{
			return EOIFKNFPPLF;
		}
		set
		{
			EOIFKNFPPLF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GINGMPINPHL
	{
		get
		{
			return ENIJACOHJLI;
		}
		set
		{
			ENIJACOHJLI = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> PHDEJJBJMFM => HOJPKBANCAE;

	[DebuggerNonUserCode]
	public string BBNGAJEBFHD
	{
		get
		{
			return OPKAAPGCKLD;
		}
		set
		{
			OPKAAPGCKLD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JPBJADINPIJ
	{
		get
		{
			return BPGPMLLMIPI;
		}
		set
		{
			BPGPMLLMIPI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IKBKHOBKHBJ
	{
		get
		{
			return CHCONMNAIGN;
		}
		set
		{
			CHCONMNAIGN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IFLLHMOKHMI
	{
		get
		{
			return DCHNLOOCNBH;
		}
		set
		{
			DCHNLOOCNBH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BIMAFLKKJOF
	{
		get
		{
			return DGOLKFHLADD;
		}
		set
		{
			DGOLKFHLADD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DLCFPGFNJPP
	{
		get
		{
			return JPMMHBMHMEH;
		}
		set
		{
			JPMMHBMHMEH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public RepeatedField<uint> GEJIPKKLIPD => MBMBPFEPGAD;

	public uint BKMHCEMMJEP => LDDGNPHGBCJ;

	public uint AOBAIHMFIBP => JLKHCGPDGII;

	public uint OLJNLKIMMFB => ACHCCCDNPPM;

	public uint FDLMKDFFEHN => JCMAKFJKNOJ;

	public uint MMKGAHDNNPP => KGBMPGMDOHP;

	public uint EGHLKDEFNBJ => JKDDEPBGDLK;

	public string KNBCDLOOFGN => EABCGMNIBLB;

	public ulong CEIGNGOLCAM => BCHMLIFGHKA;

	public uint KOIBCCMDKAP => PJHEFEKPGBO;

	public MapField<uint, uint> PMBCAMBPEKM => GEKCDAPALHE;

	public uint GIKNHKLLFGP => EBKMPANBMHN;

	public uint JKDFKDMLBNN => HFFBECEDPED;

	public double EBGNBOGNJOD => NKJMANAELFI;

	public double MEEJLNFMEJB => FMIOFMADJME;

	public uint ILJHEPMHHLB => PJNEHDNBLOL;

	public uint NEHDKAPIKBG => CJBFOMICCDN;

	public uint KGGMGNODPBD => FKFPPADFNOP;

	public uint OEKCBFBBABG => JMNACLGKKMM;

	public uint OLDNKPFDELN => INMCLHFMOMD;

	public uint FLEPPIHOAHM => BOGGEPHIHOB;

	public uint OGNPBBFEPAF => EHKBLDEPAEC;

	public uint LOMNGDJEKCJ => NPCAFKLDAPI;

	public uint GHACLOBNJCI => MDJKNICIMDG;

	public MapField<uint, uint> NDAGBLJEBPL => HCOJGIIJHFM;

	public uint PKBCJIDMGLC => HKPKHODEFBH;

	public string HCACBJKHKPB => BOGEJNHEPIK;

	public string IDBJNEMDBJK => FCKAPIGBOJE;

	public JPKBLHJDOAI PEGGPCFLEEN => AGPLMNMAPKE;

	public JPKBLHJDOAI KCFLMNOKEGD => CELNGLBHHBK;

	public JPKBLHJDOAI EDIKABMMAOG => NCJIGMJFHNA;

	public JPKBLHJDOAI EMHKCJJFIBN => PKKHNLLBGCM;

	public JPKBLHJDOAI BPCEINKGLMD => HLDAOADPJJH;

	public JPKBLHJDOAI BKOKPIJIDEG => AMLIKNCPKHC;

	public uint NLBEMJNKCEJ => LLAHOBJOHDM;

	public double KFAFKNKJDLC => CNOJJOGAKIM;

	public double PFNDPLAHPLK => PMEIGJDEHKI;

	public uint BHFAEAPFLME => BIMKOPMICCF;

	public uint AENPHEFPABL => GINGMPINPHL;

	public MapField<uint, uint> JMPDBBFKALH => PHDEJJBJMFM;

	public string APOEHNJKFHL => BBNGAJEBFHD;

	public string HMNLFBCDDPJ => JPBJADINPIJ;

	public string EIBDODNICIF => IKBKHOBKHBJ;

	public string HDKEKGOGKNC => IFLLHMOKHMI;

	public string BFCOHEIDIGA => BIMAFLKKJOF;

	public string PBOOKPOCNAE => DLCFPGFNJPP;

	[DebuggerNonUserCode]
	public void MergeFrom(MHJLIKCPLAK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		IIFLEIINOHL.Add(FAGMGGJEEDO.IIFLEIINOHL);
		if (FAGMGGJEEDO.LDDGNPHGBCJ != 0)
		{
			LDDGNPHGBCJ = FAGMGGJEEDO.LDDGNPHGBCJ;
		}
		if (FAGMGGJEEDO.JLKHCGPDGII != 0)
		{
			JLKHCGPDGII = FAGMGGJEEDO.JLKHCGPDGII;
		}
		if (FAGMGGJEEDO.ACHCCCDNPPM != 0)
		{
			ACHCCCDNPPM = FAGMGGJEEDO.ACHCCCDNPPM;
		}
		if (FAGMGGJEEDO.JCMAKFJKNOJ != 0)
		{
			JCMAKFJKNOJ = FAGMGGJEEDO.JCMAKFJKNOJ;
		}
		if (FAGMGGJEEDO.KGBMPGMDOHP != 0)
		{
			KGBMPGMDOHP = FAGMGGJEEDO.KGBMPGMDOHP;
		}
		if (FAGMGGJEEDO.JKDDEPBGDLK != 0)
		{
			JKDDEPBGDLK = FAGMGGJEEDO.JKDDEPBGDLK;
		}
		if (FAGMGGJEEDO.EABCGMNIBLB.Length != 0)
		{
			EABCGMNIBLB = FAGMGGJEEDO.EABCGMNIBLB;
		}
		if (FAGMGGJEEDO.BCHMLIFGHKA != 0L)
		{
			BCHMLIFGHKA = FAGMGGJEEDO.BCHMLIFGHKA;
		}
		if (FAGMGGJEEDO.PJHEFEKPGBO != 0)
		{
			PJHEFEKPGBO = FAGMGGJEEDO.PJHEFEKPGBO;
		}
		FJFEACJMADG.Add(FAGMGGJEEDO.FJFEACJMADG);
		if (FAGMGGJEEDO.EBKMPANBMHN != 0)
		{
			EBKMPANBMHN = FAGMGGJEEDO.EBKMPANBMHN;
		}
		if (FAGMGGJEEDO.HFFBECEDPED != 0)
		{
			HFFBECEDPED = FAGMGGJEEDO.HFFBECEDPED;
		}
		if (FAGMGGJEEDO.NKJMANAELFI != 0.0)
		{
			NKJMANAELFI = FAGMGGJEEDO.NKJMANAELFI;
		}
		if (FAGMGGJEEDO.FMIOFMADJME != 0.0)
		{
			FMIOFMADJME = FAGMGGJEEDO.FMIOFMADJME;
		}
		if (FAGMGGJEEDO.PJNEHDNBLOL != 0)
		{
			PJNEHDNBLOL = FAGMGGJEEDO.PJNEHDNBLOL;
		}
		if (FAGMGGJEEDO.CJBFOMICCDN != 0)
		{
			CJBFOMICCDN = FAGMGGJEEDO.CJBFOMICCDN;
		}
		if (FAGMGGJEEDO.FKFPPADFNOP != 0)
		{
			FKFPPADFNOP = FAGMGGJEEDO.FKFPPADFNOP;
		}
		if (FAGMGGJEEDO.JMNACLGKKMM != 0)
		{
			JMNACLGKKMM = FAGMGGJEEDO.JMNACLGKKMM;
		}
		if (FAGMGGJEEDO.INMCLHFMOMD != 0)
		{
			INMCLHFMOMD = FAGMGGJEEDO.INMCLHFMOMD;
		}
		if (FAGMGGJEEDO.BOGGEPHIHOB != 0)
		{
			BOGGEPHIHOB = FAGMGGJEEDO.BOGGEPHIHOB;
		}
		if (FAGMGGJEEDO.EHKBLDEPAEC != 0)
		{
			EHKBLDEPAEC = FAGMGGJEEDO.EHKBLDEPAEC;
		}
		if (FAGMGGJEEDO.NPCAFKLDAPI != 0)
		{
			NPCAFKLDAPI = FAGMGGJEEDO.NPCAFKLDAPI;
		}
		if (FAGMGGJEEDO.MDJKNICIMDG != 0)
		{
			MDJKNICIMDG = FAGMGGJEEDO.MDJKNICIMDG;
		}
		AEMOGJFOCPF.Add(FAGMGGJEEDO.AEMOGJFOCPF);
		if (FAGMGGJEEDO.HKPKHODEFBH != 0)
		{
			HKPKHODEFBH = FAGMGGJEEDO.HKPKHODEFBH;
		}
		if (FAGMGGJEEDO.BOGEJNHEPIK.Length != 0)
		{
			BOGEJNHEPIK = FAGMGGJEEDO.BOGEJNHEPIK;
		}
		if (FAGMGGJEEDO.FCKAPIGBOJE.Length != 0)
		{
			FCKAPIGBOJE = FAGMGGJEEDO.FCKAPIGBOJE;
		}
		if (FAGMGGJEEDO.OHGHBPDONFA != null)
		{
			if (OHGHBPDONFA == null)
			{
				OHGHBPDONFA = new JPKBLHJDOAI();
			}
			AGPLMNMAPKE.MergeFrom(FAGMGGJEEDO.AGPLMNMAPKE);
		}
		if (FAGMGGJEEDO.OFLFCEMCAMD != null)
		{
			if (OFLFCEMCAMD == null)
			{
				OFLFCEMCAMD = new JPKBLHJDOAI();
			}
			CELNGLBHHBK.MergeFrom(FAGMGGJEEDO.CELNGLBHHBK);
		}
		if (FAGMGGJEEDO.OAPKILIMFDP != null)
		{
			if (OAPKILIMFDP == null)
			{
				OAPKILIMFDP = new JPKBLHJDOAI();
			}
			NCJIGMJFHNA.MergeFrom(FAGMGGJEEDO.NCJIGMJFHNA);
		}
		if (FAGMGGJEEDO.FDKIMDIPBOP != null)
		{
			if (FDKIMDIPBOP == null)
			{
				FDKIMDIPBOP = new JPKBLHJDOAI();
			}
			PKKHNLLBGCM.MergeFrom(FAGMGGJEEDO.PKKHNLLBGCM);
		}
		if (FAGMGGJEEDO.CCKEIHFBCEB != null)
		{
			if (CCKEIHFBCEB == null)
			{
				CCKEIHFBCEB = new JPKBLHJDOAI();
			}
			HLDAOADPJJH.MergeFrom(FAGMGGJEEDO.HLDAOADPJJH);
		}
		if (FAGMGGJEEDO.GGOBJLFBFPK != null)
		{
			if (GGOBJLFBFPK == null)
			{
				GGOBJLFBFPK = new JPKBLHJDOAI();
			}
			AMLIKNCPKHC.MergeFrom(FAGMGGJEEDO.AMLIKNCPKHC);
		}
		if (FAGMGGJEEDO.LLAHOBJOHDM != 0)
		{
			LLAHOBJOHDM = FAGMGGJEEDO.LLAHOBJOHDM;
		}
		if (FAGMGGJEEDO.CNOJJOGAKIM != 0.0)
		{
			CNOJJOGAKIM = FAGMGGJEEDO.CNOJJOGAKIM;
		}
		if (FAGMGGJEEDO.PMEIGJDEHKI != 0.0)
		{
			PMEIGJDEHKI = FAGMGGJEEDO.PMEIGJDEHKI;
		}
		if (FAGMGGJEEDO.BIMKOPMICCF != 0)
		{
			BIMKOPMICCF = FAGMGGJEEDO.BIMKOPMICCF;
		}
		if (FAGMGGJEEDO.GINGMPINPHL != 0)
		{
			GINGMPINPHL = FAGMGGJEEDO.GINGMPINPHL;
		}
		HOJPKBANCAE.Add(FAGMGGJEEDO.HOJPKBANCAE);
		if (FAGMGGJEEDO.BBNGAJEBFHD.Length != 0)
		{
			BBNGAJEBFHD = FAGMGGJEEDO.BBNGAJEBFHD;
		}
		if (FAGMGGJEEDO.JPBJADINPIJ.Length != 0)
		{
			JPBJADINPIJ = FAGMGGJEEDO.JPBJADINPIJ;
		}
		if (FAGMGGJEEDO.IKBKHOBKHBJ.Length != 0)
		{
			IKBKHOBKHBJ = FAGMGGJEEDO.IKBKHOBKHBJ;
		}
		if (FAGMGGJEEDO.IFLLHMOKHMI.Length != 0)
		{
			IFLLHMOKHMI = FAGMGGJEEDO.IFLLHMOKHMI;
		}
		if (FAGMGGJEEDO.BIMAFLKKJOF.Length != 0)
		{
			BIMAFLKKJOF = FAGMGGJEEDO.BIMAFLKKJOF;
		}
		if (FAGMGGJEEDO.DLCFPGFNJPP.Length != 0)
		{
			DLCFPGFNJPP = FAGMGGJEEDO.DLCFPGFNJPP;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MHJLIKCPLAK);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		num ^= IIFLEIINOHL.GetHashCode();
		if (LDDGNPHGBCJ != 0)
		{
			num ^= LDDGNPHGBCJ.GetHashCode();
		}
		if (JLKHCGPDGII != 0)
		{
			num ^= JLKHCGPDGII.GetHashCode();
		}
		if (ACHCCCDNPPM != 0)
		{
			num ^= ACHCCCDNPPM.GetHashCode();
		}
		if (JCMAKFJKNOJ != 0)
		{
			num ^= JCMAKFJKNOJ.GetHashCode();
		}
		if (KGBMPGMDOHP != 0)
		{
			num ^= KGBMPGMDOHP.GetHashCode();
		}
		if (JKDDEPBGDLK != 0)
		{
			num ^= JKDDEPBGDLK.GetHashCode();
		}
		if (EABCGMNIBLB.Length != 0)
		{
			num ^= EABCGMNIBLB.GetHashCode();
		}
		if (BCHMLIFGHKA != 0L)
		{
			num ^= BCHMLIFGHKA.GetHashCode();
		}
		if (PJHEFEKPGBO != 0)
		{
			num ^= PJHEFEKPGBO.GetHashCode();
		}
		num ^= GEKCDAPALHE.GetHashCode();
		if (EBKMPANBMHN != 0)
		{
			num ^= EBKMPANBMHN.GetHashCode();
		}
		if (HFFBECEDPED != 0)
		{
			num ^= HFFBECEDPED.GetHashCode();
		}
		if (NKJMANAELFI != 0.0)
		{
			num ^= NKJMANAELFI.GetHashCode();
		}
		if (FMIOFMADJME != 0.0)
		{
			num ^= FMIOFMADJME.GetHashCode();
		}
		if (PJNEHDNBLOL != 0)
		{
			num ^= PJNEHDNBLOL.GetHashCode();
		}
		if (CJBFOMICCDN != 0)
		{
			num ^= CJBFOMICCDN.GetHashCode();
		}
		if (FKFPPADFNOP != 0)
		{
			num ^= FKFPPADFNOP.GetHashCode();
		}
		if (JMNACLGKKMM != 0)
		{
			num ^= JMNACLGKKMM.GetHashCode();
		}
		if (INMCLHFMOMD != 0)
		{
			num ^= INMCLHFMOMD.GetHashCode();
		}
		if (BOGGEPHIHOB != 0)
		{
			num ^= BOGGEPHIHOB.GetHashCode();
		}
		if (EHKBLDEPAEC != 0)
		{
			num ^= EHKBLDEPAEC.GetHashCode();
		}
		if (NPCAFKLDAPI != 0)
		{
			num ^= NPCAFKLDAPI.GetHashCode();
		}
		if (MDJKNICIMDG != 0)
		{
			num ^= MDJKNICIMDG.GetHashCode();
		}
		num ^= HCOJGIIJHFM.GetHashCode();
		if (HKPKHODEFBH != 0)
		{
			num ^= HKPKHODEFBH.GetHashCode();
		}
		if (BOGEJNHEPIK.Length != 0)
		{
			num ^= BOGEJNHEPIK.GetHashCode();
		}
		if (FCKAPIGBOJE.Length != 0)
		{
			num ^= FCKAPIGBOJE.GetHashCode();
		}
		if (OHGHBPDONFA != null)
		{
			num ^= AGPLMNMAPKE.GetHashCode();
		}
		if (OFLFCEMCAMD != null)
		{
			num ^= CELNGLBHHBK.GetHashCode();
		}
		if (OAPKILIMFDP != null)
		{
			num ^= NCJIGMJFHNA.GetHashCode();
		}
		if (FDKIMDIPBOP != null)
		{
			num ^= PKKHNLLBGCM.GetHashCode();
		}
		if (CCKEIHFBCEB != null)
		{
			num ^= HLDAOADPJJH.GetHashCode();
		}
		if (GGOBJLFBFPK != null)
		{
			num ^= AMLIKNCPKHC.GetHashCode();
		}
		if (LLAHOBJOHDM != 0)
		{
			num ^= LLAHOBJOHDM.GetHashCode();
		}
		if (CNOJJOGAKIM != 0.0)
		{
			num ^= CNOJJOGAKIM.GetHashCode();
		}
		if (PMEIGJDEHKI != 0.0)
		{
			num ^= PMEIGJDEHKI.GetHashCode();
		}
		if (BIMKOPMICCF != 0)
		{
			num ^= BIMKOPMICCF.GetHashCode();
		}
		if (GINGMPINPHL != 0)
		{
			num ^= GINGMPINPHL.GetHashCode();
		}
		num ^= PHDEJJBJMFM.GetHashCode();
		if (BBNGAJEBFHD.Length != 0)
		{
			num ^= BBNGAJEBFHD.GetHashCode();
		}
		if (JPBJADINPIJ.Length != 0)
		{
			num ^= JPBJADINPIJ.GetHashCode();
		}
		if (IKBKHOBKHBJ.Length != 0)
		{
			num ^= IKBKHOBKHBJ.GetHashCode();
		}
		if (IFLLHMOKHMI.Length != 0)
		{
			num ^= IFLLHMOKHMI.GetHashCode();
		}
		if (BIMAFLKKJOF.Length != 0)
		{
			num ^= BIMAFLKKJOF.GetHashCode();
		}
		if (DLCFPGFNJPP.Length != 0)
		{
			num ^= DLCFPGFNJPP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MHJLIKCPLAK(MHJLIKCPLAK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		IIFLEIINOHL = FAGMGGJEEDO.IIFLEIINOHL.Clone();
		BEPPKHGOMLB = FAGMGGJEEDO.BEPPKHGOMLB;
		IHHBOMIHHKH = FAGMGGJEEDO.IHHBOMIHHKH;
		EAGHOAJIIFB = FAGMGGJEEDO.EAGHOAJIIFB;
		DEHFCCFDBCK = FAGMGGJEEDO.DEHFCCFDBCK;
		FNALDIDKLLB = FAGMGGJEEDO.FNALDIDKLLB;
		NBPMOPFLCAI = FAGMGGJEEDO.NBPMOPFLCAI;
		LEHKPLLNBFO = FAGMGGJEEDO.LEHKPLLNBFO;
		CMOFMLNEPPP = FAGMGGJEEDO.CMOFMLNEPPP;
		AMIEMMHDOJK = FAGMGGJEEDO.AMIEMMHDOJK;
		FJFEACJMADG = FAGMGGJEEDO.FJFEACJMADG.Clone();
		ONPODFPJJMP = FAGMGGJEEDO.ONPODFPJJMP;
		IBFPLDGNJDA = FAGMGGJEEDO.IBFPLDGNJDA;
		IBHDOCBEKMF = FAGMGGJEEDO.IBHDOCBEKMF;
		OLHFBDGEEFJ = FAGMGGJEEDO.OLHFBDGEEFJ;
		BCMPBHBMDOJ = FAGMGGJEEDO.BCMPBHBMDOJ;
		CFGFKMAFJNC = FAGMGGJEEDO.CFGFKMAFJNC;
		PAAAFDCHCJJ = FAGMGGJEEDO.PAAAFDCHCJJ;
		HDIDJGAKPKE = FAGMGGJEEDO.HDIDJGAKPKE;
		CIIBABLAMKG = FAGMGGJEEDO.CIIBABLAMKG;
		BJFKBFOKDLA = FAGMGGJEEDO.BJFKBFOKDLA;
		MAELEIHGECH = FAGMGGJEEDO.MAELEIHGECH;
		LLFOOAMDAHF = FAGMGGJEEDO.LLFOOAMDAHF;
		CGJHJAHLIFM = FAGMGGJEEDO.CGJHJAHLIFM;
		AEMOGJFOCPF = FAGMGGJEEDO.AEMOGJFOCPF.Clone();
		CNEDLFPCEJA = FAGMGGJEEDO.CNEDLFPCEJA;
		EJIGAEHIIEA = FAGMGGJEEDO.EJIGAEHIIEA;
		PPOLGBNKAKJ = FAGMGGJEEDO.PPOLGBNKAKJ;
		AGPLMNMAPKE = ((FAGMGGJEEDO.OHGHBPDONFA != null) ? FAGMGGJEEDO.AGPLMNMAPKE.Clone() : null);
		CELNGLBHHBK = ((FAGMGGJEEDO.OFLFCEMCAMD != null) ? FAGMGGJEEDO.CELNGLBHHBK.Clone() : null);
		NCJIGMJFHNA = ((FAGMGGJEEDO.OAPKILIMFDP != null) ? FAGMGGJEEDO.NCJIGMJFHNA.Clone() : null);
		PKKHNLLBGCM = ((FAGMGGJEEDO.FDKIMDIPBOP != null) ? FAGMGGJEEDO.PKKHNLLBGCM.Clone() : null);
		HLDAOADPJJH = ((FAGMGGJEEDO.CCKEIHFBCEB != null) ? FAGMGGJEEDO.HLDAOADPJJH.Clone() : null);
		AMLIKNCPKHC = ((FAGMGGJEEDO.GGOBJLFBFPK != null) ? FAGMGGJEEDO.AMLIKNCPKHC.Clone() : null);
		INBKBENNFAD = FAGMGGJEEDO.INBKBENNFAD;
		LLEFKFEKGHF = FAGMGGJEEDO.LLEFKFEKGHF;
		PFPFBGOJGOC = FAGMGGJEEDO.PFPFBGOJGOC;
		EOIFKNFPPLF = FAGMGGJEEDO.EOIFKNFPPLF;
		ENIJACOHJLI = FAGMGGJEEDO.ENIJACOHJLI;
		HOJPKBANCAE = FAGMGGJEEDO.HOJPKBANCAE.Clone();
		OPKAAPGCKLD = FAGMGGJEEDO.OPKAAPGCKLD;
		BPGPMLLMIPI = FAGMGGJEEDO.BPGPMLLMIPI;
		CHCONMNAIGN = FAGMGGJEEDO.CHCONMNAIGN;
		DCHNLOOCNBH = FAGMGGJEEDO.DCHNLOOCNBH;
		DGOLKFHLADD = FAGMGGJEEDO.DGOLKFHLADD;
		JPMMHBMHMEH = FAGMGGJEEDO.JPMMHBMHMEH;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 24u:
			case 26u:
				IIFLEIINOHL.AddEntriesFrom(NJLELAOLJLP, EEMHAMIOHBG);
				break;
			case 32u:
				LDDGNPHGBCJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				JLKHCGPDGII = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				ACHCCCDNPPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JCMAKFJKNOJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				KGBMPGMDOHP = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				JKDDEPBGDLK = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				EABCGMNIBLB = NJLELAOLJLP.ReadString();
				break;
			case 88u:
				BCHMLIFGHKA = NJLELAOLJLP.ReadUInt64();
				break;
			case 96u:
				PJHEFEKPGBO = NJLELAOLJLP.ReadUInt32();
				break;
			case 106u:
				FJFEACJMADG.AddEntriesFrom(NJLELAOLJLP, NICHLLKBPAI);
				break;
			case 112u:
				EBKMPANBMHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				HFFBECEDPED = NJLELAOLJLP.ReadUInt32();
				break;
			case 129u:
				NKJMANAELFI = NJLELAOLJLP.ReadDouble();
				break;
			case 137u:
				FMIOFMADJME = NJLELAOLJLP.ReadDouble();
				break;
			case 144u:
				PJNEHDNBLOL = NJLELAOLJLP.ReadUInt32();
				break;
			case 152u:
				CJBFOMICCDN = NJLELAOLJLP.ReadUInt32();
				break;
			case 160u:
				FKFPPADFNOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 168u:
				JMNACLGKKMM = NJLELAOLJLP.ReadUInt32();
				break;
			case 176u:
				INMCLHFMOMD = NJLELAOLJLP.ReadUInt32();
				break;
			case 184u:
				BOGGEPHIHOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 192u:
				EHKBLDEPAEC = NJLELAOLJLP.ReadUInt32();
				break;
			case 200u:
				NPCAFKLDAPI = NJLELAOLJLP.ReadUInt32();
				break;
			case 208u:
				MDJKNICIMDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 218u:
				AEMOGJFOCPF.AddEntriesFrom(NJLELAOLJLP, MEGFIAHCIGE);
				break;
			case 224u:
				HKPKHODEFBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 234u:
				BOGEJNHEPIK = NJLELAOLJLP.ReadString();
				break;
			case 242u:
				FCKAPIGBOJE = NJLELAOLJLP.ReadString();
				break;
			case 250u:
				if (OHGHBPDONFA == null)
				{
					OHGHBPDONFA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OHGHBPDONFA);
				break;
			case 258u:
				if (OFLFCEMCAMD == null)
				{
					OFLFCEMCAMD = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OFLFCEMCAMD);
				break;
			case 266u:
				if (OAPKILIMFDP == null)
				{
					OAPKILIMFDP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OAPKILIMFDP);
				break;
			case 274u:
				if (FDKIMDIPBOP == null)
				{
					FDKIMDIPBOP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FDKIMDIPBOP);
				break;
			case 282u:
				if (CCKEIHFBCEB == null)
				{
					CCKEIHFBCEB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CCKEIHFBCEB);
				break;
			case 290u:
				if (GGOBJLFBFPK == null)
				{
					GGOBJLFBFPK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GGOBJLFBFPK);
				break;
			case 296u:
				LLAHOBJOHDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 305u:
				CNOJJOGAKIM = NJLELAOLJLP.ReadDouble();
				break;
			case 313u:
				PMEIGJDEHKI = NJLELAOLJLP.ReadDouble();
				break;
			case 320u:
				BIMKOPMICCF = NJLELAOLJLP.ReadUInt32();
				break;
			case 328u:
				GINGMPINPHL = NJLELAOLJLP.ReadUInt32();
				break;
			case 338u:
				HOJPKBANCAE.AddEntriesFrom(NJLELAOLJLP, DMDEDGHKCJF);
				break;
			case 346u:
				BBNGAJEBFHD = NJLELAOLJLP.ReadString();
				break;
			case 354u:
				JPBJADINPIJ = NJLELAOLJLP.ReadString();
				break;
			case 362u:
				IKBKHOBKHBJ = NJLELAOLJLP.ReadString();
				break;
			case 370u:
				IFLLHMOKHMI = NJLELAOLJLP.ReadString();
				break;
			case 378u:
				BIMAFLKKJOF = NJLELAOLJLP.ReadString();
				break;
			case 386u:
				DLCFPGFNJPP = NJLELAOLJLP.ReadString();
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
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		num += IIFLEIINOHL.CalculateSize(EEMHAMIOHBG);
		if (LDDGNPHGBCJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDDGNPHGBCJ);
		}
		if (JLKHCGPDGII != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JLKHCGPDGII);
		}
		if (ACHCCCDNPPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACHCCCDNPPM);
		}
		if (JCMAKFJKNOJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JCMAKFJKNOJ);
		}
		if (KGBMPGMDOHP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KGBMPGMDOHP);
		}
		if (JKDDEPBGDLK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JKDDEPBGDLK);
		}
		if (EABCGMNIBLB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EABCGMNIBLB);
		}
		if (BCHMLIFGHKA != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BCHMLIFGHKA);
		}
		if (PJHEFEKPGBO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PJHEFEKPGBO);
		}
		num += FJFEACJMADG.CalculateSize(NICHLLKBPAI);
		if (EBKMPANBMHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EBKMPANBMHN);
		}
		if (HFFBECEDPED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFFBECEDPED);
		}
		if (NKJMANAELFI != 0.0)
		{
			num += 10;
		}
		if (FMIOFMADJME != 0.0)
		{
			num += 10;
		}
		if (PJNEHDNBLOL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PJNEHDNBLOL);
		}
		if (CJBFOMICCDN != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CJBFOMICCDN);
		}
		if (FKFPPADFNOP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FKFPPADFNOP);
		}
		if (JMNACLGKKMM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JMNACLGKKMM);
		}
		if (INMCLHFMOMD != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(INMCLHFMOMD);
		}
		if (BOGGEPHIHOB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BOGGEPHIHOB);
		}
		if (EHKBLDEPAEC != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(EHKBLDEPAEC);
		}
		if (NPCAFKLDAPI != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NPCAFKLDAPI);
		}
		if (MDJKNICIMDG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MDJKNICIMDG);
		}
		num += AEMOGJFOCPF.CalculateSize(MEGFIAHCIGE);
		if (HKPKHODEFBH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HKPKHODEFBH);
		}
		if (BOGEJNHEPIK.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BOGEJNHEPIK);
		}
		if (FCKAPIGBOJE.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(FCKAPIGBOJE);
		}
		if (OHGHBPDONFA != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AGPLMNMAPKE);
		}
		if (OFLFCEMCAMD != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CELNGLBHHBK);
		}
		if (OAPKILIMFDP != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NCJIGMJFHNA);
		}
		if (FDKIMDIPBOP != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PKKHNLLBGCM);
		}
		if (CCKEIHFBCEB != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HLDAOADPJJH);
		}
		if (GGOBJLFBFPK != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AMLIKNCPKHC);
		}
		if (LLAHOBJOHDM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LLAHOBJOHDM);
		}
		if (CNOJJOGAKIM != 0.0)
		{
			num += 10;
		}
		if (PMEIGJDEHKI != 0.0)
		{
			num += 10;
		}
		if (BIMKOPMICCF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BIMKOPMICCF);
		}
		if (GINGMPINPHL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GINGMPINPHL);
		}
		num += HOJPKBANCAE.CalculateSize(DMDEDGHKCJF);
		if (BBNGAJEBFHD.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BBNGAJEBFHD);
		}
		if (JPBJADINPIJ.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(JPBJADINPIJ);
		}
		if (IKBKHOBKHBJ.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(IKBKHOBKHBJ);
		}
		if (IFLLHMOKHMI.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(IFLLHMOKHMI);
		}
		if (BIMAFLKKJOF.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BIMAFLKKJOF);
		}
		if (DLCFPGFNJPP.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DLCFPGFNJPP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MHJLIKCPLAK()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		IIFLEIINOHL.WriteTo(PIDKCNDGKEF, EEMHAMIOHBG);
		if (LDDGNPHGBCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LDDGNPHGBCJ);
		}
		if (JLKHCGPDGII != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JLKHCGPDGII);
		}
		if (ACHCCCDNPPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(ACHCCCDNPPM);
		}
		if (JCMAKFJKNOJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JCMAKFJKNOJ);
		}
		if (KGBMPGMDOHP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(KGBMPGMDOHP);
		}
		if (JKDDEPBGDLK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(JKDDEPBGDLK);
		}
		if (EABCGMNIBLB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(EABCGMNIBLB);
		}
		if (BCHMLIFGHKA != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt64(BCHMLIFGHKA);
		}
		if (PJHEFEKPGBO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(PJHEFEKPGBO);
		}
		FJFEACJMADG.WriteTo(PIDKCNDGKEF, NICHLLKBPAI);
		if (EBKMPANBMHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(EBKMPANBMHN);
		}
		if (HFFBECEDPED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(HFFBECEDPED);
		}
		if (NKJMANAELFI != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(129, 1);
			PIDKCNDGKEF.WriteDouble(NKJMANAELFI);
		}
		if (FMIOFMADJME != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(137, 1);
			PIDKCNDGKEF.WriteDouble(FMIOFMADJME);
		}
		if (PJNEHDNBLOL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(PJNEHDNBLOL);
		}
		if (CJBFOMICCDN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(CJBFOMICCDN);
		}
		if (FKFPPADFNOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(FKFPPADFNOP);
		}
		if (JMNACLGKKMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt32(JMNACLGKKMM);
		}
		if (INMCLHFMOMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteUInt32(INMCLHFMOMD);
		}
		if (BOGGEPHIHOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteUInt32(BOGGEPHIHOB);
		}
		if (EHKBLDEPAEC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteUInt32(EHKBLDEPAEC);
		}
		if (NPCAFKLDAPI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(200, 1);
			PIDKCNDGKEF.WriteUInt32(NPCAFKLDAPI);
		}
		if (MDJKNICIMDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(208, 1);
			PIDKCNDGKEF.WriteUInt32(MDJKNICIMDG);
		}
		AEMOGJFOCPF.WriteTo(PIDKCNDGKEF, MEGFIAHCIGE);
		if (HKPKHODEFBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(224, 1);
			PIDKCNDGKEF.WriteUInt32(HKPKHODEFBH);
		}
		if (BOGEJNHEPIK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(234, 1);
			PIDKCNDGKEF.WriteString(BOGEJNHEPIK);
		}
		if (FCKAPIGBOJE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(242, 1);
			PIDKCNDGKEF.WriteString(FCKAPIGBOJE);
		}
		if (OHGHBPDONFA != null)
		{
			PIDKCNDGKEF.WriteRawTag(250, 1);
			PIDKCNDGKEF.WriteMessage(AGPLMNMAPKE);
		}
		if (OFLFCEMCAMD != null)
		{
			PIDKCNDGKEF.WriteRawTag(130, 2);
			PIDKCNDGKEF.WriteMessage(CELNGLBHHBK);
		}
		if (OAPKILIMFDP != null)
		{
			PIDKCNDGKEF.WriteRawTag(138, 2);
			PIDKCNDGKEF.WriteMessage(NCJIGMJFHNA);
		}
		if (FDKIMDIPBOP != null)
		{
			PIDKCNDGKEF.WriteRawTag(146, 2);
			PIDKCNDGKEF.WriteMessage(PKKHNLLBGCM);
		}
		if (CCKEIHFBCEB != null)
		{
			PIDKCNDGKEF.WriteRawTag(154, 2);
			PIDKCNDGKEF.WriteMessage(HLDAOADPJJH);
		}
		if (GGOBJLFBFPK != null)
		{
			PIDKCNDGKEF.WriteRawTag(162, 2);
			PIDKCNDGKEF.WriteMessage(AMLIKNCPKHC);
		}
		if (LLAHOBJOHDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 2);
			PIDKCNDGKEF.WriteUInt32(LLAHOBJOHDM);
		}
		if (CNOJJOGAKIM != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(177, 2);
			PIDKCNDGKEF.WriteDouble(CNOJJOGAKIM);
		}
		if (PMEIGJDEHKI != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(185, 2);
			PIDKCNDGKEF.WriteDouble(PMEIGJDEHKI);
		}
		if (BIMKOPMICCF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 2);
			PIDKCNDGKEF.WriteUInt32(BIMKOPMICCF);
		}
		if (GINGMPINPHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(200, 2);
			PIDKCNDGKEF.WriteUInt32(GINGMPINPHL);
		}
		HOJPKBANCAE.WriteTo(PIDKCNDGKEF, DMDEDGHKCJF);
		if (BBNGAJEBFHD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(218, 2);
			PIDKCNDGKEF.WriteString(BBNGAJEBFHD);
		}
		if (JPBJADINPIJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(226, 2);
			PIDKCNDGKEF.WriteString(JPBJADINPIJ);
		}
		if (IKBKHOBKHBJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(234, 2);
			PIDKCNDGKEF.WriteString(IKBKHOBKHBJ);
		}
		if (IFLLHMOKHMI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(242, 2);
			PIDKCNDGKEF.WriteString(IFLLHMOKHMI);
		}
		if (BIMAFLKKJOF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(250, 2);
			PIDKCNDGKEF.WriteString(BIMAFLKKJOF);
		}
		if (DLCFPGFNJPP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(130, 3);
			PIDKCNDGKEF.WriteString(DLCFPGFNJPP);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MHJLIKCPLAK FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!IIFLEIINOHL.Equals(FAGMGGJEEDO.IIFLEIINOHL))
		{
			return false;
		}
		if (LDDGNPHGBCJ != FAGMGGJEEDO.LDDGNPHGBCJ)
		{
			return false;
		}
		if (JLKHCGPDGII != FAGMGGJEEDO.JLKHCGPDGII)
		{
			return false;
		}
		if (ACHCCCDNPPM != FAGMGGJEEDO.ACHCCCDNPPM)
		{
			return false;
		}
		if (JCMAKFJKNOJ != FAGMGGJEEDO.JCMAKFJKNOJ)
		{
			return false;
		}
		if (KGBMPGMDOHP != FAGMGGJEEDO.KGBMPGMDOHP)
		{
			return false;
		}
		if (JKDDEPBGDLK != FAGMGGJEEDO.JKDDEPBGDLK)
		{
			return false;
		}
		if (EABCGMNIBLB != FAGMGGJEEDO.EABCGMNIBLB)
		{
			return false;
		}
		if (BCHMLIFGHKA != FAGMGGJEEDO.BCHMLIFGHKA)
		{
			return false;
		}
		if (PJHEFEKPGBO != FAGMGGJEEDO.PJHEFEKPGBO)
		{
			return false;
		}
		if (!GEKCDAPALHE.Equals(FAGMGGJEEDO.GEKCDAPALHE))
		{
			return false;
		}
		if (EBKMPANBMHN != FAGMGGJEEDO.EBKMPANBMHN)
		{
			return false;
		}
		if (HFFBECEDPED != FAGMGGJEEDO.HFFBECEDPED)
		{
			return false;
		}
		if (NKJMANAELFI != FAGMGGJEEDO.NKJMANAELFI)
		{
			return false;
		}
		if (FMIOFMADJME != FAGMGGJEEDO.FMIOFMADJME)
		{
			return false;
		}
		if (PJNEHDNBLOL != FAGMGGJEEDO.PJNEHDNBLOL)
		{
			return false;
		}
		if (CJBFOMICCDN != FAGMGGJEEDO.CJBFOMICCDN)
		{
			return false;
		}
		if (FKFPPADFNOP != FAGMGGJEEDO.FKFPPADFNOP)
		{
			return false;
		}
		if (JMNACLGKKMM != FAGMGGJEEDO.JMNACLGKKMM)
		{
			return false;
		}
		if (INMCLHFMOMD != FAGMGGJEEDO.INMCLHFMOMD)
		{
			return false;
		}
		if (BOGGEPHIHOB != FAGMGGJEEDO.BOGGEPHIHOB)
		{
			return false;
		}
		if (EHKBLDEPAEC != FAGMGGJEEDO.EHKBLDEPAEC)
		{
			return false;
		}
		if (NPCAFKLDAPI != FAGMGGJEEDO.NPCAFKLDAPI)
		{
			return false;
		}
		if (MDJKNICIMDG != FAGMGGJEEDO.MDJKNICIMDG)
		{
			return false;
		}
		if (!HCOJGIIJHFM.Equals(FAGMGGJEEDO.HCOJGIIJHFM))
		{
			return false;
		}
		if (HKPKHODEFBH != FAGMGGJEEDO.HKPKHODEFBH)
		{
			return false;
		}
		if (BOGEJNHEPIK != FAGMGGJEEDO.BOGEJNHEPIK)
		{
			return false;
		}
		if (FCKAPIGBOJE != FAGMGGJEEDO.FCKAPIGBOJE)
		{
			return false;
		}
		if (!object.Equals(AGPLMNMAPKE, FAGMGGJEEDO.AGPLMNMAPKE))
		{
			return false;
		}
		if (!object.Equals(CELNGLBHHBK, FAGMGGJEEDO.CELNGLBHHBK))
		{
			return false;
		}
		if (!object.Equals(NCJIGMJFHNA, FAGMGGJEEDO.NCJIGMJFHNA))
		{
			return false;
		}
		if (!object.Equals(PKKHNLLBGCM, FAGMGGJEEDO.PKKHNLLBGCM))
		{
			return false;
		}
		if (!object.Equals(HLDAOADPJJH, FAGMGGJEEDO.HLDAOADPJJH))
		{
			return false;
		}
		if (!object.Equals(AMLIKNCPKHC, FAGMGGJEEDO.AMLIKNCPKHC))
		{
			return false;
		}
		if (LLAHOBJOHDM != FAGMGGJEEDO.LLAHOBJOHDM)
		{
			return false;
		}
		if (CNOJJOGAKIM != FAGMGGJEEDO.CNOJJOGAKIM)
		{
			return false;
		}
		if (PMEIGJDEHKI != FAGMGGJEEDO.PMEIGJDEHKI)
		{
			return false;
		}
		if (BIMKOPMICCF != FAGMGGJEEDO.BIMKOPMICCF)
		{
			return false;
		}
		if (GINGMPINPHL != FAGMGGJEEDO.GINGMPINPHL)
		{
			return false;
		}
		if (!PHDEJJBJMFM.Equals(FAGMGGJEEDO.PHDEJJBJMFM))
		{
			return false;
		}
		if (BBNGAJEBFHD != FAGMGGJEEDO.BBNGAJEBFHD)
		{
			return false;
		}
		if (JPBJADINPIJ != FAGMGGJEEDO.JPBJADINPIJ)
		{
			return false;
		}
		if (IKBKHOBKHBJ != FAGMGGJEEDO.IKBKHOBKHBJ)
		{
			return false;
		}
		if (IFLLHMOKHMI != FAGMGGJEEDO.IFLLHMOKHMI)
		{
			return false;
		}
		if (BIMAFLKKJOF != FAGMGGJEEDO.BIMAFLKKJOF)
		{
			return false;
		}
		if (DLCFPGFNJPP != FAGMGGJEEDO.DLCFPGFNJPP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public MHJLIKCPLAK Clone()
	{
		return new MHJLIKCPLAK(this);
	}
}
