using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FLLFFAFPEJL : FNJFJGIKAEC, IMessage<FLLFFAFPEJL>, IMessage, IEquatable<FLLFFAFPEJL>, IDeepCloneable<FLLFFAFPEJL>
{
	private static readonly MessageParser<FLLFFAFPEJL> MMNJJHHIGGP = new MessageParser<FLLFFAFPEJL>(() => new FLLFFAFPEJL());

	public const int HOJDLENDEKP = 1;

	private uint EFDABMGOCCO;

	public const int MCPOLCKKPDN = 2;

	private uint KEMDCICHNPK;

	public const int CDMHHBOOIFC = 3;

	private uint NFGBDEGBOHP;

	public const int BNCHMMGMAID = 4;

	private uint HKMFPIGCKFM;

	public const int AGMHDDDAHGM = 5;

	private uint KJKCFDCHJGE;

	public const int EDHMKHDLNGK = 6;

	private uint AFEOBKKJIFO;

	public const int OPDGJLDOCBO = 7;

	private uint MNEHDENJAAK;

	public const int NEPEAGMFELB = 8;

	private uint OKHMFONKGHJ;

	public const int HHOGIKILNEH = 9;

	private uint KNHDJFPGHBM;

	public const int CJBEPDCKPGE = 10;

	private uint PLDLINBFLNI;

	public const int LGCOPGLOFFA = 11;

	private uint MABNPHLPFCJ;

	public const int HFOHJPFOEPG = 12;

	private uint OBDLCELCOGA;

	public const int AHMENCKMGFA = 13;

	private uint CHFOBGLDKIN;

	public const int GACKLKGBLBI = 14;

	private uint NDAAGJLFJCL;

	public const int LFODPPOGDNA = 15;

	private uint HBBBJPPKPOH;

	public const int NNOGEJHCMNK = 16;

	private uint NOHKDENMGNC;

	public const int ODBHAJJHENB = 17;

	private uint BJEJGMKDAGI;

	public const int KHCMPKONOEM = 18;

	private uint NIMHAOAMLPO;

	public const int KOGHJNHLEPH = 19;

	private uint FJJDMEKDNHG;

	public const int LJMBDBGICAH = 20;

	private uint LCAICBKFGMC;

	public const int NNPDGMEOGAN = 21;

	private uint NPKDPIJPDEI;

	public const int LAPJEGPOCNA = 22;

	private uint KGDEBMOIFMD;

	public const int HGMCIJPLCEB = 23;

	private uint KGBNDJPOGAB;

	public const int BDLKADOLPFG = 24;

	private string OMJMELHGAHI = "";

	public const int BHBOFMGBLDC = 25;

	private string DGDENMLOBPA = "";

	public const int PNKBMLMEJDJ = 26;

	private string LICKDFMLOJN = "";

	public const int JNEDKOCMINJ = 27;

	private string DAMILPKMNCJ = "";

	public const int FPHGJFCLBOH = 28;

	private string JOJCPPBLJOE = "";

	public const int HNFDEPPCGPJ = 29;

	private string JOADFHKILIN = "";

	public const int IBENJCEELGK = 30;

	private string OKPBEIIGLFE = "";

	public const int AFAELCDINOP = 31;

	private string BNMKJBBAHMA = "";

	public const int MHHCFIEELME = 32;

	private double EKCEHOJMENE;

	public const int HPEOAPDEDMF = 33;

	private double GIIHOLAFENO;

	public const int HANHIHDMMDK = 34;

	private double MIAKKEIENJB;

	public const int PMCAIEDIPBF = 35;

	private double FIOBBMKOOMH;

	public const int HHKPIHBPEMA = 36;

	private double LFMHINJGHME;

	public const int AOIAENIKIGN = 37;

	private double MKENCJDHFMH;

	public const int PLHBPPPLDGI = 38;

	private uint OBKHCDPHFGM;

	public const int ICICJDOIAAJ = 39;

	private uint PKOLJIPDJFC;

	public const int BJDDDCCNFGC = 40;

	private uint CJPICPFCAOA;

	public const int CMEPCGAGEMC = 41;

	private uint GAGGJNFGMOH;

	public const int PLMMODDKBMJ = 42;

	private uint NNKOJJKBBHB;

	public const int HLGCDMJMJMJ = 43;

	private uint BKLMPEHDFHG;

	public const int AFDJPIHFDNO = 44;

	private uint EDEBHNKEMFJ;

	public const int FFAFBGLGMLC = 45;

	private static readonly FieldCodec<uint> CAOLJMHKFEB = FieldCodec.ForUInt32(362u);

	private readonly RepeatedField<uint> GHPNBEFNDFL = new RepeatedField<uint>();

	public const int JGDHHFIPIAF = 46;

	private static readonly FieldCodec<uint> CFEPMKIOFOM = FieldCodec.ForUInt32(370u);

	private readonly RepeatedField<uint> LDBFJJFCGBF = new RepeatedField<uint>();

	public const int KJIGEIEDHPK = 47;

	private uint AIDLLFENHFK;

	public const int HNLEMCMLGBF = 48;

	private uint FKBKEOGDFOC;

	public const int FIADCENPIDE = 49;

	private uint IJBECBIBFNI;

	public const int FNEIDNDCEKO = 50;

	private uint CKNPANEKLPH;

	public const int NPFHLOMPDGB = 51;

	private uint HPDGIJNGNKJ;

	public const int IILFAHEFLCD = 52;

	private uint JEJDPGJCFFK;

	public const int AHIDHKPAPOA = 53;

	private uint DGCGKNBOJHA;

	public const int BPJOBMBKGNB = 54;

	private uint NDNBOAFPGEH;

	public const int JPNFONHFBGP = 55;

	private uint NLPFEFOMDOA;

	public const int MCJGCPHEBEK = 56;

	private uint IBEGGMNLDOE;

	public const int HAOOMKILLME = 57;

	private uint CLLJGKMBJKE;

	public const int DLCFCIDNHOH = 58;

	private uint NDNMIPOLBPL;

	public const int FOLNMOCEHHF = 59;

	private uint EMJHKBEPLAJ;

	public const int DKMHCEGODFB = 60;

	private static readonly MapField<uint, uint>.Codec KJFPNKIELGN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 482u);

	private readonly MapField<uint, uint> DHFBELGOIKC = new MapField<uint, uint>();

	public const int GNPFILGMLFB = 61;

	private uint AJJIGLMOHIF;

	public const int MDELLDGNADF = 62;

	private uint OIEBHNJJADG;

	public const int NIIOBJKPLGH = 63;

	private uint GEAEMMFBBBO;

	public const int AEJEKCEDHOF = 64;

	private static readonly MapField<uint, uint>.Codec MAEKNEGCOFN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 514u);

	private readonly MapField<uint, uint> MDBILHFAGNA = new MapField<uint, uint>();

	public const int CANLKPAPHJP = 65;

	private static readonly MapField<uint, uint>.Codec JMPNHOCKAPB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 522u);

	private readonly MapField<uint, uint> FPEDMCKDNCL = new MapField<uint, uint>();

	public const int ALKGHNKKMMH = 66;

	private static readonly MapField<uint, uint>.Codec MGHKKDNAIBK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 530u);

	private readonly MapField<uint, uint> HNNIMJOKAGJ = new MapField<uint, uint>();

	public const int KBJKKEDMICJ = 67;

	private string MIOJKBNGHIF = "";

	public const int PAKDFHNJLBJ = 68;

	private string JDFJMOOAGBI = "";

	public const int BLGOMNLHHAB = 69;

	private static readonly FieldCodec<int> KNPOMCBKIGI = FieldCodec.ForInt32(554u);

	private readonly RepeatedField<int> MMCKOECAONL = new RepeatedField<int>();

	public const int KOLALOFOHFG = 70;

	private static readonly FieldCodec<int> HDEIDLONLDP = FieldCodec.ForInt32(562u);

	private readonly RepeatedField<int> KBBKDCBFNGC = new RepeatedField<int>();

	public const int MNPNJMNDPGP = 71;

	private static readonly FieldCodec<int> DEAAHPODPGM = FieldCodec.ForInt32(570u);

	private readonly RepeatedField<int> CIJPEMEIJJK = new RepeatedField<int>();

	public const int DBCMLDLLAAG = 72;

	private static readonly FieldCodec<int> POONNNBBADG = FieldCodec.ForInt32(578u);

	private readonly RepeatedField<int> GGCGFIBONIN = new RepeatedField<int>();

	public const int CEMECLOBGAF = 73;

	private static readonly FieldCodec<int> NEGBKJJKOBI = FieldCodec.ForInt32(586u);

	private readonly RepeatedField<int> CPOMKCCBAII = new RepeatedField<int>();

	public const int FFHDNBHKCIC = 74;

	private static readonly FieldCodec<int> FAHPNICEANP = FieldCodec.ForInt32(594u);

	private readonly RepeatedField<int> DNCFECFPBKL = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<FLLFFAFPEJL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarValueReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OOLODIOKKKN
	{
		get
		{
			return EFDABMGOCCO;
		}
		set
		{
			EFDABMGOCCO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KHFMNGKDEIO
	{
		get
		{
			return KEMDCICHNPK;
		}
		set
		{
			KEMDCICHNPK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DIGALHBKFJL
	{
		get
		{
			return NFGBDEGBOHP;
		}
		set
		{
			NFGBDEGBOHP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DPMNJOGIKML
	{
		get
		{
			return HKMFPIGCKFM;
		}
		set
		{
			HKMFPIGCKFM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PPGCONIJAEO
	{
		get
		{
			return KJKCFDCHJGE;
		}
		set
		{
			KJKCFDCHJGE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IDLOBLLEKMK
	{
		get
		{
			return AFEOBKKJIFO;
		}
		set
		{
			AFEOBKKJIFO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JNDLIIPJKBC
	{
		get
		{
			return MNEHDENJAAK;
		}
		set
		{
			MNEHDENJAAK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BBAJHIEAAEC
	{
		get
		{
			return OKHMFONKGHJ;
		}
		set
		{
			OKHMFONKGHJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EIADKDGNAOC
	{
		get
		{
			return KNHDJFPGHBM;
		}
		set
		{
			KNHDJFPGHBM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IOIGEHNLPNG
	{
		get
		{
			return PLDLINBFLNI;
		}
		set
		{
			PLDLINBFLNI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DMKDBNOALCD
	{
		get
		{
			return MABNPHLPFCJ;
		}
		set
		{
			MABNPHLPFCJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EKCJADHOEGE
	{
		get
		{
			return OBDLCELCOGA;
		}
		set
		{
			OBDLCELCOGA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint APNADJALNAN
	{
		get
		{
			return CHFOBGLDKIN;
		}
		set
		{
			CHFOBGLDKIN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KDICDHJJPDM
	{
		get
		{
			return NDAAGJLFJCL;
		}
		set
		{
			NDAAGJLFJCL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PAPCKDEIOKG
	{
		get
		{
			return HBBBJPPKPOH;
		}
		set
		{
			HBBBJPPKPOH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GPAANLLJFOG
	{
		get
		{
			return NOHKDENMGNC;
		}
		set
		{
			NOHKDENMGNC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AEAFJOCEFHL
	{
		get
		{
			return BJEJGMKDAGI;
		}
		set
		{
			BJEJGMKDAGI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BAGHCEAGHFJ
	{
		get
		{
			return NIMHAOAMLPO;
		}
		set
		{
			NIMHAOAMLPO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NNAALEMMDIF
	{
		get
		{
			return FJJDMEKDNHG;
		}
		set
		{
			FJJDMEKDNHG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GLPNEBEABKC
	{
		get
		{
			return LCAICBKFGMC;
		}
		set
		{
			LCAICBKFGMC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HNEBLIGLOGH
	{
		get
		{
			return NPKDPIJPDEI;
		}
		set
		{
			NPKDPIJPDEI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GHGOADKJMFJ
	{
		get
		{
			return KGDEBMOIFMD;
		}
		set
		{
			KGDEBMOIFMD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HLAEEEEFJKL
	{
		get
		{
			return KGBNDJPOGAB;
		}
		set
		{
			KGBNDJPOGAB = value;
		}
	}

	[DebuggerNonUserCode]
	public string DNAEFOCELHM
	{
		get
		{
			return OMJMELHGAHI;
		}
		set
		{
			OMJMELHGAHI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GMHIHBJGLIA
	{
		get
		{
			return DGDENMLOBPA;
		}
		set
		{
			DGDENMLOBPA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JDBGLPHPMIH
	{
		get
		{
			return LICKDFMLOJN;
		}
		set
		{
			LICKDFMLOJN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KFGJDAGPFOD
	{
		get
		{
			return DAMILPKMNCJ;
		}
		set
		{
			DAMILPKMNCJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CAKLLLKJCFK
	{
		get
		{
			return JOJCPPBLJOE;
		}
		set
		{
			JOJCPPBLJOE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FDDIILMBKNK
	{
		get
		{
			return JOADFHKILIN;
		}
		set
		{
			JOADFHKILIN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PCBHNBCPOOI
	{
		get
		{
			return OKPBEIIGLFE;
		}
		set
		{
			OKPBEIIGLFE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LDJNKBJFNAL
	{
		get
		{
			return BNMKJBBAHMA;
		}
		set
		{
			BNMKJBBAHMA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public double MOBEPOELCOA
	{
		get
		{
			return EKCEHOJMENE;
		}
		set
		{
			EKCEHOJMENE = value;
		}
	}

	[DebuggerNonUserCode]
	public double KCEICLLGOGI
	{
		get
		{
			return GIIHOLAFENO;
		}
		set
		{
			GIIHOLAFENO = value;
		}
	}

	[DebuggerNonUserCode]
	public double BGDCMEEKEGJ
	{
		get
		{
			return MIAKKEIENJB;
		}
		set
		{
			MIAKKEIENJB = value;
		}
	}

	[DebuggerNonUserCode]
	public double PKIDDGMGFAI
	{
		get
		{
			return FIOBBMKOOMH;
		}
		set
		{
			FIOBBMKOOMH = value;
		}
	}

	[DebuggerNonUserCode]
	public double NOMACOBMNKF
	{
		get
		{
			return LFMHINJGHME;
		}
		set
		{
			LFMHINJGHME = value;
		}
	}

	[DebuggerNonUserCode]
	public double OMGOHONEPPF
	{
		get
		{
			return MKENCJDHFMH;
		}
		set
		{
			MKENCJDHFMH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KCOEKJMDKMA
	{
		get
		{
			return OBKHCDPHFGM;
		}
		set
		{
			OBKHCDPHFGM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GLLPJMKNKLH
	{
		get
		{
			return PKOLJIPDJFC;
		}
		set
		{
			PKOLJIPDJFC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LIOGFPEONKF
	{
		get
		{
			return CJPICPFCAOA;
		}
		set
		{
			CJPICPFCAOA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KCCCKOHADHB
	{
		get
		{
			return GAGGJNFGMOH;
		}
		set
		{
			GAGGJNFGMOH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FJABCFJKGNE
	{
		get
		{
			return NNKOJJKBBHB;
		}
		set
		{
			NNKOJJKBBHB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AJKLGAHIGCP
	{
		get
		{
			return BKLMPEHDFHG;
		}
		set
		{
			BKLMPEHDFHG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HEGIACEEOHF
	{
		get
		{
			return EDEBHNKEMFJ;
		}
		set
		{
			EDEBHNKEMFJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PJKKFFODGED => GHPNBEFNDFL;

	[DebuggerNonUserCode]
	public RepeatedField<uint> AHEKOOHFABB => LDBFJJFCGBF;

	[DebuggerNonUserCode]
	public uint NIKNOIOPIFK
	{
		get
		{
			return AIDLLFENHFK;
		}
		set
		{
			AIDLLFENHFK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EMCDFHCDGKH
	{
		get
		{
			return FKBKEOGDFOC;
		}
		set
		{
			FKBKEOGDFOC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IMEKEGBDAAB
	{
		get
		{
			return IJBECBIBFNI;
		}
		set
		{
			IJBECBIBFNI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HJKMNMGHKDK
	{
		get
		{
			return CKNPANEKLPH;
		}
		set
		{
			CKNPANEKLPH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GEBOBILMKBG
	{
		get
		{
			return HPDGIJNGNKJ;
		}
		set
		{
			HPDGIJNGNKJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GBDFMEJJGOH
	{
		get
		{
			return JEJDPGJCFFK;
		}
		set
		{
			JEJDPGJCFFK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BALGMNFLBOH
	{
		get
		{
			return DGCGKNBOJHA;
		}
		set
		{
			DGCGKNBOJHA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FGCFHIGBDOK
	{
		get
		{
			return NDNBOAFPGEH;
		}
		set
		{
			NDNBOAFPGEH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FLLFKPGGHEO
	{
		get
		{
			return NLPFEFOMDOA;
		}
		set
		{
			NLPFEFOMDOA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MFJBMHIOGII
	{
		get
		{
			return IBEGGMNLDOE;
		}
		set
		{
			IBEGGMNLDOE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NNLPNPKDLBD
	{
		get
		{
			return CLLJGKMBJKE;
		}
		set
		{
			CLLJGKMBJKE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MHDAMDFEDPO
	{
		get
		{
			return NDNMIPOLBPL;
		}
		set
		{
			NDNMIPOLBPL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GOBEKBEILEH
	{
		get
		{
			return EMJHKBEPLAJ;
		}
		set
		{
			EMJHKBEPLAJ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> OKPPEGOGLJL => DHFBELGOIKC;

	[DebuggerNonUserCode]
	public uint FCKJCLGCACI
	{
		get
		{
			return AJJIGLMOHIF;
		}
		set
		{
			AJJIGLMOHIF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BPDLLPOMHGG
	{
		get
		{
			return OIEBHNJJADG;
		}
		set
		{
			OIEBHNJJADG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KOJBHBDPJLN
	{
		get
		{
			return GEAEMMFBBBO;
		}
		set
		{
			GEAEMMFBBBO = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NFIPGHLEMOB => MDBILHFAGNA;

	[DebuggerNonUserCode]
	public MapField<uint, uint> LPGICPJPCCH => FPEDMCKDNCL;

	[DebuggerNonUserCode]
	public MapField<uint, uint> GGCBKIDHCLG => HNNIMJOKAGJ;

	[DebuggerNonUserCode]
	public string FJNKILPOBDN
	{
		get
		{
			return MIOJKBNGHIF;
		}
		set
		{
			MIOJKBNGHIF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LIKPHDEJDGB
	{
		get
		{
			return JDFJMOOAGBI;
		}
		set
		{
			JDFJMOOAGBI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ILEDOILDOAD => MMCKOECAONL;

	[DebuggerNonUserCode]
	public RepeatedField<int> KOAJBFLKCMM => KBBKDCBFNGC;

	[DebuggerNonUserCode]
	public RepeatedField<int> ADMPMKDALAH => CIJPEMEIJJK;

	[DebuggerNonUserCode]
	public RepeatedField<int> BGGJCCFANNM => GGCGFIBONIN;

	[DebuggerNonUserCode]
	public RepeatedField<int> DMCPKJFAADP => CPOMKCCBAII;

	[DebuggerNonUserCode]
	public RepeatedField<int> PNHJOJOKILC => DNCFECFPBKL;

	public override long GetID()
	{
		return 0L;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OOLODIOKKKN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOLODIOKKKN);
		}
		if (KHFMNGKDEIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KHFMNGKDEIO);
		}
		if (DIGALHBKFJL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DIGALHBKFJL);
		}
		if (DPMNJOGIKML != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DPMNJOGIKML);
		}
		if (PPGCONIJAEO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPGCONIJAEO);
		}
		if (IDLOBLLEKMK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDLOBLLEKMK);
		}
		if (JNDLIIPJKBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JNDLIIPJKBC);
		}
		if (BBAJHIEAAEC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BBAJHIEAAEC);
		}
		if (EIADKDGNAOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EIADKDGNAOC);
		}
		if (IOIGEHNLPNG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IOIGEHNLPNG);
		}
		if (DMKDBNOALCD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMKDBNOALCD);
		}
		if (EKCJADHOEGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EKCJADHOEGE);
		}
		if (APNADJALNAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(APNADJALNAN);
		}
		if (KDICDHJJPDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KDICDHJJPDM);
		}
		if (PAPCKDEIOKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PAPCKDEIOKG);
		}
		if (GPAANLLJFOG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GPAANLLJFOG);
		}
		if (AEAFJOCEFHL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(AEAFJOCEFHL);
		}
		if (BAGHCEAGHFJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BAGHCEAGHFJ);
		}
		if (NNAALEMMDIF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NNAALEMMDIF);
		}
		if (GLPNEBEABKC != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GLPNEBEABKC);
		}
		if (HNEBLIGLOGH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HNEBLIGLOGH);
		}
		if (GHGOADKJMFJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GHGOADKJMFJ);
		}
		if (HLAEEEEFJKL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HLAEEEEFJKL);
		}
		if (DNAEFOCELHM.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DNAEFOCELHM);
		}
		if (GMHIHBJGLIA.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(GMHIHBJGLIA);
		}
		if (JDBGLPHPMIH.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(JDBGLPHPMIH);
		}
		if (KFGJDAGPFOD.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(KFGJDAGPFOD);
		}
		if (CAKLLLKJCFK.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(CAKLLLKJCFK);
		}
		if (FDDIILMBKNK.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(FDDIILMBKNK);
		}
		if (PCBHNBCPOOI.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PCBHNBCPOOI);
		}
		if (LDJNKBJFNAL.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(LDJNKBJFNAL);
		}
		if (MOBEPOELCOA != 0.0)
		{
			num += 10;
		}
		if (KCEICLLGOGI != 0.0)
		{
			num += 10;
		}
		if (BGDCMEEKEGJ != 0.0)
		{
			num += 10;
		}
		if (PKIDDGMGFAI != 0.0)
		{
			num += 10;
		}
		if (NOMACOBMNKF != 0.0)
		{
			num += 10;
		}
		if (OMGOHONEPPF != 0.0)
		{
			num += 10;
		}
		if (KCOEKJMDKMA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KCOEKJMDKMA);
		}
		if (GLLPJMKNKLH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GLLPJMKNKLH);
		}
		if (LIOGFPEONKF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LIOGFPEONKF);
		}
		if (KCCCKOHADHB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KCCCKOHADHB);
		}
		if (FJABCFJKGNE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FJABCFJKGNE);
		}
		if (AJKLGAHIGCP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(AJKLGAHIGCP);
		}
		if (HEGIACEEOHF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HEGIACEEOHF);
		}
		num += GHPNBEFNDFL.CalculateSize(CAOLJMHKFEB);
		num += LDBFJJFCGBF.CalculateSize(CFEPMKIOFOM);
		if (NIKNOIOPIFK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NIKNOIOPIFK);
		}
		if (EMCDFHCDGKH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(EMCDFHCDGKH);
		}
		if (IMEKEGBDAAB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IMEKEGBDAAB);
		}
		if (HJKMNMGHKDK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HJKMNMGHKDK);
		}
		if (GEBOBILMKBG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GEBOBILMKBG);
		}
		if (GBDFMEJJGOH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GBDFMEJJGOH);
		}
		if (BALGMNFLBOH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BALGMNFLBOH);
		}
		if (FGCFHIGBDOK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FGCFHIGBDOK);
		}
		if (FLLFKPGGHEO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FLLFKPGGHEO);
		}
		if (MFJBMHIOGII != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MFJBMHIOGII);
		}
		if (NNLPNPKDLBD != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NNLPNPKDLBD);
		}
		if (MHDAMDFEDPO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MHDAMDFEDPO);
		}
		if (GOBEKBEILEH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GOBEKBEILEH);
		}
		num += DHFBELGOIKC.CalculateSize(KJFPNKIELGN);
		if (FCKJCLGCACI != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FCKJCLGCACI);
		}
		if (BPDLLPOMHGG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BPDLLPOMHGG);
		}
		if (KOJBHBDPJLN != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KOJBHBDPJLN);
		}
		num += MDBILHFAGNA.CalculateSize(MAEKNEGCOFN);
		num += FPEDMCKDNCL.CalculateSize(JMPNHOCKAPB);
		num += HNNIMJOKAGJ.CalculateSize(MGHKKDNAIBK);
		if (FJNKILPOBDN.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(FJNKILPOBDN);
		}
		if (LIKPHDEJDGB.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(LIKPHDEJDGB);
		}
		num += MMCKOECAONL.CalculateSize(KNPOMCBKIGI);
		num += KBBKDCBFNGC.CalculateSize(HDEIDLONLDP);
		num += CIJPEMEIJJK.CalculateSize(DEAAHPODPGM);
		num += GGCGFIBONIN.CalculateSize(POONNNBBADG);
		num += CPOMKCCBAII.CalculateSize(NEGBKJJKOBI);
		return num + DNCFECFPBKL.CalculateSize(FAHPNICEANP);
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
				OOLODIOKKKN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KHFMNGKDEIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DIGALHBKFJL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				DPMNJOGIKML = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				PPGCONIJAEO = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				IDLOBLLEKMK = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JNDLIIPJKBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				BBAJHIEAAEC = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				EIADKDGNAOC = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				IOIGEHNLPNG = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				DMKDBNOALCD = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				EKCJADHOEGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				APNADJALNAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				KDICDHJJPDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				PAPCKDEIOKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				GPAANLLJFOG = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				AEAFJOCEFHL = NJLELAOLJLP.ReadUInt32();
				break;
			case 144u:
				BAGHCEAGHFJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 152u:
				NNAALEMMDIF = NJLELAOLJLP.ReadUInt32();
				break;
			case 160u:
				GLPNEBEABKC = NJLELAOLJLP.ReadUInt32();
				break;
			case 168u:
				HNEBLIGLOGH = NJLELAOLJLP.ReadUInt32();
				break;
			case 176u:
				GHGOADKJMFJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 184u:
				HLAEEEEFJKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 194u:
				DNAEFOCELHM = NJLELAOLJLP.ReadString();
				break;
			case 202u:
				GMHIHBJGLIA = NJLELAOLJLP.ReadString();
				break;
			case 210u:
				JDBGLPHPMIH = NJLELAOLJLP.ReadString();
				break;
			case 218u:
				KFGJDAGPFOD = NJLELAOLJLP.ReadString();
				break;
			case 226u:
				CAKLLLKJCFK = NJLELAOLJLP.ReadString();
				break;
			case 234u:
				FDDIILMBKNK = NJLELAOLJLP.ReadString();
				break;
			case 242u:
				PCBHNBCPOOI = NJLELAOLJLP.ReadString();
				break;
			case 250u:
				LDJNKBJFNAL = NJLELAOLJLP.ReadString();
				break;
			case 257u:
				MOBEPOELCOA = NJLELAOLJLP.ReadDouble();
				break;
			case 265u:
				KCEICLLGOGI = NJLELAOLJLP.ReadDouble();
				break;
			case 273u:
				BGDCMEEKEGJ = NJLELAOLJLP.ReadDouble();
				break;
			case 281u:
				PKIDDGMGFAI = NJLELAOLJLP.ReadDouble();
				break;
			case 289u:
				NOMACOBMNKF = NJLELAOLJLP.ReadDouble();
				break;
			case 297u:
				OMGOHONEPPF = NJLELAOLJLP.ReadDouble();
				break;
			case 304u:
				KCOEKJMDKMA = NJLELAOLJLP.ReadUInt32();
				break;
			case 312u:
				GLLPJMKNKLH = NJLELAOLJLP.ReadUInt32();
				break;
			case 320u:
				LIOGFPEONKF = NJLELAOLJLP.ReadUInt32();
				break;
			case 328u:
				KCCCKOHADHB = NJLELAOLJLP.ReadUInt32();
				break;
			case 336u:
				FJABCFJKGNE = NJLELAOLJLP.ReadUInt32();
				break;
			case 344u:
				AJKLGAHIGCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 352u:
				HEGIACEEOHF = NJLELAOLJLP.ReadUInt32();
				break;
			case 360u:
			case 362u:
				GHPNBEFNDFL.AddEntriesFrom(NJLELAOLJLP, CAOLJMHKFEB);
				break;
			case 368u:
			case 370u:
				LDBFJJFCGBF.AddEntriesFrom(NJLELAOLJLP, CFEPMKIOFOM);
				break;
			case 376u:
				NIKNOIOPIFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 384u:
				EMCDFHCDGKH = NJLELAOLJLP.ReadUInt32();
				break;
			case 392u:
				IMEKEGBDAAB = NJLELAOLJLP.ReadUInt32();
				break;
			case 400u:
				HJKMNMGHKDK = NJLELAOLJLP.ReadUInt32();
				break;
			case 408u:
				GEBOBILMKBG = NJLELAOLJLP.ReadUInt32();
				break;
			case 416u:
				GBDFMEJJGOH = NJLELAOLJLP.ReadUInt32();
				break;
			case 424u:
				BALGMNFLBOH = NJLELAOLJLP.ReadUInt32();
				break;
			case 432u:
				FGCFHIGBDOK = NJLELAOLJLP.ReadUInt32();
				break;
			case 440u:
				FLLFKPGGHEO = NJLELAOLJLP.ReadUInt32();
				break;
			case 448u:
				MFJBMHIOGII = NJLELAOLJLP.ReadUInt32();
				break;
			case 456u:
				NNLPNPKDLBD = NJLELAOLJLP.ReadUInt32();
				break;
			case 464u:
				MHDAMDFEDPO = NJLELAOLJLP.ReadUInt32();
				break;
			case 472u:
				GOBEKBEILEH = NJLELAOLJLP.ReadUInt32();
				break;
			case 482u:
				DHFBELGOIKC.AddEntriesFrom(NJLELAOLJLP, KJFPNKIELGN);
				break;
			case 488u:
				FCKJCLGCACI = NJLELAOLJLP.ReadUInt32();
				break;
			case 496u:
				BPDLLPOMHGG = NJLELAOLJLP.ReadUInt32();
				break;
			case 504u:
				KOJBHBDPJLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 514u:
				MDBILHFAGNA.AddEntriesFrom(NJLELAOLJLP, MAEKNEGCOFN);
				break;
			case 522u:
				FPEDMCKDNCL.AddEntriesFrom(NJLELAOLJLP, JMPNHOCKAPB);
				break;
			case 530u:
				HNNIMJOKAGJ.AddEntriesFrom(NJLELAOLJLP, MGHKKDNAIBK);
				break;
			case 538u:
				FJNKILPOBDN = NJLELAOLJLP.ReadString();
				break;
			case 546u:
				LIKPHDEJDGB = NJLELAOLJLP.ReadString();
				break;
			case 552u:
			case 554u:
				MMCKOECAONL.AddEntriesFrom(NJLELAOLJLP, KNPOMCBKIGI);
				break;
			case 560u:
			case 562u:
				KBBKDCBFNGC.AddEntriesFrom(NJLELAOLJLP, HDEIDLONLDP);
				break;
			case 568u:
			case 570u:
				CIJPEMEIJJK.AddEntriesFrom(NJLELAOLJLP, DEAAHPODPGM);
				break;
			case 576u:
			case 578u:
				GGCGFIBONIN.AddEntriesFrom(NJLELAOLJLP, POONNNBBADG);
				break;
			case 584u:
			case 586u:
				CPOMKCCBAII.AddEntriesFrom(NJLELAOLJLP, NEGBKJJKOBI);
				break;
			case 592u:
			case 594u:
				DNCFECFPBKL.AddEntriesFrom(NJLELAOLJLP, FAHPNICEANP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FLLFFAFPEJL);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FLLFFAFPEJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OOLODIOKKKN != 0)
			{
				OOLODIOKKKN = FAGMGGJEEDO.OOLODIOKKKN;
			}
			if (FAGMGGJEEDO.KHFMNGKDEIO != 0)
			{
				KHFMNGKDEIO = FAGMGGJEEDO.KHFMNGKDEIO;
			}
			if (FAGMGGJEEDO.DIGALHBKFJL != 0)
			{
				DIGALHBKFJL = FAGMGGJEEDO.DIGALHBKFJL;
			}
			if (FAGMGGJEEDO.DPMNJOGIKML != 0)
			{
				DPMNJOGIKML = FAGMGGJEEDO.DPMNJOGIKML;
			}
			if (FAGMGGJEEDO.PPGCONIJAEO != 0)
			{
				PPGCONIJAEO = FAGMGGJEEDO.PPGCONIJAEO;
			}
			if (FAGMGGJEEDO.IDLOBLLEKMK != 0)
			{
				IDLOBLLEKMK = FAGMGGJEEDO.IDLOBLLEKMK;
			}
			if (FAGMGGJEEDO.JNDLIIPJKBC != 0)
			{
				JNDLIIPJKBC = FAGMGGJEEDO.JNDLIIPJKBC;
			}
			if (FAGMGGJEEDO.BBAJHIEAAEC != 0)
			{
				BBAJHIEAAEC = FAGMGGJEEDO.BBAJHIEAAEC;
			}
			if (FAGMGGJEEDO.EIADKDGNAOC != 0)
			{
				EIADKDGNAOC = FAGMGGJEEDO.EIADKDGNAOC;
			}
			if (FAGMGGJEEDO.IOIGEHNLPNG != 0)
			{
				IOIGEHNLPNG = FAGMGGJEEDO.IOIGEHNLPNG;
			}
			if (FAGMGGJEEDO.DMKDBNOALCD != 0)
			{
				DMKDBNOALCD = FAGMGGJEEDO.DMKDBNOALCD;
			}
			if (FAGMGGJEEDO.EKCJADHOEGE != 0)
			{
				EKCJADHOEGE = FAGMGGJEEDO.EKCJADHOEGE;
			}
			if (FAGMGGJEEDO.APNADJALNAN != 0)
			{
				APNADJALNAN = FAGMGGJEEDO.APNADJALNAN;
			}
			if (FAGMGGJEEDO.KDICDHJJPDM != 0)
			{
				KDICDHJJPDM = FAGMGGJEEDO.KDICDHJJPDM;
			}
			if (FAGMGGJEEDO.PAPCKDEIOKG != 0)
			{
				PAPCKDEIOKG = FAGMGGJEEDO.PAPCKDEIOKG;
			}
			if (FAGMGGJEEDO.GPAANLLJFOG != 0)
			{
				GPAANLLJFOG = FAGMGGJEEDO.GPAANLLJFOG;
			}
			if (FAGMGGJEEDO.AEAFJOCEFHL != 0)
			{
				AEAFJOCEFHL = FAGMGGJEEDO.AEAFJOCEFHL;
			}
			if (FAGMGGJEEDO.BAGHCEAGHFJ != 0)
			{
				BAGHCEAGHFJ = FAGMGGJEEDO.BAGHCEAGHFJ;
			}
			if (FAGMGGJEEDO.NNAALEMMDIF != 0)
			{
				NNAALEMMDIF = FAGMGGJEEDO.NNAALEMMDIF;
			}
			if (FAGMGGJEEDO.GLPNEBEABKC != 0)
			{
				GLPNEBEABKC = FAGMGGJEEDO.GLPNEBEABKC;
			}
			if (FAGMGGJEEDO.HNEBLIGLOGH != 0)
			{
				HNEBLIGLOGH = FAGMGGJEEDO.HNEBLIGLOGH;
			}
			if (FAGMGGJEEDO.GHGOADKJMFJ != 0)
			{
				GHGOADKJMFJ = FAGMGGJEEDO.GHGOADKJMFJ;
			}
			if (FAGMGGJEEDO.HLAEEEEFJKL != 0)
			{
				HLAEEEEFJKL = FAGMGGJEEDO.HLAEEEEFJKL;
			}
			if (FAGMGGJEEDO.DNAEFOCELHM.Length != 0)
			{
				DNAEFOCELHM = FAGMGGJEEDO.DNAEFOCELHM;
			}
			if (FAGMGGJEEDO.GMHIHBJGLIA.Length != 0)
			{
				GMHIHBJGLIA = FAGMGGJEEDO.GMHIHBJGLIA;
			}
			if (FAGMGGJEEDO.JDBGLPHPMIH.Length != 0)
			{
				JDBGLPHPMIH = FAGMGGJEEDO.JDBGLPHPMIH;
			}
			if (FAGMGGJEEDO.KFGJDAGPFOD.Length != 0)
			{
				KFGJDAGPFOD = FAGMGGJEEDO.KFGJDAGPFOD;
			}
			if (FAGMGGJEEDO.CAKLLLKJCFK.Length != 0)
			{
				CAKLLLKJCFK = FAGMGGJEEDO.CAKLLLKJCFK;
			}
			if (FAGMGGJEEDO.FDDIILMBKNK.Length != 0)
			{
				FDDIILMBKNK = FAGMGGJEEDO.FDDIILMBKNK;
			}
			if (FAGMGGJEEDO.PCBHNBCPOOI.Length != 0)
			{
				PCBHNBCPOOI = FAGMGGJEEDO.PCBHNBCPOOI;
			}
			if (FAGMGGJEEDO.LDJNKBJFNAL.Length != 0)
			{
				LDJNKBJFNAL = FAGMGGJEEDO.LDJNKBJFNAL;
			}
			if (FAGMGGJEEDO.MOBEPOELCOA != 0.0)
			{
				MOBEPOELCOA = FAGMGGJEEDO.MOBEPOELCOA;
			}
			if (FAGMGGJEEDO.KCEICLLGOGI != 0.0)
			{
				KCEICLLGOGI = FAGMGGJEEDO.KCEICLLGOGI;
			}
			if (FAGMGGJEEDO.BGDCMEEKEGJ != 0.0)
			{
				BGDCMEEKEGJ = FAGMGGJEEDO.BGDCMEEKEGJ;
			}
			if (FAGMGGJEEDO.PKIDDGMGFAI != 0.0)
			{
				PKIDDGMGFAI = FAGMGGJEEDO.PKIDDGMGFAI;
			}
			if (FAGMGGJEEDO.NOMACOBMNKF != 0.0)
			{
				NOMACOBMNKF = FAGMGGJEEDO.NOMACOBMNKF;
			}
			if (FAGMGGJEEDO.OMGOHONEPPF != 0.0)
			{
				OMGOHONEPPF = FAGMGGJEEDO.OMGOHONEPPF;
			}
			if (FAGMGGJEEDO.KCOEKJMDKMA != 0)
			{
				KCOEKJMDKMA = FAGMGGJEEDO.KCOEKJMDKMA;
			}
			if (FAGMGGJEEDO.GLLPJMKNKLH != 0)
			{
				GLLPJMKNKLH = FAGMGGJEEDO.GLLPJMKNKLH;
			}
			if (FAGMGGJEEDO.LIOGFPEONKF != 0)
			{
				LIOGFPEONKF = FAGMGGJEEDO.LIOGFPEONKF;
			}
			if (FAGMGGJEEDO.KCCCKOHADHB != 0)
			{
				KCCCKOHADHB = FAGMGGJEEDO.KCCCKOHADHB;
			}
			if (FAGMGGJEEDO.FJABCFJKGNE != 0)
			{
				FJABCFJKGNE = FAGMGGJEEDO.FJABCFJKGNE;
			}
			if (FAGMGGJEEDO.AJKLGAHIGCP != 0)
			{
				AJKLGAHIGCP = FAGMGGJEEDO.AJKLGAHIGCP;
			}
			if (FAGMGGJEEDO.HEGIACEEOHF != 0)
			{
				HEGIACEEOHF = FAGMGGJEEDO.HEGIACEEOHF;
			}
			GHPNBEFNDFL.Add(FAGMGGJEEDO.GHPNBEFNDFL);
			LDBFJJFCGBF.Add(FAGMGGJEEDO.LDBFJJFCGBF);
			if (FAGMGGJEEDO.NIKNOIOPIFK != 0)
			{
				NIKNOIOPIFK = FAGMGGJEEDO.NIKNOIOPIFK;
			}
			if (FAGMGGJEEDO.EMCDFHCDGKH != 0)
			{
				EMCDFHCDGKH = FAGMGGJEEDO.EMCDFHCDGKH;
			}
			if (FAGMGGJEEDO.IMEKEGBDAAB != 0)
			{
				IMEKEGBDAAB = FAGMGGJEEDO.IMEKEGBDAAB;
			}
			if (FAGMGGJEEDO.HJKMNMGHKDK != 0)
			{
				HJKMNMGHKDK = FAGMGGJEEDO.HJKMNMGHKDK;
			}
			if (FAGMGGJEEDO.GEBOBILMKBG != 0)
			{
				GEBOBILMKBG = FAGMGGJEEDO.GEBOBILMKBG;
			}
			if (FAGMGGJEEDO.GBDFMEJJGOH != 0)
			{
				GBDFMEJJGOH = FAGMGGJEEDO.GBDFMEJJGOH;
			}
			if (FAGMGGJEEDO.BALGMNFLBOH != 0)
			{
				BALGMNFLBOH = FAGMGGJEEDO.BALGMNFLBOH;
			}
			if (FAGMGGJEEDO.FGCFHIGBDOK != 0)
			{
				FGCFHIGBDOK = FAGMGGJEEDO.FGCFHIGBDOK;
			}
			if (FAGMGGJEEDO.FLLFKPGGHEO != 0)
			{
				FLLFKPGGHEO = FAGMGGJEEDO.FLLFKPGGHEO;
			}
			if (FAGMGGJEEDO.MFJBMHIOGII != 0)
			{
				MFJBMHIOGII = FAGMGGJEEDO.MFJBMHIOGII;
			}
			if (FAGMGGJEEDO.NNLPNPKDLBD != 0)
			{
				NNLPNPKDLBD = FAGMGGJEEDO.NNLPNPKDLBD;
			}
			if (FAGMGGJEEDO.MHDAMDFEDPO != 0)
			{
				MHDAMDFEDPO = FAGMGGJEEDO.MHDAMDFEDPO;
			}
			if (FAGMGGJEEDO.GOBEKBEILEH != 0)
			{
				GOBEKBEILEH = FAGMGGJEEDO.GOBEKBEILEH;
			}
			DHFBELGOIKC.Add(FAGMGGJEEDO.DHFBELGOIKC);
			if (FAGMGGJEEDO.FCKJCLGCACI != 0)
			{
				FCKJCLGCACI = FAGMGGJEEDO.FCKJCLGCACI;
			}
			if (FAGMGGJEEDO.BPDLLPOMHGG != 0)
			{
				BPDLLPOMHGG = FAGMGGJEEDO.BPDLLPOMHGG;
			}
			if (FAGMGGJEEDO.KOJBHBDPJLN != 0)
			{
				KOJBHBDPJLN = FAGMGGJEEDO.KOJBHBDPJLN;
			}
			MDBILHFAGNA.Add(FAGMGGJEEDO.MDBILHFAGNA);
			FPEDMCKDNCL.Add(FAGMGGJEEDO.FPEDMCKDNCL);
			HNNIMJOKAGJ.Add(FAGMGGJEEDO.HNNIMJOKAGJ);
			if (FAGMGGJEEDO.FJNKILPOBDN.Length != 0)
			{
				FJNKILPOBDN = FAGMGGJEEDO.FJNKILPOBDN;
			}
			if (FAGMGGJEEDO.LIKPHDEJDGB.Length != 0)
			{
				LIKPHDEJDGB = FAGMGGJEEDO.LIKPHDEJDGB;
			}
			MMCKOECAONL.Add(FAGMGGJEEDO.MMCKOECAONL);
			KBBKDCBFNGC.Add(FAGMGGJEEDO.KBBKDCBFNGC);
			CIJPEMEIJJK.Add(FAGMGGJEEDO.CIJPEMEIJJK);
			GGCGFIBONIN.Add(FAGMGGJEEDO.GGCGFIBONIN);
			CPOMKCCBAII.Add(FAGMGGJEEDO.CPOMKCCBAII);
			DNCFECFPBKL.Add(FAGMGGJEEDO.DNCFECFPBKL);
		}
	}

	[DebuggerNonUserCode]
	public FLLFFAFPEJL Clone()
	{
		return new FLLFFAFPEJL(this);
	}

	[DebuggerNonUserCode]
	public FLLFFAFPEJL()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OOLODIOKKKN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OOLODIOKKKN);
		}
		if (KHFMNGKDEIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KHFMNGKDEIO);
		}
		if (DIGALHBKFJL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DIGALHBKFJL);
		}
		if (DPMNJOGIKML != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DPMNJOGIKML);
		}
		if (PPGCONIJAEO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PPGCONIJAEO);
		}
		if (IDLOBLLEKMK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IDLOBLLEKMK);
		}
		if (JNDLIIPJKBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JNDLIIPJKBC);
		}
		if (BBAJHIEAAEC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(BBAJHIEAAEC);
		}
		if (EIADKDGNAOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(EIADKDGNAOC);
		}
		if (IOIGEHNLPNG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(IOIGEHNLPNG);
		}
		if (DMKDBNOALCD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(DMKDBNOALCD);
		}
		if (EKCJADHOEGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(EKCJADHOEGE);
		}
		if (APNADJALNAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(APNADJALNAN);
		}
		if (KDICDHJJPDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(KDICDHJJPDM);
		}
		if (PAPCKDEIOKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(PAPCKDEIOKG);
		}
		if (GPAANLLJFOG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(GPAANLLJFOG);
		}
		if (AEAFJOCEFHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(AEAFJOCEFHL);
		}
		if (BAGHCEAGHFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(BAGHCEAGHFJ);
		}
		if (NNAALEMMDIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(NNAALEMMDIF);
		}
		if (GLPNEBEABKC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(GLPNEBEABKC);
		}
		if (HNEBLIGLOGH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt32(HNEBLIGLOGH);
		}
		if (GHGOADKJMFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteUInt32(GHGOADKJMFJ);
		}
		if (HLAEEEEFJKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteUInt32(HLAEEEEFJKL);
		}
		if (DNAEFOCELHM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(194, 1);
			PIDKCNDGKEF.WriteString(DNAEFOCELHM);
		}
		if (GMHIHBJGLIA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(202, 1);
			PIDKCNDGKEF.WriteString(GMHIHBJGLIA);
		}
		if (JDBGLPHPMIH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(210, 1);
			PIDKCNDGKEF.WriteString(JDBGLPHPMIH);
		}
		if (KFGJDAGPFOD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(218, 1);
			PIDKCNDGKEF.WriteString(KFGJDAGPFOD);
		}
		if (CAKLLLKJCFK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(226, 1);
			PIDKCNDGKEF.WriteString(CAKLLLKJCFK);
		}
		if (FDDIILMBKNK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(234, 1);
			PIDKCNDGKEF.WriteString(FDDIILMBKNK);
		}
		if (PCBHNBCPOOI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(242, 1);
			PIDKCNDGKEF.WriteString(PCBHNBCPOOI);
		}
		if (LDJNKBJFNAL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(250, 1);
			PIDKCNDGKEF.WriteString(LDJNKBJFNAL);
		}
		if (MOBEPOELCOA != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(129, 2);
			PIDKCNDGKEF.WriteDouble(MOBEPOELCOA);
		}
		if (KCEICLLGOGI != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(137, 2);
			PIDKCNDGKEF.WriteDouble(KCEICLLGOGI);
		}
		if (BGDCMEEKEGJ != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(145, 2);
			PIDKCNDGKEF.WriteDouble(BGDCMEEKEGJ);
		}
		if (PKIDDGMGFAI != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(153, 2);
			PIDKCNDGKEF.WriteDouble(PKIDDGMGFAI);
		}
		if (NOMACOBMNKF != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(161, 2);
			PIDKCNDGKEF.WriteDouble(NOMACOBMNKF);
		}
		if (OMGOHONEPPF != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(169, 2);
			PIDKCNDGKEF.WriteDouble(OMGOHONEPPF);
		}
		if (KCOEKJMDKMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 2);
			PIDKCNDGKEF.WriteUInt32(KCOEKJMDKMA);
		}
		if (GLLPJMKNKLH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 2);
			PIDKCNDGKEF.WriteUInt32(GLLPJMKNKLH);
		}
		if (LIOGFPEONKF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 2);
			PIDKCNDGKEF.WriteUInt32(LIOGFPEONKF);
		}
		if (KCCCKOHADHB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(200, 2);
			PIDKCNDGKEF.WriteUInt32(KCCCKOHADHB);
		}
		if (FJABCFJKGNE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(208, 2);
			PIDKCNDGKEF.WriteUInt32(FJABCFJKGNE);
		}
		if (AJKLGAHIGCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(216, 2);
			PIDKCNDGKEF.WriteUInt32(AJKLGAHIGCP);
		}
		if (HEGIACEEOHF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(224, 2);
			PIDKCNDGKEF.WriteUInt32(HEGIACEEOHF);
		}
		GHPNBEFNDFL.WriteTo(PIDKCNDGKEF, CAOLJMHKFEB);
		LDBFJJFCGBF.WriteTo(PIDKCNDGKEF, CFEPMKIOFOM);
		if (NIKNOIOPIFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(248, 2);
			PIDKCNDGKEF.WriteUInt32(NIKNOIOPIFK);
		}
		if (EMCDFHCDGKH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 3);
			PIDKCNDGKEF.WriteUInt32(EMCDFHCDGKH);
		}
		if (IMEKEGBDAAB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 3);
			PIDKCNDGKEF.WriteUInt32(IMEKEGBDAAB);
		}
		if (HJKMNMGHKDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 3);
			PIDKCNDGKEF.WriteUInt32(HJKMNMGHKDK);
		}
		if (GEBOBILMKBG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 3);
			PIDKCNDGKEF.WriteUInt32(GEBOBILMKBG);
		}
		if (GBDFMEJJGOH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 3);
			PIDKCNDGKEF.WriteUInt32(GBDFMEJJGOH);
		}
		if (BALGMNFLBOH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 3);
			PIDKCNDGKEF.WriteUInt32(BALGMNFLBOH);
		}
		if (FGCFHIGBDOK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 3);
			PIDKCNDGKEF.WriteUInt32(FGCFHIGBDOK);
		}
		if (FLLFKPGGHEO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 3);
			PIDKCNDGKEF.WriteUInt32(FLLFKPGGHEO);
		}
		if (MFJBMHIOGII != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 3);
			PIDKCNDGKEF.WriteUInt32(MFJBMHIOGII);
		}
		if (NNLPNPKDLBD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(200, 3);
			PIDKCNDGKEF.WriteUInt32(NNLPNPKDLBD);
		}
		if (MHDAMDFEDPO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(208, 3);
			PIDKCNDGKEF.WriteUInt32(MHDAMDFEDPO);
		}
		if (GOBEKBEILEH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(216, 3);
			PIDKCNDGKEF.WriteUInt32(GOBEKBEILEH);
		}
		DHFBELGOIKC.WriteTo(PIDKCNDGKEF, KJFPNKIELGN);
		if (FCKJCLGCACI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(232, 3);
			PIDKCNDGKEF.WriteUInt32(FCKJCLGCACI);
		}
		if (BPDLLPOMHGG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(240, 3);
			PIDKCNDGKEF.WriteUInt32(BPDLLPOMHGG);
		}
		if (KOJBHBDPJLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(248, 3);
			PIDKCNDGKEF.WriteUInt32(KOJBHBDPJLN);
		}
		MDBILHFAGNA.WriteTo(PIDKCNDGKEF, MAEKNEGCOFN);
		FPEDMCKDNCL.WriteTo(PIDKCNDGKEF, JMPNHOCKAPB);
		HNNIMJOKAGJ.WriteTo(PIDKCNDGKEF, MGHKKDNAIBK);
		if (FJNKILPOBDN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(154, 4);
			PIDKCNDGKEF.WriteString(FJNKILPOBDN);
		}
		if (LIKPHDEJDGB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(162, 4);
			PIDKCNDGKEF.WriteString(LIKPHDEJDGB);
		}
		MMCKOECAONL.WriteTo(PIDKCNDGKEF, KNPOMCBKIGI);
		KBBKDCBFNGC.WriteTo(PIDKCNDGKEF, HDEIDLONLDP);
		CIJPEMEIJJK.WriteTo(PIDKCNDGKEF, DEAAHPODPGM);
		GGCGFIBONIN.WriteTo(PIDKCNDGKEF, POONNNBBADG);
		CPOMKCCBAII.WriteTo(PIDKCNDGKEF, NEGBKJJKOBI);
		DNCFECFPBKL.WriteTo(PIDKCNDGKEF, FAHPNICEANP);
	}

	[DebuggerNonUserCode]
	public FLLFFAFPEJL(FLLFFAFPEJL FAGMGGJEEDO)
		: this()
	{
		EFDABMGOCCO = FAGMGGJEEDO.EFDABMGOCCO;
		KEMDCICHNPK = FAGMGGJEEDO.KEMDCICHNPK;
		NFGBDEGBOHP = FAGMGGJEEDO.NFGBDEGBOHP;
		HKMFPIGCKFM = FAGMGGJEEDO.HKMFPIGCKFM;
		KJKCFDCHJGE = FAGMGGJEEDO.KJKCFDCHJGE;
		AFEOBKKJIFO = FAGMGGJEEDO.AFEOBKKJIFO;
		MNEHDENJAAK = FAGMGGJEEDO.MNEHDENJAAK;
		OKHMFONKGHJ = FAGMGGJEEDO.OKHMFONKGHJ;
		KNHDJFPGHBM = FAGMGGJEEDO.KNHDJFPGHBM;
		PLDLINBFLNI = FAGMGGJEEDO.PLDLINBFLNI;
		MABNPHLPFCJ = FAGMGGJEEDO.MABNPHLPFCJ;
		OBDLCELCOGA = FAGMGGJEEDO.OBDLCELCOGA;
		CHFOBGLDKIN = FAGMGGJEEDO.CHFOBGLDKIN;
		NDAAGJLFJCL = FAGMGGJEEDO.NDAAGJLFJCL;
		HBBBJPPKPOH = FAGMGGJEEDO.HBBBJPPKPOH;
		NOHKDENMGNC = FAGMGGJEEDO.NOHKDENMGNC;
		BJEJGMKDAGI = FAGMGGJEEDO.BJEJGMKDAGI;
		NIMHAOAMLPO = FAGMGGJEEDO.NIMHAOAMLPO;
		FJJDMEKDNHG = FAGMGGJEEDO.FJJDMEKDNHG;
		LCAICBKFGMC = FAGMGGJEEDO.LCAICBKFGMC;
		NPKDPIJPDEI = FAGMGGJEEDO.NPKDPIJPDEI;
		KGDEBMOIFMD = FAGMGGJEEDO.KGDEBMOIFMD;
		KGBNDJPOGAB = FAGMGGJEEDO.KGBNDJPOGAB;
		OMJMELHGAHI = FAGMGGJEEDO.OMJMELHGAHI;
		DGDENMLOBPA = FAGMGGJEEDO.DGDENMLOBPA;
		LICKDFMLOJN = FAGMGGJEEDO.LICKDFMLOJN;
		DAMILPKMNCJ = FAGMGGJEEDO.DAMILPKMNCJ;
		JOJCPPBLJOE = FAGMGGJEEDO.JOJCPPBLJOE;
		JOADFHKILIN = FAGMGGJEEDO.JOADFHKILIN;
		OKPBEIIGLFE = FAGMGGJEEDO.OKPBEIIGLFE;
		BNMKJBBAHMA = FAGMGGJEEDO.BNMKJBBAHMA;
		EKCEHOJMENE = FAGMGGJEEDO.EKCEHOJMENE;
		GIIHOLAFENO = FAGMGGJEEDO.GIIHOLAFENO;
		MIAKKEIENJB = FAGMGGJEEDO.MIAKKEIENJB;
		FIOBBMKOOMH = FAGMGGJEEDO.FIOBBMKOOMH;
		LFMHINJGHME = FAGMGGJEEDO.LFMHINJGHME;
		MKENCJDHFMH = FAGMGGJEEDO.MKENCJDHFMH;
		OBKHCDPHFGM = FAGMGGJEEDO.OBKHCDPHFGM;
		PKOLJIPDJFC = FAGMGGJEEDO.PKOLJIPDJFC;
		CJPICPFCAOA = FAGMGGJEEDO.CJPICPFCAOA;
		GAGGJNFGMOH = FAGMGGJEEDO.GAGGJNFGMOH;
		NNKOJJKBBHB = FAGMGGJEEDO.NNKOJJKBBHB;
		BKLMPEHDFHG = FAGMGGJEEDO.BKLMPEHDFHG;
		EDEBHNKEMFJ = FAGMGGJEEDO.EDEBHNKEMFJ;
		GHPNBEFNDFL = FAGMGGJEEDO.GHPNBEFNDFL.Clone();
		LDBFJJFCGBF = FAGMGGJEEDO.LDBFJJFCGBF.Clone();
		AIDLLFENHFK = FAGMGGJEEDO.AIDLLFENHFK;
		FKBKEOGDFOC = FAGMGGJEEDO.FKBKEOGDFOC;
		IJBECBIBFNI = FAGMGGJEEDO.IJBECBIBFNI;
		CKNPANEKLPH = FAGMGGJEEDO.CKNPANEKLPH;
		HPDGIJNGNKJ = FAGMGGJEEDO.HPDGIJNGNKJ;
		JEJDPGJCFFK = FAGMGGJEEDO.JEJDPGJCFFK;
		DGCGKNBOJHA = FAGMGGJEEDO.DGCGKNBOJHA;
		NDNBOAFPGEH = FAGMGGJEEDO.NDNBOAFPGEH;
		NLPFEFOMDOA = FAGMGGJEEDO.NLPFEFOMDOA;
		IBEGGMNLDOE = FAGMGGJEEDO.IBEGGMNLDOE;
		CLLJGKMBJKE = FAGMGGJEEDO.CLLJGKMBJKE;
		NDNMIPOLBPL = FAGMGGJEEDO.NDNMIPOLBPL;
		EMJHKBEPLAJ = FAGMGGJEEDO.EMJHKBEPLAJ;
		DHFBELGOIKC = FAGMGGJEEDO.DHFBELGOIKC.Clone();
		AJJIGLMOHIF = FAGMGGJEEDO.AJJIGLMOHIF;
		OIEBHNJJADG = FAGMGGJEEDO.OIEBHNJJADG;
		GEAEMMFBBBO = FAGMGGJEEDO.GEAEMMFBBBO;
		MDBILHFAGNA = FAGMGGJEEDO.MDBILHFAGNA.Clone();
		FPEDMCKDNCL = FAGMGGJEEDO.FPEDMCKDNCL.Clone();
		HNNIMJOKAGJ = FAGMGGJEEDO.HNNIMJOKAGJ.Clone();
		MIOJKBNGHIF = FAGMGGJEEDO.MIOJKBNGHIF;
		JDFJMOOAGBI = FAGMGGJEEDO.JDFJMOOAGBI;
		MMCKOECAONL = FAGMGGJEEDO.MMCKOECAONL.Clone();
		KBBKDCBFNGC = FAGMGGJEEDO.KBBKDCBFNGC.Clone();
		CIJPEMEIJJK = FAGMGGJEEDO.CIJPEMEIJJK.Clone();
		GGCGFIBONIN = FAGMGGJEEDO.GGCGFIBONIN.Clone();
		CPOMKCCBAII = FAGMGGJEEDO.CPOMKCCBAII.Clone();
		DNCFECFPBKL = FAGMGGJEEDO.DNCFECFPBKL.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(FLLFFAFPEJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OOLODIOKKKN != FAGMGGJEEDO.OOLODIOKKKN)
		{
			return false;
		}
		if (KHFMNGKDEIO != FAGMGGJEEDO.KHFMNGKDEIO)
		{
			return false;
		}
		if (DIGALHBKFJL != FAGMGGJEEDO.DIGALHBKFJL)
		{
			return false;
		}
		if (DPMNJOGIKML != FAGMGGJEEDO.DPMNJOGIKML)
		{
			return false;
		}
		if (PPGCONIJAEO != FAGMGGJEEDO.PPGCONIJAEO)
		{
			return false;
		}
		if (IDLOBLLEKMK != FAGMGGJEEDO.IDLOBLLEKMK)
		{
			return false;
		}
		if (JNDLIIPJKBC != FAGMGGJEEDO.JNDLIIPJKBC)
		{
			return false;
		}
		if (BBAJHIEAAEC != FAGMGGJEEDO.BBAJHIEAAEC)
		{
			return false;
		}
		if (EIADKDGNAOC != FAGMGGJEEDO.EIADKDGNAOC)
		{
			return false;
		}
		if (IOIGEHNLPNG != FAGMGGJEEDO.IOIGEHNLPNG)
		{
			return false;
		}
		if (DMKDBNOALCD != FAGMGGJEEDO.DMKDBNOALCD)
		{
			return false;
		}
		if (EKCJADHOEGE != FAGMGGJEEDO.EKCJADHOEGE)
		{
			return false;
		}
		if (APNADJALNAN != FAGMGGJEEDO.APNADJALNAN)
		{
			return false;
		}
		if (KDICDHJJPDM != FAGMGGJEEDO.KDICDHJJPDM)
		{
			return false;
		}
		if (PAPCKDEIOKG != FAGMGGJEEDO.PAPCKDEIOKG)
		{
			return false;
		}
		if (GPAANLLJFOG != FAGMGGJEEDO.GPAANLLJFOG)
		{
			return false;
		}
		if (AEAFJOCEFHL != FAGMGGJEEDO.AEAFJOCEFHL)
		{
			return false;
		}
		if (BAGHCEAGHFJ != FAGMGGJEEDO.BAGHCEAGHFJ)
		{
			return false;
		}
		if (NNAALEMMDIF != FAGMGGJEEDO.NNAALEMMDIF)
		{
			return false;
		}
		if (GLPNEBEABKC != FAGMGGJEEDO.GLPNEBEABKC)
		{
			return false;
		}
		if (HNEBLIGLOGH != FAGMGGJEEDO.HNEBLIGLOGH)
		{
			return false;
		}
		if (GHGOADKJMFJ != FAGMGGJEEDO.GHGOADKJMFJ)
		{
			return false;
		}
		if (HLAEEEEFJKL != FAGMGGJEEDO.HLAEEEEFJKL)
		{
			return false;
		}
		if (DNAEFOCELHM != FAGMGGJEEDO.DNAEFOCELHM)
		{
			return false;
		}
		if (GMHIHBJGLIA != FAGMGGJEEDO.GMHIHBJGLIA)
		{
			return false;
		}
		if (JDBGLPHPMIH != FAGMGGJEEDO.JDBGLPHPMIH)
		{
			return false;
		}
		if (KFGJDAGPFOD != FAGMGGJEEDO.KFGJDAGPFOD)
		{
			return false;
		}
		if (CAKLLLKJCFK != FAGMGGJEEDO.CAKLLLKJCFK)
		{
			return false;
		}
		if (FDDIILMBKNK != FAGMGGJEEDO.FDDIILMBKNK)
		{
			return false;
		}
		if (PCBHNBCPOOI != FAGMGGJEEDO.PCBHNBCPOOI)
		{
			return false;
		}
		if (LDJNKBJFNAL != FAGMGGJEEDO.LDJNKBJFNAL)
		{
			return false;
		}
		if (MOBEPOELCOA != FAGMGGJEEDO.MOBEPOELCOA)
		{
			return false;
		}
		if (KCEICLLGOGI != FAGMGGJEEDO.KCEICLLGOGI)
		{
			return false;
		}
		if (BGDCMEEKEGJ != FAGMGGJEEDO.BGDCMEEKEGJ)
		{
			return false;
		}
		if (PKIDDGMGFAI != FAGMGGJEEDO.PKIDDGMGFAI)
		{
			return false;
		}
		if (NOMACOBMNKF != FAGMGGJEEDO.NOMACOBMNKF)
		{
			return false;
		}
		if (OMGOHONEPPF != FAGMGGJEEDO.OMGOHONEPPF)
		{
			return false;
		}
		if (KCOEKJMDKMA != FAGMGGJEEDO.KCOEKJMDKMA)
		{
			return false;
		}
		if (GLLPJMKNKLH != FAGMGGJEEDO.GLLPJMKNKLH)
		{
			return false;
		}
		if (LIOGFPEONKF != FAGMGGJEEDO.LIOGFPEONKF)
		{
			return false;
		}
		if (KCCCKOHADHB != FAGMGGJEEDO.KCCCKOHADHB)
		{
			return false;
		}
		if (FJABCFJKGNE != FAGMGGJEEDO.FJABCFJKGNE)
		{
			return false;
		}
		if (AJKLGAHIGCP != FAGMGGJEEDO.AJKLGAHIGCP)
		{
			return false;
		}
		if (HEGIACEEOHF != FAGMGGJEEDO.HEGIACEEOHF)
		{
			return false;
		}
		if (!GHPNBEFNDFL.Equals(FAGMGGJEEDO.GHPNBEFNDFL))
		{
			return false;
		}
		if (!LDBFJJFCGBF.Equals(FAGMGGJEEDO.LDBFJJFCGBF))
		{
			return false;
		}
		if (NIKNOIOPIFK != FAGMGGJEEDO.NIKNOIOPIFK)
		{
			return false;
		}
		if (EMCDFHCDGKH != FAGMGGJEEDO.EMCDFHCDGKH)
		{
			return false;
		}
		if (IMEKEGBDAAB != FAGMGGJEEDO.IMEKEGBDAAB)
		{
			return false;
		}
		if (HJKMNMGHKDK != FAGMGGJEEDO.HJKMNMGHKDK)
		{
			return false;
		}
		if (GEBOBILMKBG != FAGMGGJEEDO.GEBOBILMKBG)
		{
			return false;
		}
		if (GBDFMEJJGOH != FAGMGGJEEDO.GBDFMEJJGOH)
		{
			return false;
		}
		if (BALGMNFLBOH != FAGMGGJEEDO.BALGMNFLBOH)
		{
			return false;
		}
		if (FGCFHIGBDOK != FAGMGGJEEDO.FGCFHIGBDOK)
		{
			return false;
		}
		if (FLLFKPGGHEO != FAGMGGJEEDO.FLLFKPGGHEO)
		{
			return false;
		}
		if (MFJBMHIOGII != FAGMGGJEEDO.MFJBMHIOGII)
		{
			return false;
		}
		if (NNLPNPKDLBD != FAGMGGJEEDO.NNLPNPKDLBD)
		{
			return false;
		}
		if (MHDAMDFEDPO != FAGMGGJEEDO.MHDAMDFEDPO)
		{
			return false;
		}
		if (GOBEKBEILEH != FAGMGGJEEDO.GOBEKBEILEH)
		{
			return false;
		}
		if (!OKPPEGOGLJL.Equals(FAGMGGJEEDO.OKPPEGOGLJL))
		{
			return false;
		}
		if (FCKJCLGCACI != FAGMGGJEEDO.FCKJCLGCACI)
		{
			return false;
		}
		if (BPDLLPOMHGG != FAGMGGJEEDO.BPDLLPOMHGG)
		{
			return false;
		}
		if (KOJBHBDPJLN != FAGMGGJEEDO.KOJBHBDPJLN)
		{
			return false;
		}
		if (!NFIPGHLEMOB.Equals(FAGMGGJEEDO.NFIPGHLEMOB))
		{
			return false;
		}
		if (!LPGICPJPCCH.Equals(FAGMGGJEEDO.LPGICPJPCCH))
		{
			return false;
		}
		if (!GGCBKIDHCLG.Equals(FAGMGGJEEDO.GGCBKIDHCLG))
		{
			return false;
		}
		if (FJNKILPOBDN != FAGMGGJEEDO.FJNKILPOBDN)
		{
			return false;
		}
		if (LIKPHDEJDGB != FAGMGGJEEDO.LIKPHDEJDGB)
		{
			return false;
		}
		if (!MMCKOECAONL.Equals(FAGMGGJEEDO.MMCKOECAONL))
		{
			return false;
		}
		if (!KBBKDCBFNGC.Equals(FAGMGGJEEDO.KBBKDCBFNGC))
		{
			return false;
		}
		if (!CIJPEMEIJJK.Equals(FAGMGGJEEDO.CIJPEMEIJJK))
		{
			return false;
		}
		if (!GGCGFIBONIN.Equals(FAGMGGJEEDO.GGCGFIBONIN))
		{
			return false;
		}
		if (!CPOMKCCBAII.Equals(FAGMGGJEEDO.CPOMKCCBAII))
		{
			return false;
		}
		if (!DNCFECFPBKL.Equals(FAGMGGJEEDO.DNCFECFPBKL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OOLODIOKKKN != 0)
		{
			num ^= OOLODIOKKKN.GetHashCode();
		}
		if (KHFMNGKDEIO != 0)
		{
			num ^= KHFMNGKDEIO.GetHashCode();
		}
		if (DIGALHBKFJL != 0)
		{
			num ^= DIGALHBKFJL.GetHashCode();
		}
		if (DPMNJOGIKML != 0)
		{
			num ^= DPMNJOGIKML.GetHashCode();
		}
		if (PPGCONIJAEO != 0)
		{
			num ^= PPGCONIJAEO.GetHashCode();
		}
		if (IDLOBLLEKMK != 0)
		{
			num ^= IDLOBLLEKMK.GetHashCode();
		}
		if (JNDLIIPJKBC != 0)
		{
			num ^= JNDLIIPJKBC.GetHashCode();
		}
		if (BBAJHIEAAEC != 0)
		{
			num ^= BBAJHIEAAEC.GetHashCode();
		}
		if (EIADKDGNAOC != 0)
		{
			num ^= EIADKDGNAOC.GetHashCode();
		}
		if (IOIGEHNLPNG != 0)
		{
			num ^= IOIGEHNLPNG.GetHashCode();
		}
		if (DMKDBNOALCD != 0)
		{
			num ^= DMKDBNOALCD.GetHashCode();
		}
		if (EKCJADHOEGE != 0)
		{
			num ^= EKCJADHOEGE.GetHashCode();
		}
		if (APNADJALNAN != 0)
		{
			num ^= APNADJALNAN.GetHashCode();
		}
		if (KDICDHJJPDM != 0)
		{
			num ^= KDICDHJJPDM.GetHashCode();
		}
		if (PAPCKDEIOKG != 0)
		{
			num ^= PAPCKDEIOKG.GetHashCode();
		}
		if (GPAANLLJFOG != 0)
		{
			num ^= GPAANLLJFOG.GetHashCode();
		}
		if (AEAFJOCEFHL != 0)
		{
			num ^= AEAFJOCEFHL.GetHashCode();
		}
		if (BAGHCEAGHFJ != 0)
		{
			num ^= BAGHCEAGHFJ.GetHashCode();
		}
		if (NNAALEMMDIF != 0)
		{
			num ^= NNAALEMMDIF.GetHashCode();
		}
		if (GLPNEBEABKC != 0)
		{
			num ^= GLPNEBEABKC.GetHashCode();
		}
		if (HNEBLIGLOGH != 0)
		{
			num ^= HNEBLIGLOGH.GetHashCode();
		}
		if (GHGOADKJMFJ != 0)
		{
			num ^= GHGOADKJMFJ.GetHashCode();
		}
		if (HLAEEEEFJKL != 0)
		{
			num ^= HLAEEEEFJKL.GetHashCode();
		}
		if (DNAEFOCELHM.Length != 0)
		{
			num ^= DNAEFOCELHM.GetHashCode();
		}
		if (GMHIHBJGLIA.Length != 0)
		{
			num ^= GMHIHBJGLIA.GetHashCode();
		}
		if (JDBGLPHPMIH.Length != 0)
		{
			num ^= JDBGLPHPMIH.GetHashCode();
		}
		if (KFGJDAGPFOD.Length != 0)
		{
			num ^= KFGJDAGPFOD.GetHashCode();
		}
		if (CAKLLLKJCFK.Length != 0)
		{
			num ^= CAKLLLKJCFK.GetHashCode();
		}
		if (FDDIILMBKNK.Length != 0)
		{
			num ^= FDDIILMBKNK.GetHashCode();
		}
		if (PCBHNBCPOOI.Length != 0)
		{
			num ^= PCBHNBCPOOI.GetHashCode();
		}
		if (LDJNKBJFNAL.Length != 0)
		{
			num ^= LDJNKBJFNAL.GetHashCode();
		}
		if (MOBEPOELCOA != 0.0)
		{
			num ^= MOBEPOELCOA.GetHashCode();
		}
		if (KCEICLLGOGI != 0.0)
		{
			num ^= KCEICLLGOGI.GetHashCode();
		}
		if (BGDCMEEKEGJ != 0.0)
		{
			num ^= BGDCMEEKEGJ.GetHashCode();
		}
		if (PKIDDGMGFAI != 0.0)
		{
			num ^= PKIDDGMGFAI.GetHashCode();
		}
		if (NOMACOBMNKF != 0.0)
		{
			num ^= NOMACOBMNKF.GetHashCode();
		}
		if (OMGOHONEPPF != 0.0)
		{
			num ^= OMGOHONEPPF.GetHashCode();
		}
		if (KCOEKJMDKMA != 0)
		{
			num ^= KCOEKJMDKMA.GetHashCode();
		}
		if (GLLPJMKNKLH != 0)
		{
			num ^= GLLPJMKNKLH.GetHashCode();
		}
		if (LIOGFPEONKF != 0)
		{
			num ^= LIOGFPEONKF.GetHashCode();
		}
		if (KCCCKOHADHB != 0)
		{
			num ^= KCCCKOHADHB.GetHashCode();
		}
		if (FJABCFJKGNE != 0)
		{
			num ^= FJABCFJKGNE.GetHashCode();
		}
		if (AJKLGAHIGCP != 0)
		{
			num ^= AJKLGAHIGCP.GetHashCode();
		}
		if (HEGIACEEOHF != 0)
		{
			num ^= HEGIACEEOHF.GetHashCode();
		}
		num ^= GHPNBEFNDFL.GetHashCode();
		num ^= LDBFJJFCGBF.GetHashCode();
		if (NIKNOIOPIFK != 0)
		{
			num ^= NIKNOIOPIFK.GetHashCode();
		}
		if (EMCDFHCDGKH != 0)
		{
			num ^= EMCDFHCDGKH.GetHashCode();
		}
		if (IMEKEGBDAAB != 0)
		{
			num ^= IMEKEGBDAAB.GetHashCode();
		}
		if (HJKMNMGHKDK != 0)
		{
			num ^= HJKMNMGHKDK.GetHashCode();
		}
		if (GEBOBILMKBG != 0)
		{
			num ^= GEBOBILMKBG.GetHashCode();
		}
		if (GBDFMEJJGOH != 0)
		{
			num ^= GBDFMEJJGOH.GetHashCode();
		}
		if (BALGMNFLBOH != 0)
		{
			num ^= BALGMNFLBOH.GetHashCode();
		}
		if (FGCFHIGBDOK != 0)
		{
			num ^= FGCFHIGBDOK.GetHashCode();
		}
		if (FLLFKPGGHEO != 0)
		{
			num ^= FLLFKPGGHEO.GetHashCode();
		}
		if (MFJBMHIOGII != 0)
		{
			num ^= MFJBMHIOGII.GetHashCode();
		}
		if (NNLPNPKDLBD != 0)
		{
			num ^= NNLPNPKDLBD.GetHashCode();
		}
		if (MHDAMDFEDPO != 0)
		{
			num ^= MHDAMDFEDPO.GetHashCode();
		}
		if (GOBEKBEILEH != 0)
		{
			num ^= GOBEKBEILEH.GetHashCode();
		}
		num ^= OKPPEGOGLJL.GetHashCode();
		if (FCKJCLGCACI != 0)
		{
			num ^= FCKJCLGCACI.GetHashCode();
		}
		if (BPDLLPOMHGG != 0)
		{
			num ^= BPDLLPOMHGG.GetHashCode();
		}
		if (KOJBHBDPJLN != 0)
		{
			num ^= KOJBHBDPJLN.GetHashCode();
		}
		num ^= NFIPGHLEMOB.GetHashCode();
		num ^= LPGICPJPCCH.GetHashCode();
		num ^= GGCBKIDHCLG.GetHashCode();
		if (FJNKILPOBDN.Length != 0)
		{
			num ^= FJNKILPOBDN.GetHashCode();
		}
		if (LIKPHDEJDGB.Length != 0)
		{
			num ^= LIKPHDEJDGB.GetHashCode();
		}
		num ^= MMCKOECAONL.GetHashCode();
		num ^= KBBKDCBFNGC.GetHashCode();
		num ^= CIJPEMEIJJK.GetHashCode();
		num ^= GGCGFIBONIN.GetHashCode();
		num ^= CPOMKCCBAII.GetHashCode();
		return num ^ DNCFECFPBKL.GetHashCode();
	}
}
