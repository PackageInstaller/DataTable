using System;
using System.Collections.Generic;
using System.Diagnostics;
using GF2.Data;
using GF2.FixedMath;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using UnityEngine;

public sealed class HLNADPBABED : FNJFJGIKAEC, IMessage<HLNADPBABED>, IMessage, IEquatable<HLNADPBABED>, IDeepCloneable<HLNADPBABED>, NFJCABGNJFB, OCKHJIPBLAO
{
	public enum PEKNKKKNKIC
	{
		Forward,
		Right,
		Back,
		Left
	}

	private static readonly MessageParser<HLNADPBABED> MMNJJHHIGGP = new MessageParser<HLNADPBABED>(() => new HLNADPBABED());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int DCNILFMJKJN = 3;

	private JPKBLHJDOAI LBMHDAOMMEB;

	public const int NFOFJPNEFLA = 4;

	private static readonly FieldCodec<uint> OGELMEHNBID = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> EILJAGBFEBE = new RepeatedField<uint>();

	public const int KFCAKCJFCMC = 5;

	private JPKBLHJDOAI LIHOFEHJMCK;

	public const int FBPHGJMEJEN = 6;

	private int JGNBPOGPKIH;

	public const int PDNGOPLKGBF = 7;

	private bool PGGEPOLJEIJ;

	public const int KLKKDEJDHJN = 8;

	private uint PENPNMBMIPM;

	public const int DMNLHNDMPEE = 9;

	private static readonly FieldCodec<int> DJGOOFPGLGO = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> OBEHFIEPMOH = new RepeatedField<int>();

	public const int OJLFMDFDDKL = 10;

	private string DHEEHGFKEDA = "";

	public const int OJBNMEAGCDB = 11;

	private uint PKAFKNJBJCH;

	public const int FMLAJDMOCPA = 12;

	private bool ONELNDOHHIG;

	public const int HNKCOMCHNCG = 13;

	private uint EPDPJKIAPDI;

	public const int DDDIOPFCPMH = 14;

	private static readonly FieldCodec<int> MKLJINLPFNK = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> MEAFCFBAODD = new RepeatedField<int>();

	public const int EOCPFGLECOF = 15;

	private static readonly FieldCodec<int> CBANIOIDPPF = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> CIEIKCJALLC = new RepeatedField<int>();

	public const int AMPNIGJFKDA = 16;

	private int KPBHFABEFJO;

	public const int NEPEKNJEBMH = 17;

	private string LPLLBBOFEMB = "";

	public const int GKNMGCLDLPO = 18;

	private string CIFLJHNBPBB = "";

	public const int DNJFCCEFLGO = 19;

	private uint EMMHMAKDJEA;

	public const int FNANLIKECNL = 20;

	private string DENOIMMAEBP = "";

	public const int CEHGALPOAAL = 21;

	private static readonly FieldCodec<int> IJALEJLOKFH = FieldCodec.ForInt32(170u);

	private readonly RepeatedField<int> EOHKEDAADBJ = new RepeatedField<int>();

	public const int OEDOIBJDOML = 22;

	private int MMKPDNGLIKJ;

	public const int LPGKGEFGMPK = 23;

	private uint PBCJDKJAKAI;

	public const int GEECHDLHKDJ = 24;

	private bool OCBMHNDMNCI;

	public const int IPKIDGMIJKB = 25;

	private static readonly FieldCodec<int> NKADLMDFDDE = FieldCodec.ForInt32(202u);

	private readonly RepeatedField<int> BMOKIMMADHK = new RepeatedField<int>();

	public const int DINLOEIJPNI = 26;

	private bool JMJFDGPGOCG;

	public const int KIIABPPOKHJ = 27;

	private int LDIENLJCGDA;

	public const int FLFFMFDMDBA = 28;

	private string BJECEKJOOKB = "";

	public const int MMEAIFLMJLP = 29;

	private uint BLPDAJBEBDI;

	public const int GMFLHGGCDAB = 30;

	private uint GPDGPHOJALJ;

	public const int JGFLOGAPIBP = 31;

	private static readonly FieldCodec<uint> NGAOHOBBLOL = FieldCodec.ForUInt32(250u);

	private readonly RepeatedField<uint> FAJEGELDJKP = new RepeatedField<uint>();

	public const int CNCJPNOPEGM = 32;

	private static readonly FieldCodec<uint> LDJBKMMEHNE = FieldCodec.ForUInt32(258u);

	private readonly RepeatedField<uint> JFDLEKIHHKK = new RepeatedField<uint>();

	public const int LJHKOCBMCLH = 33;

	private uint CNJLLCELNDP;

	public const int GBOJDGBEHGJ = 34;

	private uint DNHHCFPLDAP;

	public const int BMKLPFCECAO = 35;

	private int DPGBEONNABK;

	public const int PHJEFGINNLA = 36;

	private int CBJCCELOPIJ;

	public const int HAKJJGKAOIN = 37;

	private int OPPNNOKFNAD;

	public const int JJIFBJAJOPJ = 38;

	private int JAPDLGOEJLL;

	public const int OCNGOKDNHON = 39;

	private uint EBKFLEOPFMJ;

	public const int BCPKCEDHGGJ = 40;

	private uint EGLNNNHHNDL;

	public const float EBEJMNJAJGJ = 1.8f;

	public Dictionary<PEKNKKKNKIC, Vector3> NPOMFCMPMIH = new Dictionary<PEKNKKKNKIC, Vector3>();

