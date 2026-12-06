using System;
using System.Collections.Generic;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PCODPEIDJAH : FNJFJGIKAEC, IMessage<PCODPEIDJAH>, IMessage, IEquatable<PCODPEIDJAH>, IDeepCloneable<PCODPEIDJAH>, OCKHJIPBLAO, BIBOKPINHGF
{
	public enum BLPNHEGMNEP
	{
		eNone,
		eHG,
		eSMG,
		eRF,
		eAR,
		eMG,
		eSG
	}

	private static readonly MessageParser<PCODPEIDJAH> MMNJJHHIGGP = new MessageParser<PCODPEIDJAH>(() => new PCODPEIDJAH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int OPMBHHNPJKE = 3;

	private JPKBLHJDOAI MBGNDOJCION;

	public const int IMIAMCABKCB = 4;

	private string BHBMOKPHJNJ = "";

	public const int IICKFJMAJPL = 5;

	private string LBCLLGCEHPF = "";

	public const int APODHOIIKJJ = 6;

	private JPKBLHJDOAI KDDPANMKNNA;

	public const int OFACCIIPPIH = 7;

	private JPKBLHJDOAI JAIGPJAILGG;

	public const int MOINEAANIEF = 8;

	private string EJAAPEFDGPF = "";

	public const int IHILEHLCADF = 9;

	private string AALNFNGBMLP = "";

	public const int MBKDANLEPDK = 10;

	private int GCMIOPOCHGH;

	public const int ADOMIMJPHNE = 11;

	private uint FOAMBMDHMOD;

	public const int LHMJGOPOMOJ = 12;

	private uint OEGBMAMAHHB;

	public const int GKGIPIJMACH = 13;

	private int EMIIAGCCHDE;

	public const int FLCMFGNLPHA = 14;

	private static readonly FieldCodec<uint> LJHHPNEOFHI = FieldCodec.ForUInt32(114u);

	private readonly RepeatedField<uint> LEKHLDOBOJO = new RepeatedField<uint>();

	public const int LAJALFJENKH = 15;

	private int PIHDDFKBLJN;

	public const int OPHDOCHLHNA = 16;

	private uint FGHDAPJOALD;

	public const int HFIBNPEPJBD = 17;

	private uint BDDKHPMMAKL;

	public const int GMFLHGGCDAB = 18;

	private uint GPDGPHOJALJ;

	public const int KDMANNMMDIL = 19;

	private static readonly FieldCodec<uint> JCKMHIIONEP = FieldCodec.ForUInt32(154u);

	private readonly RepeatedField<uint> JHKICELOKCL = new RepeatedField<uint>();

	public const int HPJGAFBDIKG = 20;

	private static readonly FieldCodec<uint> LBHEHMJGPLC = FieldCodec.ForUInt32(162u);

	private readonly RepeatedField<uint> FKOAJLEMPEG = new RepeatedField<uint>();

	public const int FEOFEBBCHEH = 21;

	private static readonly FieldCodec<int> CCKAOJOEBLI = FieldCodec.ForInt32(170u);

	private readonly RepeatedField<int> HBOPBKMNLJF = new RepeatedField<int>();

	public const int LLMJCBECOLP = 22;

	private uint EMCFGGHMOND;

	public const int IJPJPAMDJNE = 23;

	private uint BCKPJAIENMK;

	public const int BLLEJIKAHKA = 24;

	private static readonly FieldCodec<uint> MODLCFKNOLE = FieldCodec.ForUInt32(194u);

	private readonly RepeatedField<uint> ONMGMNNNDPL = new RepeatedField<uint>();

	public const int PIJGHGEFOBF = 25;

	private static readonly FieldCodec<uint> KLKMHKLOLJM = FieldCodec.ForUInt32(202u);

	private readonly RepeatedField<uint> HILNGHIFJEB = new RepeatedField<uint>();

	public const int ILPPNMEOJCB = 26;

	private uint GKLIPDCEEBJ;

	public const int NFGKMJOMBGI = 27;

	private uint CNCLHNCDIID;

	public const int CEKMMGFOEIJ = 28;

	private static readonly MapField<uint, uint>.Codec ANJGKKGGJDE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 226u);

	private readonly MapField<uint, uint> DLHGPBLDLEN = new MapField<uint, uint>();

	public const int MOFEEJFLLED = 29;

	private uint JPOEENCEBPF;

	public const int EKPJGCKIFAO = 30;

	private bool EMMNKIJHOBG;

	public const int LPGKGEFGMPK = 31;

	private uint PBCJDKJAKAI;

	public const int EJDMNIBIGOP = 32;

	private uint NELOKGGAEOM;

	public const int ODOLINAMFIA = 33;

	private uint KLFBOGNEFBM;

	public const int BEHPBBFNDMO = 34;

	private uint LKELOPHJIEH;

	public const int HDLMDJKPPLK = 35;

	private uint MIOIFGPHPEB;

	public const int OGANNLDMLJD = 36;

	private string BIMJBIEJBDD = "";

	public const int PDIACCOECLD = 37;

	private uint EKGCKLMOPGM;

	public const int FONLCNPNFKO = 38;

	private uint MOBOGLPGJMH;

	public const int HPHPBMOBMLE = 39;

	private static readonly FieldCodec<uint> GCGABPPAFHP = FieldCodec.ForUInt32(314u);

	private readonly RepeatedField<uint> PPBHOEDEEJM = new RepeatedField<uint>();

	public const int IBBIHMDJMON = 40;

	private uint PCFPMIJGFPO;

	public const int PEGCNJOIFOE = 41;

	private static readonly FieldCodec<uint> HMCMMBEEBDN = FieldCodec.ForUInt32(330u);

	private readonly RepeatedField<uint> HIOGGCJMOND = new RepeatedField<uint>();

	public const int HGDPAEDOMCG = 42;

	private uint NPLJLMHKGDE;

	public const int JDHIBBANGNM = 43;

	private uint HBAMCJGBMBE;

	public const int GFDJCHHCLPO = 44;

	private uint DCGPAAJHMOO;

	public const int BGEAHMLHCEO = 45;

	private uint OHMHHOKNHPO;

	public const int HEIFLNLMEEA = 46;

	private static readonly FieldCodec<uint> DOAJOEPAJMI = FieldCodec.ForUInt32(370u);

	private readonly RepeatedField<uint> DHKPHFKCHNL = new RepeatedField<uint>();

	public const int IFHLEIIDLBI = 47;

	private uint OJDADOCHGJH;

	public const int MBPFMABNAFG = 48;

	private string GLAHGNJEDGH = "";

	public const int IPKIDGMIJKB = 49;

	private static readonly FieldCodec<int> NKADLMDFDDE = FieldCodec.ForInt32(394u);

	private readonly RepeatedField<int> BMOKIMMADHK = new RepeatedField<int>();

	public const int KLKKDEJDHJN = 50;

	private uint PENPNMBMIPM;

	public const int DMNLHNDMPEE = 51;

	private string OBEHFIEPMOH = "";

	public const int OJLFMDFDDKL = 52;

	private string DHEEHGFKEDA = "";

	public const int OJBNMEAGCDB = 53;

	private uint PKAFKNJBJCH;

	public const int NKJBDDLMIPP = 54;

	private uint DHFAKMKHMGP;

	public const int JDMEGODHHCO = 55;

	private uint IFJCENHBNCL;

	public const int CCBOBJKIHAN = 56;

	private bool HMELEGPDAPJ;

	public const int EOCPFGLECOF = 57;

	private string CIEIKCJALLC = "";

	public const int CEHGALPOAAL = 58;

	private static readonly FieldCodec<int> IJALEJLOKFH = FieldCodec.ForInt32(466u);

	private readonly RepeatedField<int> EOHKEDAADBJ = new RepeatedField<int>();

	public const int MMCDNJLAAGL = 59;

	private uint NGJEEAGLOIG;

	public const int LNHNIFJIAJD = 60;

	private static readonly FieldCodec<uint> HHIFIHKJAJO = FieldCodec.ForUInt32(482u);

	private readonly RepeatedField<uint> HPFLBEDMPOA = new RepeatedField<uint>();

	public const int PHEKPEGLOGJ = 61;

	private int KINGCDADPFM;

	public const int CLEIDKPBHIG = 62;

	private int KJMFLIAJPOH;

	public const int EMBDAGANHFL = 63;

	private uint EPDCAENLPON;

	public const int DOKKCIADHNF = 64;

	private uint GEABMCGHAOH;

	public const int BMKLPFCECAO = 65;

	private int DPGBEONNABK;

	public const int IBNCLAFIJCG = 66;

	private uint CEAFEFOMCFI;

	public const int GEKGEKHIJIP = 67;

	private JPKBLHJDOAI LJFCEFNOMFC;

	public const int LKKCPDKILIF = 68;

	private static readonly FieldCodec<uint> MAHDNIMFNJC = FieldCodec.ForUInt32(546u);

	private readonly RepeatedField<uint> DBKNOKLPGEO = new RepeatedField<uint>();

	public const int IEHKDABNCBH = 69;

	private bool BIBLJDBJCIH;

	public const int JBHNGCJIJNA = 70;

	private static readonly FieldCodec<uint> DBAAJAMDIAM = FieldCodec.ForUInt32(562u);

	private readonly RepeatedField<uint> GAECMLIPCOM = new RepeatedField<uint>();

	public const int COMKAIMHBNP = 71;

	private static readonly FieldCodec<uint> NNBJLKGHIIN = FieldCodec.ForUInt32(570u);

	private readonly RepeatedField<uint> LHLJNDJJEIB = new RepeatedField<uint>();

	public const int HIFDJCMCIIL = 72;

	private uint IEKKLJCMECL;

	public BLPNHEGMNEP OPEILMDEOON;

	public int HCICEDMJFPN;

	public int HLOIMOOLGFH;

	public string[] MNDGGCGLBNA;

	public KKKHLGEPPEJ JJFJOECBHPM;

	public int DPKFJALGAJP;

	[DebuggerNonUserCode]
	public static MessageParser<PCODPEIDJAH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI DJALINLLLHN
	{
		get
		{
			return MBGNDOJCION;
		}
		set
		{
			MBGNDOJCION = value;
		}
	}

	[DebuggerNonUserCode]
	public string BHPNNBKIKDN
	{
		get
		{
			return BHBMOKPHJNJ;
		}
		set
		{
			BHBMOKPHJNJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IIGFHPBHOCL
	{
		get
		{
			return LBCLLGCEHPF;
		}
		set
		{
			LBCLLGCEHPF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI IFBLJBFLLJN
	{
		get
		{
			return KDDPANMKNNA;
		}
		set
		{
			KDDPANMKNNA = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NJIEPLGIKBO
	{
		get
		{
			return JAIGPJAILGG;
		}
		set
		{
			JAIGPJAILGG = value;
		}
	}

	[DebuggerNonUserCode]
	public string KECGDIPOJIG
	{
		get
		{
			return EJAAPEFDGPF;
		}
		set
		{
			EJAAPEFDGPF = ProtoPreconditions.CheckNotNull(value, "value");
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
	public uint CIABAKDFDMN
	{
		get
		{
			return FOAMBMDHMOD;
		}
		set
		{
			FOAMBMDHMOD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GCOMOELLLIF
	{
		get
		{
			return OEGBMAMAHHB;
		}
		set
		{
			OEGBMAMAHHB = value;
		}
	}

	[DebuggerNonUserCode]
	public int LPONIGMCBGN
	{
		get
		{
			return EMIIAGCCHDE;
		}
		set
		{
			EMIIAGCCHDE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NPCOLFGPJMK => LEKHLDOBOJO;

	[DebuggerNonUserCode]
	public int IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ICCMFIDNPGG
	{
		get
		{
			return FGHDAPJOALD;
		}
		set
		{
			FGHDAPJOALD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EHGAEKEAHEE
	{
		get
		{
			return BDDKHPMMAKL;
		}
		set
		{
			BDDKHPMMAKL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AGOHCPGMALE
	{
		get
		{
			return GPDGPHOJALJ;
		}
		set
		{
			GPDGPHOJALJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> FLJPPJJNHMC => JHKICELOKCL;

	[DebuggerNonUserCode]
	public RepeatedField<uint> CEOEGBGOGGB => FKOAJLEMPEG;

	[DebuggerNonUserCode]
	public RepeatedField<int> GPCLGILBBBI => HBOPBKMNLJF;

	[DebuggerNonUserCode]
	public uint BGNGHDPGLFL
	{
		get
		{
			return EMCFGGHMOND;
		}
		set
		{
			EMCFGGHMOND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AGOJPOMBPDK
	{
		get
		{
			return BCKPJAIENMK;
		}
		set
		{
			BCKPJAIENMK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> EKLBGPLMCND => ONMGMNNNDPL;

	[DebuggerNonUserCode]
	public RepeatedField<uint> EIMMLAMOOCI => HILNGHIFJEB;

	[DebuggerNonUserCode]
	public uint GNENGMCHKGN
	{
		get
		{
			return GKLIPDCEEBJ;
		}
		set
		{
			GKLIPDCEEBJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NGEHLFJDLCG
	{
		get
		{
			return CNCLHNCDIID;
		}
		set
		{
			CNCLHNCDIID = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NDJIJHPJHOC => DLHGPBLDLEN;

	[DebuggerNonUserCode]
	public uint EAELADBOFKE
	{
		get
		{
			return JPOEENCEBPF;
		}
		set
		{
			JPOEENCEBPF = value;
		}
	}

	[DebuggerNonUserCode]
	public bool ILKDKDGIFPC
	{
		get
		{
			return EMMNKIJHOBG;
		}
		set
		{
			EMMNKIJHOBG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DKBMLKJBFGP
	{
		get
		{
			return PBCJDKJAKAI;
		}
		set
		{
			PBCJDKJAKAI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ILFHBPIJGBG
	{
		get
		{
			return NELOKGGAEOM;
		}
		set
		{
			NELOKGGAEOM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NJOJPMADGME
	{
		get
		{
			return KLFBOGNEFBM;
		}
		set
		{
			KLFBOGNEFBM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GEHDGIPELJC
	{
		get
		{
			return LKELOPHJIEH;
		}
		set
		{
			LKELOPHJIEH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PMLLHAMHPFL
	{
		get
		{
			return MIOIFGPHPEB;
		}
		set
		{
			MIOIFGPHPEB = value;
		}
	}

	[DebuggerNonUserCode]
	public string FDJDDFKMAKG
	{
		get
		{
			return BIMJBIEJBDD;
		}
		set
		{
			BIMJBIEJBDD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint FJFJHNBDGDA
	{
		get
		{
			return EKGCKLMOPGM;
		}
		set
		{
			EKGCKLMOPGM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OKKOOLHAJIJ
	{
		get
		{
			return MOBOGLPGJMH;
		}
		set
		{
			MOBOGLPGJMH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KFEDAOJKFOF => PPBHOEDEEJM;

	[DebuggerNonUserCode]
	public uint NJAPFKJDJBP
	{
		get
		{
			return PCFPMIJGFPO;
		}
		set
		{
			PCFPMIJGFPO = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IHJBNJEDDCN => HIOGGCJMOND;

	[DebuggerNonUserCode]
	public uint OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KJEFJKMKOMK
	{
		get
		{
			return HBAMCJGBMBE;
		}
		set
		{
			HBAMCJGBMBE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HFGLBPFJAHK
	{
		get
		{
			return DCGPAAJHMOO;
		}
		set
		{
			DCGPAAJHMOO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IPNJBFHFJFK
	{
		get
		{
			return OHMHHOKNHPO;
		}
		set
		{
			OHMHHOKNHPO = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CAJNNOJDPFG => DHKPHFKCHNL;

	[DebuggerNonUserCode]
	public uint MNJGHFIMECB
	{
		get
		{
			return OJDADOCHGJH;
		}
		set
		{
			OJDADOCHGJH = value;
		}
	}

	[DebuggerNonUserCode]
	public string BLDFNEHBICI
	{
		get
		{
			return GLAHGNJEDGH;
		}
		set
		{
			GLAHGNJEDGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> MCPHGCMPOFN => BMOKIMMADHK;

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
	public string LHAICDBLGKJ
	{
		get
		{
			return DHEEHGFKEDA;
		}
		set
		{
			DHEEHGFKEDA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint MCIPADHMFBI
	{
		get
		{
			return PKAFKNJBJCH;
		}
		set
		{
			PKAFKNJBJCH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NGEFGCMFDEP
	{
		get
		{
			return DHFAKMKHMGP;
		}
		set
		{
			DHFAKMKHMGP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AHDNEPGHKBH
	{
		get
		{
			return IFJCENHBNCL;
		}
		set
		{
			IFJCENHBNCL = value;
		}
	}

	[DebuggerNonUserCode]
	public bool PGFBCNEONGP
	{
		get
		{
			return HMELEGPDAPJ;
		}
		set
		{
			HMELEGPDAPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string EFGPFIDHMIO
	{
		get
		{
			return CIEIKCJALLC;
		}
		set
		{
			CIEIKCJALLC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FKLIACPKNLC => EOHKEDAADBJ;

	[DebuggerNonUserCode]
	public uint JHEDICMCNEB
	{
		get
		{
			return NGJEEAGLOIG;
		}
		set
		{
			NGJEEAGLOIG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MAFGGLOJCLL => HPFLBEDMPOA;

	[DebuggerNonUserCode]
	public int EOJEDEBMOLB
	{
		get
		{
			return KINGCDADPFM;
		}
		set
		{
			KINGCDADPFM = value;
		}
	}

	[DebuggerNonUserCode]
	public int LLEPKMPJHAK
	{
		get
		{
			return KJMFLIAJPOH;
		}
		set
		{
			KJMFLIAJPOH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GKKIBPBBDNO
	{
		get
		{
			return EPDCAENLPON;
		}
		set
		{
			EPDCAENLPON = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AADDKGDPKKG
	{
		get
		{
			return GEABMCGHAOH;
		}
		set
		{
			GEABMCGHAOH = value;
		}
	}

	[DebuggerNonUserCode]
	public int PEMGFIPJFAB
	{
		get
		{
			return DPGBEONNABK;
		}
		set
		{
			DPGBEONNABK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EONDLMIEIPA
	{
		get
		{
			return CEAFEFOMCFI;
		}
		set
		{
			CEAFEFOMCFI = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GNMDHGHGCIL
	{
		get
		{
			return LJFCEFNOMFC;
		}
		set
		{
			LJFCEFNOMFC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> ELOCBMCEJAJ => DBKNOKLPGEO;

	[DebuggerNonUserCode]
	public bool GJPJFAKLCNK
	{
		get
		{
			return BIBLJDBJCIH;
		}
		set
		{
			BIBLJDBJCIH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BCFPNALHMNP => GAECMLIPCOM;

	[DebuggerNonUserCode]
	public RepeatedField<uint> LPKIKDPOAEK => LHLJNDJJEIB;

	[DebuggerNonUserCode]
	public uint EIDNHMGBMJI
	{
		get
		{
			return IEKKLJCMECL;
		}
		set
		{
			IEKKLJCMECL = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI NKJEENJHGMG => DJALINLLLHN;

	public string NFOGIEGKJFN => BHPNNBKIKDN;

	public string KDOFGHLOOCC => IIGFHPBHOCL;

	public JPKBLHJDOAI FNHHONGLOAE => IFBLJBFLLJN;

	public JPKBLHJDOAI ACCIGPJMFCH => NJIEPLGIKBO;

	public string LGOIJLLEAIE => KECGDIPOJIG;

	public string CLPIBAHMDDP => FKDGELDHGHP;

	public int PAPJDGEPNMB => NLCEOGLCJCH;

	public uint HFEHAIICHFN => CIABAKDFDMN;

	public uint EPPGFNADOHI => GCOMOELLLIF;

	public int NLICOIEBJDC => LPONIGMCBGN;

	public RepeatedField<uint> EIPACHJHJPO => NPCOLFGPJMK;

	public int LLHOLOLDGHL => IILPPJKCLIO;

	public uint DGPPOOEPCPP => ICCMFIDNPGG;

	public uint NHLFKPJDCCJ => EHGAEKEAHEE;

	public uint KOPGIMBDJJB => AGOHCPGMALE;

	public RepeatedField<uint> CHAAGEDMMAE => FLJPPJJNHMC;

	public RepeatedField<uint> ODBKPMEJLCO => CEOEGBGOGGB;

	public RepeatedField<int> PNBHJNPDBFH
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xCD*/;
		}
	}

	public uint FEEFMPNHIOM
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0003: Read out of bounds.*/;
		}
	}

	public uint CFMHCDOJPNJ => AGOJPOMBPDK;

	public RepeatedField<uint> GGDJBLMKGIH => EKLBGPLMCND;

	public RepeatedField<uint> BAIAFHGECIA => EIMMLAMOOCI;

	public uint FBCJAAKEGHB => GNENGMCHKGN;

	public uint IEMMBFLDMMF
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				_ = (ulong)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Invalid branch target*/;
			}
		}
	}

	public MapField<uint, uint> ANJHFKGDCFP => NDJIJHPJHOC;

	public uint KOFKJCDGIFD => EAELADBOFKE;

	public bool BPIMCKPINAP => ILKDKDGIFPC;

	public uint AHBDNJBNMKM => DKBMLKJBFGP;

	public uint JCNMFBDICCF => ILFHBPIJGBG;

	public uint FNCPCBDIIOM => NJOJPMADGME;

	public uint MFEDIPDEJIO => GEHDGIPELJC;

	public uint NEEHONMEEJE => PMLLHAMHPFL;

	public string CHJFNAIKPMA => FDJDDFKMAKG;

	public uint AFMGAJCPLGL => FJFJHNBDGDA;

	public uint LOOJIMMPAKK => OKKOOLHAJIJ;

	public RepeatedField<uint> AAJCEDDLHAD => KFEDAOJKFOF;

	public uint FOFDDIEMHCJ => NJAPFKJDJBP;

	public RepeatedField<uint> AIDMFFPFLEH => IHJBNJEDDCN;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	public uint FAOMLINJCDO => KJEFJKMKOMK;

	public uint APFFONCBFJO => HFGLBPFJAHK;

	public uint BDNKGEOOIHO => IPNJBFHFJFK;

	public RepeatedField<uint> NIENKBDPLJL => CAJNNOJDPFG;

	public uint NNEPIGDNEGL => MNJGHFIMECB;

	public string IBFFILGEKIN => BLDFNEHBICI;

	public RepeatedField<int> BIIGIECKPHG => MCPHGCMPOFN;

	public uint FJGNLLKNIHD => HFMEINEPBBE;

	public string AKBCMAECIMG => GCMPOAKJKEI;

	public string DGFAGIDBAOB => LHAICDBLGKJ;

	public uint NCICFHPJGIH => MCIPADHMFBI;

	public uint FFIJACOLDNM => NGEFGCMFDEP;

	public uint HPJGHIFBFJO => AHDNEPGHKBH;

	public bool BDOACHPHOKE => PGFBCNEONGP;

	public string FCMPFBFIEEH => EFGPFIDHMIO;

	public RepeatedField<int> MFLCJNBNNMI => FKLIACPKNLC;

	public uint PGDJCAMPOBP => JHEDICMCNEB;

	public RepeatedField<uint> FMGKGANIOGN => MAFGGLOJCLL;

	public int FLBKMBOEIHL => EOJEDEBMOLB;

	public int DKCGHDHPHEI => LLEPKMPJHAK;

	public uint KBPLKHOKBIM => GKKIBPBBDNO;

	public uint CNABKHFNNCE => AADDKGDPKKG;

	public int HJIJGILHCFN
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAD*/;
		}
	}

	public uint JCBPLPAGNLE => EONDLMIEIPA;

	public JPKBLHJDOAI HOOFIJHBEGF => GNMDHGHGCIL;

	public RepeatedField<uint> FKBBDBJJMAE => ELOCBMCEJAJ;

	public bool HALJECHLBOP => GJPJFAKLCNK;

	public RepeatedField<uint> MBHCHJEOOLD => BCFPNALHMNP;

	public RepeatedField<uint> CAKLKCDIPOC => LPKIKDPOAEK;

	public uint BNCFMDCIBNK => EIDNHMGBMJI;

	public uint LEFKPDMAAOC
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0003: Read out of bounds.*/;
		}
	}

	public int KBOAENIGFPA => DPKFJALGAJP;

	public int LOGLBIAFDIA => 0;

	public int ELJOPMMGKAH
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAD*/;
		}
	}

	public int MJKKDIJGFNA
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				_ = (ulong)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Invalid branch target*/;
			}
		}
	}

	public ICollection<int> OLIPPBIAGEB
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xCD*/;
		}
	}

	public uint MPFHIJHNEIP => 0u;

	public uint KBHJPPOEDJO => 0u;

	public uint AENAHKGIEBP
	{
		get
		{
			/*Error: Unknown opcode: 0x24*/;
		}
	}

	[DebuggerNonUserCode]
	public PCODPEIDJAH Clone()
	{
		return new PCODPEIDJAH(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PCODPEIDJAH FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.MBGNDOJCION != null)
		{
			if (MBGNDOJCION == null)
			{
				MBGNDOJCION = new JPKBLHJDOAI();
			}
			DJALINLLLHN.MergeFrom(FAGMGGJEEDO.DJALINLLLHN);
		}
		if (FAGMGGJEEDO.BHPNNBKIKDN.Length != 0)
		{
			BHPNNBKIKDN = FAGMGGJEEDO.BHPNNBKIKDN;
		}
		if (FAGMGGJEEDO.IIGFHPBHOCL.Length != 0)
		{
			IIGFHPBHOCL = FAGMGGJEEDO.IIGFHPBHOCL;
		}
		if (FAGMGGJEEDO.KDDPANMKNNA != null)
		{
			if (KDDPANMKNNA == null)
			{
				KDDPANMKNNA = new JPKBLHJDOAI();
			}
			IFBLJBFLLJN.MergeFrom(FAGMGGJEEDO.IFBLJBFLLJN);
		}
		if (FAGMGGJEEDO.JAIGPJAILGG != null)
		{
			if (JAIGPJAILGG == null)
			{
				JAIGPJAILGG = new JPKBLHJDOAI();
			}
			NJIEPLGIKBO.MergeFrom(FAGMGGJEEDO.NJIEPLGIKBO);
		}
		if (FAGMGGJEEDO.KECGDIPOJIG.Length != 0)
		{
			KECGDIPOJIG = FAGMGGJEEDO.KECGDIPOJIG;
		}
		if (FAGMGGJEEDO.FKDGELDHGHP.Length != 0)
		{
			FKDGELDHGHP = FAGMGGJEEDO.FKDGELDHGHP;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.CIABAKDFDMN != 0)
		{
			CIABAKDFDMN = FAGMGGJEEDO.CIABAKDFDMN;
		}
		if (FAGMGGJEEDO.GCOMOELLLIF != 0)
		{
			GCOMOELLLIF = FAGMGGJEEDO.GCOMOELLLIF;
		}
		if (FAGMGGJEEDO.LPONIGMCBGN != 0)
		{
			LPONIGMCBGN = FAGMGGJEEDO.LPONIGMCBGN;
		}
		LEKHLDOBOJO.Add(FAGMGGJEEDO.LEKHLDOBOJO);
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.ICCMFIDNPGG != 0)
		{
			ICCMFIDNPGG = FAGMGGJEEDO.ICCMFIDNPGG;
		}
		if (FAGMGGJEEDO.EHGAEKEAHEE != 0)
		{
			EHGAEKEAHEE = FAGMGGJEEDO.EHGAEKEAHEE;
		}
		if (FAGMGGJEEDO.AGOHCPGMALE != 0)
		{
			AGOHCPGMALE = FAGMGGJEEDO.AGOHCPGMALE;
		}
		JHKICELOKCL.Add(FAGMGGJEEDO.JHKICELOKCL);
		FKOAJLEMPEG.Add(FAGMGGJEEDO.FKOAJLEMPEG);
		HBOPBKMNLJF.Add(FAGMGGJEEDO.HBOPBKMNLJF);
		if (FAGMGGJEEDO.BGNGHDPGLFL != 0)
		{
			BGNGHDPGLFL = FAGMGGJEEDO.BGNGHDPGLFL;
		}
		if (FAGMGGJEEDO.AGOJPOMBPDK != 0)
		{
			AGOJPOMBPDK = FAGMGGJEEDO.AGOJPOMBPDK;
		}
		ONMGMNNNDPL.Add(FAGMGGJEEDO.ONMGMNNNDPL);
		HILNGHIFJEB.Add(FAGMGGJEEDO.HILNGHIFJEB);
		if (FAGMGGJEEDO.GNENGMCHKGN != 0)
		{
			GNENGMCHKGN = FAGMGGJEEDO.GNENGMCHKGN;
		}
		if (FAGMGGJEEDO.NGEHLFJDLCG != 0)
		{
			NGEHLFJDLCG = FAGMGGJEEDO.NGEHLFJDLCG;
		}
		DLHGPBLDLEN.Add(FAGMGGJEEDO.DLHGPBLDLEN);
		if (FAGMGGJEEDO.EAELADBOFKE != 0)
		{
			EAELADBOFKE = FAGMGGJEEDO.EAELADBOFKE;
		}
		if (FAGMGGJEEDO.ILKDKDGIFPC)
		{
			ILKDKDGIFPC = FAGMGGJEEDO.ILKDKDGIFPC;
		}
		if (FAGMGGJEEDO.DKBMLKJBFGP != 0)
		{
			DKBMLKJBFGP = FAGMGGJEEDO.DKBMLKJBFGP;
		}
		if (FAGMGGJEEDO.ILFHBPIJGBG != 0)
		{
			ILFHBPIJGBG = FAGMGGJEEDO.ILFHBPIJGBG;
		}
		if (FAGMGGJEEDO.NJOJPMADGME != 0)
		{
			NJOJPMADGME = FAGMGGJEEDO.NJOJPMADGME;
		}
		if (FAGMGGJEEDO.GEHDGIPELJC != 0)
		{
			GEHDGIPELJC = FAGMGGJEEDO.GEHDGIPELJC;
		}
		if (FAGMGGJEEDO.PMLLHAMHPFL != 0)
		{
			PMLLHAMHPFL = FAGMGGJEEDO.PMLLHAMHPFL;
		}
		if (FAGMGGJEEDO.FDJDDFKMAKG.Length != 0)
		{
			FDJDDFKMAKG = FAGMGGJEEDO.FDJDDFKMAKG;
		}
		if (FAGMGGJEEDO.FJFJHNBDGDA != 0)
		{
			FJFJHNBDGDA = FAGMGGJEEDO.FJFJHNBDGDA;
		}
		if (FAGMGGJEEDO.OKKOOLHAJIJ != 0)
		{
			OKKOOLHAJIJ = FAGMGGJEEDO.OKKOOLHAJIJ;
		}
		PPBHOEDEEJM.Add(FAGMGGJEEDO.PPBHOEDEEJM);
		if (FAGMGGJEEDO.NJAPFKJDJBP != 0)
		{
			NJAPFKJDJBP = FAGMGGJEEDO.NJAPFKJDJBP;
		}
		HIOGGCJMOND.Add(FAGMGGJEEDO.HIOGGCJMOND);
		if (FAGMGGJEEDO.OIHOGHDOJED != 0)
		{
			OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
		}
		if (FAGMGGJEEDO.KJEFJKMKOMK != 0)
		{
			KJEFJKMKOMK = FAGMGGJEEDO.KJEFJKMKOMK;
		}
		if (FAGMGGJEEDO.HFGLBPFJAHK != 0)
		{
			HFGLBPFJAHK = FAGMGGJEEDO.HFGLBPFJAHK;
		}
		if (FAGMGGJEEDO.IPNJBFHFJFK != 0)
		{
			IPNJBFHFJFK = FAGMGGJEEDO.IPNJBFHFJFK;
		}
		DHKPHFKCHNL.Add(FAGMGGJEEDO.DHKPHFKCHNL);
		if (FAGMGGJEEDO.MNJGHFIMECB != 0)
		{
			MNJGHFIMECB = FAGMGGJEEDO.MNJGHFIMECB;
		}
		if (FAGMGGJEEDO.BLDFNEHBICI.Length != 0)
		{
			BLDFNEHBICI = FAGMGGJEEDO.BLDFNEHBICI;
		}
		BMOKIMMADHK.Add(FAGMGGJEEDO.BMOKIMMADHK);
		if (FAGMGGJEEDO.HFMEINEPBBE != 0)
		{
			HFMEINEPBBE = FAGMGGJEEDO.HFMEINEPBBE;
		}
		if (FAGMGGJEEDO.GCMPOAKJKEI.Length != 0)
		{
			GCMPOAKJKEI = FAGMGGJEEDO.GCMPOAKJKEI;
		}
		if (FAGMGGJEEDO.LHAICDBLGKJ.Length != 0)
		{
			LHAICDBLGKJ = FAGMGGJEEDO.LHAICDBLGKJ;
		}
		if (FAGMGGJEEDO.MCIPADHMFBI != 0)
		{
			MCIPADHMFBI = FAGMGGJEEDO.MCIPADHMFBI;
		}
		if (FAGMGGJEEDO.NGEFGCMFDEP != 0)
		{
			NGEFGCMFDEP = FAGMGGJEEDO.NGEFGCMFDEP;
		}
		if (FAGMGGJEEDO.AHDNEPGHKBH != 0)
		{
			AHDNEPGHKBH = FAGMGGJEEDO.AHDNEPGHKBH;
		}
		if (FAGMGGJEEDO.PGFBCNEONGP)
		{
			PGFBCNEONGP = FAGMGGJEEDO.PGFBCNEONGP;
		}
		if (FAGMGGJEEDO.EFGPFIDHMIO.Length != 0)
		{
			EFGPFIDHMIO = FAGMGGJEEDO.EFGPFIDHMIO;
		}
		EOHKEDAADBJ.Add(FAGMGGJEEDO.EOHKEDAADBJ);
		if (FAGMGGJEEDO.JHEDICMCNEB != 0)
		{
			JHEDICMCNEB = FAGMGGJEEDO.JHEDICMCNEB;
		}
		HPFLBEDMPOA.Add(FAGMGGJEEDO.HPFLBEDMPOA);
		if (FAGMGGJEEDO.EOJEDEBMOLB != 0)
		{
			EOJEDEBMOLB = FAGMGGJEEDO.EOJEDEBMOLB;
		}
		if (FAGMGGJEEDO.LLEPKMPJHAK != 0)
		{
			LLEPKMPJHAK = FAGMGGJEEDO.LLEPKMPJHAK;
		}
		if (FAGMGGJEEDO.GKKIBPBBDNO != 0)
		{
			GKKIBPBBDNO = FAGMGGJEEDO.GKKIBPBBDNO;
		}
		if (FAGMGGJEEDO.AADDKGDPKKG != 0)
		{
			AADDKGDPKKG = FAGMGGJEEDO.AADDKGDPKKG;
		}
		if (FAGMGGJEEDO.PEMGFIPJFAB != 0)
		{
			PEMGFIPJFAB = FAGMGGJEEDO.PEMGFIPJFAB;
		}
		if (FAGMGGJEEDO.EONDLMIEIPA != 0)
		{
			EONDLMIEIPA = FAGMGGJEEDO.EONDLMIEIPA;
		}
		if (FAGMGGJEEDO.LJFCEFNOMFC != null)
		{
			if (LJFCEFNOMFC == null)
			{
				LJFCEFNOMFC = new JPKBLHJDOAI();
			}
			GNMDHGHGCIL.MergeFrom(FAGMGGJEEDO.GNMDHGHGCIL);
		}
		DBKNOKLPGEO.Add(FAGMGGJEEDO.DBKNOKLPGEO);
		if (FAGMGGJEEDO.GJPJFAKLCNK)
		{
			GJPJFAKLCNK = FAGMGGJEEDO.GJPJFAKLCNK;
		}
		GAECMLIPCOM.Add(FAGMGGJEEDO.GAECMLIPCOM);
		LHLJNDJJEIB.Add(FAGMGGJEEDO.LHLJNDJJEIB);
		if (FAGMGGJEEDO.EIDNHMGBMJI != 0)
		{
			EIDNHMGBMJI = FAGMGGJEEDO.EIDNHMGBMJI;
		}
	}

	[DebuggerNonUserCode]
	public PCODPEIDJAH()
	{
	}

	[DebuggerNonUserCode]
	public PCODPEIDJAH(PCODPEIDJAH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		DJALINLLLHN = ((FAGMGGJEEDO.MBGNDOJCION != null) ? FAGMGGJEEDO.DJALINLLLHN.Clone() : null);
		BHBMOKPHJNJ = FAGMGGJEEDO.BHBMOKPHJNJ;
		LBCLLGCEHPF = FAGMGGJEEDO.LBCLLGCEHPF;
		IFBLJBFLLJN = ((FAGMGGJEEDO.KDDPANMKNNA != null) ? FAGMGGJEEDO.IFBLJBFLLJN.Clone() : null);
		NJIEPLGIKBO = ((FAGMGGJEEDO.JAIGPJAILGG != null) ? FAGMGGJEEDO.NJIEPLGIKBO.Clone() : null);
		EJAAPEFDGPF = FAGMGGJEEDO.EJAAPEFDGPF;
		AALNFNGBMLP = FAGMGGJEEDO.AALNFNGBMLP;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		FOAMBMDHMOD = FAGMGGJEEDO.FOAMBMDHMOD;
		OEGBMAMAHHB = FAGMGGJEEDO.OEGBMAMAHHB;
		EMIIAGCCHDE = FAGMGGJEEDO.EMIIAGCCHDE;
		LEKHLDOBOJO = FAGMGGJEEDO.LEKHLDOBOJO.Clone();
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		FGHDAPJOALD = FAGMGGJEEDO.FGHDAPJOALD;
		BDDKHPMMAKL = FAGMGGJEEDO.BDDKHPMMAKL;
		GPDGPHOJALJ = FAGMGGJEEDO.GPDGPHOJALJ;
		JHKICELOKCL = FAGMGGJEEDO.JHKICELOKCL.Clone();
		FKOAJLEMPEG = FAGMGGJEEDO.FKOAJLEMPEG.Clone();
		HBOPBKMNLJF = FAGMGGJEEDO.HBOPBKMNLJF.Clone();
		EMCFGGHMOND = FAGMGGJEEDO.EMCFGGHMOND;
		BCKPJAIENMK = FAGMGGJEEDO.BCKPJAIENMK;
		ONMGMNNNDPL = FAGMGGJEEDO.ONMGMNNNDPL.Clone();
		HILNGHIFJEB = FAGMGGJEEDO.HILNGHIFJEB.Clone();
		GKLIPDCEEBJ = FAGMGGJEEDO.GKLIPDCEEBJ;
		CNCLHNCDIID = FAGMGGJEEDO.CNCLHNCDIID;
		DLHGPBLDLEN = FAGMGGJEEDO.DLHGPBLDLEN.Clone();
		JPOEENCEBPF = FAGMGGJEEDO.JPOEENCEBPF;
		EMMNKIJHOBG = FAGMGGJEEDO.EMMNKIJHOBG;
		PBCJDKJAKAI = FAGMGGJEEDO.PBCJDKJAKAI;
		NELOKGGAEOM = FAGMGGJEEDO.NELOKGGAEOM;
		KLFBOGNEFBM = FAGMGGJEEDO.KLFBOGNEFBM;
		LKELOPHJIEH = FAGMGGJEEDO.LKELOPHJIEH;
		MIOIFGPHPEB = FAGMGGJEEDO.MIOIFGPHPEB;
		BIMJBIEJBDD = FAGMGGJEEDO.BIMJBIEJBDD;
		EKGCKLMOPGM = FAGMGGJEEDO.EKGCKLMOPGM;
		MOBOGLPGJMH = FAGMGGJEEDO.MOBOGLPGJMH;
		PPBHOEDEEJM = FAGMGGJEEDO.PPBHOEDEEJM.Clone();
		PCFPMIJGFPO = FAGMGGJEEDO.PCFPMIJGFPO;
		HIOGGCJMOND = FAGMGGJEEDO.HIOGGCJMOND.Clone();
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
		HBAMCJGBMBE = FAGMGGJEEDO.HBAMCJGBMBE;
		DCGPAAJHMOO = FAGMGGJEEDO.DCGPAAJHMOO;
		OHMHHOKNHPO = FAGMGGJEEDO.OHMHHOKNHPO;
		DHKPHFKCHNL = FAGMGGJEEDO.DHKPHFKCHNL.Clone();
		OJDADOCHGJH = FAGMGGJEEDO.OJDADOCHGJH;
		GLAHGNJEDGH = FAGMGGJEEDO.GLAHGNJEDGH;
		BMOKIMMADHK = FAGMGGJEEDO.BMOKIMMADHK.Clone();
		PENPNMBMIPM = FAGMGGJEEDO.PENPNMBMIPM;
		OBEHFIEPMOH = FAGMGGJEEDO.OBEHFIEPMOH;
		DHEEHGFKEDA = FAGMGGJEEDO.DHEEHGFKEDA;
		PKAFKNJBJCH = FAGMGGJEEDO.PKAFKNJBJCH;
		DHFAKMKHMGP = FAGMGGJEEDO.DHFAKMKHMGP;
		IFJCENHBNCL = FAGMGGJEEDO.IFJCENHBNCL;
		HMELEGPDAPJ = FAGMGGJEEDO.HMELEGPDAPJ;
		CIEIKCJALLC = FAGMGGJEEDO.CIEIKCJALLC;
		EOHKEDAADBJ = FAGMGGJEEDO.EOHKEDAADBJ.Clone();
		NGJEEAGLOIG = FAGMGGJEEDO.NGJEEAGLOIG;
		HPFLBEDMPOA = FAGMGGJEEDO.HPFLBEDMPOA.Clone();
		KINGCDADPFM = FAGMGGJEEDO.KINGCDADPFM;
		KJMFLIAJPOH = FAGMGGJEEDO.KJMFLIAJPOH;
		EPDCAENLPON = FAGMGGJEEDO.EPDCAENLPON;
		GEABMCGHAOH = FAGMGGJEEDO.GEABMCGHAOH;
		DPGBEONNABK = FAGMGGJEEDO.DPGBEONNABK;
		CEAFEFOMCFI = FAGMGGJEEDO.CEAFEFOMCFI;
		GNMDHGHGCIL = ((FAGMGGJEEDO.LJFCEFNOMFC != null) ? FAGMGGJEEDO.GNMDHGHGCIL.Clone() : null);
		DBKNOKLPGEO = FAGMGGJEEDO.DBKNOKLPGEO.Clone();
		BIBLJDBJCIH = FAGMGGJEEDO.BIBLJDBJCIH;
		GAECMLIPCOM = FAGMGGJEEDO.GAECMLIPCOM.Clone();
		LHLJNDJJEIB = FAGMGGJEEDO.LHLJNDJJEIB.Clone();
		IEKKLJCMECL = FAGMGGJEEDO.IEKKLJCMECL;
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
		if (MBGNDOJCION != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DJALINLLLHN);
		}
		if (BHPNNBKIKDN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BHPNNBKIKDN);
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IIGFHPBHOCL);
		}
		if (KDDPANMKNNA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IFBLJBFLLJN);
		}
		if (JAIGPJAILGG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NJIEPLGIKBO);
		}
		if (KECGDIPOJIG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KECGDIPOJIG);
		}
		if (FKDGELDHGHP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FKDGELDHGHP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NLCEOGLCJCH);
		}
		if (CIABAKDFDMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIABAKDFDMN);
		}
		if (GCOMOELLLIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GCOMOELLLIF);
		}
		if (LPONIGMCBGN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LPONIGMCBGN);
		}
		num += LEKHLDOBOJO.CalculateSize(LJHHPNEOFHI);
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IILPPJKCLIO);
		}
		if (ICCMFIDNPGG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(ICCMFIDNPGG);
		}
		if (EHGAEKEAHEE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(EHGAEKEAHEE);
		}
		if (AGOHCPGMALE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(AGOHCPGMALE);
		}
		num += JHKICELOKCL.CalculateSize(JCKMHIIONEP);
		num += FKOAJLEMPEG.CalculateSize(LBHEHMJGPLC);
		num += HBOPBKMNLJF.CalculateSize(CCKAOJOEBLI);
		if (BGNGHDPGLFL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BGNGHDPGLFL);
		}
		if (AGOJPOMBPDK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(AGOJPOMBPDK);
		}
		num += ONMGMNNNDPL.CalculateSize(MODLCFKNOLE);
		num += HILNGHIFJEB.CalculateSize(KLKMHKLOLJM);
		if (GNENGMCHKGN != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GNENGMCHKGN);
		}
		if (NGEHLFJDLCG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NGEHLFJDLCG);
		}
		num += DLHGPBLDLEN.CalculateSize(ANJGKKGGJDE);
		if (EAELADBOFKE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(EAELADBOFKE);
		}
		if (ILKDKDGIFPC)
		{
			num += 3;
		}
		if (DKBMLKJBFGP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DKBMLKJBFGP);
		}
		if (ILFHBPIJGBG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(ILFHBPIJGBG);
		}
		if (NJOJPMADGME != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NJOJPMADGME);
		}
		if (GEHDGIPELJC != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GEHDGIPELJC);
		}
		if (PMLLHAMHPFL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PMLLHAMHPFL);
		}
		if (FDJDDFKMAKG.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(FDJDDFKMAKG);
		}
		if (FJFJHNBDGDA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FJFJHNBDGDA);
		}
		if (OKKOOLHAJIJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(OKKOOLHAJIJ);
		}
		num += PPBHOEDEEJM.CalculateSize(GCGABPPAFHP);
		if (NJAPFKJDJBP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NJAPFKJDJBP);
		}
		num += HIOGGCJMOND.CalculateSize(HMCMMBEEBDN);
		if (OIHOGHDOJED != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		if (KJEFJKMKOMK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KJEFJKMKOMK);
		}
		if (HFGLBPFJAHK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HFGLBPFJAHK);
		}
		if (IPNJBFHFJFK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IPNJBFHFJFK);
		}
		num += DHKPHFKCHNL.CalculateSize(DOAJOEPAJMI);
		if (MNJGHFIMECB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MNJGHFIMECB);
		}
		if (BLDFNEHBICI.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BLDFNEHBICI);
		}
		num += BMOKIMMADHK.CalculateSize(NKADLMDFDDE);
		if (HFMEINEPBBE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HFMEINEPBBE);
		}
		if (GCMPOAKJKEI.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(GCMPOAKJKEI);
		}
		if (LHAICDBLGKJ.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(LHAICDBLGKJ);
		}
		if (MCIPADHMFBI != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MCIPADHMFBI);
		}
		if (NGEFGCMFDEP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NGEFGCMFDEP);
		}
		if (AHDNEPGHKBH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(AHDNEPGHKBH);
		}
		if (PGFBCNEONGP)
		{
			num += 3;
		}
		if (EFGPFIDHMIO.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(EFGPFIDHMIO);
		}
		num += EOHKEDAADBJ.CalculateSize(IJALEJLOKFH);
		if (JHEDICMCNEB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JHEDICMCNEB);
		}
		num += HPFLBEDMPOA.CalculateSize(HHIFIHKJAJO);
		if (EOJEDEBMOLB != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(EOJEDEBMOLB);
		}
		if (LLEPKMPJHAK != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LLEPKMPJHAK);
		}
		if (GKKIBPBBDNO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GKKIBPBBDNO);
		}
		if (AADDKGDPKKG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(AADDKGDPKKG);
		}
		if (PEMGFIPJFAB != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PEMGFIPJFAB);
		}
		if (EONDLMIEIPA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(EONDLMIEIPA);
		}
		if (LJFCEFNOMFC != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GNMDHGHGCIL);
		}
		num += DBKNOKLPGEO.CalculateSize(MAHDNIMFNJC);
		if (GJPJFAKLCNK)
		{
			num += 3;
		}
		num += GAECMLIPCOM.CalculateSize(DBAAJAMDIAM);
		num += LHLJNDJJEIB.CalculateSize(NNBJLKGHIIN);
		if (EIDNHMGBMJI != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(EIDNHMGBMJI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PCODPEIDJAH);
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
		if (MBGNDOJCION != null)
		{
			num ^= DJALINLLLHN.GetHashCode();
		}
		if (BHPNNBKIKDN.Length != 0)
		{
			num ^= BHPNNBKIKDN.GetHashCode();
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			num ^= IIGFHPBHOCL.GetHashCode();
		}
		if (KDDPANMKNNA != null)
		{
			num ^= IFBLJBFLLJN.GetHashCode();
		}
		if (JAIGPJAILGG != null)
		{
			num ^= NJIEPLGIKBO.GetHashCode();
		}
		if (KECGDIPOJIG.Length != 0)
		{
			num ^= KECGDIPOJIG.GetHashCode();
		}
		if (FKDGELDHGHP.Length != 0)
		{
			num ^= FKDGELDHGHP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (CIABAKDFDMN != 0)
		{
			num ^= CIABAKDFDMN.GetHashCode();
		}
		if (GCOMOELLLIF != 0)
		{
			num ^= GCOMOELLLIF.GetHashCode();
		}
		if (LPONIGMCBGN != 0)
		{
			num ^= LPONIGMCBGN.GetHashCode();
		}
		num ^= LEKHLDOBOJO.GetHashCode();
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (ICCMFIDNPGG != 0)
		{
			num ^= ICCMFIDNPGG.GetHashCode();
		}
		if (EHGAEKEAHEE != 0)
		{
			num ^= EHGAEKEAHEE.GetHashCode();
		}
		if (AGOHCPGMALE != 0)
		{
			num ^= AGOHCPGMALE.GetHashCode();
		}
		num ^= JHKICELOKCL.GetHashCode();
		num ^= FKOAJLEMPEG.GetHashCode();
		num ^= HBOPBKMNLJF.GetHashCode();
		if (BGNGHDPGLFL != 0)
		{
			num ^= BGNGHDPGLFL.GetHashCode();
		}
		if (AGOJPOMBPDK != 0)
		{
			num ^= AGOJPOMBPDK.GetHashCode();
		}
		num ^= ONMGMNNNDPL.GetHashCode();
		num ^= HILNGHIFJEB.GetHashCode();
		if (GNENGMCHKGN != 0)
		{
			num ^= GNENGMCHKGN.GetHashCode();
		}
		if (NGEHLFJDLCG != 0)
		{
			num ^= NGEHLFJDLCG.GetHashCode();
		}
		num ^= NDJIJHPJHOC.GetHashCode();
		if (EAELADBOFKE != 0)
		{
			num ^= EAELADBOFKE.GetHashCode();
		}
		if (ILKDKDGIFPC)
		{
			num ^= ILKDKDGIFPC.GetHashCode();
		}
		if (DKBMLKJBFGP != 0)
		{
			num ^= DKBMLKJBFGP.GetHashCode();
		}
		if (ILFHBPIJGBG != 0)
		{
			num ^= ILFHBPIJGBG.GetHashCode();
		}
		if (NJOJPMADGME != 0)
		{
			num ^= NJOJPMADGME.GetHashCode();
		}
		if (GEHDGIPELJC != 0)
		{
			num ^= GEHDGIPELJC.GetHashCode();
		}
		if (PMLLHAMHPFL != 0)
		{
			num ^= PMLLHAMHPFL.GetHashCode();
		}
		if (FDJDDFKMAKG.Length != 0)
		{
			num ^= FDJDDFKMAKG.GetHashCode();
		}
		if (FJFJHNBDGDA != 0)
		{
			num ^= FJFJHNBDGDA.GetHashCode();
		}
		if (OKKOOLHAJIJ != 0)
		{
			num ^= OKKOOLHAJIJ.GetHashCode();
		}
		num ^= PPBHOEDEEJM.GetHashCode();
		if (NJAPFKJDJBP != 0)
		{
			num ^= NJAPFKJDJBP.GetHashCode();
		}
		num ^= HIOGGCJMOND.GetHashCode();
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		if (KJEFJKMKOMK != 0)
		{
			num ^= KJEFJKMKOMK.GetHashCode();
		}
		if (HFGLBPFJAHK != 0)
		{
			num ^= HFGLBPFJAHK.GetHashCode();
		}
		if (IPNJBFHFJFK != 0)
		{
			num ^= IPNJBFHFJFK.GetHashCode();
		}
		num ^= DHKPHFKCHNL.GetHashCode();
		if (MNJGHFIMECB != 0)
		{
			num ^= MNJGHFIMECB.GetHashCode();
		}
		if (BLDFNEHBICI.Length != 0)
		{
			num ^= BLDFNEHBICI.GetHashCode();
		}
		num ^= BMOKIMMADHK.GetHashCode();
		if (HFMEINEPBBE != 0)
		{
			num ^= HFMEINEPBBE.GetHashCode();
		}
		if (GCMPOAKJKEI.Length != 0)
		{
			num ^= GCMPOAKJKEI.GetHashCode();
		}
		if (LHAICDBLGKJ.Length != 0)
		{
			num ^= LHAICDBLGKJ.GetHashCode();
		}
		if (MCIPADHMFBI != 0)
		{
			num ^= MCIPADHMFBI.GetHashCode();
		}
		if (NGEFGCMFDEP != 0)
		{
			num ^= NGEFGCMFDEP.GetHashCode();
		}
		if (AHDNEPGHKBH != 0)
		{
			num ^= AHDNEPGHKBH.GetHashCode();
		}
		if (PGFBCNEONGP)
		{
			num ^= PGFBCNEONGP.GetHashCode();
		}
		if (EFGPFIDHMIO.Length != 0)
		{
			num ^= EFGPFIDHMIO.GetHashCode();
		}
		num ^= EOHKEDAADBJ.GetHashCode();
		if (JHEDICMCNEB != 0)
		{
			num ^= JHEDICMCNEB.GetHashCode();
		}
		num ^= HPFLBEDMPOA.GetHashCode();
		if (EOJEDEBMOLB != 0)
		{
			num ^= EOJEDEBMOLB.GetHashCode();
		}
		if (LLEPKMPJHAK != 0)
		{
			num ^= LLEPKMPJHAK.GetHashCode();
		}
		if (GKKIBPBBDNO != 0)
		{
			num ^= GKKIBPBBDNO.GetHashCode();
		}
		if (AADDKGDPKKG != 0)
		{
			num ^= AADDKGDPKKG.GetHashCode();
		}
		if (PEMGFIPJFAB != 0)
		{
			num ^= PEMGFIPJFAB.GetHashCode();
		}
		if (EONDLMIEIPA != 0)
		{
			num ^= EONDLMIEIPA.GetHashCode();
		}
		if (LJFCEFNOMFC != null)
		{
			num ^= GNMDHGHGCIL.GetHashCode();
		}
		num ^= DBKNOKLPGEO.GetHashCode();
		if (GJPJFAKLCNK)
		{
			num ^= GJPJFAKLCNK.GetHashCode();
		}
		num ^= GAECMLIPCOM.GetHashCode();
		num ^= LHLJNDJJEIB.GetHashCode();
		if (EIDNHMGBMJI != 0)
		{
			num ^= EIDNHMGBMJI.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
		if (MBGNDOJCION != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(DJALINLLLHN);
		}
		if (BHPNNBKIKDN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(BHPNNBKIKDN);
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(IIGFHPBHOCL);
		}
		if (KDDPANMKNNA != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(IFBLJBFLLJN);
		}
		if (JAIGPJAILGG != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(NJIEPLGIKBO);
		}
		if (KECGDIPOJIG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(KECGDIPOJIG);
		}
		if (FKDGELDHGHP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(FKDGELDHGHP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(NLCEOGLCJCH);
		}
		if (CIABAKDFDMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(CIABAKDFDMN);
		}
		if (GCOMOELLLIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(GCOMOELLLIF);
		}
		if (LPONIGMCBGN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteInt32(LPONIGMCBGN);
		}
		LEKHLDOBOJO.WriteTo(PIDKCNDGKEF, LJHHPNEOFHI);
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteInt32(IILPPJKCLIO);
		}
		if (ICCMFIDNPGG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(ICCMFIDNPGG);
		}
		if (EHGAEKEAHEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(EHGAEKEAHEE);
		}
		if (AGOHCPGMALE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(AGOHCPGMALE);
		}
		JHKICELOKCL.WriteTo(PIDKCNDGKEF, JCKMHIIONEP);
		FKOAJLEMPEG.WriteTo(PIDKCNDGKEF, LBHEHMJGPLC);
		HBOPBKMNLJF.WriteTo(PIDKCNDGKEF, CCKAOJOEBLI);
		if (BGNGHDPGLFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteUInt32(BGNGHDPGLFL);
		}
		if (AGOJPOMBPDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteUInt32(AGOJPOMBPDK);
		}
		ONMGMNNNDPL.WriteTo(PIDKCNDGKEF, MODLCFKNOLE);
		HILNGHIFJEB.WriteTo(PIDKCNDGKEF, KLKMHKLOLJM);
		if (GNENGMCHKGN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(208, 1);
			PIDKCNDGKEF.WriteUInt32(GNENGMCHKGN);
		}
		if (NGEHLFJDLCG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(216, 1);
			PIDKCNDGKEF.WriteUInt32(NGEHLFJDLCG);
		}
		DLHGPBLDLEN.WriteTo(PIDKCNDGKEF, ANJGKKGGJDE);
		if (EAELADBOFKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(232, 1);
			PIDKCNDGKEF.WriteUInt32(EAELADBOFKE);
		}
		if (ILKDKDGIFPC)
		{
			PIDKCNDGKEF.WriteRawTag(240, 1);
			PIDKCNDGKEF.WriteBool(ILKDKDGIFPC);
		}
		if (DKBMLKJBFGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(248, 1);
			PIDKCNDGKEF.WriteUInt32(DKBMLKJBFGP);
		}
		if (ILFHBPIJGBG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 2);
			PIDKCNDGKEF.WriteUInt32(ILFHBPIJGBG);
		}
		if (NJOJPMADGME != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 2);
			PIDKCNDGKEF.WriteUInt32(NJOJPMADGME);
		}
		if (GEHDGIPELJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 2);
			PIDKCNDGKEF.WriteUInt32(GEHDGIPELJC);
		}
		if (PMLLHAMHPFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 2);
			PIDKCNDGKEF.WriteUInt32(PMLLHAMHPFL);
		}
		if (FDJDDFKMAKG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(162, 2);
			PIDKCNDGKEF.WriteString(FDJDDFKMAKG);
		}
		if (FJFJHNBDGDA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 2);
			PIDKCNDGKEF.WriteUInt32(FJFJHNBDGDA);
		}
		if (OKKOOLHAJIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 2);
			PIDKCNDGKEF.WriteUInt32(OKKOOLHAJIJ);
		}
		PPBHOEDEEJM.WriteTo(PIDKCNDGKEF, GCGABPPAFHP);
		if (NJAPFKJDJBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 2);
			PIDKCNDGKEF.WriteUInt32(NJAPFKJDJBP);
		}
		HIOGGCJMOND.WriteTo(PIDKCNDGKEF, HMCMMBEEBDN);
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(208, 2);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
		if (KJEFJKMKOMK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(216, 2);
			PIDKCNDGKEF.WriteUInt32(KJEFJKMKOMK);
		}
		if (HFGLBPFJAHK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(224, 2);
			PIDKCNDGKEF.WriteUInt32(HFGLBPFJAHK);
		}
		if (IPNJBFHFJFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(232, 2);
			PIDKCNDGKEF.WriteUInt32(IPNJBFHFJFK);
		}
		DHKPHFKCHNL.WriteTo(PIDKCNDGKEF, DOAJOEPAJMI);
		if (MNJGHFIMECB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(248, 2);
			PIDKCNDGKEF.WriteUInt32(MNJGHFIMECB);
		}
		if (BLDFNEHBICI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(130, 3);
			PIDKCNDGKEF.WriteString(BLDFNEHBICI);
		}
		BMOKIMMADHK.WriteTo(PIDKCNDGKEF, NKADLMDFDDE);
		if (HFMEINEPBBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 3);
			PIDKCNDGKEF.WriteUInt32(HFMEINEPBBE);
		}
		if (GCMPOAKJKEI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(154, 3);
			PIDKCNDGKEF.WriteString(GCMPOAKJKEI);
		}
		if (LHAICDBLGKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(162, 3);
			PIDKCNDGKEF.WriteString(LHAICDBLGKJ);
		}
		if (MCIPADHMFBI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 3);
			PIDKCNDGKEF.WriteUInt32(MCIPADHMFBI);
		}
		if (NGEFGCMFDEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 3);
			PIDKCNDGKEF.WriteUInt32(NGEFGCMFDEP);
		}
		if (AHDNEPGHKBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 3);
			PIDKCNDGKEF.WriteUInt32(AHDNEPGHKBH);
		}
		if (PGFBCNEONGP)
		{
			PIDKCNDGKEF.WriteRawTag(192, 3);
			PIDKCNDGKEF.WriteBool(PGFBCNEONGP);
		}
		if (EFGPFIDHMIO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(202, 3);
			PIDKCNDGKEF.WriteString(EFGPFIDHMIO);
		}
		EOHKEDAADBJ.WriteTo(PIDKCNDGKEF, IJALEJLOKFH);
		if (JHEDICMCNEB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(216, 3);
			PIDKCNDGKEF.WriteUInt32(JHEDICMCNEB);
		}
		HPFLBEDMPOA.WriteTo(PIDKCNDGKEF, HHIFIHKJAJO);
		if (EOJEDEBMOLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(232, 3);
			PIDKCNDGKEF.WriteInt32(EOJEDEBMOLB);
		}
		if (LLEPKMPJHAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(240, 3);
			PIDKCNDGKEF.WriteInt32(LLEPKMPJHAK);
		}
		if (GKKIBPBBDNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(248, 3);
			PIDKCNDGKEF.WriteUInt32(GKKIBPBBDNO);
		}
		if (AADDKGDPKKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 4);
			PIDKCNDGKEF.WriteUInt32(AADDKGDPKKG);
		}
		if (PEMGFIPJFAB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 4);
			PIDKCNDGKEF.WriteInt32(PEMGFIPJFAB);
		}
		if (EONDLMIEIPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 4);
			PIDKCNDGKEF.WriteUInt32(EONDLMIEIPA);
		}
		if (LJFCEFNOMFC != null)
		{
			PIDKCNDGKEF.WriteRawTag(154, 4);
			PIDKCNDGKEF.WriteMessage(GNMDHGHGCIL);
		}
		DBKNOKLPGEO.WriteTo(PIDKCNDGKEF, MAHDNIMFNJC);
		if (GJPJFAKLCNK)
		{
			PIDKCNDGKEF.WriteRawTag(168, 4);
			PIDKCNDGKEF.WriteBool(GJPJFAKLCNK);
		}
		GAECMLIPCOM.WriteTo(PIDKCNDGKEF, DBAAJAMDIAM);
		LHLJNDJJEIB.WriteTo(PIDKCNDGKEF, NNBJLKGHIIN);
		if (EIDNHMGBMJI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 4);
			PIDKCNDGKEF.WriteUInt32(EIDNHMGBMJI);
		}
	}

	public void Init()
	{
		OPEILMDEOON = (BLPNHEGMNEP)NLCEOGLCJCH;
		HCICEDMJFPN = NLCEOGLCJCH;
		HLOIMOOLGFH = 1 << NLCEOGLCJCH - 1;
		JJFJOECBHPM = (KKKHLGEPPEJ)NGEFGCMFDEP;
		DPKFJALGAJP = DGAGCDIJHME.AOLHCJJKHBA(EFGPFIDHMIO);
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
			case 26u:
				if (MBGNDOJCION == null)
				{
					MBGNDOJCION = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MBGNDOJCION);
				break;
			case 34u:
				BHPNNBKIKDN = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				IIGFHPBHOCL = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				if (KDDPANMKNNA == null)
				{
					KDDPANMKNNA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KDDPANMKNNA);
				break;
			case 58u:
				if (JAIGPJAILGG == null)
				{
					JAIGPJAILGG = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(JAIGPJAILGG);
				break;
			case 66u:
				KECGDIPOJIG = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				FKDGELDHGHP = NJLELAOLJLP.ReadString();
				break;
			case 80u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadInt32();
				break;
			case 88u:
				CIABAKDFDMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				GCOMOELLLIF = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				LPONIGMCBGN = NJLELAOLJLP.ReadInt32();
				break;
			case 112u:
			case 114u:
				LEKHLDOBOJO.AddEntriesFrom(NJLELAOLJLP, LJHHPNEOFHI);
				break;
			case 120u:
				IILPPJKCLIO = NJLELAOLJLP.ReadInt32();
				break;
			case 128u:
				ICCMFIDNPGG = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				EHGAEKEAHEE = NJLELAOLJLP.ReadUInt32();
				break;
			case 144u:
				AGOHCPGMALE = NJLELAOLJLP.ReadUInt32();
				break;
			case 152u:
			case 154u:
				JHKICELOKCL.AddEntriesFrom(NJLELAOLJLP, JCKMHIIONEP);
				break;
			case 160u:
			case 162u:
				FKOAJLEMPEG.AddEntriesFrom(NJLELAOLJLP, LBHEHMJGPLC);
				break;
			case 168u:
			case 170u:
				HBOPBKMNLJF.AddEntriesFrom(NJLELAOLJLP, CCKAOJOEBLI);
				break;
			case 176u:
				BGNGHDPGLFL = NJLELAOLJLP.ReadUInt32();
				break;
			case 184u:
				AGOJPOMBPDK = NJLELAOLJLP.ReadUInt32();
				break;
			case 192u:
			case 194u:
				ONMGMNNNDPL.AddEntriesFrom(NJLELAOLJLP, MODLCFKNOLE);
				break;
			case 200u:
			case 202u:
				HILNGHIFJEB.AddEntriesFrom(NJLELAOLJLP, KLKMHKLOLJM);
				break;
			case 208u:
				GNENGMCHKGN = NJLELAOLJLP.ReadUInt32();
				break;
			case 216u:
				NGEHLFJDLCG = NJLELAOLJLP.ReadUInt32();
				break;
			case 226u:
				DLHGPBLDLEN.AddEntriesFrom(NJLELAOLJLP, ANJGKKGGJDE);
				break;
			case 232u:
				EAELADBOFKE = NJLELAOLJLP.ReadUInt32();
				break;
			case 240u:
				ILKDKDGIFPC = NJLELAOLJLP.ReadBool();
				break;
			case 248u:
				DKBMLKJBFGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 256u:
				ILFHBPIJGBG = NJLELAOLJLP.ReadUInt32();
				break;
			case 264u:
				NJOJPMADGME = NJLELAOLJLP.ReadUInt32();
				break;
			case 272u:
				GEHDGIPELJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 280u:
				PMLLHAMHPFL = NJLELAOLJLP.ReadUInt32();
				break;
			case 290u:
				FDJDDFKMAKG = NJLELAOLJLP.ReadString();
				break;
			case 296u:
				FJFJHNBDGDA = NJLELAOLJLP.ReadUInt32();
				break;
			case 304u:
				OKKOOLHAJIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 312u:
			case 314u:
				PPBHOEDEEJM.AddEntriesFrom(NJLELAOLJLP, GCGABPPAFHP);
				break;
			case 320u:
				NJAPFKJDJBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 328u:
			case 330u:
				HIOGGCJMOND.AddEntriesFrom(NJLELAOLJLP, HMCMMBEEBDN);
				break;
			case 336u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			case 344u:
				KJEFJKMKOMK = NJLELAOLJLP.ReadUInt32();
				break;
			case 352u:
				HFGLBPFJAHK = NJLELAOLJLP.ReadUInt32();
				break;
			case 360u:
				IPNJBFHFJFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 368u:
			case 370u:
				DHKPHFKCHNL.AddEntriesFrom(NJLELAOLJLP, DOAJOEPAJMI);
				break;
			case 376u:
				MNJGHFIMECB = NJLELAOLJLP.ReadUInt32();
				break;
			case 386u:
				BLDFNEHBICI = NJLELAOLJLP.ReadString();
				break;
			case 392u:
			case 394u:
				BMOKIMMADHK.AddEntriesFrom(NJLELAOLJLP, NKADLMDFDDE);
				break;
			case 400u:
				HFMEINEPBBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 410u:
				GCMPOAKJKEI = NJLELAOLJLP.ReadString();
				break;
			case 418u:
				LHAICDBLGKJ = NJLELAOLJLP.ReadString();
				break;
			case 424u:
				MCIPADHMFBI = NJLELAOLJLP.ReadUInt32();
				break;
			case 432u:
				NGEFGCMFDEP = NJLELAOLJLP.ReadUInt32();
				break;
			case 440u:
				AHDNEPGHKBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 448u:
				PGFBCNEONGP = NJLELAOLJLP.ReadBool();
				break;
			case 458u:
				EFGPFIDHMIO = NJLELAOLJLP.ReadString();
				break;
			case 464u:
			case 466u:
				EOHKEDAADBJ.AddEntriesFrom(NJLELAOLJLP, IJALEJLOKFH);
				break;
			case 472u:
				JHEDICMCNEB = NJLELAOLJLP.ReadUInt32();
				break;
			case 480u:
			case 482u:
				HPFLBEDMPOA.AddEntriesFrom(NJLELAOLJLP, HHIFIHKJAJO);
				break;
			case 488u:
				EOJEDEBMOLB = NJLELAOLJLP.ReadInt32();
				break;
			case 496u:
				LLEPKMPJHAK = NJLELAOLJLP.ReadInt32();
				break;
			case 504u:
				GKKIBPBBDNO = NJLELAOLJLP.ReadUInt32();
				break;
			case 512u:
				AADDKGDPKKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 520u:
				PEMGFIPJFAB = NJLELAOLJLP.ReadInt32();
				break;
			case 528u:
				EONDLMIEIPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 538u:
				if (LJFCEFNOMFC == null)
				{
					LJFCEFNOMFC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LJFCEFNOMFC);
				break;
			case 544u:
			case 546u:
				DBKNOKLPGEO.AddEntriesFrom(NJLELAOLJLP, MAHDNIMFNJC);
				break;
			case 552u:
				GJPJFAKLCNK = NJLELAOLJLP.ReadBool();
				break;
			case 560u:
			case 562u:
				GAECMLIPCOM.AddEntriesFrom(NJLELAOLJLP, DBAAJAMDIAM);
				break;
			case 568u:
			case 570u:
				LHLJNDJJEIB.AddEntriesFrom(NJLELAOLJLP, NNBJLKGHIIN);
				break;
			case 576u:
				EIDNHMGBMJI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(PCODPEIDJAH FAGMGGJEEDO)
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
		if (!object.Equals(DJALINLLLHN, FAGMGGJEEDO.DJALINLLLHN))
		{
			return false;
		}
		if (BHPNNBKIKDN != FAGMGGJEEDO.BHPNNBKIKDN)
		{
			return false;
		}
		if (IIGFHPBHOCL != FAGMGGJEEDO.IIGFHPBHOCL)
		{
			return false;
		}
		if (!object.Equals(IFBLJBFLLJN, FAGMGGJEEDO.IFBLJBFLLJN))
		{
			return false;
		}
		if (!object.Equals(NJIEPLGIKBO, FAGMGGJEEDO.NJIEPLGIKBO))
		{
			return false;
		}
		if (KECGDIPOJIG != FAGMGGJEEDO.KECGDIPOJIG)
		{
			return false;
		}
		if (FKDGELDHGHP != FAGMGGJEEDO.FKDGELDHGHP)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (CIABAKDFDMN != FAGMGGJEEDO.CIABAKDFDMN)
		{
			return false;
		}
		if (GCOMOELLLIF != FAGMGGJEEDO.GCOMOELLLIF)
		{
			return false;
		}
		if (LPONIGMCBGN != FAGMGGJEEDO.LPONIGMCBGN)
		{
			return false;
		}
		if (!LEKHLDOBOJO.Equals(FAGMGGJEEDO.LEKHLDOBOJO))
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (ICCMFIDNPGG != FAGMGGJEEDO.ICCMFIDNPGG)
		{
			return false;
		}
		if (EHGAEKEAHEE != FAGMGGJEEDO.EHGAEKEAHEE)
		{
			return false;
		}
		if (AGOHCPGMALE != FAGMGGJEEDO.AGOHCPGMALE)
		{
			return false;
		}
		if (!JHKICELOKCL.Equals(FAGMGGJEEDO.JHKICELOKCL))
		{
			return false;
		}
		if (!FKOAJLEMPEG.Equals(FAGMGGJEEDO.FKOAJLEMPEG))
		{
			return false;
		}
		if (!HBOPBKMNLJF.Equals(FAGMGGJEEDO.HBOPBKMNLJF))
		{
			return false;
		}
		if (BGNGHDPGLFL != FAGMGGJEEDO.BGNGHDPGLFL)
		{
			return false;
		}
		if (AGOJPOMBPDK != FAGMGGJEEDO.AGOJPOMBPDK)
		{
			return false;
		}
		if (!ONMGMNNNDPL.Equals(FAGMGGJEEDO.ONMGMNNNDPL))
		{
			return false;
		}
		if (!HILNGHIFJEB.Equals(FAGMGGJEEDO.HILNGHIFJEB))
		{
			return false;
		}
		if (GNENGMCHKGN != FAGMGGJEEDO.GNENGMCHKGN)
		{
			return false;
		}
		if (NGEHLFJDLCG != FAGMGGJEEDO.NGEHLFJDLCG)
		{
			return false;
		}
		if (!NDJIJHPJHOC.Equals(FAGMGGJEEDO.NDJIJHPJHOC))
		{
			return false;
		}
		if (EAELADBOFKE != FAGMGGJEEDO.EAELADBOFKE)
		{
			return false;
		}
		if (ILKDKDGIFPC != FAGMGGJEEDO.ILKDKDGIFPC)
		{
			return false;
		}
		if (DKBMLKJBFGP != FAGMGGJEEDO.DKBMLKJBFGP)
		{
			return false;
		}
		if (ILFHBPIJGBG != FAGMGGJEEDO.ILFHBPIJGBG)
		{
			return false;
		}
		if (NJOJPMADGME != FAGMGGJEEDO.NJOJPMADGME)
		{
			return false;
		}
		if (GEHDGIPELJC != FAGMGGJEEDO.GEHDGIPELJC)
		{
			return false;
		}
		if (PMLLHAMHPFL != FAGMGGJEEDO.PMLLHAMHPFL)
		{
			return false;
		}
		if (FDJDDFKMAKG != FAGMGGJEEDO.FDJDDFKMAKG)
		{
			return false;
		}
		if (FJFJHNBDGDA != FAGMGGJEEDO.FJFJHNBDGDA)
		{
			return false;
		}
		if (OKKOOLHAJIJ != FAGMGGJEEDO.OKKOOLHAJIJ)
		{
			return false;
		}
		if (!PPBHOEDEEJM.Equals(FAGMGGJEEDO.PPBHOEDEEJM))
		{
			return false;
		}
		if (NJAPFKJDJBP != FAGMGGJEEDO.NJAPFKJDJBP)
		{
			return false;
		}
		if (!HIOGGCJMOND.Equals(FAGMGGJEEDO.HIOGGCJMOND))
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		if (KJEFJKMKOMK != FAGMGGJEEDO.KJEFJKMKOMK)
		{
			return false;
		}
		if (HFGLBPFJAHK != FAGMGGJEEDO.HFGLBPFJAHK)
		{
			return false;
		}
		if (IPNJBFHFJFK != FAGMGGJEEDO.IPNJBFHFJFK)
		{
			return false;
		}
		if (!DHKPHFKCHNL.Equals(FAGMGGJEEDO.DHKPHFKCHNL))
		{
			return false;
		}
		if (MNJGHFIMECB != FAGMGGJEEDO.MNJGHFIMECB)
		{
			return false;
		}
		if (BLDFNEHBICI != FAGMGGJEEDO.BLDFNEHBICI)
		{
			return false;
		}
		if (!BMOKIMMADHK.Equals(FAGMGGJEEDO.BMOKIMMADHK))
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
		if (LHAICDBLGKJ != FAGMGGJEEDO.LHAICDBLGKJ)
		{
			return false;
		}
		if (MCIPADHMFBI != FAGMGGJEEDO.MCIPADHMFBI)
		{
			return false;
		}
		if (NGEFGCMFDEP != FAGMGGJEEDO.NGEFGCMFDEP)
		{
			return false;
		}
		if (AHDNEPGHKBH != FAGMGGJEEDO.AHDNEPGHKBH)
		{
			return false;
		}
		if (PGFBCNEONGP != FAGMGGJEEDO.PGFBCNEONGP)
		{
			return false;
		}
		if (EFGPFIDHMIO != FAGMGGJEEDO.EFGPFIDHMIO)
		{
			return false;
		}
		if (!EOHKEDAADBJ.Equals(FAGMGGJEEDO.EOHKEDAADBJ))
		{
			return false;
		}
		if (JHEDICMCNEB != FAGMGGJEEDO.JHEDICMCNEB)
		{
			return false;
		}
		if (!HPFLBEDMPOA.Equals(FAGMGGJEEDO.HPFLBEDMPOA))
		{
			return false;
		}
		if (EOJEDEBMOLB != FAGMGGJEEDO.EOJEDEBMOLB)
		{
			return false;
		}
		if (LLEPKMPJHAK != FAGMGGJEEDO.LLEPKMPJHAK)
		{
			return false;
		}
		if (GKKIBPBBDNO != FAGMGGJEEDO.GKKIBPBBDNO)
		{
			return false;
		}
		if (AADDKGDPKKG != FAGMGGJEEDO.AADDKGDPKKG)
		{
			return false;
		}
		if (PEMGFIPJFAB != FAGMGGJEEDO.PEMGFIPJFAB)
		{
			return false;
		}
		if (EONDLMIEIPA != FAGMGGJEEDO.EONDLMIEIPA)
		{
			return false;
		}
		if (!object.Equals(GNMDHGHGCIL, FAGMGGJEEDO.GNMDHGHGCIL))
		{
			return false;
		}
		if (!DBKNOKLPGEO.Equals(FAGMGGJEEDO.DBKNOKLPGEO))
		{
			return false;
		}
		if (GJPJFAKLCNK != FAGMGGJEEDO.GJPJFAKLCNK)
		{
			return false;
		}
		if (!GAECMLIPCOM.Equals(FAGMGGJEEDO.GAECMLIPCOM))
		{
			return false;
		}
		if (!LHLJNDJJEIB.Equals(FAGMGGJEEDO.LHLJNDJJEIB))
		{
			return false;
		}
		if (EIDNHMGBMJI != FAGMGGJEEDO.EIDNHMGBMJI)
		{
			return false;
		}
		return true;
	}
}
