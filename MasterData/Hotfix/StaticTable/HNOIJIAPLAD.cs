using System;
using System.Diagnostics;
using System.IO;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HNOIJIAPLAD : FNJFJGIKAEC, IMessage<HNOIJIAPLAD>, IMessage, IEquatable<HNOIJIAPLAD>, IDeepCloneable<HNOIJIAPLAD>, OCKHJIPBLAO, IDOAFPENDPP
{
	private static readonly MessageParser<HNOIJIAPLAD> MMNJJHHIGGP = new MessageParser<HNOIJIAPLAD>(() => new HNOIJIAPLAD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OCOGDPOFJIB = 2;

	private uint OOJLOAJKAPJ;

	public const int IHILEHLCADF = 3;

	private string AALNFNGBMLP = "";

	public const int GGOECJMOCLC = 4;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int HGMCFLNBGDB = 5;

	private JPKBLHJDOAI MOLCFJMFEBP;

	public const int FMBMGCKALLD = 6;

	private JPKBLHJDOAI JNMOLEMNPNA;

	public const int KIPJKAEHPCH = 7;

	private uint CDAINPGMDFA;

	public const int OGMOJNNENIC = 8;

	private uint FFBJOPNKOIH;

	public const int NJJMOCJAFKB = 9;

	private uint ELCEEBBGMHI;

	public const int HEJOPHNNDJL = 10;

	private uint IJJKDOLLIOD;

	public const int MGOBGABJPAH = 11;

	private uint ECDFHGINCPC;

	public const int LHGKPIBHNME = 12;

	private uint BOEBODCDHDO;

	public const int HGAGINPHCFG = 13;

	private string BKBGFNGEFJB = "";

	public const int EAHPGGOHAKP = 14;

	private static readonly FieldCodec<uint> DHFGLENEDIO = FieldCodec.ForUInt32(114u);

	private readonly RepeatedField<uint> NCHJBALGMDM = new RepeatedField<uint>();

	public const int DGBDNODLHHN = 15;

	private static readonly MapField<uint, uint>.Codec LJCDJPGBFFG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 122u);

	private readonly MapField<uint, uint> BACCFAGOGJK = new MapField<uint, uint>();

	public const int KCHOHIOIEMK = 16;

	private uint JNGMPMPOBIA;

	public const int OKICEABCEFE = 17;

	private static readonly MapField<uint, uint>.Codec HNCOFIFPPPD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 138u);

	private readonly MapField<uint, uint> ILNNFCIDBEF = new MapField<uint, uint>();

	public const int NIENLOCAKDI = 18;

	private static readonly FieldCodec<uint> NDJNPDOKELB = FieldCodec.ForUInt32(146u);

	private readonly RepeatedField<uint> HHCFKFIIPCL = new RepeatedField<uint>();

	public const int JMFFFACPJCO = 19;

	private static readonly MapField<uint, uint>.Codec GCKFNFHCEDE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 154u);

	private readonly MapField<uint, uint> KEMJBLPNGLD = new MapField<uint, uint>();

	public const int MBKDANLEPDK = 20;

	private int GCMIOPOCHGH;

	public const int LAOJEEIEHCM = 21;

	private int FHIMPALFIBN;

	public const int PLBMIOMDHFJ = 22;

	private uint GDOBJGIHIJM;

	public const int NHMEGMHKNFA = 23;

	private uint AOBDCAKKLIN;

	public const int BNBIFCDFCHB = 24;

	private uint AIAMMJACCME;

	public const int JJPCGMOCPEN = 25;

	private string HHBILMIFPBH = "";

	public const int BNFONOGNBLO = 26;

	private uint CPJBBGKDHLD;

	public const int GIAKEIEAIGE = 27;

	private uint PLIGHNEFBGL;

	public const int PCJGALDBIOO = 28;

	private uint EFLADMHKFFN;

	public const int EHGOONMNPLK = 29;

	private uint JGONLFGKABA;

	public const int HEFKLEJIGFI = 30;

	private uint OGGELPJGJLF;

	public const int AJCHOGKCGEK = 31;

	private int PCEBLLJCGLI;

	public const int ALPLJNPAJBG = 32;

	private int EHLGODFHJOF;

	public const int COHCOIGGPDE = 33;

	private string BPFFMKIDBIP = "";

	public const int GHBONBBABKK = 34;

	private uint PGKMFPHDKBG;

	public const int LMEKIIGLDAH = 35;

	private string JBJDEJKKOMM = "";

	public const int PHIIKLAKEAI = 36;

	private uint AIAACPAMLNA;

	public const int OECAILGDAMM = 37;

	private uint CNCONOPMGFL;

	public const int IFPOPKIOLGK = 38;

	private bool INHFDOOGAAD;

	public const int GEGJMBCEPAL = 39;

	private uint BHDGAKOCIKD;

	public const int FABHOKODGJA = 40;

	private uint CDDJMGONAOH;

	public const int EDACIBHIEPJ = 41;

	private uint MBGKLMICCGA;

	public const int CIHHEBMIMAN = 42;

	private int MOPLCCJGFIO;

	public const int OIPPGAIAMHI = 43;

	private string GDLAOKBANLI = "";

	public const int CCFJLFNJKJK = 44;

	private bool PJPPLCEJPFO;

	public const int AFJCLLOINFG = 45;

	private uint GNKFDKJFKOP;

	public const int DOLGAPKAKML = 46;

	private uint OOBBPCFMHLA;

	public const int FIIGDKMNEHC = 47;

	private static readonly FieldCodec<int> MBGGPOKOMNB = FieldCodec.ForInt32(378u);

	private readonly RepeatedField<int> PPFNCIJMMOD = new RepeatedField<int>();

	public const int OOBICIGAKJI = 48;

	private uint OPDKOBPKDNK;

	public const int NLPEAHIOBBA = 49;

	private MEGLKEEKOOK JDAGIKLDCGH;

	public const int BGGPFGBMKHA = 50;

	private HPAOFLCNNBM MKEMIOIDLAH;

	public const int DIKIHJEHFJE = 51;

	private string JMKMLMOGNJM = "";

	public const int DEJEHPOMLBK = 52;

	private int ANMFKEDLKPK;

	public const int BBILDPNJPAO = 53;

	private int GLHKGOMDKGG;

	public const int HFNHAMODGGJ = 54;

	private static readonly FieldCodec<int> DNALIBAFJFA = FieldCodec.ForInt32(434u);

	private readonly RepeatedField<int> PDALLJAJBDJ = new RepeatedField<int>();

	public const int DFKDEGABFKI = 55;

	private string EMPBPMOOLNK = "";

	public const int BNHOEAGJMBJ = 56;

	private int NMFKNDNHHCC;

	public const int LKHGOPKOCJF = 57;

	private string IADOAJJOLFO = "";

	public const int ADHDGONNGHI = 58;

	private static readonly FieldCodec<int> PLEPPJBKPKN = FieldCodec.ForInt32(466u);

	private readonly RepeatedField<int> FICNLCKMJGP = new RepeatedField<int>();

	public const int NJIJEALCFEB = 59;

	private uint EOLOMDFACFO;

	public const int MKINLEFMLBB = 60;

	private string CPEKOKNOFBG = "";

	public const int BKMCMNKAKCI = 61;

	private bool MPGBCHIMBLL;

	public const int JMKMIEBMKJN = 62;

	private bool KIMMOANMFJH;

	public const int LBIPDLKGJOP = 63;

	private static readonly FieldCodec<uint> CPPFBCOOINK = FieldCodec.ForUInt32(506u);

	private readonly RepeatedField<uint> JCGDPHONNBI = new RepeatedField<uint>();

	public const int GLOAABHFKNF = 64;

	private static readonly MapField<uint, uint>.Codec MGMICIBJJFD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 514u);

	private readonly MapField<uint, uint> ODEGCOCIJNP = new MapField<uint, uint>();

	public const int LIPDPPIJFFG = 65;

	private uint HHAIOLMKAEI;

	public const int ACBALGKDKEA = 66;

	private uint ONNKEEGJMJF;

	public const int GABHCBFHLNI = 67;

	private uint FJDPPIALFCI;

	public const int IJKBIOAAIML = 68;

	private uint IOHKKPMAOMA;

	public const int FAAFBBFMMLO = 69;

	private uint LKFLOPNJNKL;

	public const int HCLLKDMIALL = 70;

	private uint LGFKGBCOFNK;

	public const int DKALOBMHJOG = 71;

	private uint PNLJDEMCDOA;

	public const int KGGKNIFGKGD = 72;

	private uint GCGNEJGBBLF;

	public const int COCPBCPPEOE = 73;

	private uint INEMOJHGJGC;

	public const int ILMCHHHEGMI = 74;

	private string BKAOGDCAIDK = "";

	public const int AEIPHGFFHMC = 75;

	private static readonly FieldCodec<double> IIELNNEHFIF = FieldCodec.ForDouble(602u);

	private readonly RepeatedField<double> OECEJEKBLOI = new RepeatedField<double>();

	public const int LMACLDKBADO = 76;

	private string BCMBLODIPFP = "";

	public const int COBECHPIHBD = 77;

	private string CELBLOMOGOG = "";

	public const int HMBLAJIBMLI = 78;

	private double OMKDIEJMIBE;

	public const int MILIJLBCPGH = 79;

	private bool OMJCMNNHCKF;

	public const int BCONCLLNLLN = 80;

	private bool OPCHAOJJNMP;

	public const int ACGKEENHNHI = 81;

	private bool GEHENNCHNMI;

	public const int ODDHCOKAGHO = 82;

	private bool HHLAFIDPGAD;

	public const int MLEDIAPDFHC = 83;

	private uint HNFLBPLOMCC;

	public const int DMNFFGPCFOH = 84;

	private int LDHCAPLAGEK;

	public const int MCCLLEMMGIG = 85;

	private uint PDLCLFKEOOF;

	public const int GDGOCBCDPBM = 86;

	private bool EEHGHFAJIID;

	public const int HJDLGNPDMFG = 87;

	private uint AALCMJAFDNG;

	public const int NJJHBFHHIOP = 88;

	private int PNPHPPMMNOA;

	public const int NJELEPBNPGE = 89;

	private static readonly FieldCodec<int> HDHIIENAEIJ = FieldCodec.ForInt32(714u);

	private readonly RepeatedField<int> DNMEFMPMEBJ = new RepeatedField<int>();

	public const int MEGHGIKNGNE = 90;

	private bool DPCNMEMOCLE;

	public const int KOOPBAADNLO = 91;

	private int KKBCLIFEBKF;

	public const int GNKNMINCKKI = 92;

	private double NGIFICILFGI;

	public const int PIDKBBLHBBI = 93;

	private bool NBPEMHGJDKJ;

	public const int FAPBABPMLAK = 94;

	private uint JOHKHCEIHIJ;

	public const int AKMKPDKHCGE = 95;

	private uint JCMHMMAOFIA;

	public const int BLAIABFEKBG = 96;

	private uint NJJEBJONDDG;

	public const int IMLOBAEFJDK = 97;

	private int BFGPMALFIOO;

	public const int ENDAKEMDOOB = 98;

	private int GBCFPPBNKKK;

	public const int AMBDBKJBFMN = 99;

	private int CONOCKKKECG;

	public const int BMNCJIOLBFJ = 100;

	private int GBANFAABBEP;

	public const int DEDLBMJNDGD = 101;

	private int FBDAEMBJPLF;

	public const int LGIBIMJJFEM = 102;

	private string MEGFKIACOFE = "";

	public const int CLEFOAPFBIL = 103;

	private bool OEEKPGNCEFI;

	public const int DILDEMGLDNL = 104;

	private double HNNJCFJEKMA;

	public const int COANLJOHGOM = 105;

	private int HDFKJNCKPLH;

	public const int CABCNIEAEFH = 106;

	private int AGLLKKCNMPI;

	public const int KKNEBMHKCIG = 107;

	private uint GALEIMEBJKN;

	public const int JNJHPEKPBMD = 108;

	private static readonly FieldCodec<uint> BLOKJGIBAAL = FieldCodec.ForUInt32(866u);

	private readonly RepeatedField<uint> FMGBGCJJDJD = new RepeatedField<uint>();

	public const int CHAHNOHJMGK = 109;

	private static readonly FieldCodec<uint> FDKKEEOPDOM = FieldCodec.ForUInt32(874u);

	private readonly RepeatedField<uint> LBBEDCOCOJG = new RepeatedField<uint>();

	public const int MKCJEJPHAMD = 110;

	private uint CHALFLKKIKN;

	public const int BCDBJPCHKHJ = 111;

	private string IPNGJLBNHIB = "";

	public const int BBIMAEJGNGB = 112;

	private int NIKNGKAAJMI;

	public const int GBOFBLJIJBM = 113;

	private static readonly FieldCodec<int> FJIPKGFGCOJ = FieldCodec.ForInt32(906u);

	private readonly RepeatedField<int> CIFIKOIBBKE = new RepeatedField<int>();

	public const int ECBNEAHBLBO = 114;

	private int NABHNHLHEGN;

	public const int BGFBNPFNIAH = 115;

	private uint ILMEPDNLMAL;

	public const int FIENJAMMKCE = 116;

	private static readonly FieldCodec<uint> GGDLFKIIFEH = FieldCodec.ForUInt32(930u);

	private readonly RepeatedField<uint> BIAFDBJFJMC = new RepeatedField<uint>();

	public bool COMLDAPOLHC = true;

	private string JNANKEPGOAA;

	private string GBEACIFBLIM;

	private string OAAJHHACGBF;

	private string AFBJODFPEHL;

	private HHJMIOFNAOC BCBKBJOMFPC;

	private bool NLEPCAMPMMN;

	[DebuggerNonUserCode]
	public static MessageParser<HNOIJIAPLAD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint KOIMMNKCGEE
	{
		get
		{
			return OOJLOAJKAPJ;
		}
		set
		{
			OOJLOAJKAPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string FKDGELDHGHP
	{
		get
		{
			return AALNFNGBMLP;
		}
		set
		{
			AALNFNGBMLP = ProtoPreconditions.CheckNotNull(value, "value");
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
	public JPKBLHJDOAI HGJOJJNDECG
	{
		get
		{
			return MOLCFJMFEBP;
		}
		set
		{
			MOLCFJMFEBP = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CKODOHIKMIF
	{
		get
		{
			return JNMOLEMNPNA;
		}
		set
		{
			JNMOLEMNPNA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EOKOKEOPBGK
	{
		get
		{
			return CDAINPGMDFA;
		}
		set
		{
			CDAINPGMDFA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MFLGAMGFFAL
	{
		get
		{
			return FFBJOPNKOIH;
		}
		set
		{
			FFBJOPNKOIH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KLAEPHABIBA
	{
		get
		{
			return ELCEEBBGMHI;
		}
		set
		{
			ELCEEBBGMHI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FKNGKMICFOJ
	{
		get
		{
			return IJJKDOLLIOD;
		}
		set
		{
			IJJKDOLLIOD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JKGCDHFGLEF
	{
		get
		{
			return BOEBODCDHDO;
		}
		set
		{
			BOEBODCDHDO = value;
		}
	}

	[DebuggerNonUserCode]
	public string PKINGNJCLPE
	{
		get
		{
			return BKBGFNGEFJB;
		}
		set
		{
			BKBGFNGEFJB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IIHDGNAOLPM => NCHJBALGMDM;

	[DebuggerNonUserCode]
	public MapField<uint, uint> KMKKPPIPBCC => BACCFAGOGJK;

	[DebuggerNonUserCode]
	public uint CPNDFIDKOMJ
	{
		get
		{
			return JNGMPMPOBIA;
		}
		set
		{
			JNGMPMPOBIA = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> IDOLKBAMHEF => ILNNFCIDBEF;

	[DebuggerNonUserCode]
	public RepeatedField<uint> HFPOANJEDIB => HHCFKFIIPCL;

	[DebuggerNonUserCode]
	public MapField<uint, uint> FAGNPEBEBKC => KEMJBLPNGLD;

	[DebuggerNonUserCode]
	public int NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public int FPFKPDKPDHO
	{
		get
		{
			return FHIMPALFIBN;
		}
		set
		{
			FHIMPALFIBN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MDOHJIEDHKB
	{
		get
		{
			return GDOBJGIHIJM;
		}
		set
		{
			GDOBJGIHIJM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EGJDDMCBANP
	{
		get
		{
			return AOBDCAKKLIN;
		}
		set
		{
			AOBDCAKKLIN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CMMIDOMAAOA
	{
		get
		{
			return AIAMMJACCME;
		}
		set
		{
			AIAMMJACCME = value;
		}
	}

	[DebuggerNonUserCode]
	public string PPGDKONNEKJ
	{
		get
		{
			return HHBILMIFPBH;
		}
		set
		{
			HHBILMIFPBH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint EBIJGBFLIBJ
	{
		get
		{
			return CPJBBGKDHLD;
		}
		set
		{
			CPJBBGKDHLD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AELHPPBOCHM
	{
		get
		{
			return PLIGHNEFBGL;
		}
		set
		{
			PLIGHNEFBGL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JDNOFBGFBPL
	{
		get
		{
			return EFLADMHKFFN;
		}
		set
		{
			EFLADMHKFFN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DEEHHMGDHMB
	{
		get
		{
			return JGONLFGKABA;
		}
		set
		{
			JGONLFGKABA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OONHNGBFGMI
	{
		get
		{
			return OGGELPJGJLF;
		}
		set
		{
			OGGELPJGJLF = value;
		}
	}

	[DebuggerNonUserCode]
	public int KBHILBENCGE
	{
		get
		{
			return PCEBLLJCGLI;
		}
		set
		{
			PCEBLLJCGLI = value;
		}
	}

	[DebuggerNonUserCode]
	public int FGEBFJNKIGP
	{
		get
		{
			return EHLGODFHJOF;
		}
		set
		{
			EHLGODFHJOF = value;
		}
	}

	[DebuggerNonUserCode]
	public string KBCKJBBCBNM
	{
		get
		{
			return BPFFMKIDBIP;
		}
		set
		{
			BPFFMKIDBIP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint PMNHHPFICLO
	{
		get
		{
			return PGKMFPHDKBG;
		}
		set
		{
			PGKMFPHDKBG = value;
		}
	}

	[DebuggerNonUserCode]
	public string LOJDGHMDKOG
	{
		get
		{
			return JBJDEJKKOMM;
		}
		set
		{
			JBJDEJKKOMM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint PJMAGDIMLGE
	{
		get
		{
			return AIAACPAMLNA;
		}
		set
		{
			AIAACPAMLNA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DOHLBIOGOFE
	{
		get
		{
			return CNCONOPMGFL;
		}
		set
		{
			CNCONOPMGFL = value;
		}
	}

	[DebuggerNonUserCode]
	public bool LGIMDHHLABA
	{
		get
		{
			return INHFDOOGAAD;
		}
		set
		{
			INHFDOOGAAD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MIBKKGLOEFK
	{
		get
		{
			return BHDGAKOCIKD;
		}
		set
		{
			BHDGAKOCIKD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MGFPLMPLCFH
	{
		get
		{
			return CDDJMGONAOH;
		}
		set
		{
			CDDJMGONAOH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BCGNDGLJCFK
	{
		get
		{
			return MBGKLMICCGA;
		}
		set
		{
			MBGKLMICCGA = value;
		}
	}

	[DebuggerNonUserCode]
	public int LONGGHLNLAA
	{
		get
		{
			return MOPLCCJGFIO;
		}
		set
		{
			MOPLCCJGFIO = value;
		}
	}

	[DebuggerNonUserCode]
	public string JEILEFJDOIL
	{
		get
		{
			return GDLAOKBANLI;
		}
		set
		{
			GDLAOKBANLI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool CDNMGOFJLJB
	{
		get
		{
			return PJPPLCEJPFO;
		}
		set
		{
			PJPPLCEJPFO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OLPLGBLGLOI
	{
		get
		{
			return GNKFDKJFKOP;
		}
		set
		{
			GNKFDKJFKOP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PCPCHNNNNKN
	{
		get
		{
			return OOBBPCFMHLA;
		}
		set
		{
			OOBBPCFMHLA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> NMPNMHNLPGE => PPFNCIJMMOD;

	[DebuggerNonUserCode]
	public uint JAKMGNOKHMP
	{
		get
		{
			return OPDKOBPKDNK;
		}
		set
		{
			OPDKOBPKDNK = value;
		}
	}

	[DebuggerNonUserCode]
	public MEGLKEEKOOK IPAAIIGIIAF
	{
		get
		{
			return JDAGIKLDCGH;
		}
		set
		{
			JDAGIKLDCGH = value;
		}
	}

	[DebuggerNonUserCode]
	public HPAOFLCNNBM KJBBMPMNNEI
	{
		get
		{
			return MKEMIOIDLAH;
		}
		set
		{
			MKEMIOIDLAH = value;
		}
	}

	[DebuggerNonUserCode]
	public string LAKBADFFOKM
	{
		get
		{
			return JMKMLMOGNJM;
		}
		set
		{
			JMKMLMOGNJM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int IFDJGLHIPEG
	{
		get
		{
			return ANMFKEDLKPK;
		}
		set
		{
			ANMFKEDLKPK = value;
		}
	}

	[DebuggerNonUserCode]
	public int HBOMHICAAFK
	{
		get
		{
			return GLHKGOMDKGG;
		}
		set
		{
			GLHKGOMDKGG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> KHFCPGFGDCA => PDALLJAJBDJ;

	[DebuggerNonUserCode]
	public string EOAHDBNEGHC
	{
		get
		{
			return EMPBPMOOLNK;
		}
		set
		{
			EMPBPMOOLNK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int INAAOFEJGHB
	{
		get
		{
			return NMFKNDNHHCC;
		}
		set
		{
			NMFKNDNHHCC = value;
		}
	}

	[DebuggerNonUserCode]
	public string GAEOPFIDAKL
	{
		get
		{
			return IADOAJJOLFO;
		}
		set
		{
			IADOAJJOLFO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> OAHPONOJEMC => FICNLCKMJGP;

	[DebuggerNonUserCode]
	public uint PPDCOPPPEGD
	{
		get
		{
			return EOLOMDFACFO;
		}
		set
		{
			EOLOMDFACFO = value;
		}
	}

	[DebuggerNonUserCode]
	public string INHCFKICBGD
	{
		get
		{
			return CPEKOKNOFBG;
		}
		set
		{
			CPEKOKNOFBG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool IBNFNEBOHML
	{
		get
		{
			return MPGBCHIMBLL;
		}
		set
		{
			MPGBCHIMBLL = value;
		}
	}

	[DebuggerNonUserCode]
	public bool HCLMNMFDEMI
	{
		get
		{
			return KIMMOANMFJH;
		}
		set
		{
			KIMMOANMFJH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> FFLGBKEPDHK => JCGDPHONNBI;

	[DebuggerNonUserCode]
	public MapField<uint, uint> DCNBOMNPDGD => ODEGCOCIJNP;

	[DebuggerNonUserCode]
	public uint FFLEPPPIBHJ
	{
		get
		{
			return HHAIOLMKAEI;
		}
		set
		{
			HHAIOLMKAEI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PCLJNBCNCHF
	{
		get
		{
			return ONNKEEGJMJF;
		}
		set
		{
			ONNKEEGJMJF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JMCLMDMFAND
	{
		get
		{
			return FJDPPIALFCI;
		}
		set
		{
			FJDPPIALFCI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JPCNIMAMLFO
	{
		get
		{
			return IOHKKPMAOMA;
		}
		set
		{
			IOHKKPMAOMA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MHICGKPLJPM
	{
		get
		{
			return LKFLOPNJNKL;
		}
		set
		{
			LKFLOPNJNKL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DCKHJEPAPOG
	{
		get
		{
			return LGFKGBCOFNK;
		}
		set
		{
			LGFKGBCOFNK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EFFGKOPENII
	{
		get
		{
			return PNLJDEMCDOA;
		}
		set
		{
			PNLJDEMCDOA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FKAKKHFICMI
	{
		get
		{
			return GCGNEJGBBLF;
		}
		set
		{
			GCGNEJGBBLF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint COIGNOJOHPC
	{
		get
		{
			return INEMOJHGJGC;
		}
		set
		{
			INEMOJHGJGC = value;
		}
	}

	[DebuggerNonUserCode]
	public string LGDNAJAPDHE
	{
		get
		{
			return BKAOGDCAIDK;
		}
		set
		{
			BKAOGDCAIDK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> OEEMCFIKHOM => OECEJEKBLOI;

	[DebuggerNonUserCode]
	public string DDNMMBHCDAI
	{
		get
		{
			return BCMBLODIPFP;
		}
		set
		{
			BCMBLODIPFP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EMEGFAMHCCF
	{
		get
		{
			return CELBLOMOGOG;
		}
		set
		{
			CELBLOMOGOG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public double JACEIEDLMBP
	{
		get
		{
			return OMKDIEJMIBE;
		}
		set
		{
			OMKDIEJMIBE = value;
		}
	}

	[DebuggerNonUserCode]
	public bool MAGLOJKJJHB
	{
		get
		{
			return OMJCMNNHCKF;
		}
		set
		{
			OMJCMNNHCKF = value;
		}
	}

	[DebuggerNonUserCode]
	public bool DCDLMDBBFAH
	{
		get
		{
			return OPCHAOJJNMP;
		}
		set
		{
			OPCHAOJJNMP = value;
		}
	}

	[DebuggerNonUserCode]
	public bool PHIKMACEOJC
	{
		get
		{
			return GEHENNCHNMI;
		}
		set
		{
			GEHENNCHNMI = value;
		}
	}

	[DebuggerNonUserCode]
	public bool HPKCFEEBFDF
	{
		get
		{
			return HHLAFIDPGAD;
		}
		set
		{
			HHLAFIDPGAD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HBDLKHOOLFF
	{
		get
		{
			return HNFLBPLOMCC;
		}
		set
		{
			HNFLBPLOMCC = value;
		}
	}

	[DebuggerNonUserCode]
	public int KMFAKHNMPGJ
	{
		get
		{
			return LDHCAPLAGEK;
		}
		set
		{
			LDHCAPLAGEK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HFCDCOABCDO
	{
		get
		{
			return PDLCLFKEOOF;
		}
		set
		{
			PDLCLFKEOOF = value;
		}
	}

	[DebuggerNonUserCode]
	public bool DOKBLABPNID
	{
		get
		{
			return EEHGHFAJIID;
		}
		set
		{
			EEHGHFAJIID = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HBANBFINADP
	{
		get
		{
			return AALCMJAFDNG;
		}
		set
		{
			AALCMJAFDNG = value;
		}
	}

	[DebuggerNonUserCode]
	public int PFIHIPFBJPN
	{
		get
		{
			return PNPHPPMMNOA;
		}
		set
		{
			PNPHPPMMNOA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> GMJKMJDHHDI => DNMEFMPMEBJ;

	[DebuggerNonUserCode]
	public bool KCNKKOCJPAN
	{
		get
		{
			return DPCNMEMOCLE;
		}
		set
		{
			DPCNMEMOCLE = value;
		}
	}

	[DebuggerNonUserCode]
	public int JDKOBKHPMNP
	{
		get
		{
			return KKBCLIFEBKF;
		}
		set
		{
			KKBCLIFEBKF = value;
		}
	}

	[DebuggerNonUserCode]
	public double GFICBGBFDJC
	{
		get
		{
			return NGIFICILFGI;
		}
		set
		{
			NGIFICILFGI = value;
		}
	}

	[DebuggerNonUserCode]
	public bool NGDDOMMHHAA
	{
		get
		{
			return NBPEMHGJDKJ;
		}
		set
		{
			NBPEMHGJDKJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JBGHEACNBPL
	{
		get
		{
			return JOHKHCEIHIJ;
		}
		set
		{
			JOHKHCEIHIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CEFKFDLLBIK
	{
		get
		{
			return JCMHMMAOFIA;
		}
		set
		{
			JCMHMMAOFIA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HPOMACBONJI
	{
		get
		{
			return NJJEBJONDDG;
		}
		set
		{
			NJJEBJONDDG = value;
		}
	}

	[DebuggerNonUserCode]
	public int GAFOCGPFANB
	{
		get
		{
			return BFGPMALFIOO;
		}
		set
		{
			BFGPMALFIOO = value;
		}
	}

	[DebuggerNonUserCode]
	public int KIJEOHHPNNB
	{
		get
		{
			return GBCFPPBNKKK;
		}
		set
		{
			GBCFPPBNKKK = value;
		}
	}

	[DebuggerNonUserCode]
	public int AOLKCFLGJCI
	{
		get
		{
			return CONOCKKKECG;
		}
		set
		{
			CONOCKKKECG = value;
		}
	}

	[DebuggerNonUserCode]
	public int IIBEEHBKFDG
	{
		get
		{
			return GBANFAABBEP;
		}
		set
		{
			GBANFAABBEP = value;
		}
	}

	[DebuggerNonUserCode]
	public int EOIJGNMFBBG
	{
		get
		{
			return FBDAEMBJPLF;
		}
		set
		{
			FBDAEMBJPLF = value;
		}
	}

	[DebuggerNonUserCode]
	public string LKHHCOPGFMP
	{
		get
		{
			return MEGFKIACOFE;
		}
		set
		{
			MEGFKIACOFE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool FHKBAMLPNOG
	{
		get
		{
			return OEEKPGNCEFI;
		}
		set
		{
			OEEKPGNCEFI = value;
		}
	}

	[DebuggerNonUserCode]
	public double PNDCELNFDPL
	{
		get
		{
			return HNNJCFJEKMA;
		}
		set
		{
			HNNJCFJEKMA = value;
		}
	}

	[DebuggerNonUserCode]
	public int LKIHBHPKLGA
	{
		get
		{
			return HDFKJNCKPLH;
		}
		set
		{
			HDFKJNCKPLH = value;
		}
	}

	[DebuggerNonUserCode]
	public int PAMPPKANCML
	{
		get
		{
			return AGLLKKCNMPI;
		}
		set
		{
			AGLLKKCNMPI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LDEFEAMDDEL
	{
		get
		{
			return GALEIMEBJKN;
		}
		set
		{
			GALEIMEBJKN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BMEACNGCOKB => FMGBGCJJDJD;

	[DebuggerNonUserCode]
	public RepeatedField<uint> LNJMKFILNNF => LBBEDCOCOJG;

	[DebuggerNonUserCode]
	public uint LHKBDOEFNOM
	{
		get
		{
			return CHALFLKKIKN;
		}
		set
		{
			CHALFLKKIKN = value;
		}
	}

	[DebuggerNonUserCode]
	public string DDOKMDAENBO
	{
		get
		{
			return IPNGJLBNHIB;
		}
		set
		{
			IPNGJLBNHIB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int LNHFAFFEPHL
	{
		get
		{
			return NIKNGKAAJMI;
		}
		set
		{
			NIKNGKAAJMI = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FEFGJIJLBMB => CIFIKOIBBKE;

	[DebuggerNonUserCode]
	public int JGIFIEKGKOG
	{
		get
		{
			return NABHNHLHEGN;
		}
		set
		{
			NABHNHLHEGN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CAJHINBCBEJ
	{
		get
		{
			return ILMEPDNLMAL;
		}
		set
		{
			ILMEPDNLMAL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> COBCAIFNHMH => BIAFDBJFJMC;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DDEBGGPJONC => KOIMMNKCGEE;

	public string CLPIBAHMDDP => FKDGELDHGHP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI NBJGJHLOPNJ => HGJOJJNDECG;

	public JPKBLHJDOAI JAHKKHCNIIK => CKODOHIKMIF;

	public uint PLNDMPOOKLH => EOKOKEOPBGK;

	public uint IMEAODHGMCO => MFLGAMGFFAL;

	public uint JNELCBJGAKC => KLAEPHABIBA;

	public uint FMKLGIOCNFD => FKNGKMICFOJ;

	public uint GOLBJICPKEE => LDGIGHCJCIM;

	public uint IGKFAOEJFEI => JKGCDHFGLEF;

	public string HNKMHNBCDNL => PKINGNJCLPE;

	public RepeatedField<uint> EODFAJBFABI => IIHDGNAOLPM;

	public MapField<uint, uint> DFIPPKOLGFJ => KMKKPPIPBCC;

	public uint IMAICEODEPA => CPNDFIDKOMJ;

	public MapField<uint, uint> DLKLPJDAMBJ => IDOLKBAMHEF;

	public RepeatedField<uint> PMFMDMBAMLB => HFPOANJEDIB;

	public MapField<uint, uint> POADAGNMMJL => FAGNPEBEBKC;

	public int PAPJDGEPNMB => NLCEOGLCJCH;

	public int OECMNJCCHKC => FPFKPDKPDHO;

	public uint FABGJIGAPIE => MDOHJIEDHKB;

	public uint OFPNIJOJJPE => EGJDDMCBANP;

	public uint HOODCNOPKON => CMMIDOMAAOA;

	public string NKLOIHCAJOG => PPGDKONNEKJ;

	public uint DABMILPHGHA => EBIJGBFLIBJ;

	public uint OJPEGHCNPIP => AELHPPBOCHM;

	public uint DMMNFLJHMCE => JDNOFBGFBPL;

	public uint BDJMJJMOJBK => DEEHHMGDHMB;

	public uint NHBHIGPEDDC => OONHNGBFGMI;

	public int FJNCGPKEJGE => KBHILBENCGE;

	public int IOCLNOFLAEL => FGEBFJNKIGP;

	public string ELCJMHEJFIJ => KBCKJBBCBNM;

	public uint DEJCPNDDMDJ => PMNHHPFICLO;

	public string AAKDHBCAAGE => LOJDGHMDKOG;

	public uint ECFFFEBMAJB => PJMAGDIMLGE;

	public uint IMCKOCNKAED => DOHLBIOGOFE;

	public bool CMLMODPNBMM => LGIMDHHLABA;

	public uint GDPNEMMBNKC => MIBKKGLOEFK;

	public uint HCJLBGFKGGC => MGFPLMPLCFH;

	public uint APHNAKNEGED => BCGNDGLJCFK;

	public int KHBGCNEHCKJ => LONGGHLNLAA;

	public string LJNHDHLPJNO => JEILEFJDOIL;

	public bool ECEOMBDGKLI => CDNMGOFJLJB;

	public uint MOFKELKINND => OLPLGBLGLOI;

	public uint ALJGEACFGAG => PCPCHNNNNKN;

	public RepeatedField<int> IMBIMBAHBLL => NMPNMHNLPGE;

	public uint IALDFLCHACM => JAKMGNOKHMP;

	public MEGLKEEKOOK MAOBCMLMBNE => IPAAIIGIIAF;

	public HPAOFLCNNBM ABAGKGKPCMM => KJBBMPMNNEI;

	public string AGBAHMECILD => LAKBADFFOKM;

	public int FMGPKLBEELH => IFDJGLHIPEG;

	public int LNJDKNAAIAJ => HBOMHICAAFK;

	public RepeatedField<int> IFMOJNCBAEO => KHFCPGFGDCA;

	public string MGIDDEHPEML => EOAHDBNEGHC;

	public int LOCIMMIMIMO => INAAOFEJGHB;

	public string JNLMCCGHBLL => GAEOPFIDAKL;

	public RepeatedField<int> EEEDOEHPJME => OAHPONOJEMC;

	public uint PPDNOMMJDAP => PPDCOPPPEGD;

	public string EPNPGDDBFMD => INHCFKICBGD;

	public bool OAFKPJCJNEL => IBNFNEBOHML;

	public bool OEGHGOLCLPG => HCLMNMFDEMI;

	public RepeatedField<uint> HGJOHHEJJIH => FFLGBKEPDHK;

	public MapField<uint, uint> AKMOGJKMKAM => DCNBOMNPDGD;

	public uint NEBFFEHLCFC => FFLEPPPIBHJ;

	public uint JFBEIMIBHPP => PCLJNBCNCHF;

	public uint LEEIOEODMJG => JMCLMDMFAND;

	public uint HKJMPPKDFGE => JPCNIMAMLFO;

	public uint BBGANPKCCHJ => MHICGKPLJPM;

	public uint BJCLDOAMCNB => DCKHJEPAPOG;

	public uint PJLOPONPKNB => EFFGKOPENII;

	public uint AEKEJJMGOAH => FKAKKHFICMI;

	public uint PNGLPEHOINE => COIGNOJOHPC;

	public string NMKKMNKICBD => LGDNAJAPDHE;

	public RepeatedField<double> DJKMEPDLHDA => OEEMCFIKHOM;

	public string EGGHLGNKJEJ => DDNMMBHCDAI;

	public string EGFFKCGHKKG => EMEGFAMHCCF;

	public double ALAKEKDGMOG => JACEIEDLMBP;

	public bool JMHNECIFMDE => MAGLOJKJJHB;

	public bool JJGDADDBJKG => DCDLMDBBFAH;

	public bool GJOFHADAGJN => PHIKMACEOJC;

	public bool IOBAIHOOCDJ => HPKCFEEBFDF;

	public uint CBJELKJFKKC => HBDLKHOOLFF;

	public int GOCLMJMHKDP => KMFAKHNMPGJ;

	public uint FINECPAPKOM => HFCDCOABCDO;

	public bool CBHCDMJBLJD => DOKBLABPNID;

	public uint KNGIGMINNKK => HBANBFINADP;

	public int EDLIDJBHFBE => PFIHIPFBJPN;

	public RepeatedField<int> MFHLBJHAHLA => GMJKMJDHHDI;

	public bool BIGDMKLOFBP => KCNKKOCJPAN;

	public int AGMBBAAGPLA => JDKOBKHPMNP;

	public double JEJKDIPAFBO => GFICBGBFDJC;

	public bool LGLHBOHHOHK => NGDDOMMHHAA;

	public uint FGNHJGPCEKI => JBGHEACNBPL;

	public uint HKAFPCNCPLD => CEFKFDLLBIK;

	public uint BPMEBKILGKM => HPOMACBONJI;

	public int KHBPIGJBKIP => GAFOCGPFANB;

	public int FHCNNHCPNPE => KIJEOHHPNNB;

	public int PGGCEPKIMON => AOLKCFLGJCI;

	public int IPMJLMKAEGL => IIBEEHBKFDG;

	public int MBEHNBHLCFN => EOIJGNMFBBG;

	public string KJJNKJAAKIB => LKHHCOPGFMP;

	public bool DHCGAPFEDMD => FHKBAMLPNOG;

	public double HDFFCAMHBKO => PNDCELNFDPL;

	public int AINGHICAGKC => LKIHBHPKLGA;

	public int PJICELFFDAC => PAMPPKANCML;

	public uint LEONCGGKOMH => LDEFEAMDDEL;

	public RepeatedField<uint> DFDGNKJHHIN => BMEACNGCOKB;

	public RepeatedField<uint> OKENLEIFBEN => LNJMKFILNNF;

	public uint ENDFLPADDOP => LHKBDOEFNOM;

	public string PHDKKKAFLOB => DDOKMDAENBO;

	public int NBFKLDNBNEB => LNHFAFFEPHL;

	public RepeatedField<int> EHNDLHDLMDE => FEFGJIJLBMB;

	public int OHNFFKBJCAI => JGIFIEKGKOG;

	public uint NMIBPHMBALG => CAJHINBCBEJ;

	public RepeatedField<uint> KFPDGCBMIFK => COBCAIFNHMH;

	public string DMMMCJNEBOB
	{
		get
		{
			IICBPLJIGEM();
			return JNANKEPGOAA;
		}
	}

	public string EMGFJFNMNGB
	{
		get
		{
			IICBPLJIGEM();
			return GBEACIFBLIM;
		}
	}

	public string FMCFBLNOGLF
	{
		get
		{
			IICBPLJIGEM();
			return OAAJHHACGBF;
		}
	}

	public string JPKIHCJGKFK
	{
		get
		{
			IICBPLJIGEM();
			return AFBJODFPEHL;
		}
	}

	public HHJMIOFNAOC OPHCNFHPCBI
	{
		get
		{
			IICBPLJIGEM();
			return BCBKBJOMFPC;
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HNOIJIAPLAD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.KOIMMNKCGEE != 0)
		{
			KOIMMNKCGEE = FAGMGGJEEDO.KOIMMNKCGEE;
		}
		if (FAGMGGJEEDO.FKDGELDHGHP.Length != 0)
		{
			FKDGELDHGHP = FAGMGGJEEDO.FKDGELDHGHP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.MOLCFJMFEBP != null)
		{
			if (MOLCFJMFEBP == null)
			{
				MOLCFJMFEBP = new JPKBLHJDOAI();
			}
			HGJOJJNDECG.MergeFrom(FAGMGGJEEDO.HGJOJJNDECG);
		}
		if (FAGMGGJEEDO.JNMOLEMNPNA != null)
		{
			if (JNMOLEMNPNA == null)
			{
				JNMOLEMNPNA = new JPKBLHJDOAI();
			}
			CKODOHIKMIF.MergeFrom(FAGMGGJEEDO.CKODOHIKMIF);
		}
		if (FAGMGGJEEDO.EOKOKEOPBGK != 0)
		{
			EOKOKEOPBGK = FAGMGGJEEDO.EOKOKEOPBGK;
		}
		if (FAGMGGJEEDO.MFLGAMGFFAL != 0)
		{
			MFLGAMGFFAL = FAGMGGJEEDO.MFLGAMGFFAL;
		}
		if (FAGMGGJEEDO.KLAEPHABIBA != 0)
		{
			KLAEPHABIBA = FAGMGGJEEDO.KLAEPHABIBA;
		}
		if (FAGMGGJEEDO.FKNGKMICFOJ != 0)
		{
			FKNGKMICFOJ = FAGMGGJEEDO.FKNGKMICFOJ;
		}
		if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
		{
			LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
		}
		if (FAGMGGJEEDO.JKGCDHFGLEF != 0)
		{
			JKGCDHFGLEF = FAGMGGJEEDO.JKGCDHFGLEF;
		}
		if (FAGMGGJEEDO.PKINGNJCLPE.Length != 0)
		{
			PKINGNJCLPE = FAGMGGJEEDO.PKINGNJCLPE;
		}
		NCHJBALGMDM.Add(FAGMGGJEEDO.NCHJBALGMDM);
		BACCFAGOGJK.Add(FAGMGGJEEDO.BACCFAGOGJK);
		if (FAGMGGJEEDO.CPNDFIDKOMJ != 0)
		{
			CPNDFIDKOMJ = FAGMGGJEEDO.CPNDFIDKOMJ;
		}
		ILNNFCIDBEF.Add(FAGMGGJEEDO.ILNNFCIDBEF);
		HHCFKFIIPCL.Add(FAGMGGJEEDO.HHCFKFIIPCL);
		KEMJBLPNGLD.Add(FAGMGGJEEDO.KEMJBLPNGLD);
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.FPFKPDKPDHO != 0)
		{
			FPFKPDKPDHO = FAGMGGJEEDO.FPFKPDKPDHO;
		}
		if (FAGMGGJEEDO.MDOHJIEDHKB != 0)
		{
			MDOHJIEDHKB = FAGMGGJEEDO.MDOHJIEDHKB;
		}
		if (FAGMGGJEEDO.EGJDDMCBANP != 0)
		{
			EGJDDMCBANP = FAGMGGJEEDO.EGJDDMCBANP;
		}
		if (FAGMGGJEEDO.CMMIDOMAAOA != 0)
		{
			CMMIDOMAAOA = FAGMGGJEEDO.CMMIDOMAAOA;
		}
		if (FAGMGGJEEDO.PPGDKONNEKJ.Length != 0)
		{
			PPGDKONNEKJ = FAGMGGJEEDO.PPGDKONNEKJ;
		}
		if (FAGMGGJEEDO.EBIJGBFLIBJ != 0)
		{
			EBIJGBFLIBJ = FAGMGGJEEDO.EBIJGBFLIBJ;
		}
		if (FAGMGGJEEDO.AELHPPBOCHM != 0)
		{
			AELHPPBOCHM = FAGMGGJEEDO.AELHPPBOCHM;
		}
		if (FAGMGGJEEDO.JDNOFBGFBPL != 0)
		{
			JDNOFBGFBPL = FAGMGGJEEDO.JDNOFBGFBPL;
		}
		if (FAGMGGJEEDO.DEEHHMGDHMB != 0)
		{
			DEEHHMGDHMB = FAGMGGJEEDO.DEEHHMGDHMB;
		}
		if (FAGMGGJEEDO.OONHNGBFGMI != 0)
		{
			OONHNGBFGMI = FAGMGGJEEDO.OONHNGBFGMI;
		}
		if (FAGMGGJEEDO.KBHILBENCGE != 0)
		{
			KBHILBENCGE = FAGMGGJEEDO.KBHILBENCGE;
		}
		if (FAGMGGJEEDO.FGEBFJNKIGP != 0)
		{
			FGEBFJNKIGP = FAGMGGJEEDO.FGEBFJNKIGP;
		}
		if (FAGMGGJEEDO.KBCKJBBCBNM.Length != 0)
		{
			KBCKJBBCBNM = FAGMGGJEEDO.KBCKJBBCBNM;
		}
		if (FAGMGGJEEDO.PMNHHPFICLO != 0)
		{
			PMNHHPFICLO = FAGMGGJEEDO.PMNHHPFICLO;
		}
		if (FAGMGGJEEDO.LOJDGHMDKOG.Length != 0)
		{
			LOJDGHMDKOG = FAGMGGJEEDO.LOJDGHMDKOG;
		}
		if (FAGMGGJEEDO.PJMAGDIMLGE != 0)
		{
			PJMAGDIMLGE = FAGMGGJEEDO.PJMAGDIMLGE;
		}
		if (FAGMGGJEEDO.DOHLBIOGOFE != 0)
		{
			DOHLBIOGOFE = FAGMGGJEEDO.DOHLBIOGOFE;
		}
		if (FAGMGGJEEDO.LGIMDHHLABA)
		{
			LGIMDHHLABA = FAGMGGJEEDO.LGIMDHHLABA;
		}
		if (FAGMGGJEEDO.MIBKKGLOEFK != 0)
		{
			MIBKKGLOEFK = FAGMGGJEEDO.MIBKKGLOEFK;
		}
		if (FAGMGGJEEDO.MGFPLMPLCFH != 0)
		{
			MGFPLMPLCFH = FAGMGGJEEDO.MGFPLMPLCFH;
		}
		if (FAGMGGJEEDO.BCGNDGLJCFK != 0)
		{
			BCGNDGLJCFK = FAGMGGJEEDO.BCGNDGLJCFK;
		}
		if (FAGMGGJEEDO.LONGGHLNLAA != 0)
		{
			LONGGHLNLAA = FAGMGGJEEDO.LONGGHLNLAA;
		}
		if (FAGMGGJEEDO.JEILEFJDOIL.Length != 0)
		{
			JEILEFJDOIL = FAGMGGJEEDO.JEILEFJDOIL;
		}
		if (FAGMGGJEEDO.CDNMGOFJLJB)
		{
			CDNMGOFJLJB = FAGMGGJEEDO.CDNMGOFJLJB;
		}
		if (FAGMGGJEEDO.OLPLGBLGLOI != 0)
		{
			OLPLGBLGLOI = FAGMGGJEEDO.OLPLGBLGLOI;
		}
		if (FAGMGGJEEDO.PCPCHNNNNKN != 0)
		{
			PCPCHNNNNKN = FAGMGGJEEDO.PCPCHNNNNKN;
		}
		PPFNCIJMMOD.Add(FAGMGGJEEDO.PPFNCIJMMOD);
		if (FAGMGGJEEDO.JAKMGNOKHMP != 0)
		{
			JAKMGNOKHMP = FAGMGGJEEDO.JAKMGNOKHMP;
		}
		if (FAGMGGJEEDO.IPAAIIGIIAF != MEGLKEEKOOK.None)
		{
			IPAAIIGIIAF = FAGMGGJEEDO.IPAAIIGIIAF;
		}
		if (FAGMGGJEEDO.KJBBMPMNNEI != HPAOFLCNNBM.None)
		{
			KJBBMPMNNEI = FAGMGGJEEDO.KJBBMPMNNEI;
		}
		if (FAGMGGJEEDO.LAKBADFFOKM.Length != 0)
		{
			LAKBADFFOKM = FAGMGGJEEDO.LAKBADFFOKM;
		}
		if (FAGMGGJEEDO.IFDJGLHIPEG != 0)
		{
			IFDJGLHIPEG = FAGMGGJEEDO.IFDJGLHIPEG;
		}
		if (FAGMGGJEEDO.HBOMHICAAFK != 0)
		{
			HBOMHICAAFK = FAGMGGJEEDO.HBOMHICAAFK;
		}
		PDALLJAJBDJ.Add(FAGMGGJEEDO.PDALLJAJBDJ);
		if (FAGMGGJEEDO.EOAHDBNEGHC.Length != 0)
		{
			EOAHDBNEGHC = FAGMGGJEEDO.EOAHDBNEGHC;
		}
		if (FAGMGGJEEDO.INAAOFEJGHB != 0)
		{
			INAAOFEJGHB = FAGMGGJEEDO.INAAOFEJGHB;
		}
		if (FAGMGGJEEDO.GAEOPFIDAKL.Length != 0)
		{
			GAEOPFIDAKL = FAGMGGJEEDO.GAEOPFIDAKL;
		}
		FICNLCKMJGP.Add(FAGMGGJEEDO.FICNLCKMJGP);
		if (FAGMGGJEEDO.PPDCOPPPEGD != 0)
		{
			PPDCOPPPEGD = FAGMGGJEEDO.PPDCOPPPEGD;
		}
		if (FAGMGGJEEDO.INHCFKICBGD.Length != 0)
		{
			INHCFKICBGD = FAGMGGJEEDO.INHCFKICBGD;
		}
		if (FAGMGGJEEDO.IBNFNEBOHML)
		{
			IBNFNEBOHML = FAGMGGJEEDO.IBNFNEBOHML;
		}
		if (FAGMGGJEEDO.HCLMNMFDEMI)
		{
			HCLMNMFDEMI = FAGMGGJEEDO.HCLMNMFDEMI;
		}
		JCGDPHONNBI.Add(FAGMGGJEEDO.JCGDPHONNBI);
		ODEGCOCIJNP.Add(FAGMGGJEEDO.ODEGCOCIJNP);
		if (FAGMGGJEEDO.FFLEPPPIBHJ != 0)
		{
			FFLEPPPIBHJ = FAGMGGJEEDO.FFLEPPPIBHJ;
		}
		if (FAGMGGJEEDO.PCLJNBCNCHF != 0)
		{
			PCLJNBCNCHF = FAGMGGJEEDO.PCLJNBCNCHF;
		}
		if (FAGMGGJEEDO.JMCLMDMFAND != 0)
		{
			JMCLMDMFAND = FAGMGGJEEDO.JMCLMDMFAND;
		}
		if (FAGMGGJEEDO.JPCNIMAMLFO != 0)
		{
			JPCNIMAMLFO = FAGMGGJEEDO.JPCNIMAMLFO;
		}
		if (FAGMGGJEEDO.MHICGKPLJPM != 0)
		{
			MHICGKPLJPM = FAGMGGJEEDO.MHICGKPLJPM;
		}
		if (FAGMGGJEEDO.DCKHJEPAPOG != 0)
		{
			DCKHJEPAPOG = FAGMGGJEEDO.DCKHJEPAPOG;
		}
		if (FAGMGGJEEDO.EFFGKOPENII != 0)
		{
			EFFGKOPENII = FAGMGGJEEDO.EFFGKOPENII;
		}
		if (FAGMGGJEEDO.FKAKKHFICMI != 0)
		{
			FKAKKHFICMI = FAGMGGJEEDO.FKAKKHFICMI;
		}
		if (FAGMGGJEEDO.COIGNOJOHPC != 0)
		{
			COIGNOJOHPC = FAGMGGJEEDO.COIGNOJOHPC;
		}
		if (FAGMGGJEEDO.LGDNAJAPDHE.Length != 0)
		{
			LGDNAJAPDHE = FAGMGGJEEDO.LGDNAJAPDHE;
		}
		OECEJEKBLOI.Add(FAGMGGJEEDO.OECEJEKBLOI);
		if (FAGMGGJEEDO.DDNMMBHCDAI.Length != 0)
		{
			DDNMMBHCDAI = FAGMGGJEEDO.DDNMMBHCDAI;
		}
		if (FAGMGGJEEDO.EMEGFAMHCCF.Length != 0)
		{
			EMEGFAMHCCF = FAGMGGJEEDO.EMEGFAMHCCF;
		}
		if (FAGMGGJEEDO.JACEIEDLMBP != 0.0)
		{
			JACEIEDLMBP = FAGMGGJEEDO.JACEIEDLMBP;
		}
		if (FAGMGGJEEDO.MAGLOJKJJHB)
		{
			MAGLOJKJJHB = FAGMGGJEEDO.MAGLOJKJJHB;
		}
		if (FAGMGGJEEDO.DCDLMDBBFAH)
		{
			DCDLMDBBFAH = FAGMGGJEEDO.DCDLMDBBFAH;
		}
		if (FAGMGGJEEDO.PHIKMACEOJC)
		{
			PHIKMACEOJC = FAGMGGJEEDO.PHIKMACEOJC;
		}
		if (FAGMGGJEEDO.HPKCFEEBFDF)
		{
			HPKCFEEBFDF = FAGMGGJEEDO.HPKCFEEBFDF;
		}
		if (FAGMGGJEEDO.HBDLKHOOLFF != 0)
		{
			HBDLKHOOLFF = FAGMGGJEEDO.HBDLKHOOLFF;
		}
		if (FAGMGGJEEDO.KMFAKHNMPGJ != 0)
		{
			KMFAKHNMPGJ = FAGMGGJEEDO.KMFAKHNMPGJ;
		}
		if (FAGMGGJEEDO.HFCDCOABCDO != 0)
		{
			HFCDCOABCDO = FAGMGGJEEDO.HFCDCOABCDO;
		}
		if (FAGMGGJEEDO.DOKBLABPNID)
		{
			DOKBLABPNID = FAGMGGJEEDO.DOKBLABPNID;
		}
		if (FAGMGGJEEDO.HBANBFINADP != 0)
		{
			HBANBFINADP = FAGMGGJEEDO.HBANBFINADP;
		}
		if (FAGMGGJEEDO.PFIHIPFBJPN != 0)
		{
			PFIHIPFBJPN = FAGMGGJEEDO.PFIHIPFBJPN;
		}
		DNMEFMPMEBJ.Add(FAGMGGJEEDO.DNMEFMPMEBJ);
		if (FAGMGGJEEDO.KCNKKOCJPAN)
		{
			KCNKKOCJPAN = FAGMGGJEEDO.KCNKKOCJPAN;
		}
		if (FAGMGGJEEDO.JDKOBKHPMNP != 0)
		{
			JDKOBKHPMNP = FAGMGGJEEDO.JDKOBKHPMNP;
		}
		if (FAGMGGJEEDO.GFICBGBFDJC != 0.0)
		{
			GFICBGBFDJC = FAGMGGJEEDO.GFICBGBFDJC;
		}
		if (FAGMGGJEEDO.NGDDOMMHHAA)
		{
			NGDDOMMHHAA = FAGMGGJEEDO.NGDDOMMHHAA;
		}
		if (FAGMGGJEEDO.JBGHEACNBPL != 0)
		{
			JBGHEACNBPL = FAGMGGJEEDO.JBGHEACNBPL;
		}
		if (FAGMGGJEEDO.CEFKFDLLBIK != 0)
		{
			CEFKFDLLBIK = FAGMGGJEEDO.CEFKFDLLBIK;
		}
		if (FAGMGGJEEDO.HPOMACBONJI != 0)
		{
			HPOMACBONJI = FAGMGGJEEDO.HPOMACBONJI;
		}
		if (FAGMGGJEEDO.GAFOCGPFANB != 0)
		{
			GAFOCGPFANB = FAGMGGJEEDO.GAFOCGPFANB;
		}
		if (FAGMGGJEEDO.KIJEOHHPNNB != 0)
		{
			KIJEOHHPNNB = FAGMGGJEEDO.KIJEOHHPNNB;
		}
		if (FAGMGGJEEDO.AOLKCFLGJCI != 0)
		{
			AOLKCFLGJCI = FAGMGGJEEDO.AOLKCFLGJCI;
		}
		if (FAGMGGJEEDO.IIBEEHBKFDG != 0)
		{
			IIBEEHBKFDG = FAGMGGJEEDO.IIBEEHBKFDG;
		}
		if (FAGMGGJEEDO.EOIJGNMFBBG != 0)
		{
			EOIJGNMFBBG = FAGMGGJEEDO.EOIJGNMFBBG;
		}
		if (FAGMGGJEEDO.LKHHCOPGFMP.Length != 0)
		{
			LKHHCOPGFMP = FAGMGGJEEDO.LKHHCOPGFMP;
		}
		if (FAGMGGJEEDO.FHKBAMLPNOG)
		{
			FHKBAMLPNOG = FAGMGGJEEDO.FHKBAMLPNOG;
		}
		if (FAGMGGJEEDO.PNDCELNFDPL != 0.0)
		{
			PNDCELNFDPL = FAGMGGJEEDO.PNDCELNFDPL;
		}
		if (FAGMGGJEEDO.LKIHBHPKLGA != 0)
		{
			LKIHBHPKLGA = FAGMGGJEEDO.LKIHBHPKLGA;
		}
		if (FAGMGGJEEDO.PAMPPKANCML != 0)
		{
			PAMPPKANCML = FAGMGGJEEDO.PAMPPKANCML;
		}
		if (FAGMGGJEEDO.LDEFEAMDDEL != 0)
		{
			LDEFEAMDDEL = FAGMGGJEEDO.LDEFEAMDDEL;
		}
		FMGBGCJJDJD.Add(FAGMGGJEEDO.FMGBGCJJDJD);
		LBBEDCOCOJG.Add(FAGMGGJEEDO.LBBEDCOCOJG);
		if (FAGMGGJEEDO.LHKBDOEFNOM != 0)
		{
			LHKBDOEFNOM = FAGMGGJEEDO.LHKBDOEFNOM;
		}
		if (FAGMGGJEEDO.DDOKMDAENBO.Length != 0)
		{
			DDOKMDAENBO = FAGMGGJEEDO.DDOKMDAENBO;
		}
		if (FAGMGGJEEDO.LNHFAFFEPHL != 0)
		{
			LNHFAFFEPHL = FAGMGGJEEDO.LNHFAFFEPHL;
		}
		CIFIKOIBBKE.Add(FAGMGGJEEDO.CIFIKOIBBKE);
		if (FAGMGGJEEDO.JGIFIEKGKOG != 0)
		{
			JGIFIEKGKOG = FAGMGGJEEDO.JGIFIEKGKOG;
		}
		if (FAGMGGJEEDO.CAJHINBCBEJ != 0)
		{
			CAJHINBCBEJ = FAGMGGJEEDO.CAJHINBCBEJ;
		}
		BIAFDBJFJMC.Add(FAGMGGJEEDO.BIAFDBJFJMC);
	}

	[DebuggerNonUserCode]
	public HNOIJIAPLAD Clone()
	{
		return new HNOIJIAPLAD(this);
	}

	[DebuggerNonUserCode]
	public HNOIJIAPLAD(HNOIJIAPLAD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OOJLOAJKAPJ = FAGMGGJEEDO.OOJLOAJKAPJ;
		AALNFNGBMLP = FAGMGGJEEDO.AALNFNGBMLP;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		HGJOJJNDECG = ((FAGMGGJEEDO.MOLCFJMFEBP != null) ? FAGMGGJEEDO.HGJOJJNDECG.Clone() : null);
		CKODOHIKMIF = ((FAGMGGJEEDO.JNMOLEMNPNA != null) ? FAGMGGJEEDO.CKODOHIKMIF.Clone() : null);
		CDAINPGMDFA = FAGMGGJEEDO.CDAINPGMDFA;
		FFBJOPNKOIH = FAGMGGJEEDO.FFBJOPNKOIH;
		ELCEEBBGMHI = FAGMGGJEEDO.ELCEEBBGMHI;
		IJJKDOLLIOD = FAGMGGJEEDO.IJJKDOLLIOD;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		BOEBODCDHDO = FAGMGGJEEDO.BOEBODCDHDO;
		BKBGFNGEFJB = FAGMGGJEEDO.BKBGFNGEFJB;
		NCHJBALGMDM = FAGMGGJEEDO.NCHJBALGMDM.Clone();
		BACCFAGOGJK = FAGMGGJEEDO.BACCFAGOGJK.Clone();
		JNGMPMPOBIA = FAGMGGJEEDO.JNGMPMPOBIA;
		ILNNFCIDBEF = FAGMGGJEEDO.ILNNFCIDBEF.Clone();
		HHCFKFIIPCL = FAGMGGJEEDO.HHCFKFIIPCL.Clone();
		KEMJBLPNGLD = FAGMGGJEEDO.KEMJBLPNGLD.Clone();
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		FHIMPALFIBN = FAGMGGJEEDO.FHIMPALFIBN;
		GDOBJGIHIJM = FAGMGGJEEDO.GDOBJGIHIJM;
		AOBDCAKKLIN = FAGMGGJEEDO.AOBDCAKKLIN;
		AIAMMJACCME = FAGMGGJEEDO.AIAMMJACCME;
		HHBILMIFPBH = FAGMGGJEEDO.HHBILMIFPBH;
		CPJBBGKDHLD = FAGMGGJEEDO.CPJBBGKDHLD;
		PLIGHNEFBGL = FAGMGGJEEDO.PLIGHNEFBGL;
		EFLADMHKFFN = FAGMGGJEEDO.EFLADMHKFFN;
		JGONLFGKABA = FAGMGGJEEDO.JGONLFGKABA;
		OGGELPJGJLF = FAGMGGJEEDO.OGGELPJGJLF;
		PCEBLLJCGLI = FAGMGGJEEDO.PCEBLLJCGLI;
		EHLGODFHJOF = FAGMGGJEEDO.EHLGODFHJOF;
		BPFFMKIDBIP = FAGMGGJEEDO.BPFFMKIDBIP;
		PGKMFPHDKBG = FAGMGGJEEDO.PGKMFPHDKBG;
		JBJDEJKKOMM = FAGMGGJEEDO.JBJDEJKKOMM;
		AIAACPAMLNA = FAGMGGJEEDO.AIAACPAMLNA;
		CNCONOPMGFL = FAGMGGJEEDO.CNCONOPMGFL;
		INHFDOOGAAD = FAGMGGJEEDO.INHFDOOGAAD;
		BHDGAKOCIKD = FAGMGGJEEDO.BHDGAKOCIKD;
		CDDJMGONAOH = FAGMGGJEEDO.CDDJMGONAOH;
		MBGKLMICCGA = FAGMGGJEEDO.MBGKLMICCGA;
		MOPLCCJGFIO = FAGMGGJEEDO.MOPLCCJGFIO;
		GDLAOKBANLI = FAGMGGJEEDO.GDLAOKBANLI;
		PJPPLCEJPFO = FAGMGGJEEDO.PJPPLCEJPFO;
		GNKFDKJFKOP = FAGMGGJEEDO.GNKFDKJFKOP;
		OOBBPCFMHLA = FAGMGGJEEDO.OOBBPCFMHLA;
		PPFNCIJMMOD = FAGMGGJEEDO.PPFNCIJMMOD.Clone();
		OPDKOBPKDNK = FAGMGGJEEDO.OPDKOBPKDNK;
		JDAGIKLDCGH = FAGMGGJEEDO.JDAGIKLDCGH;
		MKEMIOIDLAH = FAGMGGJEEDO.MKEMIOIDLAH;
		JMKMLMOGNJM = FAGMGGJEEDO.JMKMLMOGNJM;
		ANMFKEDLKPK = FAGMGGJEEDO.ANMFKEDLKPK;
		GLHKGOMDKGG = FAGMGGJEEDO.GLHKGOMDKGG;
		PDALLJAJBDJ = FAGMGGJEEDO.PDALLJAJBDJ.Clone();
		EMPBPMOOLNK = FAGMGGJEEDO.EMPBPMOOLNK;
		NMFKNDNHHCC = FAGMGGJEEDO.NMFKNDNHHCC;
		IADOAJJOLFO = FAGMGGJEEDO.IADOAJJOLFO;
		FICNLCKMJGP = FAGMGGJEEDO.FICNLCKMJGP.Clone();
		EOLOMDFACFO = FAGMGGJEEDO.EOLOMDFACFO;
		CPEKOKNOFBG = FAGMGGJEEDO.CPEKOKNOFBG;
		MPGBCHIMBLL = FAGMGGJEEDO.MPGBCHIMBLL;
		KIMMOANMFJH = FAGMGGJEEDO.KIMMOANMFJH;
		JCGDPHONNBI = FAGMGGJEEDO.JCGDPHONNBI.Clone();
		ODEGCOCIJNP = FAGMGGJEEDO.ODEGCOCIJNP.Clone();
		HHAIOLMKAEI = FAGMGGJEEDO.HHAIOLMKAEI;
		ONNKEEGJMJF = FAGMGGJEEDO.ONNKEEGJMJF;
		FJDPPIALFCI = FAGMGGJEEDO.FJDPPIALFCI;
		IOHKKPMAOMA = FAGMGGJEEDO.IOHKKPMAOMA;
		LKFLOPNJNKL = FAGMGGJEEDO.LKFLOPNJNKL;
		LGFKGBCOFNK = FAGMGGJEEDO.LGFKGBCOFNK;
		PNLJDEMCDOA = FAGMGGJEEDO.PNLJDEMCDOA;
		GCGNEJGBBLF = FAGMGGJEEDO.GCGNEJGBBLF;
		INEMOJHGJGC = FAGMGGJEEDO.INEMOJHGJGC;
		BKAOGDCAIDK = FAGMGGJEEDO.BKAOGDCAIDK;
		OECEJEKBLOI = FAGMGGJEEDO.OECEJEKBLOI.Clone();
		BCMBLODIPFP = FAGMGGJEEDO.BCMBLODIPFP;
		CELBLOMOGOG = FAGMGGJEEDO.CELBLOMOGOG;
		OMKDIEJMIBE = FAGMGGJEEDO.OMKDIEJMIBE;
		OMJCMNNHCKF = FAGMGGJEEDO.OMJCMNNHCKF;
		OPCHAOJJNMP = FAGMGGJEEDO.OPCHAOJJNMP;
		GEHENNCHNMI = FAGMGGJEEDO.GEHENNCHNMI;
		HHLAFIDPGAD = FAGMGGJEEDO.HHLAFIDPGAD;
		HNFLBPLOMCC = FAGMGGJEEDO.HNFLBPLOMCC;
		LDHCAPLAGEK = FAGMGGJEEDO.LDHCAPLAGEK;
		PDLCLFKEOOF = FAGMGGJEEDO.PDLCLFKEOOF;
		EEHGHFAJIID = FAGMGGJEEDO.EEHGHFAJIID;
		AALCMJAFDNG = FAGMGGJEEDO.AALCMJAFDNG;
		PNPHPPMMNOA = FAGMGGJEEDO.PNPHPPMMNOA;
		DNMEFMPMEBJ = FAGMGGJEEDO.DNMEFMPMEBJ.Clone();
		DPCNMEMOCLE = FAGMGGJEEDO.DPCNMEMOCLE;
		KKBCLIFEBKF = FAGMGGJEEDO.KKBCLIFEBKF;
		NGIFICILFGI = FAGMGGJEEDO.NGIFICILFGI;
		NBPEMHGJDKJ = FAGMGGJEEDO.NBPEMHGJDKJ;
		JOHKHCEIHIJ = FAGMGGJEEDO.JOHKHCEIHIJ;
		JCMHMMAOFIA = FAGMGGJEEDO.JCMHMMAOFIA;
		NJJEBJONDDG = FAGMGGJEEDO.NJJEBJONDDG;
		BFGPMALFIOO = FAGMGGJEEDO.BFGPMALFIOO;
		GBCFPPBNKKK = FAGMGGJEEDO.GBCFPPBNKKK;
		CONOCKKKECG = FAGMGGJEEDO.CONOCKKKECG;
		GBANFAABBEP = FAGMGGJEEDO.GBANFAABBEP;
		FBDAEMBJPLF = FAGMGGJEEDO.FBDAEMBJPLF;
		MEGFKIACOFE = FAGMGGJEEDO.MEGFKIACOFE;
		OEEKPGNCEFI = FAGMGGJEEDO.OEEKPGNCEFI;
		HNNJCFJEKMA = FAGMGGJEEDO.HNNJCFJEKMA;
		HDFKJNCKPLH = FAGMGGJEEDO.HDFKJNCKPLH;
		AGLLKKCNMPI = FAGMGGJEEDO.AGLLKKCNMPI;
		GALEIMEBJKN = FAGMGGJEEDO.GALEIMEBJKN;
		FMGBGCJJDJD = FAGMGGJEEDO.FMGBGCJJDJD.Clone();
		LBBEDCOCOJG = FAGMGGJEEDO.LBBEDCOCOJG.Clone();
		CHALFLKKIKN = FAGMGGJEEDO.CHALFLKKIKN;
		IPNGJLBNHIB = FAGMGGJEEDO.IPNGJLBNHIB;
		NIKNGKAAJMI = FAGMGGJEEDO.NIKNGKAAJMI;
		CIFIKOIBBKE = FAGMGGJEEDO.CIFIKOIBBKE.Clone();
		NABHNHLHEGN = FAGMGGJEEDO.NABHNHLHEGN;
		ILMEPDNLMAL = FAGMGGJEEDO.ILMEPDNLMAL;
		BIAFDBJFJMC = FAGMGGJEEDO.BIAFDBJFJMC.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HNOIJIAPLAD);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (KOIMMNKCGEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KOIMMNKCGEE);
		}
		if (FKDGELDHGHP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(FKDGELDHGHP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (MOLCFJMFEBP != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(HGJOJJNDECG);
		}
		if (JNMOLEMNPNA != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(CKODOHIKMIF);
		}
		if (EOKOKEOPBGK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(EOKOKEOPBGK);
		}
		if (MFLGAMGFFAL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(MFLGAMGFFAL);
		}
		if (KLAEPHABIBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(KLAEPHABIBA);
		}
		if (FKNGKMICFOJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(FKNGKMICFOJ);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (JKGCDHFGLEF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(JKGCDHFGLEF);
		}
		if (PKINGNJCLPE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(PKINGNJCLPE);
		}
		NCHJBALGMDM.WriteTo(PIDKCNDGKEF, DHFGLENEDIO);
		BACCFAGOGJK.WriteTo(PIDKCNDGKEF, LJCDJPGBFFG);
		if (CPNDFIDKOMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(CPNDFIDKOMJ);
		}
		ILNNFCIDBEF.WriteTo(PIDKCNDGKEF, HNCOFIFPPPD);
		HHCFKFIIPCL.WriteTo(PIDKCNDGKEF, NDJNPDOKELB);
		KEMJBLPNGLD.WriteTo(PIDKCNDGKEF, GCKFNFHCEDE);
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteInt32(NLCEOGLCJCH);
		}
		if (FPFKPDKPDHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteInt32(FPFKPDKPDHO);
		}
		if (MDOHJIEDHKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteUInt32(MDOHJIEDHKB);
		}
		if (EGJDDMCBANP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteUInt32(EGJDDMCBANP);
		}
		if (CMMIDOMAAOA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteUInt32(CMMIDOMAAOA);
		}
		if (PPGDKONNEKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(202, 1);
			PIDKCNDGKEF.WriteString(PPGDKONNEKJ);
		}
		if (EBIJGBFLIBJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(208, 1);
			PIDKCNDGKEF.WriteUInt32(EBIJGBFLIBJ);
		}
		if (AELHPPBOCHM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(216, 1);
			PIDKCNDGKEF.WriteUInt32(AELHPPBOCHM);
		}
		if (JDNOFBGFBPL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(224, 1);
			PIDKCNDGKEF.WriteUInt32(JDNOFBGFBPL);
		}
		if (DEEHHMGDHMB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(232, 1);
			PIDKCNDGKEF.WriteUInt32(DEEHHMGDHMB);
		}
		if (OONHNGBFGMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(240, 1);
			PIDKCNDGKEF.WriteUInt32(OONHNGBFGMI);
		}
		if (KBHILBENCGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(248, 1);
			PIDKCNDGKEF.WriteInt32(KBHILBENCGE);
		}
		if (FGEBFJNKIGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 2);
			PIDKCNDGKEF.WriteInt32(FGEBFJNKIGP);
		}
		if (KBCKJBBCBNM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(138, 2);
			PIDKCNDGKEF.WriteString(KBCKJBBCBNM);
		}
		if (PMNHHPFICLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 2);
			PIDKCNDGKEF.WriteUInt32(PMNHHPFICLO);
		}
		if (LOJDGHMDKOG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(154, 2);
			PIDKCNDGKEF.WriteString(LOJDGHMDKOG);
		}
		if (PJMAGDIMLGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 2);
			PIDKCNDGKEF.WriteUInt32(PJMAGDIMLGE);
		}
		if (DOHLBIOGOFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 2);
			PIDKCNDGKEF.WriteUInt32(DOHLBIOGOFE);
		}
		if (LGIMDHHLABA)
		{
			PIDKCNDGKEF.WriteRawTag(176, 2);
			PIDKCNDGKEF.WriteBool(LGIMDHHLABA);
		}
		if (MIBKKGLOEFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 2);
			PIDKCNDGKEF.WriteUInt32(MIBKKGLOEFK);
		}
		if (MGFPLMPLCFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 2);
			PIDKCNDGKEF.WriteUInt32(MGFPLMPLCFH);
		}
		if (BCGNDGLJCFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(200, 2);
			PIDKCNDGKEF.WriteUInt32(BCGNDGLJCFK);
		}
		if (LONGGHLNLAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(208, 2);
			PIDKCNDGKEF.WriteInt32(LONGGHLNLAA);
		}
		if (JEILEFJDOIL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(218, 2);
			PIDKCNDGKEF.WriteString(JEILEFJDOIL);
		}
		if (CDNMGOFJLJB)
		{
			PIDKCNDGKEF.WriteRawTag(224, 2);
			PIDKCNDGKEF.WriteBool(CDNMGOFJLJB);
		}
		if (OLPLGBLGLOI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(232, 2);
			PIDKCNDGKEF.WriteUInt32(OLPLGBLGLOI);
		}
		if (PCPCHNNNNKN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(240, 2);
			PIDKCNDGKEF.WriteUInt32(PCPCHNNNNKN);
		}
		PPFNCIJMMOD.WriteTo(PIDKCNDGKEF, MBGGPOKOMNB);
		if (JAKMGNOKHMP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 3);
			PIDKCNDGKEF.WriteUInt32(JAKMGNOKHMP);
		}
		if (IPAAIIGIIAF != MEGLKEEKOOK.None)
		{
			PIDKCNDGKEF.WriteRawTag(136, 3);
			PIDKCNDGKEF.WriteEnum((int)IPAAIIGIIAF);
		}
		if (KJBBMPMNNEI != HPAOFLCNNBM.None)
		{
			PIDKCNDGKEF.WriteRawTag(144, 3);
			PIDKCNDGKEF.WriteEnum((int)KJBBMPMNNEI);
		}
		if (LAKBADFFOKM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(154, 3);
			PIDKCNDGKEF.WriteString(LAKBADFFOKM);
		}
		if (IFDJGLHIPEG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 3);
			PIDKCNDGKEF.WriteInt32(IFDJGLHIPEG);
		}
		if (HBOMHICAAFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 3);
			PIDKCNDGKEF.WriteInt32(HBOMHICAAFK);
		}
		PDALLJAJBDJ.WriteTo(PIDKCNDGKEF, DNALIBAFJFA);
		if (EOAHDBNEGHC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(186, 3);
			PIDKCNDGKEF.WriteString(EOAHDBNEGHC);
		}
		if (INAAOFEJGHB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 3);
			PIDKCNDGKEF.WriteInt32(INAAOFEJGHB);
		}
		if (GAEOPFIDAKL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(202, 3);
			PIDKCNDGKEF.WriteString(GAEOPFIDAKL);
		}
		FICNLCKMJGP.WriteTo(PIDKCNDGKEF, PLEPPJBKPKN);
		if (PPDCOPPPEGD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(216, 3);
			PIDKCNDGKEF.WriteUInt32(PPDCOPPPEGD);
		}
		if (INHCFKICBGD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(226, 3);
			PIDKCNDGKEF.WriteString(INHCFKICBGD);
		}
		if (IBNFNEBOHML)
		{
			PIDKCNDGKEF.WriteRawTag(232, 3);
			PIDKCNDGKEF.WriteBool(IBNFNEBOHML);
		}
		if (HCLMNMFDEMI)
		{
			PIDKCNDGKEF.WriteRawTag(240, 3);
			PIDKCNDGKEF.WriteBool(HCLMNMFDEMI);
		}
		JCGDPHONNBI.WriteTo(PIDKCNDGKEF, CPPFBCOOINK);
		ODEGCOCIJNP.WriteTo(PIDKCNDGKEF, MGMICIBJJFD);
		if (FFLEPPPIBHJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 4);
			PIDKCNDGKEF.WriteUInt32(FFLEPPPIBHJ);
		}
		if (PCLJNBCNCHF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 4);
			PIDKCNDGKEF.WriteUInt32(PCLJNBCNCHF);
		}
		if (JMCLMDMFAND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 4);
			PIDKCNDGKEF.WriteUInt32(JMCLMDMFAND);
		}
		if (JPCNIMAMLFO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 4);
			PIDKCNDGKEF.WriteUInt32(JPCNIMAMLFO);
		}
		if (MHICGKPLJPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 4);
			PIDKCNDGKEF.WriteUInt32(MHICGKPLJPM);
		}
		if (DCKHJEPAPOG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 4);
			PIDKCNDGKEF.WriteUInt32(DCKHJEPAPOG);
		}
		if (EFFGKOPENII != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 4);
			PIDKCNDGKEF.WriteUInt32(EFFGKOPENII);
		}
		if (FKAKKHFICMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 4);
			PIDKCNDGKEF.WriteUInt32(FKAKKHFICMI);
		}
		if (COIGNOJOHPC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(200, 4);
			PIDKCNDGKEF.WriteUInt32(COIGNOJOHPC);
		}
		if (LGDNAJAPDHE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(210, 4);
			PIDKCNDGKEF.WriteString(LGDNAJAPDHE);
		}
		OECEJEKBLOI.WriteTo(PIDKCNDGKEF, IIELNNEHFIF);
		if (DDNMMBHCDAI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(226, 4);
			PIDKCNDGKEF.WriteString(DDNMMBHCDAI);
		}
		if (EMEGFAMHCCF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(234, 4);
			PIDKCNDGKEF.WriteString(EMEGFAMHCCF);
		}
		if (JACEIEDLMBP != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(241, 4);
			PIDKCNDGKEF.WriteDouble(JACEIEDLMBP);
		}
		if (MAGLOJKJJHB)
		{
			PIDKCNDGKEF.WriteRawTag(248, 4);
			PIDKCNDGKEF.WriteBool(MAGLOJKJJHB);
		}
		if (DCDLMDBBFAH)
		{
			PIDKCNDGKEF.WriteRawTag(128, 5);
			PIDKCNDGKEF.WriteBool(DCDLMDBBFAH);
		}
		if (PHIKMACEOJC)
		{
			PIDKCNDGKEF.WriteRawTag(136, 5);
			PIDKCNDGKEF.WriteBool(PHIKMACEOJC);
		}
		if (HPKCFEEBFDF)
		{
			PIDKCNDGKEF.WriteRawTag(144, 5);
			PIDKCNDGKEF.WriteBool(HPKCFEEBFDF);
		}
		if (HBDLKHOOLFF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 5);
			PIDKCNDGKEF.WriteUInt32(HBDLKHOOLFF);
		}
		if (KMFAKHNMPGJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 5);
			PIDKCNDGKEF.WriteInt32(KMFAKHNMPGJ);
		}
		if (HFCDCOABCDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 5);
			PIDKCNDGKEF.WriteUInt32(HFCDCOABCDO);
		}
		if (DOKBLABPNID)
		{
			PIDKCNDGKEF.WriteRawTag(176, 5);
			PIDKCNDGKEF.WriteBool(DOKBLABPNID);
		}
		if (HBANBFINADP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 5);
			PIDKCNDGKEF.WriteUInt32(HBANBFINADP);
		}
		if (PFIHIPFBJPN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 5);
			PIDKCNDGKEF.WriteInt32(PFIHIPFBJPN);
		}
		DNMEFMPMEBJ.WriteTo(PIDKCNDGKEF, HDHIIENAEIJ);
		if (KCNKKOCJPAN)
		{
			PIDKCNDGKEF.WriteRawTag(208, 5);
			PIDKCNDGKEF.WriteBool(KCNKKOCJPAN);
		}
		if (JDKOBKHPMNP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(216, 5);
			PIDKCNDGKEF.WriteInt32(JDKOBKHPMNP);
		}
		if (GFICBGBFDJC != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(225, 5);
			PIDKCNDGKEF.WriteDouble(GFICBGBFDJC);
		}
		if (NGDDOMMHHAA)
		{
			PIDKCNDGKEF.WriteRawTag(232, 5);
			PIDKCNDGKEF.WriteBool(NGDDOMMHHAA);
		}
		if (JBGHEACNBPL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(240, 5);
			PIDKCNDGKEF.WriteUInt32(JBGHEACNBPL);
		}
		if (CEFKFDLLBIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(248, 5);
			PIDKCNDGKEF.WriteUInt32(CEFKFDLLBIK);
		}
		if (HPOMACBONJI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 6);
			PIDKCNDGKEF.WriteUInt32(HPOMACBONJI);
		}
		if (GAFOCGPFANB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 6);
			PIDKCNDGKEF.WriteInt32(GAFOCGPFANB);
		}
		if (KIJEOHHPNNB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 6);
			PIDKCNDGKEF.WriteInt32(KIJEOHHPNNB);
		}
		if (AOLKCFLGJCI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 6);
			PIDKCNDGKEF.WriteInt32(AOLKCFLGJCI);
		}
		if (IIBEEHBKFDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 6);
			PIDKCNDGKEF.WriteInt32(IIBEEHBKFDG);
		}
		if (EOIJGNMFBBG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 6);
			PIDKCNDGKEF.WriteInt32(EOIJGNMFBBG);
		}
		if (LKHHCOPGFMP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(178, 6);
			PIDKCNDGKEF.WriteString(LKHHCOPGFMP);
		}
		if (FHKBAMLPNOG)
		{
			PIDKCNDGKEF.WriteRawTag(184, 6);
			PIDKCNDGKEF.WriteBool(FHKBAMLPNOG);
		}
		if (PNDCELNFDPL != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(193, 6);
			PIDKCNDGKEF.WriteDouble(PNDCELNFDPL);
		}
		if (LKIHBHPKLGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(200, 6);
			PIDKCNDGKEF.WriteInt32(LKIHBHPKLGA);
		}
		if (PAMPPKANCML != 0)
		{
			PIDKCNDGKEF.WriteRawTag(208, 6);
			PIDKCNDGKEF.WriteInt32(PAMPPKANCML);
		}
		if (LDEFEAMDDEL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(216, 6);
			PIDKCNDGKEF.WriteUInt32(LDEFEAMDDEL);
		}
		FMGBGCJJDJD.WriteTo(PIDKCNDGKEF, BLOKJGIBAAL);
		LBBEDCOCOJG.WriteTo(PIDKCNDGKEF, FDKKEEOPDOM);
		if (LHKBDOEFNOM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(240, 6);
			PIDKCNDGKEF.WriteUInt32(LHKBDOEFNOM);
		}
		if (DDOKMDAENBO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(250, 6);
			PIDKCNDGKEF.WriteString(DDOKMDAENBO);
		}
		if (LNHFAFFEPHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 7);
			PIDKCNDGKEF.WriteInt32(LNHFAFFEPHL);
		}
		CIFIKOIBBKE.WriteTo(PIDKCNDGKEF, FJIPKGFGCOJ);
		if (JGIFIEKGKOG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 7);
			PIDKCNDGKEF.WriteInt32(JGIFIEKGKOG);
		}
		if (CAJHINBCBEJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 7);
			PIDKCNDGKEF.WriteUInt32(CAJHINBCBEJ);
		}
		BIAFDBJFJMC.WriteTo(PIDKCNDGKEF, GGDLFKIIFEH);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (KOIMMNKCGEE != 0)
		{
			num ^= KOIMMNKCGEE.GetHashCode();
		}
		if (FKDGELDHGHP.Length != 0)
		{
			num ^= FKDGELDHGHP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (MOLCFJMFEBP != null)
		{
			num ^= HGJOJJNDECG.GetHashCode();
		}
		if (JNMOLEMNPNA != null)
		{
			num ^= CKODOHIKMIF.GetHashCode();
		}
		if (EOKOKEOPBGK != 0)
		{
			num ^= EOKOKEOPBGK.GetHashCode();
		}
		if (MFLGAMGFFAL != 0)
		{
			num ^= MFLGAMGFFAL.GetHashCode();
		}
		if (KLAEPHABIBA != 0)
		{
			num ^= KLAEPHABIBA.GetHashCode();
		}
		if (FKNGKMICFOJ != 0)
		{
			num ^= FKNGKMICFOJ.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (JKGCDHFGLEF != 0)
		{
			num ^= JKGCDHFGLEF.GetHashCode();
		}
		if (PKINGNJCLPE.Length != 0)
		{
			num ^= PKINGNJCLPE.GetHashCode();
		}
		num ^= NCHJBALGMDM.GetHashCode();
		num ^= KMKKPPIPBCC.GetHashCode();
		if (CPNDFIDKOMJ != 0)
		{
			num ^= CPNDFIDKOMJ.GetHashCode();
		}
		num ^= IDOLKBAMHEF.GetHashCode();
		num ^= HHCFKFIIPCL.GetHashCode();
		num ^= FAGNPEBEBKC.GetHashCode();
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (FPFKPDKPDHO != 0)
		{
			num ^= FPFKPDKPDHO.GetHashCode();
		}
		if (MDOHJIEDHKB != 0)
		{
			num ^= MDOHJIEDHKB.GetHashCode();
		}
		if (EGJDDMCBANP != 0)
		{
			num ^= EGJDDMCBANP.GetHashCode();
		}
		if (CMMIDOMAAOA != 0)
		{
			num ^= CMMIDOMAAOA.GetHashCode();
		}
		if (PPGDKONNEKJ.Length != 0)
		{
			num ^= PPGDKONNEKJ.GetHashCode();
		}
		if (EBIJGBFLIBJ != 0)
		{
			num ^= EBIJGBFLIBJ.GetHashCode();
		}
		if (AELHPPBOCHM != 0)
		{
			num ^= AELHPPBOCHM.GetHashCode();
		}
		if (JDNOFBGFBPL != 0)
		{
			num ^= JDNOFBGFBPL.GetHashCode();
		}
		if (DEEHHMGDHMB != 0)
		{
			num ^= DEEHHMGDHMB.GetHashCode();
		}
		if (OONHNGBFGMI != 0)
		{
			num ^= OONHNGBFGMI.GetHashCode();
		}
		if (KBHILBENCGE != 0)
		{
			num ^= KBHILBENCGE.GetHashCode();
		}
		if (FGEBFJNKIGP != 0)
		{
			num ^= FGEBFJNKIGP.GetHashCode();
		}
		if (KBCKJBBCBNM.Length != 0)
		{
			num ^= KBCKJBBCBNM.GetHashCode();
		}
		if (PMNHHPFICLO != 0)
		{
			num ^= PMNHHPFICLO.GetHashCode();
		}
		if (LOJDGHMDKOG.Length != 0)
		{
			num ^= LOJDGHMDKOG.GetHashCode();
		}
		if (PJMAGDIMLGE != 0)
		{
			num ^= PJMAGDIMLGE.GetHashCode();
		}
		if (DOHLBIOGOFE != 0)
		{
			num ^= DOHLBIOGOFE.GetHashCode();
		}
		if (LGIMDHHLABA)
		{
			num ^= LGIMDHHLABA.GetHashCode();
		}
		if (MIBKKGLOEFK != 0)
		{
			num ^= MIBKKGLOEFK.GetHashCode();
		}
		if (MGFPLMPLCFH != 0)
		{
			num ^= MGFPLMPLCFH.GetHashCode();
		}
		if (BCGNDGLJCFK != 0)
		{
			num ^= BCGNDGLJCFK.GetHashCode();
		}
		if (LONGGHLNLAA != 0)
		{
			num ^= LONGGHLNLAA.GetHashCode();
		}
		if (JEILEFJDOIL.Length != 0)
		{
			num ^= JEILEFJDOIL.GetHashCode();
		}
		if (CDNMGOFJLJB)
		{
			num ^= CDNMGOFJLJB.GetHashCode();
		}
		if (OLPLGBLGLOI != 0)
		{
			num ^= OLPLGBLGLOI.GetHashCode();
		}
		if (PCPCHNNNNKN != 0)
		{
			num ^= PCPCHNNNNKN.GetHashCode();
		}
		num ^= PPFNCIJMMOD.GetHashCode();
		if (JAKMGNOKHMP != 0)
		{
			num ^= JAKMGNOKHMP.GetHashCode();
		}
		if (IPAAIIGIIAF != MEGLKEEKOOK.None)
		{
			num ^= IPAAIIGIIAF.GetHashCode();
		}
		if (KJBBMPMNNEI != HPAOFLCNNBM.None)
		{
			num ^= KJBBMPMNNEI.GetHashCode();
		}
		if (LAKBADFFOKM.Length != 0)
		{
			num ^= LAKBADFFOKM.GetHashCode();
		}
		if (IFDJGLHIPEG != 0)
		{
			num ^= IFDJGLHIPEG.GetHashCode();
		}
		if (HBOMHICAAFK != 0)
		{
			num ^= HBOMHICAAFK.GetHashCode();
		}
		num ^= PDALLJAJBDJ.GetHashCode();
		if (EOAHDBNEGHC.Length != 0)
		{
			num ^= EOAHDBNEGHC.GetHashCode();
		}
		if (INAAOFEJGHB != 0)
		{
			num ^= INAAOFEJGHB.GetHashCode();
		}
		if (GAEOPFIDAKL.Length != 0)
		{
			num ^= GAEOPFIDAKL.GetHashCode();
		}
		num ^= FICNLCKMJGP.GetHashCode();
		if (PPDCOPPPEGD != 0)
		{
			num ^= PPDCOPPPEGD.GetHashCode();
		}
		if (INHCFKICBGD.Length != 0)
		{
			num ^= INHCFKICBGD.GetHashCode();
		}
		if (IBNFNEBOHML)
		{
			num ^= IBNFNEBOHML.GetHashCode();
		}
		if (HCLMNMFDEMI)
		{
			num ^= HCLMNMFDEMI.GetHashCode();
		}
		num ^= JCGDPHONNBI.GetHashCode();
		num ^= DCNBOMNPDGD.GetHashCode();
		if (FFLEPPPIBHJ != 0)
		{
			num ^= FFLEPPPIBHJ.GetHashCode();
		}
		if (PCLJNBCNCHF != 0)
		{
			num ^= PCLJNBCNCHF.GetHashCode();
		}
		if (JMCLMDMFAND != 0)
		{
			num ^= JMCLMDMFAND.GetHashCode();
		}
		if (JPCNIMAMLFO != 0)
		{
			num ^= JPCNIMAMLFO.GetHashCode();
		}
		if (MHICGKPLJPM != 0)
		{
			num ^= MHICGKPLJPM.GetHashCode();
		}
		if (DCKHJEPAPOG != 0)
		{
			num ^= DCKHJEPAPOG.GetHashCode();
		}
		if (EFFGKOPENII != 0)
		{
			num ^= EFFGKOPENII.GetHashCode();
		}
		if (FKAKKHFICMI != 0)
		{
			num ^= FKAKKHFICMI.GetHashCode();
		}
		if (COIGNOJOHPC != 0)
		{
			num ^= COIGNOJOHPC.GetHashCode();
		}
		if (LGDNAJAPDHE.Length != 0)
		{
			num ^= LGDNAJAPDHE.GetHashCode();
		}
		num ^= OECEJEKBLOI.GetHashCode();
		if (DDNMMBHCDAI.Length != 0)
		{
			num ^= DDNMMBHCDAI.GetHashCode();
		}
		if (EMEGFAMHCCF.Length != 0)
		{
			num ^= EMEGFAMHCCF.GetHashCode();
		}
		if (JACEIEDLMBP != 0.0)
		{
			num ^= JACEIEDLMBP.GetHashCode();
		}
		if (MAGLOJKJJHB)
		{
			num ^= MAGLOJKJJHB.GetHashCode();
		}
		if (DCDLMDBBFAH)
		{
			num ^= DCDLMDBBFAH.GetHashCode();
		}
		if (PHIKMACEOJC)
		{
			num ^= PHIKMACEOJC.GetHashCode();
		}
		if (HPKCFEEBFDF)
		{
			num ^= HPKCFEEBFDF.GetHashCode();
		}
		if (HBDLKHOOLFF != 0)
		{
			num ^= HBDLKHOOLFF.GetHashCode();
		}
		if (KMFAKHNMPGJ != 0)
		{
			num ^= KMFAKHNMPGJ.GetHashCode();
		}
		if (HFCDCOABCDO != 0)
		{
			num ^= HFCDCOABCDO.GetHashCode();
		}
		if (DOKBLABPNID)
		{
			num ^= DOKBLABPNID.GetHashCode();
		}
		if (HBANBFINADP != 0)
		{
			num ^= HBANBFINADP.GetHashCode();
		}
		if (PFIHIPFBJPN != 0)
		{
			num ^= PFIHIPFBJPN.GetHashCode();
		}
		num ^= DNMEFMPMEBJ.GetHashCode();
		if (KCNKKOCJPAN)
		{
			num ^= KCNKKOCJPAN.GetHashCode();
		}
		if (JDKOBKHPMNP != 0)
		{
			num ^= JDKOBKHPMNP.GetHashCode();
		}
		if (GFICBGBFDJC != 0.0)
		{
			num ^= GFICBGBFDJC.GetHashCode();
		}
		if (NGDDOMMHHAA)
		{
			num ^= NGDDOMMHHAA.GetHashCode();
		}
		if (JBGHEACNBPL != 0)
		{
			num ^= JBGHEACNBPL.GetHashCode();
		}
		if (CEFKFDLLBIK != 0)
		{
			num ^= CEFKFDLLBIK.GetHashCode();
		}
		if (HPOMACBONJI != 0)
		{
			num ^= HPOMACBONJI.GetHashCode();
		}
		if (GAFOCGPFANB != 0)
		{
			num ^= GAFOCGPFANB.GetHashCode();
		}
		if (KIJEOHHPNNB != 0)
		{
			num ^= KIJEOHHPNNB.GetHashCode();
		}
		if (AOLKCFLGJCI != 0)
		{
			num ^= AOLKCFLGJCI.GetHashCode();
		}
		if (IIBEEHBKFDG != 0)
		{
			num ^= IIBEEHBKFDG.GetHashCode();
		}
		if (EOIJGNMFBBG != 0)
		{
			num ^= EOIJGNMFBBG.GetHashCode();
		}
		if (LKHHCOPGFMP.Length != 0)
		{
			num ^= LKHHCOPGFMP.GetHashCode();
		}
		if (FHKBAMLPNOG)
		{
			num ^= FHKBAMLPNOG.GetHashCode();
		}
		if (PNDCELNFDPL != 0.0)
		{
			num ^= PNDCELNFDPL.GetHashCode();
		}
		if (LKIHBHPKLGA != 0)
		{
			num ^= LKIHBHPKLGA.GetHashCode();
		}
		if (PAMPPKANCML != 0)
		{
			num ^= PAMPPKANCML.GetHashCode();
		}
		if (LDEFEAMDDEL != 0)
		{
			num ^= LDEFEAMDDEL.GetHashCode();
		}
		num ^= FMGBGCJJDJD.GetHashCode();
		num ^= LBBEDCOCOJG.GetHashCode();
		if (LHKBDOEFNOM != 0)
		{
			num ^= LHKBDOEFNOM.GetHashCode();
		}
		if (DDOKMDAENBO.Length != 0)
		{
			num ^= DDOKMDAENBO.GetHashCode();
		}
		if (LNHFAFFEPHL != 0)
		{
			num ^= LNHFAFFEPHL.GetHashCode();
		}
		num ^= CIFIKOIBBKE.GetHashCode();
		if (JGIFIEKGKOG != 0)
		{
			num ^= JGIFIEKGKOG.GetHashCode();
		}
		if (CAJHINBCBEJ != 0)
		{
			num ^= CAJHINBCBEJ.GetHashCode();
		}
		return num ^ BIAFDBJFJMC.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (KOIMMNKCGEE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KOIMMNKCGEE);
		}
		if (FKDGELDHGHP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FKDGELDHGHP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (MOLCFJMFEBP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HGJOJJNDECG);
		}
		if (JNMOLEMNPNA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CKODOHIKMIF);
		}
		if (EOKOKEOPBGK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EOKOKEOPBGK);
		}
		if (MFLGAMGFFAL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFLGAMGFFAL);
		}
		if (KLAEPHABIBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KLAEPHABIBA);
		}
		if (FKNGKMICFOJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKNGKMICFOJ);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		if (JKGCDHFGLEF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JKGCDHFGLEF);
		}
		if (PKINGNJCLPE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PKINGNJCLPE);
		}
		num += NCHJBALGMDM.CalculateSize(DHFGLENEDIO);
		num += BACCFAGOGJK.CalculateSize(LJCDJPGBFFG);
		if (CPNDFIDKOMJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CPNDFIDKOMJ);
		}
		num += ILNNFCIDBEF.CalculateSize(HNCOFIFPPPD);
		num += HHCFKFIIPCL.CalculateSize(NDJNPDOKELB);
		num += KEMJBLPNGLD.CalculateSize(GCKFNFHCEDE);
		if (NLCEOGLCJCH != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(NLCEOGLCJCH);
		}
		if (FPFKPDKPDHO != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FPFKPDKPDHO);
		}
		if (MDOHJIEDHKB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MDOHJIEDHKB);
		}
		if (EGJDDMCBANP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(EGJDDMCBANP);
		}
		if (CMMIDOMAAOA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CMMIDOMAAOA);
		}
		if (PPGDKONNEKJ.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PPGDKONNEKJ);
		}
		if (EBIJGBFLIBJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(EBIJGBFLIBJ);
		}
		if (AELHPPBOCHM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(AELHPPBOCHM);
		}
		if (JDNOFBGFBPL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JDNOFBGFBPL);
		}
		if (DEEHHMGDHMB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DEEHHMGDHMB);
		}
		if (OONHNGBFGMI != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(OONHNGBFGMI);
		}
		if (KBHILBENCGE != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(KBHILBENCGE);
		}
		if (FGEBFJNKIGP != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FGEBFJNKIGP);
		}
		if (KBCKJBBCBNM.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(KBCKJBBCBNM);
		}
		if (PMNHHPFICLO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PMNHHPFICLO);
		}
		if (LOJDGHMDKOG.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(LOJDGHMDKOG);
		}
		if (PJMAGDIMLGE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PJMAGDIMLGE);
		}
		if (DOHLBIOGOFE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DOHLBIOGOFE);
		}
		if (LGIMDHHLABA)
		{
			num += 3;
		}
		if (MIBKKGLOEFK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MIBKKGLOEFK);
		}
		if (MGFPLMPLCFH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MGFPLMPLCFH);
		}
		if (BCGNDGLJCFK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BCGNDGLJCFK);
		}
		if (LONGGHLNLAA != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LONGGHLNLAA);
		}
		if (JEILEFJDOIL.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(JEILEFJDOIL);
		}
		if (CDNMGOFJLJB)
		{
			num += 3;
		}
		if (OLPLGBLGLOI != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(OLPLGBLGLOI);
		}
		if (PCPCHNNNNKN != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PCPCHNNNNKN);
		}
		num += PPFNCIJMMOD.CalculateSize(MBGGPOKOMNB);
		if (JAKMGNOKHMP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JAKMGNOKHMP);
		}
		if (IPAAIIGIIAF != MEGLKEEKOOK.None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)IPAAIIGIIAF);
		}
		if (KJBBMPMNNEI != HPAOFLCNNBM.None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)KJBBMPMNNEI);
		}
		if (LAKBADFFOKM.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(LAKBADFFOKM);
		}
		if (IFDJGLHIPEG != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(IFDJGLHIPEG);
		}
		if (HBOMHICAAFK != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(HBOMHICAAFK);
		}
		num += PDALLJAJBDJ.CalculateSize(DNALIBAFJFA);
		if (EOAHDBNEGHC.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(EOAHDBNEGHC);
		}
		if (INAAOFEJGHB != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(INAAOFEJGHB);
		}
		if (GAEOPFIDAKL.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(GAEOPFIDAKL);
		}
		num += FICNLCKMJGP.CalculateSize(PLEPPJBKPKN);
		if (PPDCOPPPEGD != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PPDCOPPPEGD);
		}
		if (INHCFKICBGD.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(INHCFKICBGD);
		}
		if (IBNFNEBOHML)
		{
			num += 3;
		}
		if (HCLMNMFDEMI)
		{
			num += 3;
		}
		num += JCGDPHONNBI.CalculateSize(CPPFBCOOINK);
		num += ODEGCOCIJNP.CalculateSize(MGMICIBJJFD);
		if (FFLEPPPIBHJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FFLEPPPIBHJ);
		}
		if (PCLJNBCNCHF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PCLJNBCNCHF);
		}
		if (JMCLMDMFAND != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JMCLMDMFAND);
		}
		if (JPCNIMAMLFO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JPCNIMAMLFO);
		}
		if (MHICGKPLJPM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MHICGKPLJPM);
		}
		if (DCKHJEPAPOG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DCKHJEPAPOG);
		}
		if (EFFGKOPENII != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(EFFGKOPENII);
		}
		if (FKAKKHFICMI != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FKAKKHFICMI);
		}
		if (COIGNOJOHPC != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(COIGNOJOHPC);
		}
		if (LGDNAJAPDHE.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(LGDNAJAPDHE);
		}
		num += OECEJEKBLOI.CalculateSize(IIELNNEHFIF);
		if (DDNMMBHCDAI.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DDNMMBHCDAI);
		}
		if (EMEGFAMHCCF.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(EMEGFAMHCCF);
		}
		if (JACEIEDLMBP != 0.0)
		{
			num += 10;
		}
		if (MAGLOJKJJHB)
		{
			num += 3;
		}
		if (DCDLMDBBFAH)
		{
			num += 3;
		}
		if (PHIKMACEOJC)
		{
			num += 3;
		}
		if (HPKCFEEBFDF)
		{
			num += 3;
		}
		if (HBDLKHOOLFF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HBDLKHOOLFF);
		}
		if (KMFAKHNMPGJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(KMFAKHNMPGJ);
		}
		if (HFCDCOABCDO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HFCDCOABCDO);
		}
		if (DOKBLABPNID)
		{
			num += 3;
		}
		if (HBANBFINADP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HBANBFINADP);
		}
		if (PFIHIPFBJPN != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PFIHIPFBJPN);
		}
		num += DNMEFMPMEBJ.CalculateSize(HDHIIENAEIJ);
		if (KCNKKOCJPAN)
		{
			num += 3;
		}
		if (JDKOBKHPMNP != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(JDKOBKHPMNP);
		}
		if (GFICBGBFDJC != 0.0)
		{
			num += 10;
		}
		if (NGDDOMMHHAA)
		{
			num += 3;
		}
		if (JBGHEACNBPL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JBGHEACNBPL);
		}
		if (CEFKFDLLBIK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CEFKFDLLBIK);
		}
		if (HPOMACBONJI != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HPOMACBONJI);
		}
		if (GAFOCGPFANB != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GAFOCGPFANB);
		}
		if (KIJEOHHPNNB != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(KIJEOHHPNNB);
		}
		if (AOLKCFLGJCI != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AOLKCFLGJCI);
		}
		if (IIBEEHBKFDG != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(IIBEEHBKFDG);
		}
		if (EOIJGNMFBBG != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(EOIJGNMFBBG);
		}
		if (LKHHCOPGFMP.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(LKHHCOPGFMP);
		}
		if (FHKBAMLPNOG)
		{
			num += 3;
		}
		if (PNDCELNFDPL != 0.0)
		{
			num += 10;
		}
		if (LKIHBHPKLGA != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LKIHBHPKLGA);
		}
		if (PAMPPKANCML != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PAMPPKANCML);
		}
		if (LDEFEAMDDEL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LDEFEAMDDEL);
		}
		num += FMGBGCJJDJD.CalculateSize(BLOKJGIBAAL);
		num += LBBEDCOCOJG.CalculateSize(FDKKEEOPDOM);
		if (LHKBDOEFNOM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LHKBDOEFNOM);
		}
		if (DDOKMDAENBO.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DDOKMDAENBO);
		}
		if (LNHFAFFEPHL != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LNHFAFFEPHL);
		}
		num += CIFIKOIBBKE.CalculateSize(FJIPKGFGCOJ);
		if (JGIFIEKGKOG != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(JGIFIEKGKOG);
		}
		if (CAJHINBCBEJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CAJHINBCBEJ);
		}
		return num + BIAFDBJFJMC.CalculateSize(GGDLFKIIFEH);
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
				KOIMMNKCGEE = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				FKDGELDHGHP = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 42u:
				if (MOLCFJMFEBP == null)
				{
					MOLCFJMFEBP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MOLCFJMFEBP);
				break;
			case 50u:
				if (JNMOLEMNPNA == null)
				{
					JNMOLEMNPNA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(JNMOLEMNPNA);
				break;
			case 56u:
				EOKOKEOPBGK = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				MFLGAMGFFAL = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				KLAEPHABIBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				FKNGKMICFOJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				JKGCDHFGLEF = NJLELAOLJLP.ReadUInt32();
				break;
			case 106u:
				PKINGNJCLPE = NJLELAOLJLP.ReadString();
				break;
			case 112u:
			case 114u:
				NCHJBALGMDM.AddEntriesFrom(NJLELAOLJLP, DHFGLENEDIO);
				break;
			case 122u:
				BACCFAGOGJK.AddEntriesFrom(NJLELAOLJLP, LJCDJPGBFFG);
				break;
			case 128u:
				CPNDFIDKOMJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 138u:
				ILNNFCIDBEF.AddEntriesFrom(NJLELAOLJLP, HNCOFIFPPPD);
				break;
			case 144u:
			case 146u:
				HHCFKFIIPCL.AddEntriesFrom(NJLELAOLJLP, NDJNPDOKELB);
				break;
			case 154u:
				KEMJBLPNGLD.AddEntriesFrom(NJLELAOLJLP, GCKFNFHCEDE);
				break;
			case 160u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadInt32();
				break;
			case 168u:
				FPFKPDKPDHO = NJLELAOLJLP.ReadInt32();
				break;
			case 176u:
				MDOHJIEDHKB = NJLELAOLJLP.ReadUInt32();
				break;
			case 184u:
				EGJDDMCBANP = NJLELAOLJLP.ReadUInt32();
				break;
			case 192u:
				CMMIDOMAAOA = NJLELAOLJLP.ReadUInt32();
				break;
			case 202u:
				PPGDKONNEKJ = NJLELAOLJLP.ReadString();
				break;
			case 208u:
				EBIJGBFLIBJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 216u:
				AELHPPBOCHM = NJLELAOLJLP.ReadUInt32();
				break;
			case 224u:
				JDNOFBGFBPL = NJLELAOLJLP.ReadUInt32();
				break;
			case 232u:
				DEEHHMGDHMB = NJLELAOLJLP.ReadUInt32();
				break;
			case 240u:
				OONHNGBFGMI = NJLELAOLJLP.ReadUInt32();
				break;
			case 248u:
				KBHILBENCGE = NJLELAOLJLP.ReadInt32();
				break;
			case 256u:
				FGEBFJNKIGP = NJLELAOLJLP.ReadInt32();
				break;
			case 266u:
				KBCKJBBCBNM = NJLELAOLJLP.ReadString();
				break;
			case 272u:
				PMNHHPFICLO = NJLELAOLJLP.ReadUInt32();
				break;
			case 282u:
				LOJDGHMDKOG = NJLELAOLJLP.ReadString();
				break;
			case 288u:
				PJMAGDIMLGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 296u:
				DOHLBIOGOFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 304u:
				LGIMDHHLABA = NJLELAOLJLP.ReadBool();
				break;
			case 312u:
				MIBKKGLOEFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 320u:
				MGFPLMPLCFH = NJLELAOLJLP.ReadUInt32();
				break;
			case 328u:
				BCGNDGLJCFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 336u:
				LONGGHLNLAA = NJLELAOLJLP.ReadInt32();
				break;
			case 346u:
				JEILEFJDOIL = NJLELAOLJLP.ReadString();
				break;
			case 352u:
				CDNMGOFJLJB = NJLELAOLJLP.ReadBool();
				break;
			case 360u:
				OLPLGBLGLOI = NJLELAOLJLP.ReadUInt32();
				break;
			case 368u:
				PCPCHNNNNKN = NJLELAOLJLP.ReadUInt32();
				break;
			case 376u:
			case 378u:
				PPFNCIJMMOD.AddEntriesFrom(NJLELAOLJLP, MBGGPOKOMNB);
				break;
			case 384u:
				JAKMGNOKHMP = NJLELAOLJLP.ReadUInt32();
				break;
			case 392u:
				JDAGIKLDCGH = (MEGLKEEKOOK)NJLELAOLJLP.ReadEnum();
				break;
			case 400u:
				MKEMIOIDLAH = (HPAOFLCNNBM)NJLELAOLJLP.ReadEnum();
				break;
			case 410u:
				LAKBADFFOKM = NJLELAOLJLP.ReadString();
				break;
			case 416u:
				IFDJGLHIPEG = NJLELAOLJLP.ReadInt32();
				break;
			case 424u:
				HBOMHICAAFK = NJLELAOLJLP.ReadInt32();
				break;
			case 432u:
			case 434u:
				PDALLJAJBDJ.AddEntriesFrom(NJLELAOLJLP, DNALIBAFJFA);
				break;
			case 442u:
				EOAHDBNEGHC = NJLELAOLJLP.ReadString();
				break;
			case 448u:
				INAAOFEJGHB = NJLELAOLJLP.ReadInt32();
				break;
			case 458u:
				GAEOPFIDAKL = NJLELAOLJLP.ReadString();
				break;
			case 464u:
			case 466u:
				FICNLCKMJGP.AddEntriesFrom(NJLELAOLJLP, PLEPPJBKPKN);
				break;
			case 472u:
				PPDCOPPPEGD = NJLELAOLJLP.ReadUInt32();
				break;
			case 482u:
				INHCFKICBGD = NJLELAOLJLP.ReadString();
				break;
			case 488u:
				IBNFNEBOHML = NJLELAOLJLP.ReadBool();
				break;
			case 496u:
				HCLMNMFDEMI = NJLELAOLJLP.ReadBool();
				break;
			case 504u:
			case 506u:
				JCGDPHONNBI.AddEntriesFrom(NJLELAOLJLP, CPPFBCOOINK);
				break;
			case 514u:
				ODEGCOCIJNP.AddEntriesFrom(NJLELAOLJLP, MGMICIBJJFD);
				break;
			case 520u:
				FFLEPPPIBHJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 528u:
				PCLJNBCNCHF = NJLELAOLJLP.ReadUInt32();
				break;
			case 536u:
				JMCLMDMFAND = NJLELAOLJLP.ReadUInt32();
				break;
			case 544u:
				JPCNIMAMLFO = NJLELAOLJLP.ReadUInt32();
				break;
			case 552u:
				MHICGKPLJPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 560u:
				DCKHJEPAPOG = NJLELAOLJLP.ReadUInt32();
				break;
			case 568u:
				EFFGKOPENII = NJLELAOLJLP.ReadUInt32();
				break;
			case 576u:
				FKAKKHFICMI = NJLELAOLJLP.ReadUInt32();
				break;
			case 584u:
				COIGNOJOHPC = NJLELAOLJLP.ReadUInt32();
				break;
			case 594u:
				LGDNAJAPDHE = NJLELAOLJLP.ReadString();
				break;
			case 601u:
			case 602u:
				OECEJEKBLOI.AddEntriesFrom(NJLELAOLJLP, IIELNNEHFIF);
				break;
			case 610u:
				DDNMMBHCDAI = NJLELAOLJLP.ReadString();
				break;
			case 618u:
				EMEGFAMHCCF = NJLELAOLJLP.ReadString();
				break;
			case 625u:
				JACEIEDLMBP = NJLELAOLJLP.ReadDouble();
				break;
			case 632u:
				MAGLOJKJJHB = NJLELAOLJLP.ReadBool();
				break;
			case 640u:
				DCDLMDBBFAH = NJLELAOLJLP.ReadBool();
				break;
			case 648u:
				PHIKMACEOJC = NJLELAOLJLP.ReadBool();
				break;
			case 656u:
				HPKCFEEBFDF = NJLELAOLJLP.ReadBool();
				break;
			case 664u:
				HBDLKHOOLFF = NJLELAOLJLP.ReadUInt32();
				break;
			case 672u:
				KMFAKHNMPGJ = NJLELAOLJLP.ReadInt32();
				break;
			case 680u:
				HFCDCOABCDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 688u:
				DOKBLABPNID = NJLELAOLJLP.ReadBool();
				break;
			case 696u:
				HBANBFINADP = NJLELAOLJLP.ReadUInt32();
				break;
			case 704u:
				PFIHIPFBJPN = NJLELAOLJLP.ReadInt32();
				break;
			case 712u:
			case 714u:
				DNMEFMPMEBJ.AddEntriesFrom(NJLELAOLJLP, HDHIIENAEIJ);
				break;
			case 720u:
				KCNKKOCJPAN = NJLELAOLJLP.ReadBool();
				break;
			case 728u:
				JDKOBKHPMNP = NJLELAOLJLP.ReadInt32();
				break;
			case 737u:
				GFICBGBFDJC = NJLELAOLJLP.ReadDouble();
				break;
			case 744u:
				NGDDOMMHHAA = NJLELAOLJLP.ReadBool();
				break;
			case 752u:
				JBGHEACNBPL = NJLELAOLJLP.ReadUInt32();
				break;
			case 760u:
				CEFKFDLLBIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 768u:
				HPOMACBONJI = NJLELAOLJLP.ReadUInt32();
				break;
			case 776u:
				GAFOCGPFANB = NJLELAOLJLP.ReadInt32();
				break;
			case 784u:
				KIJEOHHPNNB = NJLELAOLJLP.ReadInt32();
				break;
			case 792u:
				AOLKCFLGJCI = NJLELAOLJLP.ReadInt32();
				break;
			case 800u:
				IIBEEHBKFDG = NJLELAOLJLP.ReadInt32();
				break;
			case 808u:
				EOIJGNMFBBG = NJLELAOLJLP.ReadInt32();
				break;
			case 818u:
				LKHHCOPGFMP = NJLELAOLJLP.ReadString();
				break;
			case 824u:
				FHKBAMLPNOG = NJLELAOLJLP.ReadBool();
				break;
			case 833u:
				PNDCELNFDPL = NJLELAOLJLP.ReadDouble();
				break;
			case 840u:
				LKIHBHPKLGA = NJLELAOLJLP.ReadInt32();
				break;
			case 848u:
				PAMPPKANCML = NJLELAOLJLP.ReadInt32();
				break;
			case 856u:
				LDEFEAMDDEL = NJLELAOLJLP.ReadUInt32();
				break;
			case 864u:
			case 866u:
				FMGBGCJJDJD.AddEntriesFrom(NJLELAOLJLP, BLOKJGIBAAL);
				break;
			case 872u:
			case 874u:
				LBBEDCOCOJG.AddEntriesFrom(NJLELAOLJLP, FDKKEEOPDOM);
				break;
			case 880u:
				LHKBDOEFNOM = NJLELAOLJLP.ReadUInt32();
				break;
			case 890u:
				DDOKMDAENBO = NJLELAOLJLP.ReadString();
				break;
			case 896u:
				LNHFAFFEPHL = NJLELAOLJLP.ReadInt32();
				break;
			case 904u:
			case 906u:
				CIFIKOIBBKE.AddEntriesFrom(NJLELAOLJLP, FJIPKGFGCOJ);
				break;
			case 912u:
				JGIFIEKGKOG = NJLELAOLJLP.ReadInt32();
				break;
			case 920u:
				CAJHINBCBEJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 928u:
			case 930u:
				BIAFDBJFJMC.AddEntriesFrom(NJLELAOLJLP, GGDLFKIIFEH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(HNOIJIAPLAD FAGMGGJEEDO)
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
		if (KOIMMNKCGEE != FAGMGGJEEDO.KOIMMNKCGEE)
		{
			return false;
		}
		if (FKDGELDHGHP != FAGMGGJEEDO.FKDGELDHGHP)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(HGJOJJNDECG, FAGMGGJEEDO.HGJOJJNDECG))
		{
			return false;
		}
		if (!object.Equals(CKODOHIKMIF, FAGMGGJEEDO.CKODOHIKMIF))
		{
			return false;
		}
		if (EOKOKEOPBGK != FAGMGGJEEDO.EOKOKEOPBGK)
		{
			return false;
		}
		if (MFLGAMGFFAL != FAGMGGJEEDO.MFLGAMGFFAL)
		{
			return false;
		}
		if (KLAEPHABIBA != FAGMGGJEEDO.KLAEPHABIBA)
		{
			return false;
		}
		if (FKNGKMICFOJ != FAGMGGJEEDO.FKNGKMICFOJ)
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (JKGCDHFGLEF != FAGMGGJEEDO.JKGCDHFGLEF)
		{
			return false;
		}
		if (PKINGNJCLPE != FAGMGGJEEDO.PKINGNJCLPE)
		{
			return false;
		}
		if (!NCHJBALGMDM.Equals(FAGMGGJEEDO.NCHJBALGMDM))
		{
			return false;
		}
		if (!KMKKPPIPBCC.Equals(FAGMGGJEEDO.KMKKPPIPBCC))
		{
			return false;
		}
		if (CPNDFIDKOMJ != FAGMGGJEEDO.CPNDFIDKOMJ)
		{
			return false;
		}
		if (!IDOLKBAMHEF.Equals(FAGMGGJEEDO.IDOLKBAMHEF))
		{
			return false;
		}
		if (!HHCFKFIIPCL.Equals(FAGMGGJEEDO.HHCFKFIIPCL))
		{
			return false;
		}
		if (!FAGNPEBEBKC.Equals(FAGMGGJEEDO.FAGNPEBEBKC))
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (FPFKPDKPDHO != FAGMGGJEEDO.FPFKPDKPDHO)
		{
			return false;
		}
		if (MDOHJIEDHKB != FAGMGGJEEDO.MDOHJIEDHKB)
		{
			return false;
		}
		if (EGJDDMCBANP != FAGMGGJEEDO.EGJDDMCBANP)
		{
			return false;
		}
		if (CMMIDOMAAOA != FAGMGGJEEDO.CMMIDOMAAOA)
		{
			return false;
		}
		if (PPGDKONNEKJ != FAGMGGJEEDO.PPGDKONNEKJ)
		{
			return false;
		}
		if (EBIJGBFLIBJ != FAGMGGJEEDO.EBIJGBFLIBJ)
		{
			return false;
		}
		if (AELHPPBOCHM != FAGMGGJEEDO.AELHPPBOCHM)
		{
			return false;
		}
		if (JDNOFBGFBPL != FAGMGGJEEDO.JDNOFBGFBPL)
		{
			return false;
		}
		if (DEEHHMGDHMB != FAGMGGJEEDO.DEEHHMGDHMB)
		{
			return false;
		}
		if (OONHNGBFGMI != FAGMGGJEEDO.OONHNGBFGMI)
		{
			return false;
		}
		if (KBHILBENCGE != FAGMGGJEEDO.KBHILBENCGE)
		{
			return false;
		}
		if (FGEBFJNKIGP != FAGMGGJEEDO.FGEBFJNKIGP)
		{
			return false;
		}
		if (KBCKJBBCBNM != FAGMGGJEEDO.KBCKJBBCBNM)
		{
			return false;
		}
		if (PMNHHPFICLO != FAGMGGJEEDO.PMNHHPFICLO)
		{
			return false;
		}
		if (LOJDGHMDKOG != FAGMGGJEEDO.LOJDGHMDKOG)
		{
			return false;
		}
		if (PJMAGDIMLGE != FAGMGGJEEDO.PJMAGDIMLGE)
		{
			return false;
		}
		if (DOHLBIOGOFE != FAGMGGJEEDO.DOHLBIOGOFE)
		{
			return false;
		}
		if (LGIMDHHLABA != FAGMGGJEEDO.LGIMDHHLABA)
		{
			return false;
		}
		if (MIBKKGLOEFK != FAGMGGJEEDO.MIBKKGLOEFK)
		{
			return false;
		}
		if (MGFPLMPLCFH != FAGMGGJEEDO.MGFPLMPLCFH)
		{
			return false;
		}
		if (BCGNDGLJCFK != FAGMGGJEEDO.BCGNDGLJCFK)
		{
			return false;
		}
		if (LONGGHLNLAA != FAGMGGJEEDO.LONGGHLNLAA)
		{
			return false;
		}
		if (JEILEFJDOIL != FAGMGGJEEDO.JEILEFJDOIL)
		{
			return false;
		}
		if (CDNMGOFJLJB != FAGMGGJEEDO.CDNMGOFJLJB)
		{
			return false;
		}
		if (OLPLGBLGLOI != FAGMGGJEEDO.OLPLGBLGLOI)
		{
			return false;
		}
		if (PCPCHNNNNKN != FAGMGGJEEDO.PCPCHNNNNKN)
		{
			return false;
		}
		if (!PPFNCIJMMOD.Equals(FAGMGGJEEDO.PPFNCIJMMOD))
		{
			return false;
		}
		if (JAKMGNOKHMP != FAGMGGJEEDO.JAKMGNOKHMP)
		{
			return false;
		}
		if (IPAAIIGIIAF != FAGMGGJEEDO.IPAAIIGIIAF)
		{
			return false;
		}
		if (KJBBMPMNNEI != FAGMGGJEEDO.KJBBMPMNNEI)
		{
			return false;
		}
		if (LAKBADFFOKM != FAGMGGJEEDO.LAKBADFFOKM)
		{
			return false;
		}
		if (IFDJGLHIPEG != FAGMGGJEEDO.IFDJGLHIPEG)
		{
			return false;
		}
		if (HBOMHICAAFK != FAGMGGJEEDO.HBOMHICAAFK)
		{
			return false;
		}
		if (!PDALLJAJBDJ.Equals(FAGMGGJEEDO.PDALLJAJBDJ))
		{
			return false;
		}
		if (EOAHDBNEGHC != FAGMGGJEEDO.EOAHDBNEGHC)
		{
			return false;
		}
		if (INAAOFEJGHB != FAGMGGJEEDO.INAAOFEJGHB)
		{
			return false;
		}
		if (GAEOPFIDAKL != FAGMGGJEEDO.GAEOPFIDAKL)
		{
			return false;
		}
		if (!FICNLCKMJGP.Equals(FAGMGGJEEDO.FICNLCKMJGP))
		{
			return false;
		}
		if (PPDCOPPPEGD != FAGMGGJEEDO.PPDCOPPPEGD)
		{
			return false;
		}
		if (INHCFKICBGD != FAGMGGJEEDO.INHCFKICBGD)
		{
			return false;
		}
		if (IBNFNEBOHML != FAGMGGJEEDO.IBNFNEBOHML)
		{
			return false;
		}
		if (HCLMNMFDEMI != FAGMGGJEEDO.HCLMNMFDEMI)
		{
			return false;
		}
		if (!JCGDPHONNBI.Equals(FAGMGGJEEDO.JCGDPHONNBI))
		{
			return false;
		}
		if (!DCNBOMNPDGD.Equals(FAGMGGJEEDO.DCNBOMNPDGD))
		{
			return false;
		}
		if (FFLEPPPIBHJ != FAGMGGJEEDO.FFLEPPPIBHJ)
		{
			return false;
		}
		if (PCLJNBCNCHF != FAGMGGJEEDO.PCLJNBCNCHF)
		{
			return false;
		}
		if (JMCLMDMFAND != FAGMGGJEEDO.JMCLMDMFAND)
		{
			return false;
		}
		if (JPCNIMAMLFO != FAGMGGJEEDO.JPCNIMAMLFO)
		{
			return false;
		}
		if (MHICGKPLJPM != FAGMGGJEEDO.MHICGKPLJPM)
		{
			return false;
		}
		if (DCKHJEPAPOG != FAGMGGJEEDO.DCKHJEPAPOG)
		{
			return false;
		}
		if (EFFGKOPENII != FAGMGGJEEDO.EFFGKOPENII)
		{
			return false;
		}
		if (FKAKKHFICMI != FAGMGGJEEDO.FKAKKHFICMI)
		{
			return false;
		}
		if (COIGNOJOHPC != FAGMGGJEEDO.COIGNOJOHPC)
		{
			return false;
		}
		if (LGDNAJAPDHE != FAGMGGJEEDO.LGDNAJAPDHE)
		{
			return false;
		}
		if (!OECEJEKBLOI.Equals(FAGMGGJEEDO.OECEJEKBLOI))
		{
			return false;
		}
		if (DDNMMBHCDAI != FAGMGGJEEDO.DDNMMBHCDAI)
		{
			return false;
		}
		if (EMEGFAMHCCF != FAGMGGJEEDO.EMEGFAMHCCF)
		{
			return false;
		}
		if (JACEIEDLMBP != FAGMGGJEEDO.JACEIEDLMBP)
		{
			return false;
		}
		if (MAGLOJKJJHB != FAGMGGJEEDO.MAGLOJKJJHB)
		{
			return false;
		}
		if (DCDLMDBBFAH != FAGMGGJEEDO.DCDLMDBBFAH)
		{
			return false;
		}
		if (PHIKMACEOJC != FAGMGGJEEDO.PHIKMACEOJC)
		{
			return false;
		}
		if (HPKCFEEBFDF != FAGMGGJEEDO.HPKCFEEBFDF)
		{
			return false;
		}
		if (HBDLKHOOLFF != FAGMGGJEEDO.HBDLKHOOLFF)
		{
			return false;
		}
		if (KMFAKHNMPGJ != FAGMGGJEEDO.KMFAKHNMPGJ)
		{
			return false;
		}
		if (HFCDCOABCDO != FAGMGGJEEDO.HFCDCOABCDO)
		{
			return false;
		}
		if (DOKBLABPNID != FAGMGGJEEDO.DOKBLABPNID)
		{
			return false;
		}
		if (HBANBFINADP != FAGMGGJEEDO.HBANBFINADP)
		{
			return false;
		}
		if (PFIHIPFBJPN != FAGMGGJEEDO.PFIHIPFBJPN)
		{
			return false;
		}
		if (!DNMEFMPMEBJ.Equals(FAGMGGJEEDO.DNMEFMPMEBJ))
		{
			return false;
		}
		if (KCNKKOCJPAN != FAGMGGJEEDO.KCNKKOCJPAN)
		{
			return false;
		}
		if (JDKOBKHPMNP != FAGMGGJEEDO.JDKOBKHPMNP)
		{
			return false;
		}
		if (GFICBGBFDJC != FAGMGGJEEDO.GFICBGBFDJC)
		{
			return false;
		}
		if (NGDDOMMHHAA != FAGMGGJEEDO.NGDDOMMHHAA)
		{
			return false;
		}
		if (JBGHEACNBPL != FAGMGGJEEDO.JBGHEACNBPL)
		{
			return false;
		}
		if (CEFKFDLLBIK != FAGMGGJEEDO.CEFKFDLLBIK)
		{
			return false;
		}
		if (HPOMACBONJI != FAGMGGJEEDO.HPOMACBONJI)
		{
			return false;
		}
		if (GAFOCGPFANB != FAGMGGJEEDO.GAFOCGPFANB)
		{
			return false;
		}
		if (KIJEOHHPNNB != FAGMGGJEEDO.KIJEOHHPNNB)
		{
			return false;
		}
		if (AOLKCFLGJCI != FAGMGGJEEDO.AOLKCFLGJCI)
		{
			return false;
		}
		if (IIBEEHBKFDG != FAGMGGJEEDO.IIBEEHBKFDG)
		{
			return false;
		}
		if (EOIJGNMFBBG != FAGMGGJEEDO.EOIJGNMFBBG)
		{
			return false;
		}
		if (LKHHCOPGFMP != FAGMGGJEEDO.LKHHCOPGFMP)
		{
			return false;
		}
		if (FHKBAMLPNOG != FAGMGGJEEDO.FHKBAMLPNOG)
		{
			return false;
		}
		if (PNDCELNFDPL != FAGMGGJEEDO.PNDCELNFDPL)
		{
			return false;
		}
		if (LKIHBHPKLGA != FAGMGGJEEDO.LKIHBHPKLGA)
		{
			return false;
		}
		if (PAMPPKANCML != FAGMGGJEEDO.PAMPPKANCML)
		{
			return false;
		}
		if (LDEFEAMDDEL != FAGMGGJEEDO.LDEFEAMDDEL)
		{
			return false;
		}
		if (!FMGBGCJJDJD.Equals(FAGMGGJEEDO.FMGBGCJJDJD))
		{
			return false;
		}
		if (!LBBEDCOCOJG.Equals(FAGMGGJEEDO.LBBEDCOCOJG))
		{
			return false;
		}
		if (LHKBDOEFNOM != FAGMGGJEEDO.LHKBDOEFNOM)
		{
			return false;
		}
		if (DDOKMDAENBO != FAGMGGJEEDO.DDOKMDAENBO)
		{
			return false;
		}
		if (LNHFAFFEPHL != FAGMGGJEEDO.LNHFAFFEPHL)
		{
			return false;
		}
		if (!CIFIKOIBBKE.Equals(FAGMGGJEEDO.CIFIKOIBBKE))
		{
			return false;
		}
		if (JGIFIEKGKOG != FAGMGGJEEDO.JGIFIEKGKOG)
		{
			return false;
		}
		if (CAJHINBCBEJ != FAGMGGJEEDO.CAJHINBCBEJ)
		{
			return false;
		}
		if (!BIAFDBJFJMC.Equals(FAGMGGJEEDO.BIAFDBJFJMC))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	public bool JGGCBFMNCFN()
	{
		return NLCEOGLCJCH == 52;
	}

	public bool EDIJBGMFGCB()
	{
		return KHBGCNEHCKJ == 2;
	}

	private void IICBPLJIGEM()
	{
		if (!NLEPCAMPMMN)
		{
			NLEPCAMPMMN = true;
			BCBKBJOMFPC = LKPKEOCIFAI.EKAILJAPOFG.GetDataById(DABMILPHGHA, ignoreEmpty: true);
			if (OPHCNFHPCBI != null)
			{
				GBEACIFBLIM = LKPKEOCIFAI.PNHOAAHJBCH.GetDataById(OPHCNFHPCBI.OBABGIKACIM).NKLOIHCAJOG;
				JNANKEPGOAA = Path.GetFileName(GBEACIFBLIM);
				AFBJODFPEHL = "Assets/ArtsResource/Scene/" + Path.GetDirectoryName(GBEACIFBLIM).Replace("\\", "/");
				GBEACIFBLIM = "Assets/ArtsResource/Scene/" + GBEACIFBLIM;
				OAAJHHACGBF = LKPKEOCIFAI.PNHOAAHJBCH.GetDataById(BCBKBJOMFPC.OBABGIKACIM).AEJGELHKGGJ;
				OAAJHHACGBF = "Assets/Level/" + OAAJHHACGBF;
			}
		}
	}

	public bool EMGACOIJGDC()
	{
		return LNJMKFILNNF.Count != 0;
	}

	public bool MCDPOOHIEMG()
	{
		if (NLCEOGLCJCH != 30)
		{
			return NLCEOGLCJCH == 35;
		}
		return true;
	}

	public void Init()
	{
		NLEPCAMPMMN = false;
	}

	[DebuggerNonUserCode]
	public HNOIJIAPLAD()
	{
	}
}