	[DebuggerNonUserCode]
	public static MessageParser<HLNADPBABED> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EnemyChildReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI CBKAMNBKFLA
	{
		get
		{
			return LBMHDAOMMEB;
		}
		set
		{
			LBMHDAOMMEB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> EMEHIDIAAOD => EILJAGBFEBE;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI IAELMNIGCLG
	{
		get
		{
			return LIHOFEHJMCK;
		}
		set
		{
			LIHOFEHJMCK = value;
		}
	}

	[DebuggerNonUserCode]
	public int MHLEGCLEIKJ
	{
		get
		{
			return JGNBPOGPKIH;
		}
		set
		{
			JGNBPOGPKIH = value;
		}
	}

	[DebuggerNonUserCode]
	public bool HDLDOEDBAOM
	{
		get
		{
			return PGGEPOLJEIJ;
		}
		set
		{
			PGGEPOLJEIJ = value;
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
	public RepeatedField<int> GCMPOAKJKEI => OBEHFIEPMOH;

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
	public bool HCDCPELLODK
	{
		get
		{
			return ONELNDOHHIG;
		}
		set
		{
			ONELNDOHHIG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AENAHKGIEBP
	{
		get
		{
			return EPDPJKIAPDI;
		}
		set
		{
			EPDPJKIAPDI = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CHFANEJAFCF => MEAFCFBAODD;

	[DebuggerNonUserCode]
	public RepeatedField<int> EFGPFIDHMIO => CIEIKCJALLC;

	[DebuggerNonUserCode]
	public int OHCBCPOILPO
	{
		get
		{
			return KPBHFABEFJO;
		}
		set
		{
			KPBHFABEFJO = value;
		}
	}

	[DebuggerNonUserCode]
	public string PGBEJJJCEPI
	{
		get
		{
			return LPLLBBOFEMB;
		}
		set
		{
			LPLLBBOFEMB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FELKHJFBMGO
	{
		get
		{
			return CIFLJHNBPBB;
		}
		set
		{
			CIFLJHNBPBB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint CNKAPIOBDKI
	{
		get
		{
			return EMMHMAKDJEA;
		}
		set
		{
			EMMHMAKDJEA = value;
		}
	}

	[DebuggerNonUserCode]
	public string APAIGFKEJKE
	{
		get
		{
			return DENOIMMAEBP;
		}
		set
		{
			DENOIMMAEBP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FKLIACPKNLC => EOHKEDAADBJ;

	[DebuggerNonUserCode]
	public int OCDBEMKEIPD
	{
		get
		{
			return MMKPDNGLIKJ;
		}
		set
		{
			MMKPDNGLIKJ = value;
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
	public bool LDJBABIKIKP
	{
		get
		{
			return OCBMHNDMNCI;
		}
		set
		{
			OCBMHNDMNCI = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> MCPHGCMPOFN => BMOKIMMADHK;

	[DebuggerNonUserCode]
	public bool KNHKKPBJOPK
	{
		get
		{
			return JMJFDGPGOCG;
		}
		set
		{
			JMJFDGPGOCG = value;
		}
	}

	[DebuggerNonUserCode]
	public int GJNLLFPAPPG
	{
		get
		{
			return LDIENLJCGDA;
		}
		set
		{
			LDIENLJCGDA = value;
		}
	}

	[DebuggerNonUserCode]
	public string NBAJHIOHHID
	{
		get
		{
			return BJECEKJOOKB;
		}
		set
		{
			BJECEKJOOKB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IDOMIMABNKL
	{
		get
		{
			return BLPDAJBEBDI;
		}
		set
		{
			BLPDAJBEBDI = value;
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
	public RepeatedField<uint> IPDBNGPEPGA => FAJEGELDJKP;

	[DebuggerNonUserCode]
	public RepeatedField<uint> HEENKKEOHHD => JFDLEKIHHKK;

	[DebuggerNonUserCode]
	public uint FHMCEHHFFJF
	{
		get
		{
			return CNJLLCELNDP;
		}
		set
		{
			CNJLLCELNDP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AANEJELPNHK
	{
		get
		{
			return DNHHCFPLDAP;
		}
		set
		{
			DNHHCFPLDAP = value;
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
	public int DLHDOAINFIG
	{
		get
		{
			return OPPNNOKFNAD;
		}
		set
		{
			OPPNNOKFNAD = value;
		}
	}

	[DebuggerNonUserCode]
	public int BPDHKHNKLDG
	{
		get
		{
			return JAPDLGOEJLL;
		}
		set
		{
			JAPDLGOEJLL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OLGHHLPPAMF
	{
		get
		{
			return EBKFLEOPFMJ;
		}
		set
		{
			EBKFLEOPFMJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IMCLHANGPAJ
	{
		get
		{
			return EGLNNNHHNDL;
		}
		set
		{
			EGLNNNHHNDL = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI JNKJGPLPKNN => CBKAMNBKFLA;

	public RepeatedField<uint> ACAHCHMDFHE => EMEHIDIAAOD;

	public JPKBLHJDOAI BCFDEEDILJM => IAELMNIGCLG;

	public int LGBJJDFAJLI => MHLEGCLEIKJ;

	public bool IJFDFJNFCHH => HDLDOEDBAOM;

	public uint FJGNLLKNIHD => HFMEINEPBBE;

	public RepeatedField<int> AKBCMAECIMG => GCMPOAKJKEI;

	public string DGFAGIDBAOB => LHAICDBLGKJ;

	public uint NCICFHPJGIH => MCIPADHMFBI;

	public bool PAOBBEOKGDC => HCDCPELLODK;

	public uint PMPAMOCPNCK => AENAHKGIEBP;

	public RepeatedField<int> PKFKAFNPPOD => CHFANEJAFCF;

	public RepeatedField<int> FCMPFBFIEEH => EFGPFIDHMIO;

	public int MAJEBPJAIAH => OHCBCPOILPO;

	public string OCCDDJPEGCP => PGBEJJJCEPI;

	public string LCOIFHHGKMF => FELKHJFBMGO;

	public uint EOOJNLOIJMP => CNKAPIOBDKI;

	public string PCHNJGGAAKM => APAIGFKEJKE;

	public RepeatedField<int> MFLCJNBNNMI => FKLIACPKNLC;

	public int DNODFMAFGGN
	{
		get
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*OpCode not supported: DebugBreak*/;
			if ((int)/*Error near IL_0006: Stack underflow*/ < (int)/*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
	}

	public uint AHBDNJBNMKM => DKBMLKJBFGP;

	public bool DMBNPEOACDM => LDJBABIKIKP;

	public RepeatedField<int> BIIGIECKPHG => MCPHGCMPOFN;

	public bool BLIFGMKPOPI => KNHKKPBJOPK;

	public int PKCHJNIIAIJ => GJNLLFPAPPG;

	public string GECJANICDID
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0003: Stack underflow*/- /*Error near IL_0003: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
	}

	public uint BNJKGFOACLB => IDOMIMABNKL;

	public uint KOPGIMBDJJB => AGOHCPGMALE;

	public RepeatedField<uint> ODPBAFHHPOP => IPDBNGPEPGA;

	public RepeatedField<uint> CJLMGGHBLBA => HEENKKEOHHD;

	public uint IEMACJMPBBI => FHMCEHHFFJF;

	public uint AOCJEDFOJLE => AANEJELPNHK;

	public int HJIJGILHCFN => PEMGFIPJFAB;

	public int JBKELCOFPOO => GCKKBKIHPHM;

	public int BKOMLMBOPHA => DLHDOAINFIG;

	public int GEANFDGMPOH => BPDHKHNKLDG;

	public uint CDFIDHOJAMF => OLGHHLPPAMF;

	public uint AMEJHNPMCOF => IMCLHANGPAJ;

	[DebuggerNonUserCode]
	public void MergeFrom(HLNADPBABED FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.LBMHDAOMMEB != null)
		{
			if (LBMHDAOMMEB == null)
			{
				LBMHDAOMMEB = new JPKBLHJDOAI();
			}
			CBKAMNBKFLA.MergeFrom(FAGMGGJEEDO.CBKAMNBKFLA);
		}
		EILJAGBFEBE.Add(FAGMGGJEEDO.EILJAGBFEBE);
		if (FAGMGGJEEDO.LIHOFEHJMCK != null)
		{
			if (LIHOFEHJMCK == null)
			{
				LIHOFEHJMCK = new JPKBLHJDOAI();
			}
			IAELMNIGCLG.MergeFrom(FAGMGGJEEDO.IAELMNIGCLG);
		}
		if (FAGMGGJEEDO.MHLEGCLEIKJ != 0)
		{
			MHLEGCLEIKJ = FAGMGGJEEDO.MHLEGCLEIKJ;
		}
		if (FAGMGGJEEDO.HDLDOEDBAOM)
		{
			HDLDOEDBAOM = FAGMGGJEEDO.HDLDOEDBAOM;
		}
		if (FAGMGGJEEDO.HFMEINEPBBE != 0)
		{
			HFMEINEPBBE = FAGMGGJEEDO.HFMEINEPBBE;
		}
		OBEHFIEPMOH.Add(FAGMGGJEEDO.OBEHFIEPMOH);
		if (FAGMGGJEEDO.LHAICDBLGKJ.Length != 0)
		{
			LHAICDBLGKJ = FAGMGGJEEDO.LHAICDBLGKJ;
		}
		if (FAGMGGJEEDO.MCIPADHMFBI != 0)
		{
			MCIPADHMFBI = FAGMGGJEEDO.MCIPADHMFBI;
		}
		if (FAGMGGJEEDO.HCDCPELLODK)
		{
			HCDCPELLODK = FAGMGGJEEDO.HCDCPELLODK;
		}
		if (FAGMGGJEEDO.AENAHKGIEBP != 0)
		{
			AENAHKGIEBP = FAGMGGJEEDO.AENAHKGIEBP;
		}
		MEAFCFBAODD.Add(FAGMGGJEEDO.MEAFCFBAODD);
		CIEIKCJALLC.Add(FAGMGGJEEDO.CIEIKCJALLC);
		if (FAGMGGJEEDO.OHCBCPOILPO != 0)
		{
			OHCBCPOILPO = FAGMGGJEEDO.OHCBCPOILPO;
		}
		if (FAGMGGJEEDO.PGBEJJJCEPI.Length != 0)
		{
			PGBEJJJCEPI = FAGMGGJEEDO.PGBEJJJCEPI;
		}
		if (FAGMGGJEEDO.FELKHJFBMGO.Length != 0)
		{
			FELKHJFBMGO = FAGMGGJEEDO.FELKHJFBMGO;
		}
		if (FAGMGGJEEDO.CNKAPIOBDKI != 0)
		{
			CNKAPIOBDKI = FAGMGGJEEDO.CNKAPIOBDKI;
		}
		if (FAGMGGJEEDO.APAIGFKEJKE.Length != 0)
		{
			APAIGFKEJKE = FAGMGGJEEDO.APAIGFKEJKE;
		}
		EOHKEDAADBJ.Add(FAGMGGJEEDO.EOHKEDAADBJ);
		if (FAGMGGJEEDO.OCDBEMKEIPD != 0)
		{
			OCDBEMKEIPD = FAGMGGJEEDO.OCDBEMKEIPD;
		}
		if (FAGMGGJEEDO.DKBMLKJBFGP != 0)
		{
			DKBMLKJBFGP = FAGMGGJEEDO.DKBMLKJBFGP;
		}
		if (FAGMGGJEEDO.LDJBABIKIKP)
		{
			LDJBABIKIKP = FAGMGGJEEDO.LDJBABIKIKP;
		}
		BMOKIMMADHK.Add(FAGMGGJEEDO.BMOKIMMADHK);
		if (FAGMGGJEEDO.KNHKKPBJOPK)
		{
			KNHKKPBJOPK = FAGMGGJEEDO.KNHKKPBJOPK;
		}
		if (FAGMGGJEEDO.GJNLLFPAPPG != 0)
		{
			GJNLLFPAPPG = FAGMGGJEEDO.GJNLLFPAPPG;
		}
		if (FAGMGGJEEDO.NBAJHIOHHID.Length != 0)
		{
			NBAJHIOHHID = FAGMGGJEEDO.NBAJHIOHHID;
		}
		if (FAGMGGJEEDO.IDOMIMABNKL != 0)
		{
			IDOMIMABNKL = FAGMGGJEEDO.IDOMIMABNKL;
		}
		if (FAGMGGJEEDO.AGOHCPGMALE != 0)
		{
			AGOHCPGMALE = FAGMGGJEEDO.AGOHCPGMALE;
		}
		FAJEGELDJKP.Add(FAGMGGJEEDO.FAJEGELDJKP);
		JFDLEKIHHKK.Add(FAGMGGJEEDO.JFDLEKIHHKK);
		if (FAGMGGJEEDO.FHMCEHHFFJF != 0)
		{
			FHMCEHHFFJF = FAGMGGJEEDO.FHMCEHHFFJF;
		}
		if (FAGMGGJEEDO.AANEJELPNHK != 0)
		{
			AANEJELPNHK = FAGMGGJEEDO.AANEJELPNHK;
		}
		if (FAGMGGJEEDO.PEMGFIPJFAB != 0)
		{
			PEMGFIPJFAB = FAGMGGJEEDO.PEMGFIPJFAB;
		}
		if (FAGMGGJEEDO.GCKKBKIHPHM != 0)
		{
			GCKKBKIHPHM = FAGMGGJEEDO.GCKKBKIHPHM;
		}
		if (FAGMGGJEEDO.DLHDOAINFIG != 0)
		{
			DLHDOAINFIG = FAGMGGJEEDO.DLHDOAINFIG;
		}
		if (FAGMGGJEEDO.BPDHKHNKLDG != 0)
		{
			BPDHKHNKLDG = FAGMGGJEEDO.BPDHKHNKLDG;
		}
		if (FAGMGGJEEDO.OLGHHLPPAMF != 0)
		{
			OLGHHLPPAMF = FAGMGGJEEDO.OLGHHLPPAMF;
		}
		if (FAGMGGJEEDO.IMCLHANGPAJ != 0)
		{
			IMCLHANGPAJ = FAGMGGJEEDO.IMCLHANGPAJ;
		}
	}

	public bool OMBMBNHHFID()
	{
		return false;
	}

	public void Init()
	{
		RepeatedField<int> repeatedField = CHFANEJAFCF;
		if (repeatedField.Length <= 1 || (repeatedField[0] == 0 && repeatedField[1] == 0))
		{
			return;
		}
		for (int i = 0; i < 4; i++)
		{
			Vector3 value = default;
			if (repeatedField[0] != 0)
			{
				Vector3 vector = Vector3.forward.DCLAJKEOCMC(fix64.MEKONCAOKFG(90 * i)).DCLAJKEOCMC(fix64.MEKONCAOKFG((repeatedField[0] < 0) ? 90 : (-90))) * (1.8f * (float)((repeatedField[0] > 0) ? repeatedField[0] : (-repeatedField[0])));
				value += vector;
			}
			if (repeatedField[1] != 0)
			{
				Vector3 vector2 = Vector3.forward.DCLAJKEOCMC(fix64.MEKONCAOKFG(90 * i)) * (1.8f * (float)((repeatedField[1] > 0) ? repeatedField[1] : (-repeatedField[1])));
				value += ((repeatedField[1] < 0) ? (-vector2) : vector2);
			}
			NPOMFCMPMIH.Add((PEKNKKKNKIC)i, value);
		}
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
		if (LBMHDAOMMEB != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(CBKAMNBKFLA);
		}
		EILJAGBFEBE.WriteTo(PIDKCNDGKEF, OGELMEHNBID);
		if (LIHOFEHJMCK != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(IAELMNIGCLG);
		}
		if (MHLEGCLEIKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(MHLEGCLEIKJ);
		}
		if (HDLDOEDBAOM)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(HDLDOEDBAOM);
		}
		if (HFMEINEPBBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(HFMEINEPBBE);
		}
		OBEHFIEPMOH.WriteTo(PIDKCNDGKEF, DJGOOFPGLGO);
		if (LHAICDBLGKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(LHAICDBLGKJ);
		}
		if (MCIPADHMFBI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(MCIPADHMFBI);
		}
		if (HCDCPELLODK)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteBool(HCDCPELLODK);
		}
		if (AENAHKGIEBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(AENAHKGIEBP);
		}
		MEAFCFBAODD.WriteTo(PIDKCNDGKEF, MKLJINLPFNK);
		CIEIKCJALLC.WriteTo(PIDKCNDGKEF, CBANIOIDPPF);
		if (OHCBCPOILPO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteInt32(OHCBCPOILPO);
		}
		if (PGBEJJJCEPI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteString(PGBEJJJCEPI);
		}
		if (FELKHJFBMGO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteString(FELKHJFBMGO);
		}
		if (CNKAPIOBDKI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(CNKAPIOBDKI);
		}
		if (APAIGFKEJKE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
			PIDKCNDGKEF.WriteString(APAIGFKEJKE);
		}
		EOHKEDAADBJ.WriteTo(PIDKCNDGKEF, IJALEJLOKFH);
		if (OCDBEMKEIPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteInt32(OCDBEMKEIPD);
		}
		if (DKBMLKJBFGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteUInt32(DKBMLKJBFGP);
		}
		if (LDJBABIKIKP)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteBool(LDJBABIKIKP);
		}
		BMOKIMMADHK.WriteTo(PIDKCNDGKEF, NKADLMDFDDE);
		if (KNHKKPBJOPK)
		{
			PIDKCNDGKEF.WriteRawTag(208, 1);
			PIDKCNDGKEF.WriteBool(KNHKKPBJOPK);
		}
		if (GJNLLFPAPPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(216, 1);
			PIDKCNDGKEF.WriteInt32(GJNLLFPAPPG);
		}
		if (NBAJHIOHHID.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(226, 1);
			PIDKCNDGKEF.WriteString(NBAJHIOHHID);
		}
		if (IDOMIMABNKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(232, 1);
			PIDKCNDGKEF.WriteUInt32(IDOMIMABNKL);
		}
		if (AGOHCPGMALE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(240, 1);
			PIDKCNDGKEF.WriteUInt32(AGOHCPGMALE);
		}
		FAJEGELDJKP.WriteTo(PIDKCNDGKEF, NGAOHOBBLOL);
		JFDLEKIHHKK.WriteTo(PIDKCNDGKEF, LDJBKMMEHNE);
		if (FHMCEHHFFJF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 2);
			PIDKCNDGKEF.WriteUInt32(FHMCEHHFFJF);
		}
		if (AANEJELPNHK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 2);
			PIDKCNDGKEF.WriteUInt32(AANEJELPNHK);
		}
		if (PEMGFIPJFAB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 2);
			PIDKCNDGKEF.WriteInt32(PEMGFIPJFAB);
		}
		if (GCKKBKIHPHM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 2);
			PIDKCNDGKEF.WriteInt32(GCKKBKIHPHM);
		}
		if (DLHDOAINFIG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 2);
			PIDKCNDGKEF.WriteInt32(DLHDOAINFIG);
		}
		if (BPDHKHNKLDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 2);
			PIDKCNDGKEF.WriteInt32(BPDHKHNKLDG);
		}
		if (OLGHHLPPAMF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 2);
			PIDKCNDGKEF.WriteUInt32(OLGHHLPPAMF);
		}
		if (IMCLHANGPAJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 2);
			PIDKCNDGKEF.WriteUInt32(IMCLHANGPAJ);
		}
	}

	[DebuggerNonUserCode]
	public HLNADPBABED()
	{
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
				if (LBMHDAOMMEB == null)
				{
					LBMHDAOMMEB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LBMHDAOMMEB);
				break;
			case 32u:
			case 34u:
				EILJAGBFEBE.AddEntriesFrom(NJLELAOLJLP, OGELMEHNBID);
				break;
			case 42u:
				if (LIHOFEHJMCK == null)
				{
					LIHOFEHJMCK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LIHOFEHJMCK);
				break;
			case 48u:
				MHLEGCLEIKJ = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				HDLDOEDBAOM = NJLELAOLJLP.ReadBool();
				break;
			case 64u:
				HFMEINEPBBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
			case 74u:
				OBEHFIEPMOH.AddEntriesFrom(NJLELAOLJLP, DJGOOFPGLGO);
				break;
			case 82u:
				LHAICDBLGKJ = NJLELAOLJLP.ReadString();
				break;
			case 88u:
				MCIPADHMFBI = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				HCDCPELLODK = NJLELAOLJLP.ReadBool();
				break;
			case 104u:
				AENAHKGIEBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
			case 114u:
				MEAFCFBAODD.AddEntriesFrom(NJLELAOLJLP, MKLJINLPFNK);
				break;
			case 120u:
			case 122u:
				CIEIKCJALLC.AddEntriesFrom(NJLELAOLJLP, CBANIOIDPPF);
				break;
			case 128u:
				OHCBCPOILPO = NJLELAOLJLP.ReadInt32();
				break;
			case 138u:
				PGBEJJJCEPI = NJLELAOLJLP.ReadString();
				break;
			case 146u:
				FELKHJFBMGO = NJLELAOLJLP.ReadString();
				break;
			case 152u:
				CNKAPIOBDKI = NJLELAOLJLP.ReadUInt32();
				break;
			case 162u:
				APAIGFKEJKE = NJLELAOLJLP.ReadString();
				break;
			case 168u:
			case 170u:
				EOHKEDAADBJ.AddEntriesFrom(NJLELAOLJLP, IJALEJLOKFH);
				break;
			case 176u:
				OCDBEMKEIPD = NJLELAOLJLP.ReadInt32();
				break;
			case 184u:
				DKBMLKJBFGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 192u:
				LDJBABIKIKP = NJLELAOLJLP.ReadBool();
				break;
			case 200u:
			case 202u:
				BMOKIMMADHK.AddEntriesFrom(NJLELAOLJLP, NKADLMDFDDE);
				break;
			case 208u:
				KNHKKPBJOPK = NJLELAOLJLP.ReadBool();
				break;
			case 216u:
				GJNLLFPAPPG = NJLELAOLJLP.ReadInt32();
				break;
			case 226u:
				NBAJHIOHHID = NJLELAOLJLP.ReadString();
				break;
			case 232u:
				IDOMIMABNKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 240u:
				AGOHCPGMALE = NJLELAOLJLP.ReadUInt32();
				break;
			case 248u:
			case 250u:
				FAJEGELDJKP.AddEntriesFrom(NJLELAOLJLP, NGAOHOBBLOL);
				break;
			case 256u:
			case 258u:
				JFDLEKIHHKK.AddEntriesFrom(NJLELAOLJLP, LDJBKMMEHNE);
				break;
			case 264u:
				FHMCEHHFFJF = NJLELAOLJLP.ReadUInt32();
				break;
			case 272u:
				AANEJELPNHK = NJLELAOLJLP.ReadUInt32();
				break;
			case 280u:
				PEMGFIPJFAB = NJLELAOLJLP.ReadInt32();
				break;
			case 288u:
				GCKKBKIHPHM = NJLELAOLJLP.ReadInt32();
				break;
			case 296u:
				DLHDOAINFIG = NJLELAOLJLP.ReadInt32();
				break;
			case 304u:
				BPDHKHNKLDG = NJLELAOLJLP.ReadInt32();
				break;
			case 312u:
				OLGHHLPPAMF = NJLELAOLJLP.ReadUInt32();
				break;
			case 320u:
				IMCLHANGPAJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HLNADPBABED);
	}

	public string CGEOGFPAOOP()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0003: Stack underflow*/- /*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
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
		if (LBMHDAOMMEB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBKAMNBKFLA);
		}
		num += EILJAGBFEBE.CalculateSize(OGELMEHNBID);
		if (LIHOFEHJMCK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IAELMNIGCLG);
		}
		if (MHLEGCLEIKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MHLEGCLEIKJ);
		}
		if (HDLDOEDBAOM)
		{
			num += 2;
		}
		if (HFMEINEPBBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFMEINEPBBE);
		}
		num += OBEHFIEPMOH.CalculateSize(DJGOOFPGLGO);
		if (LHAICDBLGKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LHAICDBLGKJ);
		}
		if (MCIPADHMFBI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCIPADHMFBI);
		}
		if (HCDCPELLODK)
		{
			num += 2;
		}
		if (AENAHKGIEBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AENAHKGIEBP);
		}
		num += MEAFCFBAODD.CalculateSize(MKLJINLPFNK);
		num += CIEIKCJALLC.CalculateSize(CBANIOIDPPF);
		if (OHCBCPOILPO != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(OHCBCPOILPO);
		}
		if (PGBEJJJCEPI.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PGBEJJJCEPI);
		}
		if (FELKHJFBMGO.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(FELKHJFBMGO);
		}
		if (CNKAPIOBDKI != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CNKAPIOBDKI);
		}
		if (APAIGFKEJKE.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(APAIGFKEJKE);
		}
		num += EOHKEDAADBJ.CalculateSize(IJALEJLOKFH);
		if (OCDBEMKEIPD != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(OCDBEMKEIPD);
		}
		if (DKBMLKJBFGP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DKBMLKJBFGP);
		}
		if (LDJBABIKIKP)
		{
			num += 3;
		}
		num += BMOKIMMADHK.CalculateSize(NKADLMDFDDE);
		if (KNHKKPBJOPK)
		{
			num += 3;
		}
		if (GJNLLFPAPPG != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GJNLLFPAPPG);
		}
		if (NBAJHIOHHID.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NBAJHIOHHID);
		}
		if (IDOMIMABNKL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IDOMIMABNKL);
		}
		if (AGOHCPGMALE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(AGOHCPGMALE);
		}
		num += FAJEGELDJKP.CalculateSize(NGAOHOBBLOL);
		num += JFDLEKIHHKK.CalculateSize(LDJBKMMEHNE);
		if (FHMCEHHFFJF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FHMCEHHFFJF);
		}
		if (AANEJELPNHK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(AANEJELPNHK);
		}
		if (PEMGFIPJFAB != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PEMGFIPJFAB);
		}
		if (GCKKBKIHPHM != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GCKKBKIHPHM);
		}
		if (DLHDOAINFIG != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DLHDOAINFIG);
		}
		if (BPDHKHNKLDG != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BPDHKHNKLDG);
		}
		if (OLGHHLPPAMF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(OLGHHLPPAMF);
		}
		if (IMCLHANGPAJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IMCLHANGPAJ);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public HLNADPBABED Clone()
	{
		return new HLNADPBABED(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(HLNADPBABED FAGMGGJEEDO)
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
		if (!object.Equals(CBKAMNBKFLA, FAGMGGJEEDO.CBKAMNBKFLA))
		{
			return false;
		}
		if (!EILJAGBFEBE.Equals(FAGMGGJEEDO.EILJAGBFEBE))
		{
			return false;
		}
		if (!object.Equals(IAELMNIGCLG, FAGMGGJEEDO.IAELMNIGCLG))
		{
			return false;
		}
		if (MHLEGCLEIKJ != FAGMGGJEEDO.MHLEGCLEIKJ)
		{
			return false;
		}
		if (HDLDOEDBAOM != FAGMGGJEEDO.HDLDOEDBAOM)
		{
			return false;
		}
		if (HFMEINEPBBE != FAGMGGJEEDO.HFMEINEPBBE)
		{
			return false;
		}
		if (!OBEHFIEPMOH.Equals(FAGMGGJEEDO.OBEHFIEPMOH))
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
		if (HCDCPELLODK != FAGMGGJEEDO.HCDCPELLODK)
		{
			return false;
		}
		if (AENAHKGIEBP != FAGMGGJEEDO.AENAHKGIEBP)
		{
			return false;
		}
		if (!MEAFCFBAODD.Equals(FAGMGGJEEDO.MEAFCFBAODD))
		{
			return false;
		}
		if (!CIEIKCJALLC.Equals(FAGMGGJEEDO.CIEIKCJALLC))
		{
			return false;
		}
		if (OHCBCPOILPO != FAGMGGJEEDO.OHCBCPOILPO)
		{
			return false;
		}
		if (PGBEJJJCEPI != FAGMGGJEEDO.PGBEJJJCEPI)
		{
			return false;
		}
		if (FELKHJFBMGO != FAGMGGJEEDO.FELKHJFBMGO)
		{
			return false;
		}
		if (CNKAPIOBDKI != FAGMGGJEEDO.CNKAPIOBDKI)
		{
			return false;
		}
		if (APAIGFKEJKE != FAGMGGJEEDO.APAIGFKEJKE)
		{
			return false;
		}
		if (!EOHKEDAADBJ.Equals(FAGMGGJEEDO.EOHKEDAADBJ))
		{
			return false;
		}
		if (OCDBEMKEIPD != FAGMGGJEEDO.OCDBEMKEIPD)
		{
			return false;
		}
		if (DKBMLKJBFGP != FAGMGGJEEDO.DKBMLKJBFGP)
		{
			return false;
		}
		if (LDJBABIKIKP != FAGMGGJEEDO.LDJBABIKIKP)
		{
			return false;
		}
		if (!BMOKIMMADHK.Equals(FAGMGGJEEDO.BMOKIMMADHK))
		{
			return false;
		}
		if (KNHKKPBJOPK != FAGMGGJEEDO.KNHKKPBJOPK)
		{
			return false;
		}
		if (GJNLLFPAPPG != FAGMGGJEEDO.GJNLLFPAPPG)
		{
			return false;
		}
		if (NBAJHIOHHID != FAGMGGJEEDO.NBAJHIOHHID)
		{
			return false;
		}
		if (IDOMIMABNKL != FAGMGGJEEDO.IDOMIMABNKL)
		{
			return false;
		}
		if (AGOHCPGMALE != FAGMGGJEEDO.AGOHCPGMALE)
		{
			return false;
		}
		if (!FAJEGELDJKP.Equals(FAGMGGJEEDO.FAJEGELDJKP))
		{
			return false;
		}
		if (!JFDLEKIHHKK.Equals(FAGMGGJEEDO.JFDLEKIHHKK))
		{
			return false;
		}
		if (FHMCEHHFFJF != FAGMGGJEEDO.FHMCEHHFFJF)
		{
			return false;
		}
		if (AANEJELPNHK != FAGMGGJEEDO.AANEJELPNHK)
		{
			return false;
		}
		if (PEMGFIPJFAB != FAGMGGJEEDO.PEMGFIPJFAB)
		{
			return false;
		}
		if (GCKKBKIHPHM != FAGMGGJEEDO.GCKKBKIHPHM)
		{
			return false;
		}
		if (DLHDOAINFIG != FAGMGGJEEDO.DLHDOAINFIG)
		{
			return false;
		}
		if (BPDHKHNKLDG != FAGMGGJEEDO.BPDHKHNKLDG)
		{
			return false;
		}
		if (OLGHHLPPAMF != FAGMGGJEEDO.OLGHHLPPAMF)
		{
			return false;
		}
		if (IMCLHANGPAJ != FAGMGGJEEDO.IMCLHANGPAJ)
		{
			return false;
		}
		return true;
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
		if (LBMHDAOMMEB != null)
		{
			num ^= CBKAMNBKFLA.GetHashCode();
		}
		num ^= EILJAGBFEBE.GetHashCode();
		if (LIHOFEHJMCK != null)
		{
			num ^= IAELMNIGCLG.GetHashCode();
		}
		if (MHLEGCLEIKJ != 0)
		{
			num ^= MHLEGCLEIKJ.GetHashCode();
		}
		if (HDLDOEDBAOM)
		{
			num ^= HDLDOEDBAOM.GetHashCode();
		}
		if (HFMEINEPBBE != 0)
		{
			num ^= HFMEINEPBBE.GetHashCode();
		}
		num ^= OBEHFIEPMOH.GetHashCode();
		if (LHAICDBLGKJ.Length != 0)
		{
			num ^= LHAICDBLGKJ.GetHashCode();
		}
		if (MCIPADHMFBI != 0)
		{
			num ^= MCIPADHMFBI.GetHashCode();
		}
		if (HCDCPELLODK)
		{
			num ^= HCDCPELLODK.GetHashCode();
		}
		if (AENAHKGIEBP != 0)
		{
			num ^= AENAHKGIEBP.GetHashCode();
		}
		num ^= MEAFCFBAODD.GetHashCode();
		num ^= CIEIKCJALLC.GetHashCode();
		if (OHCBCPOILPO != 0)
		{
			num ^= OHCBCPOILPO.GetHashCode();
		}
		if (PGBEJJJCEPI.Length != 0)
		{
			num ^= PGBEJJJCEPI.GetHashCode();
		}
		if (FELKHJFBMGO.Length != 0)
		{
			num ^= FELKHJFBMGO.GetHashCode();
		}
		if (CNKAPIOBDKI != 0)
		{
			num ^= CNKAPIOBDKI.GetHashCode();
		}
		if (APAIGFKEJKE.Length != 0)
		{
			num ^= APAIGFKEJKE.GetHashCode();
		}
		num ^= EOHKEDAADBJ.GetHashCode();
		if (OCDBEMKEIPD != 0)
		{
			num ^= OCDBEMKEIPD.GetHashCode();
		}
		if (DKBMLKJBFGP != 0)
		{
			num ^= DKBMLKJBFGP.GetHashCode();
		}
		if (LDJBABIKIKP)
		{
			num ^= LDJBABIKIKP.GetHashCode();
		}
		num ^= BMOKIMMADHK.GetHashCode();
		if (KNHKKPBJOPK)
		{
			num ^= KNHKKPBJOPK.GetHashCode();
		}
		if (GJNLLFPAPPG != 0)
		{
			num ^= GJNLLFPAPPG.GetHashCode();
		}
		if (NBAJHIOHHID.Length != 0)
		{
			num ^= NBAJHIOHHID.GetHashCode();
		}
		if (IDOMIMABNKL != 0)
		{
			num ^= IDOMIMABNKL.GetHashCode();
		}
		if (AGOHCPGMALE != 0)
		{
			num ^= AGOHCPGMALE.GetHashCode();
		}
		num ^= FAJEGELDJKP.GetHashCode();
		num ^= JFDLEKIHHKK.GetHashCode();
		if (FHMCEHHFFJF != 0)
		{
			num ^= FHMCEHHFFJF.GetHashCode();
		}
		if (AANEJELPNHK != 0)
		{
			num ^= AANEJELPNHK.GetHashCode();
		}
		if (PEMGFIPJFAB != 0)
		{
			num ^= PEMGFIPJFAB.GetHashCode();
		}
		if (GCKKBKIHPHM != 0)
		{
			num ^= GCKKBKIHPHM.GetHashCode();
		}
		if (DLHDOAINFIG != 0)
		{
			num ^= DLHDOAINFIG.GetHashCode();
		}
		if (BPDHKHNKLDG != 0)
		{
			num ^= BPDHKHNKLDG.GetHashCode();
		}
		if (OLGHHLPPAMF != 0)
		{
			num ^= OLGHHLPPAMF.GetHashCode();
		}
		if (IMCLHANGPAJ != 0)
		{
			num ^= IMCLHANGPAJ.GetHashCode();
		}
		return num;
	}

	public int OHFBDEKFDLE()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		if ((int)/*Error near IL_0006: Stack underflow*/ < (int)/*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public int EHJGHLOHAAP()
	{
		/*Error: Unknown opcode: 0x24*/;
	}

	[DebuggerNonUserCode]
	public HLNADPBABED(HLNADPBABED FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		CBKAMNBKFLA = ((FAGMGGJEEDO.LBMHDAOMMEB != null) ? FAGMGGJEEDO.CBKAMNBKFLA.Clone() : null);
		EILJAGBFEBE = FAGMGGJEEDO.EILJAGBFEBE.Clone();
		IAELMNIGCLG = ((FAGMGGJEEDO.LIHOFEHJMCK != null) ? FAGMGGJEEDO.IAELMNIGCLG.Clone() : null);
		JGNBPOGPKIH = FAGMGGJEEDO.JGNBPOGPKIH;
		PGGEPOLJEIJ = FAGMGGJEEDO.PGGEPOLJEIJ;
		PENPNMBMIPM = FAGMGGJEEDO.PENPNMBMIPM;
		OBEHFIEPMOH = FAGMGGJEEDO.OBEHFIEPMOH.Clone();
		DHEEHGFKEDA = FAGMGGJEEDO.DHEEHGFKEDA;
		PKAFKNJBJCH = FAGMGGJEEDO.PKAFKNJBJCH;
		ONELNDOHHIG = FAGMGGJEEDO.ONELNDOHHIG;
		EPDPJKIAPDI = FAGMGGJEEDO.EPDPJKIAPDI;
		MEAFCFBAODD = FAGMGGJEEDO.MEAFCFBAODD.Clone();
		CIEIKCJALLC = FAGMGGJEEDO.CIEIKCJALLC.Clone();
		KPBHFABEFJO = FAGMGGJEEDO.KPBHFABEFJO;
		LPLLBBOFEMB = FAGMGGJEEDO.LPLLBBOFEMB;
		CIFLJHNBPBB = FAGMGGJEEDO.CIFLJHNBPBB;
		EMMHMAKDJEA = FAGMGGJEEDO.EMMHMAKDJEA;
		DENOIMMAEBP = FAGMGGJEEDO.DENOIMMAEBP;
		EOHKEDAADBJ = FAGMGGJEEDO.EOHKEDAADBJ.Clone();
		MMKPDNGLIKJ = FAGMGGJEEDO.MMKPDNGLIKJ;
		PBCJDKJAKAI = FAGMGGJEEDO.PBCJDKJAKAI;
		OCBMHNDMNCI = FAGMGGJEEDO.OCBMHNDMNCI;
		BMOKIMMADHK = FAGMGGJEEDO.BMOKIMMADHK.Clone();
		JMJFDGPGOCG = FAGMGGJEEDO.JMJFDGPGOCG;
		LDIENLJCGDA = FAGMGGJEEDO.LDIENLJCGDA;
		BJECEKJOOKB = FAGMGGJEEDO.BJECEKJOOKB;
		BLPDAJBEBDI = FAGMGGJEEDO.BLPDAJBEBDI;
		GPDGPHOJALJ = FAGMGGJEEDO.GPDGPHOJALJ;
		FAJEGELDJKP = FAGMGGJEEDO.FAJEGELDJKP.Clone();
		JFDLEKIHHKK = FAGMGGJEEDO.JFDLEKIHHKK.Clone();
		CNJLLCELNDP = FAGMGGJEEDO.CNJLLCELNDP;
		DNHHCFPLDAP = FAGMGGJEEDO.DNHHCFPLDAP;
		DPGBEONNABK = FAGMGGJEEDO.DPGBEONNABK;
		CBJCCELOPIJ = FAGMGGJEEDO.CBJCCELOPIJ;
		OPPNNOKFNAD = FAGMGGJEEDO.OPPNNOKFNAD;
		JAPDLGOEJLL = FAGMGGJEEDO.JAPDLGOEJLL;
		EBKFLEOPFMJ = FAGMGGJEEDO.EBKFLEOPFMJ;
		EGLNNNHHNDL = FAGMGGJEEDO.EGLNNNHHNDL;
	}
}
