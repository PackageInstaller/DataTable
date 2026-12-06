using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EKHEIDDEGML : IMessage<EKHEIDDEGML>, IMessage, IEquatable<EKHEIDDEGML>, IDeepCloneable<EKHEIDDEGML>, IBufferMessage
{
	private static readonly MessageParser<EKHEIDDEGML> MMNJJHHIGGP = new MessageParser<EKHEIDDEGML>(() => new EKHEIDDEGML());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OCGBBEJJFLD = 1;

	private HAMDIOKCGCD KBNBDNMDLNA;

	public const int FDELAJOIECE = 2;

	private HEPJPOBEHLM BFPNPOCNICF;

	public const int INANFGCDKMP = 3;

	private JOINEEFKECC HOPJPFCAPPA;

	public const int LKPBJFDBGIJ = 4;

	private static readonly FieldCodec<FBGCLIOMHED> CDJAKNNAJPL = FieldCodec.ForMessage(34u, FBGCLIOMHED.IDHIIDONIOL);

	private readonly RepeatedField<FBGCLIOMHED> BBNALJPIKLN = new RepeatedField<FBGCLIOMHED>();

	public const int GOMKDOADGLI = 5;

	private static readonly MapField<uint, ICNGOCBOOCJ>.Codec ECGMHDLGECG = new MapField<uint, ICNGOCBOOCJ>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, ICNGOCBOOCJ.IDHIIDONIOL), 42u);

	private readonly MapField<uint, ICNGOCBOOCJ> KMBHFNOKILM = new MapField<uint, ICNGOCBOOCJ>();

	public const int BEDLFONJJDG = 6;

	private static readonly MapField<uint, IMLPDBIBFOM>.Codec INFIMCKDEBM = new MapField<uint, IMLPDBIBFOM>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, IMLPDBIBFOM.IDHIIDONIOL), 50u);

	private readonly MapField<uint, IMLPDBIBFOM> OEDBKJOBFPB = new MapField<uint, IMLPDBIBFOM>();

	public const int MJHHJFKCOCP = 7;

	private static readonly MapField<uint, uint>.Codec JMKNKEEDHAE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 58u);

	private readonly MapField<uint, uint> IGEOMKOHAIJ = new MapField<uint, uint>();

	public const int ILABFOIFMNB = 8;

	private uint HLFNJMDJLOB;

	public const int FKJPNDIMAFC = 9;

	private uint NIPMIILHIKJ;

	public const int LPEDMBDKCLN = 10;

	private static readonly FieldCodec<uint> JFGAAHCOLJL = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> FOMJKANDNLJ = new RepeatedField<uint>();

	public const int LCAJKFAHLNK = 11;

	private static readonly MapField<uint, MFBDLPIDKCB>.Codec PDCHCNPMAFO = new MapField<uint, MFBDLPIDKCB>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, MFBDLPIDKCB.IDHIIDONIOL), 90u);

	private readonly MapField<uint, MFBDLPIDKCB> FEDILNGIGIE = new MapField<uint, MFBDLPIDKCB>();

	public const int GPNEIAGJOCE = 13;

	private uint HKHJMKCCPLL;

	public const int EMDNBIAGDAC = 14;

	private uint NNLCAHCOCNC;

	public const int CCMOJDPLMLB = 15;

	private JACGOGHBPJJ LCBNCFJAPKJ;

	public const int CNOONDEPPNG = 16;

	private static readonly MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.HPMLLNCJJCH>.Codec IEMHKLLGNMG = new MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.HPMLLNCJJCH>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HNMPDEFMNGK.GHILIFAPMEP.HPMLLNCJJCH.IDHIIDONIOL), 130u);

	private readonly MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.HPMLLNCJJCH> HOBKGPGKDHG = new MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.HPMLLNCJJCH>();

	public const int EPNCMIKAOLE = 17;

	private static readonly MapField<uint, BHOINBGJFFG>.Codec OJNHLNPPGCB = new MapField<uint, BHOINBGJFFG>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, BHOINBGJFFG.IDHIIDONIOL), 138u);

	private readonly MapField<uint, BHOINBGJFFG> JMIPCAGLABI = new MapField<uint, BHOINBGJFFG>();

	public const int DHPOKMDENHG = 18;

	private static readonly MapField<uint, uint>.Codec LBJHBHGJCDK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 146u);

	private readonly MapField<uint, uint> IDCNCNOKMBJ = new MapField<uint, uint>();

	public const int PBBFBLMAFDL = 19;

	private static readonly MapField<uint, uint>.Codec LKNHNBPFPOB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 154u);

	private readonly MapField<uint, uint> GEPGHNDNABH = new MapField<uint, uint>();

	public const int KKHLAJNLGLB = 20;

	private static readonly MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.DLPMDCFJEBJ>.Codec DPCOHBEKKNP = new MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.DLPMDCFJEBJ>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HNMPDEFMNGK.GHILIFAPMEP.DLPMDCFJEBJ.IDHIIDONIOL), 162u);

	private readonly MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.DLPMDCFJEBJ> MIADLICDLAL = new MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.DLPMDCFJEBJ>();

	public const int BKHLMINEICJ = 21;

	private static readonly MapField<uint, uint>.Codec AIODACEPLGA = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 170u);

	private readonly MapField<uint, uint> FPFAONOJCMN = new MapField<uint, uint>();

	public const int CPCJOPHDCIB = 22;

	private static readonly MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.LGNFFOFDHMH>.Codec PDAFOAPAGED = new MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.LGNFFOFDHMH>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HNMPDEFMNGK.GHILIFAPMEP.LGNFFOFDHMH.IDHIIDONIOL), 178u);

	private readonly MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.LGNFFOFDHMH> LAIIBBDAGKK = new MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.LGNFFOFDHMH>();

	public const int HCDPGGFINGH = 23;

	private static readonly MapField<uint, uint>.Codec AIOALNNEOOE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 186u);

	private readonly MapField<uint, uint> IKKJLPEOFBH = new MapField<uint, uint>();

	public const int EGNOEEDAAKJ = 24;

	private static readonly MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.PAPDCDDGOFG>.Codec OFKNHKMADNH = new MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.PAPDCDDGOFG>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HNMPDEFMNGK.GHILIFAPMEP.PAPDCDDGOFG.IDHIIDONIOL), 194u);

	private readonly MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.PAPDCDDGOFG> MKILKOKPPPB = new MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.PAPDCDDGOFG>();

	public const int HAJBEEIFGHM = 25;

	private static readonly MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.APDCNIJNJIG>.Codec JIHHHKENOOG = new MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.APDCNIJNJIG>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HNMPDEFMNGK.GHILIFAPMEP.APDCNIJNJIG.IDHIIDONIOL), 202u);

	private readonly MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.APDCNIJNJIG> JBGJNBCDNGN = new MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.APDCNIJNJIG>();

	public const int IJEOKBMPKKN = 26;

	private static readonly MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.HPGPDKGBBLM>.Codec GCIBIDOIJCM = new MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.HPGPDKGBBLM>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HNMPDEFMNGK.GHILIFAPMEP.HPGPDKGBBLM.IDHIIDONIOL), 210u);

	private readonly MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.HPGPDKGBBLM> POBBEKHFFNA = new MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.HPGPDKGBBLM>();

	public const int FCJKCOKADAA = 27;

	private static readonly MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.IFEJFLECMAB>.Codec AMBKBCAIPJH = new MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.IFEJFLECMAB>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HNMPDEFMNGK.GHILIFAPMEP.IFEJFLECMAB.IDHIIDONIOL), 218u);

	private readonly MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.IFEJFLECMAB> IBHDOLJIJMJ = new MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.IFEJFLECMAB>();

	public const int LMKLOOOEDJN = 28;

	private static readonly MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.CJFBCOCHLGF>.Codec BBKBNJNCGJG = new MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.CJFBCOCHLGF>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HNMPDEFMNGK.GHILIFAPMEP.CJFBCOCHLGF.IDHIIDONIOL), 226u);

	private readonly MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.CJFBCOCHLGF> MGINKANIKKJ = new MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.CJFBCOCHLGF>();

	public const int HKJELLAFPPD = 29;

	private static readonly MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.BFJDOAKGAIM>.Codec CNLEFBNFPBG = new MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.BFJDOAKGAIM>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HNMPDEFMNGK.GHILIFAPMEP.BFJDOAKGAIM.IDHIIDONIOL), 234u);

	private readonly MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.BFJDOAKGAIM> FBEFOPFPJDE = new MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.BFJDOAKGAIM>();

	public const int EGNDMCDAJJF = 30;

	private static readonly MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.AADGAECDHHK>.Codec KNIJEIDKHKC = new MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.AADGAECDHHK>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HNMPDEFMNGK.GHILIFAPMEP.AADGAECDHHK.IDHIIDONIOL), 242u);

	private readonly MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.AADGAECDHHK> MFELLHDBEPA = new MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.AADGAECDHHK>();

	public const int BFHDDDGDBGL = 31;

	private static readonly MapField<uint, uint>.Codec LLNGDDGAAPF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 250u);

	private readonly MapField<uint, uint> ADHAECMGENO = new MapField<uint, uint>();

	public const int BDLFINAPJPP = 32;

	private static readonly MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.BCGKEFJGANA>.Codec DDGJGHKMMJL = new MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.BCGKEFJGANA>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HNMPDEFMNGK.GHILIFAPMEP.BCGKEFJGANA.IDHIIDONIOL), 258u);

	private readonly MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.BCGKEFJGANA> EOKEOODIFOI = new MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.BCGKEFJGANA>();

	public const int BHLIEMKCPHK = 33;

	private static readonly MapField<uint, bool>.Codec PFGBGLEFPNN = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 266u);

	private readonly MapField<uint, bool> PBEFPOHPMJA = new MapField<uint, bool>();

	public const int JDLFKOIDJJJ = 37;

	private static readonly MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.CBCOPACLNDC>.Codec CFCFMAJENEH = new MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.CBCOPACLNDC>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HNMPDEFMNGK.GHILIFAPMEP.CBCOPACLNDC.IDHIIDONIOL), 298u);

	private readonly MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.CBCOPACLNDC> NCPNNOHIEBB = new MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.CBCOPACLNDC>();

	public const int LEEILCJBGCP = 38;

	private static readonly MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.ALBGKMBJLPD>.Codec HBAHCOCOMKG = new MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.ALBGKMBJLPD>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HNMPDEFMNGK.GHILIFAPMEP.ALBGKMBJLPD.IDHIIDONIOL), 306u);

	private readonly MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.ALBGKMBJLPD> DHOKBILLDIO = new MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.ALBGKMBJLPD>();

	public const int EHHDGOHFOLI = 39;

	private static readonly MapField<uint, OCABOLCIGIL>.Codec HBDILFOFDAP = new MapField<uint, OCABOLCIGIL>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, OCABOLCIGIL.IDHIIDONIOL), 314u);

	private readonly MapField<uint, OCABOLCIGIL> FHKCNANFPAN = new MapField<uint, OCABOLCIGIL>();

	public const int OJIKFCHJOHF = 41;

	private static readonly MapField<uint, JBJOELMHLFF>.Codec EDLLPEEFMLG = new MapField<uint, JBJOELMHLFF>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JBJOELMHLFF.IDHIIDONIOL), 330u);

	private readonly MapField<uint, JBJOELMHLFF> GHKHMJCMGNK = new MapField<uint, JBJOELMHLFF>();

	public const int JPFCDCODDHB = 42;

	private JBJOELMHLFF EFDOBKALHCP;

	public const int EBNJOJNONCK = 43;

	private GLLNHNCCLAI JBHPPBOFEFG;

	public const int DOBONPOHPKE = 44;

	private long OLGEKMIJDJJ;

	public const int MOCKILGNBBK = 45;

	private long FPIJAIPHBFJ;

	public const int KNPLGCJIAMO = 46;

	private long FNBDIEJNGMI;

	public const int ECLKOGFOPII = 47;

	private uint HFKKKJOOMBP;

	public const int MFCGICKEHAK = 48;

	private bool KODEGJJIKIF;

	public const int CEEFNKMOCOD = 49;

	private static readonly MapField<uint, uint>.Codec DBGMLADKJKC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 394u);

	private readonly MapField<uint, uint> IJDHLPMKCBJ = new MapField<uint, uint>();

	public const int LGEKFMEFEIB = 50;

	private static readonly FieldCodec<FBABFDCANHJ> IGAFBNDJOCD = FieldCodec.ForMessage(402u, FBABFDCANHJ.IDHIIDONIOL);

	private readonly RepeatedField<FBABFDCANHJ> JMOBANJDNMA = new RepeatedField<FBABFDCANHJ>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EKHEIDDEGML> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HAMDIOKCGCD GBAHOHHICCB
	{
		get
		{
			return KBNBDNMDLNA;
		}
		set
		{
			KBNBDNMDLNA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HEPJPOBEHLM FFAHJOPCPBL
	{
		get
		{
			return BFPNPOCNICF;
		}
		set
		{
			BFPNPOCNICF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOINEEFKECC NNJELAHPNIH
	{
		get
		{
			return HOPJPFCAPPA;
		}
		set
		{
			HOPJPFCAPPA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<FBGCLIOMHED> NNLNCDFHMCM => BBNALJPIKLN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, ICNGOCBOOCJ> BOGGAAAKMCA => KMBHFNOKILM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, IMLPDBIBFOM> GDGDELMJCPI => OEDBKJOBFPB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> EKDOBCIBHKE => IGEOMKOHAIJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OGBKNMDCBFK
	{
		get
		{
			return HLFNJMDJLOB;
		}
		set
		{
			HLFNJMDJLOB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MJEEPGAOFKA
	{
		get
		{
			return NIPMIILHIKJ;
		}
		set
		{
			NIPMIILHIKJ = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> AICNFPFBKID => FOMJKANDNLJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, MFBDLPIDKCB> ANFKPNGPCAG => FEDILNGIGIE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PLLAJINEPFL
	{
		get
		{
			return HKHJMKCCPLL;
		}
		set
		{
			HKHJMKCCPLL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FGDGNADJIHP
	{
		get
		{
			return NNLCAHCOCNC;
		}
		set
		{
			NNLCAHCOCNC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JACGOGHBPJJ OCCKOBLHHPH
	{
		get
		{
			return LCBNCFJAPKJ;
		}
		set
		{
			LCBNCFJAPKJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.HPMLLNCJJCH> ABBIAMLCMGM => HOBKGPGKDHG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, BHOINBGJFFG> HLGOIOIKFFK => JMIPCAGLABI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> DILBIFJCDEC => IDCNCNOKMBJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> BDKCKOIDNHH => GEPGHNDNABH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.DLPMDCFJEBJ> GKLOOJOKCOD => MIADLICDLAL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> KALMOHJEHFP => FPFAONOJCMN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.LGNFFOFDHMH> DKDJMKAPMOC => LAIIBBDAGKK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> EEMKMKPNHBM => IKKJLPEOFBH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.PAPDCDDGOFG> DPJIGLALGCJ => MKILKOKPPPB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.APDCNIJNJIG> MNAEIBGCKIF => JBGJNBCDNGN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.HPGPDKGBBLM> ELLIBCKCIFG => POBBEKHFFNA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.IFEJFLECMAB> NEJKLEFJGMD => IBHDOLJIJMJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.CJFBCOCHLGF> BDAGBKLJLMK => MGINKANIKKJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.BFJDOAKGAIM> CDCBJNGFIGA => FBEFOPFPJDE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.AADGAECDHHK> ADJEJKOFBGN => MFELLHDBEPA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> FLFJDMCBBGO => ADHAECMGENO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.BCGKEFJGANA> FDPGPHBCJNH => EOKEOODIFOI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> PJLGDGGBIFL => PBEFPOHPMJA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.CBCOPACLNDC> PANIOKDCOKB => NCPNNOHIEBB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, HNMPDEFMNGK.GHILIFAPMEP.ALBGKMBJLPD> EIEPPDMBHEP => DHOKBILLDIO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, OCABOLCIGIL> PGGLBHNBNBI => FHKCNANFPAN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, JBJOELMHLFF> NDIEJKLKGEP => GHKHMJCMGNK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JBJOELMHLFF IFBNAPHAPGF
	{
		get
		{
			return EFDOBKALHCP;
		}
		set
		{
			EFDOBKALHCP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GLLNHNCCLAI BGFJIHCIOGM
	{
		get
		{
			return JBHPPBOFEFG;
		}
		set
		{
			JBHPPBOFEFG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long OLFFCCHBKAN
	{
		get
		{
			return OLGEKMIJDJJ;
		}
		set
		{
			OLGEKMIJDJJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long DDEIPKLLCDB
	{
		get
		{
			return FPIJAIPHBFJ;
		}
		set
		{
			FPIJAIPHBFJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long IDCDOBMGOKG
	{
		get
		{
			return FNBDIEJNGMI;
		}
		set
		{
			FNBDIEJNGMI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BAOEPAKCDLP
	{
		get
		{
			return HFKKKJOOMBP;
		}
		set
		{
			HFKKKJOOMBP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool LKOIMBIFPLB
	{
		get
		{
			return KODEGJJIKIF;
		}
		set
		{
			KODEGJJIKIF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> MCBHOGDJEBO => IJDHLPMKCBJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<FBABFDCANHJ> KLEJFKJOBJH => JMOBANJDNMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKHEIDDEGML Clone()
	{
		return new EKHEIDDEGML(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KBNBDNMDLNA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GBAHOHHICCB);
		}
		if (BFPNPOCNICF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FFAHJOPCPBL);
		}
		if (HOPJPFCAPPA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NNJELAHPNIH);
		}
		num += BBNALJPIKLN.CalculateSize(CDJAKNNAJPL);
		num += KMBHFNOKILM.CalculateSize(ECGMHDLGECG);
		num += OEDBKJOBFPB.CalculateSize(INFIMCKDEBM);
		num += IGEOMKOHAIJ.CalculateSize(JMKNKEEDHAE);
		if (OGBKNMDCBFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OGBKNMDCBFK);
		}
		if (MJEEPGAOFKA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJEEPGAOFKA);
		}
		num += FOMJKANDNLJ.CalculateSize(JFGAAHCOLJL);
		num += FEDILNGIGIE.CalculateSize(PDCHCNPMAFO);
		if (PLLAJINEPFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLLAJINEPFL);
		}
		if (FGDGNADJIHP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FGDGNADJIHP);
		}
		if (LCBNCFJAPKJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OCCKOBLHHPH);
		}
		num += HOBKGPGKDHG.CalculateSize(IEMHKLLGNMG);
		num += JMIPCAGLABI.CalculateSize(OJNHLNPPGCB);
		num += IDCNCNOKMBJ.CalculateSize(LBJHBHGJCDK);
		num += GEPGHNDNABH.CalculateSize(LKNHNBPFPOB);
		num += MIADLICDLAL.CalculateSize(DPCOHBEKKNP);
		num += FPFAONOJCMN.CalculateSize(AIODACEPLGA);
		num += LAIIBBDAGKK.CalculateSize(PDAFOAPAGED);
		num += IKKJLPEOFBH.CalculateSize(AIOALNNEOOE);
		num += MKILKOKPPPB.CalculateSize(OFKNHKMADNH);
		num += JBGJNBCDNGN.CalculateSize(JIHHHKENOOG);
		num += POBBEKHFFNA.CalculateSize(GCIBIDOIJCM);
		num += IBHDOLJIJMJ.CalculateSize(AMBKBCAIPJH);
		num += MGINKANIKKJ.CalculateSize(BBKBNJNCGJG);
		num += FBEFOPFPJDE.CalculateSize(CNLEFBNFPBG);
		num += MFELLHDBEPA.CalculateSize(KNIJEIDKHKC);
		num += ADHAECMGENO.CalculateSize(LLNGDDGAAPF);
		num += EOKEOODIFOI.CalculateSize(DDGJGHKMMJL);
		num += PBEFPOHPMJA.CalculateSize(PFGBGLEFPNN);
		num += NCPNNOHIEBB.CalculateSize(CFCFMAJENEH);
		num += DHOKBILLDIO.CalculateSize(HBAHCOCOMKG);
		num += FHKCNANFPAN.CalculateSize(HBDILFOFDAP);
		num += GHKHMJCMGNK.CalculateSize(EDLLPEEFMLG);
		if (EFDOBKALHCP != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IFBNAPHAPGF);
		}
		if (JBHPPBOFEFG != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BGFJIHCIOGM);
		}
		if (OLFFCCHBKAN != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(OLFFCCHBKAN);
		}
		if (DDEIPKLLCDB != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(DDEIPKLLCDB);
		}
		if (IDCDOBMGOKG != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(IDCDOBMGOKG);
		}
		if (BAOEPAKCDLP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BAOEPAKCDLP);
		}
		if (LKOIMBIFPLB)
		{
			num += 3;
		}
		num += IJDHLPMKCBJ.CalculateSize(DBGMLADKJKC);
		num += JMOBANJDNMA.CalculateSize(IGAFBNDJOCD);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EKHEIDDEGML()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (KBNBDNMDLNA != null)
		{
			num ^= GBAHOHHICCB.GetHashCode();
		}
		if (BFPNPOCNICF != null)
		{
			num ^= FFAHJOPCPBL.GetHashCode();
		}
		if (HOPJPFCAPPA != null)
		{
			num ^= NNJELAHPNIH.GetHashCode();
		}
		num ^= BBNALJPIKLN.GetHashCode();
		num ^= BOGGAAAKMCA.GetHashCode();
		num ^= GDGDELMJCPI.GetHashCode();
		num ^= EKDOBCIBHKE.GetHashCode();
		if (OGBKNMDCBFK != 0)
		{
			num ^= OGBKNMDCBFK.GetHashCode();
		}
		if (MJEEPGAOFKA != 0)
		{
			num ^= MJEEPGAOFKA.GetHashCode();
		}
		num ^= FOMJKANDNLJ.GetHashCode();
		num ^= ANFKPNGPCAG.GetHashCode();
		if (PLLAJINEPFL != 0)
		{
			num ^= PLLAJINEPFL.GetHashCode();
		}
		if (FGDGNADJIHP != 0)
		{
			num ^= FGDGNADJIHP.GetHashCode();
		}
		if (LCBNCFJAPKJ != null)
		{
			num ^= OCCKOBLHHPH.GetHashCode();
		}
		num ^= ABBIAMLCMGM.GetHashCode();
		num ^= HLGOIOIKFFK.GetHashCode();
		num ^= DILBIFJCDEC.GetHashCode();
		num ^= BDKCKOIDNHH.GetHashCode();
		num ^= GKLOOJOKCOD.GetHashCode();
		num ^= KALMOHJEHFP.GetHashCode();
		num ^= DKDJMKAPMOC.GetHashCode();
		num ^= EEMKMKPNHBM.GetHashCode();
		num ^= DPJIGLALGCJ.GetHashCode();
		num ^= MNAEIBGCKIF.GetHashCode();
		num ^= ELLIBCKCIFG.GetHashCode();
		num ^= NEJKLEFJGMD.GetHashCode();
		num ^= BDAGBKLJLMK.GetHashCode();
		num ^= CDCBJNGFIGA.GetHashCode();
		num ^= ADJEJKOFBGN.GetHashCode();
		num ^= FLFJDMCBBGO.GetHashCode();
		num ^= FDPGPHBCJNH.GetHashCode();
		num ^= PJLGDGGBIFL.GetHashCode();
		num ^= PANIOKDCOKB.GetHashCode();
		num ^= EIEPPDMBHEP.GetHashCode();
		num ^= PGGLBHNBNBI.GetHashCode();
		num ^= NDIEJKLKGEP.GetHashCode();
		if (EFDOBKALHCP != null)
		{
			num ^= IFBNAPHAPGF.GetHashCode();
		}
		if (JBHPPBOFEFG != null)
		{
			num ^= BGFJIHCIOGM.GetHashCode();
		}
		if (OLFFCCHBKAN != 0L)
		{
			num ^= OLFFCCHBKAN.GetHashCode();
		}
		if (DDEIPKLLCDB != 0L)
		{
			num ^= DDEIPKLLCDB.GetHashCode();
		}
		if (IDCDOBMGOKG != 0L)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (BAOEPAKCDLP != 0)
		{
			num ^= BAOEPAKCDLP.GetHashCode();
		}
		if (LKOIMBIFPLB)
		{
			num ^= LKOIMBIFPLB.GetHashCode();
		}
		num ^= MCBHOGDJEBO.GetHashCode();
		num ^= JMOBANJDNMA.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(EKHEIDDEGML FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(GBAHOHHICCB, FAGMGGJEEDO.GBAHOHHICCB))
		{
			return false;
		}
		if (!object.Equals(FFAHJOPCPBL, FAGMGGJEEDO.FFAHJOPCPBL))
		{
			return false;
		}
		if (!object.Equals(NNJELAHPNIH, FAGMGGJEEDO.NNJELAHPNIH))
		{
			return false;
		}
		if (!BBNALJPIKLN.Equals(FAGMGGJEEDO.BBNALJPIKLN))
		{
			return false;
		}
		if (!BOGGAAAKMCA.Equals(FAGMGGJEEDO.BOGGAAAKMCA))
		{
			return false;
		}
		if (!GDGDELMJCPI.Equals(FAGMGGJEEDO.GDGDELMJCPI))
		{
			return false;
		}
		if (!EKDOBCIBHKE.Equals(FAGMGGJEEDO.EKDOBCIBHKE))
		{
			return false;
		}
		if (OGBKNMDCBFK != FAGMGGJEEDO.OGBKNMDCBFK)
		{
			return false;
		}
		if (MJEEPGAOFKA != FAGMGGJEEDO.MJEEPGAOFKA)
		{
			return false;
		}
		if (!FOMJKANDNLJ.Equals(FAGMGGJEEDO.FOMJKANDNLJ))
		{
			return false;
		}
		if (!ANFKPNGPCAG.Equals(FAGMGGJEEDO.ANFKPNGPCAG))
		{
			return false;
		}
		if (PLLAJINEPFL != FAGMGGJEEDO.PLLAJINEPFL)
		{
			return false;
		}
		if (FGDGNADJIHP != FAGMGGJEEDO.FGDGNADJIHP)
		{
			return false;
		}
		if (!object.Equals(OCCKOBLHHPH, FAGMGGJEEDO.OCCKOBLHHPH))
		{
			return false;
		}
		if (!ABBIAMLCMGM.Equals(FAGMGGJEEDO.ABBIAMLCMGM))
		{
			return false;
		}
		if (!HLGOIOIKFFK.Equals(FAGMGGJEEDO.HLGOIOIKFFK))
		{
			return false;
		}
		if (!DILBIFJCDEC.Equals(FAGMGGJEEDO.DILBIFJCDEC))
		{
			return false;
		}
		if (!BDKCKOIDNHH.Equals(FAGMGGJEEDO.BDKCKOIDNHH))
		{
			return false;
		}
		if (!GKLOOJOKCOD.Equals(FAGMGGJEEDO.GKLOOJOKCOD))
		{
			return false;
		}
		if (!KALMOHJEHFP.Equals(FAGMGGJEEDO.KALMOHJEHFP))
		{
			return false;
		}
		if (!DKDJMKAPMOC.Equals(FAGMGGJEEDO.DKDJMKAPMOC))
		{
			return false;
		}
		if (!EEMKMKPNHBM.Equals(FAGMGGJEEDO.EEMKMKPNHBM))
		{
			return false;
		}
		if (!DPJIGLALGCJ.Equals(FAGMGGJEEDO.DPJIGLALGCJ))
		{
			return false;
		}
		if (!MNAEIBGCKIF.Equals(FAGMGGJEEDO.MNAEIBGCKIF))
		{
			return false;
		}
		if (!ELLIBCKCIFG.Equals(FAGMGGJEEDO.ELLIBCKCIFG))
		{
			return false;
		}
		if (!NEJKLEFJGMD.Equals(FAGMGGJEEDO.NEJKLEFJGMD))
		{
			return false;
		}
		if (!BDAGBKLJLMK.Equals(FAGMGGJEEDO.BDAGBKLJLMK))
		{
			return false;
		}
		if (!CDCBJNGFIGA.Equals(FAGMGGJEEDO.CDCBJNGFIGA))
		{
			return false;
		}
		if (!ADJEJKOFBGN.Equals(FAGMGGJEEDO.ADJEJKOFBGN))
		{
			return false;
		}
		if (!FLFJDMCBBGO.Equals(FAGMGGJEEDO.FLFJDMCBBGO))
		{
			return false;
		}
		if (!FDPGPHBCJNH.Equals(FAGMGGJEEDO.FDPGPHBCJNH))
		{
			return false;
		}
		if (!PJLGDGGBIFL.Equals(FAGMGGJEEDO.PJLGDGGBIFL))
		{
			return false;
		}
		if (!PANIOKDCOKB.Equals(FAGMGGJEEDO.PANIOKDCOKB))
		{
			return false;
		}
		if (!EIEPPDMBHEP.Equals(FAGMGGJEEDO.EIEPPDMBHEP))
		{
			return false;
		}
		if (!PGGLBHNBNBI.Equals(FAGMGGJEEDO.PGGLBHNBNBI))
		{
			return false;
		}
		if (!NDIEJKLKGEP.Equals(FAGMGGJEEDO.NDIEJKLKGEP))
		{
			return false;
		}
		if (!object.Equals(IFBNAPHAPGF, FAGMGGJEEDO.IFBNAPHAPGF))
		{
			return false;
		}
		if (!object.Equals(BGFJIHCIOGM, FAGMGGJEEDO.BGFJIHCIOGM))
		{
			return false;
		}
		if (OLFFCCHBKAN != FAGMGGJEEDO.OLFFCCHBKAN)
		{
			return false;
		}
		if (DDEIPKLLCDB != FAGMGGJEEDO.DDEIPKLLCDB)
		{
			return false;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (BAOEPAKCDLP != FAGMGGJEEDO.BAOEPAKCDLP)
		{
			return false;
		}
		if (LKOIMBIFPLB != FAGMGGJEEDO.LKOIMBIFPLB)
		{
			return false;
		}
		if (!MCBHOGDJEBO.Equals(FAGMGGJEEDO.MCBHOGDJEBO))
		{
			return false;
		}
		if (!JMOBANJDNMA.Equals(FAGMGGJEEDO.JMOBANJDNMA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EKHEIDDEGML);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KBNBDNMDLNA != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(GBAHOHHICCB);
		}
		if (BFPNPOCNICF != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(FFAHJOPCPBL);
		}
		if (HOPJPFCAPPA != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(NNJELAHPNIH);
		}
		BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, CDJAKNNAJPL);
		KMBHFNOKILM.WriteTo(ref PIDKCNDGKEF, ECGMHDLGECG);
		OEDBKJOBFPB.WriteTo(ref PIDKCNDGKEF, INFIMCKDEBM);
		IGEOMKOHAIJ.WriteTo(ref PIDKCNDGKEF, JMKNKEEDHAE);
		if (OGBKNMDCBFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(OGBKNMDCBFK);
		}
		if (MJEEPGAOFKA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(MJEEPGAOFKA);
		}
		FOMJKANDNLJ.WriteTo(ref PIDKCNDGKEF, JFGAAHCOLJL);
		FEDILNGIGIE.WriteTo(ref PIDKCNDGKEF, PDCHCNPMAFO);
		if (PLLAJINEPFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(PLLAJINEPFL);
		}
		if (FGDGNADJIHP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(FGDGNADJIHP);
		}
		if (LCBNCFJAPKJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteMessage(OCCKOBLHHPH);
		}
		HOBKGPGKDHG.WriteTo(ref PIDKCNDGKEF, IEMHKLLGNMG);
		JMIPCAGLABI.WriteTo(ref PIDKCNDGKEF, OJNHLNPPGCB);
		IDCNCNOKMBJ.WriteTo(ref PIDKCNDGKEF, LBJHBHGJCDK);
		GEPGHNDNABH.WriteTo(ref PIDKCNDGKEF, LKNHNBPFPOB);
		MIADLICDLAL.WriteTo(ref PIDKCNDGKEF, DPCOHBEKKNP);
		FPFAONOJCMN.WriteTo(ref PIDKCNDGKEF, AIODACEPLGA);
		LAIIBBDAGKK.WriteTo(ref PIDKCNDGKEF, PDAFOAPAGED);
		IKKJLPEOFBH.WriteTo(ref PIDKCNDGKEF, AIOALNNEOOE);
		MKILKOKPPPB.WriteTo(ref PIDKCNDGKEF, OFKNHKMADNH);
		JBGJNBCDNGN.WriteTo(ref PIDKCNDGKEF, JIHHHKENOOG);
		POBBEKHFFNA.WriteTo(ref PIDKCNDGKEF, GCIBIDOIJCM);
		IBHDOLJIJMJ.WriteTo(ref PIDKCNDGKEF, AMBKBCAIPJH);
		MGINKANIKKJ.WriteTo(ref PIDKCNDGKEF, BBKBNJNCGJG);
		FBEFOPFPJDE.WriteTo(ref PIDKCNDGKEF, CNLEFBNFPBG);
		MFELLHDBEPA.WriteTo(ref PIDKCNDGKEF, KNIJEIDKHKC);
		ADHAECMGENO.WriteTo(ref PIDKCNDGKEF, LLNGDDGAAPF);
		EOKEOODIFOI.WriteTo(ref PIDKCNDGKEF, DDGJGHKMMJL);
		PBEFPOHPMJA.WriteTo(ref PIDKCNDGKEF, PFGBGLEFPNN);
		NCPNNOHIEBB.WriteTo(ref PIDKCNDGKEF, CFCFMAJENEH);
		DHOKBILLDIO.WriteTo(ref PIDKCNDGKEF, HBAHCOCOMKG);
		FHKCNANFPAN.WriteTo(ref PIDKCNDGKEF, HBDILFOFDAP);
		GHKHMJCMGNK.WriteTo(ref PIDKCNDGKEF, EDLLPEEFMLG);
		if (EFDOBKALHCP != null)
		{
			PIDKCNDGKEF.WriteRawTag(210, 2);
			PIDKCNDGKEF.WriteMessage(IFBNAPHAPGF);
		}
		if (JBHPPBOFEFG != null)
		{
			PIDKCNDGKEF.WriteRawTag(218, 2);
			PIDKCNDGKEF.WriteMessage(BGFJIHCIOGM);
		}
		if (OLFFCCHBKAN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(224, 2);
			PIDKCNDGKEF.WriteInt64(OLFFCCHBKAN);
		}
		if (DDEIPKLLCDB != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(232, 2);
			PIDKCNDGKEF.WriteInt64(DDEIPKLLCDB);
		}
		if (IDCDOBMGOKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(240, 2);
			PIDKCNDGKEF.WriteInt64(IDCDOBMGOKG);
		}
		if (BAOEPAKCDLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(248, 2);
			PIDKCNDGKEF.WriteUInt32(BAOEPAKCDLP);
		}
		if (LKOIMBIFPLB)
		{
			PIDKCNDGKEF.WriteRawTag(128, 3);
			PIDKCNDGKEF.WriteBool(LKOIMBIFPLB);
		}
		IJDHLPMKCBJ.WriteTo(ref PIDKCNDGKEF, DBGMLADKJKC);
		JMOBANJDNMA.WriteTo(ref PIDKCNDGKEF, IGAFBNDJOCD);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EKHEIDDEGML FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KBNBDNMDLNA != null)
		{
			if (KBNBDNMDLNA == null)
			{
				GBAHOHHICCB = new HAMDIOKCGCD();
			}
			GBAHOHHICCB.MergeFrom(FAGMGGJEEDO.GBAHOHHICCB);
		}
		if (FAGMGGJEEDO.BFPNPOCNICF != null)
		{
			if (BFPNPOCNICF == null)
			{
				FFAHJOPCPBL = new HEPJPOBEHLM();
			}
			FFAHJOPCPBL.MergeFrom(FAGMGGJEEDO.FFAHJOPCPBL);
		}
		if (FAGMGGJEEDO.HOPJPFCAPPA != null)
		{
			if (HOPJPFCAPPA == null)
			{
				NNJELAHPNIH = new JOINEEFKECC();
			}
			NNJELAHPNIH.MergeFrom(FAGMGGJEEDO.NNJELAHPNIH);
		}
		BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
		KMBHFNOKILM.Add(FAGMGGJEEDO.KMBHFNOKILM);
		OEDBKJOBFPB.Add(FAGMGGJEEDO.OEDBKJOBFPB);
		IGEOMKOHAIJ.Add(FAGMGGJEEDO.IGEOMKOHAIJ);
		if (FAGMGGJEEDO.OGBKNMDCBFK != 0)
		{
			OGBKNMDCBFK = FAGMGGJEEDO.OGBKNMDCBFK;
		}
		if (FAGMGGJEEDO.MJEEPGAOFKA != 0)
		{
			MJEEPGAOFKA = FAGMGGJEEDO.MJEEPGAOFKA;
		}
		FOMJKANDNLJ.Add(FAGMGGJEEDO.FOMJKANDNLJ);
		FEDILNGIGIE.Add(FAGMGGJEEDO.FEDILNGIGIE);
		if (FAGMGGJEEDO.PLLAJINEPFL != 0)
		{
			PLLAJINEPFL = FAGMGGJEEDO.PLLAJINEPFL;
		}
		if (FAGMGGJEEDO.FGDGNADJIHP != 0)
		{
			FGDGNADJIHP = FAGMGGJEEDO.FGDGNADJIHP;
		}
		if (FAGMGGJEEDO.LCBNCFJAPKJ != null)
		{
			if (LCBNCFJAPKJ == null)
			{
				OCCKOBLHHPH = new JACGOGHBPJJ();
			}
			OCCKOBLHHPH.MergeFrom(FAGMGGJEEDO.OCCKOBLHHPH);
		}
		HOBKGPGKDHG.Add(FAGMGGJEEDO.HOBKGPGKDHG);
		JMIPCAGLABI.Add(FAGMGGJEEDO.JMIPCAGLABI);
		IDCNCNOKMBJ.Add(FAGMGGJEEDO.IDCNCNOKMBJ);
		GEPGHNDNABH.Add(FAGMGGJEEDO.GEPGHNDNABH);
		MIADLICDLAL.Add(FAGMGGJEEDO.MIADLICDLAL);
		FPFAONOJCMN.Add(FAGMGGJEEDO.FPFAONOJCMN);
		LAIIBBDAGKK.Add(FAGMGGJEEDO.LAIIBBDAGKK);
		IKKJLPEOFBH.Add(FAGMGGJEEDO.IKKJLPEOFBH);
		MKILKOKPPPB.Add(FAGMGGJEEDO.MKILKOKPPPB);
		JBGJNBCDNGN.Add(FAGMGGJEEDO.JBGJNBCDNGN);
		POBBEKHFFNA.Add(FAGMGGJEEDO.POBBEKHFFNA);
		IBHDOLJIJMJ.Add(FAGMGGJEEDO.IBHDOLJIJMJ);
		MGINKANIKKJ.Add(FAGMGGJEEDO.MGINKANIKKJ);
		FBEFOPFPJDE.Add(FAGMGGJEEDO.FBEFOPFPJDE);
		MFELLHDBEPA.Add(FAGMGGJEEDO.MFELLHDBEPA);
		ADHAECMGENO.Add(FAGMGGJEEDO.ADHAECMGENO);
		EOKEOODIFOI.Add(FAGMGGJEEDO.EOKEOODIFOI);
		PBEFPOHPMJA.Add(FAGMGGJEEDO.PBEFPOHPMJA);
		NCPNNOHIEBB.Add(FAGMGGJEEDO.NCPNNOHIEBB);
		DHOKBILLDIO.Add(FAGMGGJEEDO.DHOKBILLDIO);
		FHKCNANFPAN.Add(FAGMGGJEEDO.FHKCNANFPAN);
		GHKHMJCMGNK.Add(FAGMGGJEEDO.GHKHMJCMGNK);
		if (FAGMGGJEEDO.EFDOBKALHCP != null)
		{
			if (EFDOBKALHCP == null)
			{
				IFBNAPHAPGF = new JBJOELMHLFF();
			}
			IFBNAPHAPGF.MergeFrom(FAGMGGJEEDO.IFBNAPHAPGF);
		}
		if (FAGMGGJEEDO.JBHPPBOFEFG != null)
		{
			if (JBHPPBOFEFG == null)
			{
				BGFJIHCIOGM = new GLLNHNCCLAI();
			}
			BGFJIHCIOGM.MergeFrom(FAGMGGJEEDO.BGFJIHCIOGM);
		}
		if (FAGMGGJEEDO.OLFFCCHBKAN != 0L)
		{
			OLFFCCHBKAN = FAGMGGJEEDO.OLFFCCHBKAN;
		}
		if (FAGMGGJEEDO.DDEIPKLLCDB != 0L)
		{
			DDEIPKLLCDB = FAGMGGJEEDO.DDEIPKLLCDB;
		}
		if (FAGMGGJEEDO.IDCDOBMGOKG != 0L)
		{
			IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
		}
		if (FAGMGGJEEDO.BAOEPAKCDLP != 0)
		{
			BAOEPAKCDLP = FAGMGGJEEDO.BAOEPAKCDLP;
		}
		if (FAGMGGJEEDO.LKOIMBIFPLB)
		{
			LKOIMBIFPLB = FAGMGGJEEDO.LKOIMBIFPLB;
		}
		IJDHLPMKCBJ.Add(FAGMGGJEEDO.IJDHLPMKCBJ);
		JMOBANJDNMA.Add(FAGMGGJEEDO.JMOBANJDNMA);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 10u:
				if (KBNBDNMDLNA == null)
				{
					GBAHOHHICCB = new HAMDIOKCGCD();
				}
				NJLELAOLJLP.ReadMessage(GBAHOHHICCB);
				break;
			case 18u:
				if (BFPNPOCNICF == null)
				{
					FFAHJOPCPBL = new HEPJPOBEHLM();
				}
				NJLELAOLJLP.ReadMessage(FFAHJOPCPBL);
				break;
			case 26u:
				if (HOPJPFCAPPA == null)
				{
					NNJELAHPNIH = new JOINEEFKECC();
				}
				NJLELAOLJLP.ReadMessage(NNJELAHPNIH);
				break;
			case 34u:
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, CDJAKNNAJPL);
				break;
			case 42u:
				KMBHFNOKILM.AddEntriesFrom(ref NJLELAOLJLP, ECGMHDLGECG);
				break;
			case 50u:
				OEDBKJOBFPB.AddEntriesFrom(ref NJLELAOLJLP, INFIMCKDEBM);
				break;
			case 58u:
				IGEOMKOHAIJ.AddEntriesFrom(ref NJLELAOLJLP, JMKNKEEDHAE);
				break;
			case 64u:
				OGBKNMDCBFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				MJEEPGAOFKA = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
			case 82u:
				FOMJKANDNLJ.AddEntriesFrom(ref NJLELAOLJLP, JFGAAHCOLJL);
				break;
			case 90u:
				FEDILNGIGIE.AddEntriesFrom(ref NJLELAOLJLP, PDCHCNPMAFO);
				break;
			case 104u:
				PLLAJINEPFL = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				FGDGNADJIHP = NJLELAOLJLP.ReadUInt32();
				break;
			case 122u:
				if (LCBNCFJAPKJ == null)
				{
					OCCKOBLHHPH = new JACGOGHBPJJ();
				}
				NJLELAOLJLP.ReadMessage(OCCKOBLHHPH);
				break;
			case 130u:
				HOBKGPGKDHG.AddEntriesFrom(ref NJLELAOLJLP, IEMHKLLGNMG);
				break;
			case 138u:
				JMIPCAGLABI.AddEntriesFrom(ref NJLELAOLJLP, OJNHLNPPGCB);
				break;
			case 146u:
				IDCNCNOKMBJ.AddEntriesFrom(ref NJLELAOLJLP, LBJHBHGJCDK);
				break;
			case 154u:
				GEPGHNDNABH.AddEntriesFrom(ref NJLELAOLJLP, LKNHNBPFPOB);
				break;
			case 162u:
				MIADLICDLAL.AddEntriesFrom(ref NJLELAOLJLP, DPCOHBEKKNP);
				break;
			case 170u:
				FPFAONOJCMN.AddEntriesFrom(ref NJLELAOLJLP, AIODACEPLGA);
				break;
			case 178u:
				LAIIBBDAGKK.AddEntriesFrom(ref NJLELAOLJLP, PDAFOAPAGED);
				break;
			case 186u:
				IKKJLPEOFBH.AddEntriesFrom(ref NJLELAOLJLP, AIOALNNEOOE);
				break;
			case 194u:
				MKILKOKPPPB.AddEntriesFrom(ref NJLELAOLJLP, OFKNHKMADNH);
				break;
			case 202u:
				JBGJNBCDNGN.AddEntriesFrom(ref NJLELAOLJLP, JIHHHKENOOG);
				break;
			case 210u:
				POBBEKHFFNA.AddEntriesFrom(ref NJLELAOLJLP, GCIBIDOIJCM);
				break;
			case 218u:
				IBHDOLJIJMJ.AddEntriesFrom(ref NJLELAOLJLP, AMBKBCAIPJH);
				break;
			case 226u:
				MGINKANIKKJ.AddEntriesFrom(ref NJLELAOLJLP, BBKBNJNCGJG);
				break;
			case 234u:
				FBEFOPFPJDE.AddEntriesFrom(ref NJLELAOLJLP, CNLEFBNFPBG);
				break;
			case 242u:
				MFELLHDBEPA.AddEntriesFrom(ref NJLELAOLJLP, KNIJEIDKHKC);
				break;
			case 250u:
				ADHAECMGENO.AddEntriesFrom(ref NJLELAOLJLP, LLNGDDGAAPF);
				break;
			case 258u:
				EOKEOODIFOI.AddEntriesFrom(ref NJLELAOLJLP, DDGJGHKMMJL);
				break;
			case 266u:
				PBEFPOHPMJA.AddEntriesFrom(ref NJLELAOLJLP, PFGBGLEFPNN);
				break;
			case 298u:
				NCPNNOHIEBB.AddEntriesFrom(ref NJLELAOLJLP, CFCFMAJENEH);
				break;
			case 306u:
				DHOKBILLDIO.AddEntriesFrom(ref NJLELAOLJLP, HBAHCOCOMKG);
				break;
			case 314u:
				FHKCNANFPAN.AddEntriesFrom(ref NJLELAOLJLP, HBDILFOFDAP);
				break;
			case 330u:
				GHKHMJCMGNK.AddEntriesFrom(ref NJLELAOLJLP, EDLLPEEFMLG);
				break;
			case 338u:
				if (EFDOBKALHCP == null)
				{
					IFBNAPHAPGF = new JBJOELMHLFF();
				}
				NJLELAOLJLP.ReadMessage(IFBNAPHAPGF);
				break;
			case 346u:
				if (JBHPPBOFEFG == null)
				{
					BGFJIHCIOGM = new GLLNHNCCLAI();
				}
				NJLELAOLJLP.ReadMessage(BGFJIHCIOGM);
				break;
			case 352u:
				OLFFCCHBKAN = NJLELAOLJLP.ReadInt64();
				break;
			case 360u:
				DDEIPKLLCDB = NJLELAOLJLP.ReadInt64();
				break;
			case 368u:
				IDCDOBMGOKG = NJLELAOLJLP.ReadInt64();
				break;
			case 376u:
				BAOEPAKCDLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 384u:
				LKOIMBIFPLB = NJLELAOLJLP.ReadBool();
				break;
			case 394u:
				IJDHLPMKCBJ.AddEntriesFrom(ref NJLELAOLJLP, DBGMLADKJKC);
				break;
			case 402u:
				JMOBANJDNMA.AddEntriesFrom(ref NJLELAOLJLP, IGAFBNDJOCD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKHEIDDEGML(EKHEIDDEGML FAGMGGJEEDO)
		: this()
	{
		KBNBDNMDLNA = ((FAGMGGJEEDO.KBNBDNMDLNA != null) ? FAGMGGJEEDO.KBNBDNMDLNA.Clone() : null);
		BFPNPOCNICF = ((FAGMGGJEEDO.BFPNPOCNICF != null) ? FAGMGGJEEDO.BFPNPOCNICF.Clone() : null);
		HOPJPFCAPPA = ((FAGMGGJEEDO.HOPJPFCAPPA != null) ? FAGMGGJEEDO.HOPJPFCAPPA.Clone() : null);
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		KMBHFNOKILM = FAGMGGJEEDO.KMBHFNOKILM.Clone();
		OEDBKJOBFPB = FAGMGGJEEDO.OEDBKJOBFPB.Clone();
		IGEOMKOHAIJ = FAGMGGJEEDO.IGEOMKOHAIJ.Clone();
		HLFNJMDJLOB = FAGMGGJEEDO.HLFNJMDJLOB;
		NIPMIILHIKJ = FAGMGGJEEDO.NIPMIILHIKJ;
		FOMJKANDNLJ = FAGMGGJEEDO.FOMJKANDNLJ.Clone();
		FEDILNGIGIE = FAGMGGJEEDO.FEDILNGIGIE.Clone();
		HKHJMKCCPLL = FAGMGGJEEDO.HKHJMKCCPLL;
		NNLCAHCOCNC = FAGMGGJEEDO.NNLCAHCOCNC;
		LCBNCFJAPKJ = ((FAGMGGJEEDO.LCBNCFJAPKJ != null) ? FAGMGGJEEDO.LCBNCFJAPKJ.Clone() : null);
		HOBKGPGKDHG = FAGMGGJEEDO.HOBKGPGKDHG.Clone();
		JMIPCAGLABI = FAGMGGJEEDO.JMIPCAGLABI.Clone();
		IDCNCNOKMBJ = FAGMGGJEEDO.IDCNCNOKMBJ.Clone();
		GEPGHNDNABH = FAGMGGJEEDO.GEPGHNDNABH.Clone();
		MIADLICDLAL = FAGMGGJEEDO.MIADLICDLAL.Clone();
		FPFAONOJCMN = FAGMGGJEEDO.FPFAONOJCMN.Clone();
		LAIIBBDAGKK = FAGMGGJEEDO.LAIIBBDAGKK.Clone();
		IKKJLPEOFBH = FAGMGGJEEDO.IKKJLPEOFBH.Clone();
		MKILKOKPPPB = FAGMGGJEEDO.MKILKOKPPPB.Clone();
		JBGJNBCDNGN = FAGMGGJEEDO.JBGJNBCDNGN.Clone();
		POBBEKHFFNA = FAGMGGJEEDO.POBBEKHFFNA.Clone();
		IBHDOLJIJMJ = FAGMGGJEEDO.IBHDOLJIJMJ.Clone();
		MGINKANIKKJ = FAGMGGJEEDO.MGINKANIKKJ.Clone();
		FBEFOPFPJDE = FAGMGGJEEDO.FBEFOPFPJDE.Clone();
		MFELLHDBEPA = FAGMGGJEEDO.MFELLHDBEPA.Clone();
		ADHAECMGENO = FAGMGGJEEDO.ADHAECMGENO.Clone();
		EOKEOODIFOI = FAGMGGJEEDO.EOKEOODIFOI.Clone();
		PBEFPOHPMJA = FAGMGGJEEDO.PBEFPOHPMJA.Clone();
		NCPNNOHIEBB = FAGMGGJEEDO.NCPNNOHIEBB.Clone();
		DHOKBILLDIO = FAGMGGJEEDO.DHOKBILLDIO.Clone();
		FHKCNANFPAN = FAGMGGJEEDO.FHKCNANFPAN.Clone();
		GHKHMJCMGNK = FAGMGGJEEDO.GHKHMJCMGNK.Clone();
		EFDOBKALHCP = ((FAGMGGJEEDO.EFDOBKALHCP != null) ? FAGMGGJEEDO.EFDOBKALHCP.Clone() : null);
		JBHPPBOFEFG = ((FAGMGGJEEDO.JBHPPBOFEFG != null) ? FAGMGGJEEDO.JBHPPBOFEFG.Clone() : null);
		OLGEKMIJDJJ = FAGMGGJEEDO.OLGEKMIJDJJ;
		FPIJAIPHBFJ = FAGMGGJEEDO.FPIJAIPHBFJ;
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		HFKKKJOOMBP = FAGMGGJEEDO.HFKKKJOOMBP;
		KODEGJJIKIF = FAGMGGJEEDO.KODEGJJIKIF;
		IJDHLPMKCBJ = FAGMGGJEEDO.IJDHLPMKCBJ.Clone();
		JMOBANJDNMA = FAGMGGJEEDO.JMOBANJDNMA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
