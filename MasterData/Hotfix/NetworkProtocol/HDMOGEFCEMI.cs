using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HDMOGEFCEMI : IMessage<HDMOGEFCEMI>, IMessage, IEquatable<HDMOGEFCEMI>, IDeepCloneable<HDMOGEFCEMI>, IBufferMessage
{
	public enum LFMDPNHHEIK
	{
		None = 0,
		Enemy = 100,
		Player = 101,
		Mirage = 102,
		Summoned = 103,
		Support = 104
	}

	private static readonly MessageParser<HDMOGEFCEMI> MMNJJHHIGGP = new MessageParser<HDMOGEFCEMI>(() => new HDMOGEFCEMI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHCFLKDCFOL = 1;

	private KODIKFKHDEP AJPBLNCEMNJ;

	public const int BIEOJOFPEEH = 2;

	private static readonly FieldCodec<HHKOGPHCAEF> MHMDCOCEGBC = FieldCodec.ForMessage(18u, HHKOGPHCAEF.IDHIIDONIOL);

	private readonly RepeatedField<HHKOGPHCAEF> MJOHDLJGANJ = new RepeatedField<HHKOGPHCAEF>();

	public const int MMBLFEIEHIP = 3;

	private static readonly FieldCodec<KHPMIAGOOLF> PNFOIKKENOC = FieldCodec.ForMessage(26u, KHPMIAGOOLF.IDHIIDONIOL);

	private readonly RepeatedField<KHPMIAGOOLF> PGJOODCMFJK = new RepeatedField<KHPMIAGOOLF>();

	public const int EJEPNACGJKK = 4;

	private LOFHGBGKOJO MHJOIOLCJBK;

	public const int BMKLPFCECAO = 5;

	private int DPGBEONNABK;

	public const int CFGKBCABLMD = 6;

	private static readonly MapField<int, BOHCIPGCJKD>.Codec FFNPGMKFEAF = new MapField<int, BOHCIPGCJKD>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage(18u, BOHCIPGCJKD.IDHIIDONIOL), 50u);

	private readonly MapField<int, BOHCIPGCJKD> AOHPPLAKPBB = new MapField<int, BOHCIPGCJKD>();

	public const int OJPAHFALKLD = 7;

	private uint NMDFKFKKJCI;

	public const int JFAFGKEOJBL = 8;

	private bool EENEEELBOJB;

	public const int PODDDBODJOB = 9;

	private static readonly FieldCodec<int> IEDAHICOBCC = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> KGGGEJDDANI = new RepeatedField<int>();

	public const int EBECIEFGDIM = 10;

	private static readonly MapField<int, PNOEMGPHEAN>.Codec ACFNFAPIBII = new MapField<int, PNOEMGPHEAN>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage(18u, PNOEMGPHEAN.IDHIIDONIOL), 82u);

	private readonly MapField<int, PNOEMGPHEAN> CCMAAJAIOOJ = new MapField<int, PNOEMGPHEAN>();

	public const int BCGBNHPKELJ = 11;

	private static readonly MapField<int, NDBMJHEGDCP>.Codec IEFBJLJIHGJ = new MapField<int, NDBMJHEGDCP>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage(18u, NDBMJHEGDCP.IDHIIDONIOL), 90u);

	private readonly MapField<int, NDBMJHEGDCP> CNCLHLMFIGE = new MapField<int, NDBMJHEGDCP>();

	public const int MEAJGKOHCOI = 12;

	private static readonly MapField<int, int>.Codec OCKGPMJAAFL = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 98u);

	private readonly MapField<int, int> MDKONPBFCBG = new MapField<int, int>();

	public const int BMMPAPMOGHM = 13;

	private LCPAEHNOAIH ONGGIKBGKIO;

	public const int KKEMCLFGPBN = 14;

	private static readonly FieldCodec<int> AEDFDBEDNDD = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> CAKCPBMDFOF = new RepeatedField<int>();

	public const int NFIJDEOKJNH = 15;

	private static readonly FieldCodec<int> IBMJJACGEKH = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> CEKPPEOMIBI = new RepeatedField<int>();

	public const int LIJJLNANDGH = 16;

	private static readonly MapField<int, int>.Codec IHNLKPPPJPG = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 130u);

	private readonly MapField<int, int> KAKHNAILPHK = new MapField<int, int>();

	public const int KOOOMJBLMED = 17;

	private bool AIEFDFJCPMG;

	public const int PIDFFBGLNCK = 18;

	private long IDDOFGAMNLK;

	public const int IKMCODFHNKG = 19;

	private long NHMGADGDBPJ;

	public const int AOKNAINELDL = 20;

	private int LLPBBBMILIJ;

	public const int PGCMCHJMCGC = 21;

	private static readonly MapField<int, AABLHDBJCPN>.Codec HPMBDECFKBG = new MapField<int, AABLHDBJCPN>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage(18u, AABLHDBJCPN.IDHIIDONIOL), 170u);

	private readonly MapField<int, AABLHDBJCPN> DNJFJIKLFDI = new MapField<int, AABLHDBJCPN>();

	public const int BLNDLIKNOCF = 22;

	private bool GEFAMFAOMJH;

	public const int PFJBGIFHPOA = 23;

	private int OCPMMGDAJNM;

	public const int CNOALPKLHIF = 24;

	private int AGOBOJNFLFL;

	public const int ODCFLMNFNIG = 25;

	private static readonly FieldCodec<int> EPNGPFAEKAG = FieldCodec.ForInt32(202u);

	private readonly RepeatedField<int> MLDFLGMJOCJ = new RepeatedField<int>();

	public const int HAIIEDBBKAN = 26;

	private static readonly FieldCodec<int> OBKBFLBGBFL = FieldCodec.ForInt32(210u);

	private readonly RepeatedField<int> KIPCJHAKBLO = new RepeatedField<int>();

	public const int EGOHLHCAFLK = 100;

	public const int NOFOOCMELHL = 101;

	public const int LIHKBONCCJN = 102;

	public const int FPPNKLGPPFK = 103;

	public const int IHPAJKJELAL = 104;

	private object IFGEKNPHOLG;

	private LFMDPNHHEIK NFMKFPDAPIK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HDMOGEFCEMI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ELACEEOADHM.AJBGJDMNCDO.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KODIKFKHDEP FLCMLPBODFC
	{
		get
		{
			return AJPBLNCEMNJ;
		}
		set
		{
			AJPBLNCEMNJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<HHKOGPHCAEF> DIKIAIPKKEG => MJOHDLJGANJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<KHPMIAGOOLF> LNNJLAEBBNP => PGJOODCMFJK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LOFHGBGKOJO DCLAJKEOCMC
	{
		get
		{
			return MHJOIOLCJBK;
		}
		set
		{
			MHJOIOLCJBK = value;
		}
	}

	[GeneratedCode("protoc", null)]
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
	[GeneratedCode("protoc", null)]
	public MapField<int, BOHCIPGCJKD> LAIAPLIFKDN => AOHPPLAKPBB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PLGJGJFGKAP
	{
		get
		{
			return NMDFKFKKJCI;
		}
		set
		{
			NMDFKFKKJCI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OHAAPMNAEPF
	{
		get
		{
			return EENEEELBOJB;
		}
		set
		{
			EENEEELBOJB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> LDBBBGHINLJ => KGGGEJDDANI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<int, PNOEMGPHEAN> EKKFOBFIFMC => CCMAAJAIOOJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<int, NDBMJHEGDCP> DMNOIIOKILB => CNCLHLMFIGE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<int, int> LHEKHBBMGKE => MDKONPBFCBG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LCPAEHNOAIH MHEDDFIOEOM
	{
		get
		{
			return ONGGIKBGKIO;
		}
		set
		{
			ONGGIKBGKIO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<int> LBLEOIOAMGM => CAKCPBMDFOF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<int> KFIIIANDLNC => CEKPPEOMIBI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> OKCICFGCHML => KAKHNAILPHK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool AEICEFFJCMP
	{
		get
		{
			return AIEFDFJCPMG;
		}
		set
		{
			AIEFDFJCPMG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long KCAALKFBMFI
	{
		get
		{
			return IDDOFGAMNLK;
		}
		set
		{
			IDDOFGAMNLK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long BNFAMKLNEBE
	{
		get
		{
			return NHMGADGDBPJ;
		}
		set
		{
			NHMGADGDBPJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int DIBDDOCPDFF
	{
		get
		{
			return LLPBBBMILIJ;
		}
		set
		{
			LLPBBBMILIJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<int, AABLHDBJCPN> PLAHLFJCFLH => DNJFJIKLFDI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ODLBILOMDMJ
	{
		get
		{
			return GEFAMFAOMJH;
		}
		set
		{
			GEFAMFAOMJH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int COBJHKGCLJC
	{
		get
		{
			return OCPMMGDAJNM;
		}
		set
		{
			OCPMMGDAJNM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LEGJNCLMJMN
	{
		get
		{
			return AGOBOJNFLFL;
		}
		set
		{
			AGOBOJNFLFL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<int> NLNJPIGHAAA => MLDFLGMJOCJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<int> HIPIGHDDDIE => KIPCJHAKBLO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CMDBCCHBLFP DMDLFEDPPDD
	{
		get
		{
			if (NFMKFPDAPIK != LFMDPNHHEIK.Enemy)
			{
				return null;
			}
			return (CMDBCCHBLFP)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LFMDPNHHEIK.Enemy : LFMDPNHHEIK.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OFHBGHGAILP NEPGIDBICHN
	{
		get
		{
			if (NFMKFPDAPIK != LFMDPNHHEIK.Player)
			{
				return null;
			}
			return (OFHBGHGAILP)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LFMDPNHHEIK.Player : LFMDPNHHEIK.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CLIPCMHDIHF BLJCCFNKEKI
	{
		get
		{
			if (NFMKFPDAPIK != LFMDPNHHEIK.Mirage)
			{
				return null;
			}
			return (CLIPCMHDIHF)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LFMDPNHHEIK.Mirage : LFMDPNHHEIK.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OOIEGLOIPCN MIPDEAGPMJL
	{
		get
		{
			if (NFMKFPDAPIK != LFMDPNHHEIK.Summoned)
			{
				return null;
			}
			return (OOIEGLOIPCN)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LFMDPNHHEIK.Summoned : LFMDPNHHEIK.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MDBINPBBLCA NPEBCGMOLHB
	{
		get
		{
			if (NFMKFPDAPIK != LFMDPNHHEIK.Support)
			{
				return null;
			}
			return (MDBINPBBLCA)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LFMDPNHHEIK.Support : LFMDPNHHEIK.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LFMDPNHHEIK BMNIEEOHEIA => NFMKFPDAPIK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HDMOGEFCEMI(HDMOGEFCEMI FAGMGGJEEDO)
		: this()
	{
		AJPBLNCEMNJ = ((FAGMGGJEEDO.AJPBLNCEMNJ != null) ? FAGMGGJEEDO.AJPBLNCEMNJ.Clone() : null);
		MJOHDLJGANJ = FAGMGGJEEDO.MJOHDLJGANJ.Clone();
		PGJOODCMFJK = FAGMGGJEEDO.PGJOODCMFJK.Clone();
		MHJOIOLCJBK = ((FAGMGGJEEDO.MHJOIOLCJBK != null) ? FAGMGGJEEDO.MHJOIOLCJBK.Clone() : null);
		DPGBEONNABK = FAGMGGJEEDO.DPGBEONNABK;
		AOHPPLAKPBB = FAGMGGJEEDO.AOHPPLAKPBB.Clone();
		NMDFKFKKJCI = FAGMGGJEEDO.NMDFKFKKJCI;
		EENEEELBOJB = FAGMGGJEEDO.EENEEELBOJB;
		KGGGEJDDANI = FAGMGGJEEDO.KGGGEJDDANI.Clone();
		CCMAAJAIOOJ = FAGMGGJEEDO.CCMAAJAIOOJ.Clone();
		CNCLHLMFIGE = FAGMGGJEEDO.CNCLHLMFIGE.Clone();
		MDKONPBFCBG = FAGMGGJEEDO.MDKONPBFCBG.Clone();
		ONGGIKBGKIO = ((FAGMGGJEEDO.ONGGIKBGKIO != null) ? FAGMGGJEEDO.ONGGIKBGKIO.Clone() : null);
		CAKCPBMDFOF = FAGMGGJEEDO.CAKCPBMDFOF.Clone();
		CEKPPEOMIBI = FAGMGGJEEDO.CEKPPEOMIBI.Clone();
		KAKHNAILPHK = FAGMGGJEEDO.KAKHNAILPHK.Clone();
		AIEFDFJCPMG = FAGMGGJEEDO.AIEFDFJCPMG;
		IDDOFGAMNLK = FAGMGGJEEDO.IDDOFGAMNLK;
		NHMGADGDBPJ = FAGMGGJEEDO.NHMGADGDBPJ;
		LLPBBBMILIJ = FAGMGGJEEDO.LLPBBBMILIJ;
		DNJFJIKLFDI = FAGMGGJEEDO.DNJFJIKLFDI.Clone();
		GEFAMFAOMJH = FAGMGGJEEDO.GEFAMFAOMJH;
		OCPMMGDAJNM = FAGMGGJEEDO.OCPMMGDAJNM;
		AGOBOJNFLFL = FAGMGGJEEDO.AGOBOJNFLFL;
		MLDFLGMJOCJ = FAGMGGJEEDO.MLDFLGMJOCJ.Clone();
		KIPCJHAKBLO = FAGMGGJEEDO.KIPCJHAKBLO.Clone();
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case LFMDPNHHEIK.Enemy:
			DMDLFEDPPDD = FAGMGGJEEDO.DMDLFEDPPDD.Clone();
			break;
		case LFMDPNHHEIK.Player:
			NEPGIDBICHN = FAGMGGJEEDO.NEPGIDBICHN.Clone();
			break;
		case LFMDPNHHEIK.Mirage:
			BLJCCFNKEKI = FAGMGGJEEDO.BLJCCFNKEKI.Clone();
			break;
		case LFMDPNHHEIK.Summoned:
			MIPDEAGPMJL = FAGMGGJEEDO.MIPDEAGPMJL.Clone();
			break;
		case LFMDPNHHEIK.Support:
			NPEBCGMOLHB = FAGMGGJEEDO.NPEBCGMOLHB.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (AJPBLNCEMNJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(FLCMLPBODFC);
		}
		MJOHDLJGANJ.WriteTo(ref PIDKCNDGKEF, MHMDCOCEGBC);
		PGJOODCMFJK.WriteTo(ref PIDKCNDGKEF, PNFOIKKENOC);
		if (MHJOIOLCJBK != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(DCLAJKEOCMC);
		}
		if (PEMGFIPJFAB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(PEMGFIPJFAB);
		}
		AOHPPLAKPBB.WriteTo(ref PIDKCNDGKEF, FFNPGMKFEAF);
		if (PLGJGJFGKAP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(PLGJGJFGKAP);
		}
		if (OHAAPMNAEPF)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(OHAAPMNAEPF);
		}
		KGGGEJDDANI.WriteTo(ref PIDKCNDGKEF, IEDAHICOBCC);
		CCMAAJAIOOJ.WriteTo(ref PIDKCNDGKEF, ACFNFAPIBII);
		CNCLHLMFIGE.WriteTo(ref PIDKCNDGKEF, IEFBJLJIHGJ);
		MDKONPBFCBG.WriteTo(ref PIDKCNDGKEF, OCKGPMJAAFL);
		if (ONGGIKBGKIO != null)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(MHEDDFIOEOM);
		}
		CAKCPBMDFOF.WriteTo(ref PIDKCNDGKEF, AEDFDBEDNDD);
		CEKPPEOMIBI.WriteTo(ref PIDKCNDGKEF, IBMJJACGEKH);
		KAKHNAILPHK.WriteTo(ref PIDKCNDGKEF, IHNLKPPPJPG);
		if (AEICEFFJCMP)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteBool(AEICEFFJCMP);
		}
		if (KCAALKFBMFI != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteInt64(KCAALKFBMFI);
		}
		if (BNFAMKLNEBE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteInt64(BNFAMKLNEBE);
		}
		if (DIBDDOCPDFF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteInt32(DIBDDOCPDFF);
		}
		DNJFJIKLFDI.WriteTo(ref PIDKCNDGKEF, HPMBDECFKBG);
		if (ODLBILOMDMJ)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteBool(ODLBILOMDMJ);
		}
		if (COBJHKGCLJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteInt32(COBJHKGCLJC);
		}
		if (LEGJNCLMJMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteInt32(LEGJNCLMJMN);
		}
		MLDFLGMJOCJ.WriteTo(ref PIDKCNDGKEF, EPNGPFAEKAG);
		KIPCJHAKBLO.WriteTo(ref PIDKCNDGKEF, OBKBFLBGBFL);
		if (NFMKFPDAPIK == LFMDPNHHEIK.Enemy)
		{
			PIDKCNDGKEF.WriteRawTag(162, 6);
			PIDKCNDGKEF.WriteMessage(DMDLFEDPPDD);
		}
		if (NFMKFPDAPIK == LFMDPNHHEIK.Player)
		{
			PIDKCNDGKEF.WriteRawTag(170, 6);
			PIDKCNDGKEF.WriteMessage(NEPGIDBICHN);
		}
		if (NFMKFPDAPIK == LFMDPNHHEIK.Mirage)
		{
			PIDKCNDGKEF.WriteRawTag(178, 6);
			PIDKCNDGKEF.WriteMessage(BLJCCFNKEKI);
		}
		if (NFMKFPDAPIK == LFMDPNHHEIK.Summoned)
		{
			PIDKCNDGKEF.WriteRawTag(186, 6);
			PIDKCNDGKEF.WriteMessage(MIPDEAGPMJL);
		}
		if (NFMKFPDAPIK == LFMDPNHHEIK.Support)
		{
			PIDKCNDGKEF.WriteRawTag(194, 6);
			PIDKCNDGKEF.WriteMessage(NPEBCGMOLHB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void DHMJIMGBMHD()
	{
		NFMKFPDAPIK = LFMDPNHHEIK.None;
		IFGEKNPHOLG = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HDMOGEFCEMI Clone()
	{
		return new HDMOGEFCEMI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HDMOGEFCEMI()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HDMOGEFCEMI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(FLCMLPBODFC, FAGMGGJEEDO.FLCMLPBODFC))
		{
			return false;
		}
		if (!MJOHDLJGANJ.Equals(FAGMGGJEEDO.MJOHDLJGANJ))
		{
			return false;
		}
		if (!PGJOODCMFJK.Equals(FAGMGGJEEDO.PGJOODCMFJK))
		{
			return false;
		}
		if (!object.Equals(DCLAJKEOCMC, FAGMGGJEEDO.DCLAJKEOCMC))
		{
			return false;
		}
		if (PEMGFIPJFAB != FAGMGGJEEDO.PEMGFIPJFAB)
		{
			return false;
		}
		if (!LAIAPLIFKDN.Equals(FAGMGGJEEDO.LAIAPLIFKDN))
		{
			return false;
		}
		if (PLGJGJFGKAP != FAGMGGJEEDO.PLGJGJFGKAP)
		{
			return false;
		}
		if (OHAAPMNAEPF != FAGMGGJEEDO.OHAAPMNAEPF)
		{
			return false;
		}
		if (!KGGGEJDDANI.Equals(FAGMGGJEEDO.KGGGEJDDANI))
		{
			return false;
		}
		if (!EKKFOBFIFMC.Equals(FAGMGGJEEDO.EKKFOBFIFMC))
		{
			return false;
		}
		if (!DMNOIIOKILB.Equals(FAGMGGJEEDO.DMNOIIOKILB))
		{
			return false;
		}
		if (!LHEKHBBMGKE.Equals(FAGMGGJEEDO.LHEKHBBMGKE))
		{
			return false;
		}
		if (!object.Equals(MHEDDFIOEOM, FAGMGGJEEDO.MHEDDFIOEOM))
		{
			return false;
		}
		if (!CAKCPBMDFOF.Equals(FAGMGGJEEDO.CAKCPBMDFOF))
		{
			return false;
		}
		if (!CEKPPEOMIBI.Equals(FAGMGGJEEDO.CEKPPEOMIBI))
		{
			return false;
		}
		if (!OKCICFGCHML.Equals(FAGMGGJEEDO.OKCICFGCHML))
		{
			return false;
		}
		if (AEICEFFJCMP != FAGMGGJEEDO.AEICEFFJCMP)
		{
			return false;
		}
		if (KCAALKFBMFI != FAGMGGJEEDO.KCAALKFBMFI)
		{
			return false;
		}
		if (BNFAMKLNEBE != FAGMGGJEEDO.BNFAMKLNEBE)
		{
			return false;
		}
		if (DIBDDOCPDFF != FAGMGGJEEDO.DIBDDOCPDFF)
		{
			return false;
		}
		if (!PLAHLFJCFLH.Equals(FAGMGGJEEDO.PLAHLFJCFLH))
		{
			return false;
		}
		if (ODLBILOMDMJ != FAGMGGJEEDO.ODLBILOMDMJ)
		{
			return false;
		}
		if (COBJHKGCLJC != FAGMGGJEEDO.COBJHKGCLJC)
		{
			return false;
		}
		if (LEGJNCLMJMN != FAGMGGJEEDO.LEGJNCLMJMN)
		{
			return false;
		}
		if (!MLDFLGMJOCJ.Equals(FAGMGGJEEDO.MLDFLGMJOCJ))
		{
			return false;
		}
		if (!KIPCJHAKBLO.Equals(FAGMGGJEEDO.KIPCJHAKBLO))
		{
			return false;
		}
		if (!object.Equals(DMDLFEDPPDD, FAGMGGJEEDO.DMDLFEDPPDD))
		{
			return false;
		}
		if (!object.Equals(NEPGIDBICHN, FAGMGGJEEDO.NEPGIDBICHN))
		{
			return false;
		}
		if (!object.Equals(BLJCCFNKEKI, FAGMGGJEEDO.BLJCCFNKEKI))
		{
			return false;
		}
		if (!object.Equals(MIPDEAGPMJL, FAGMGGJEEDO.MIPDEAGPMJL))
		{
			return false;
		}
		if (!object.Equals(NPEBCGMOLHB, FAGMGGJEEDO.NPEBCGMOLHB))
		{
			return false;
		}
		if (BMNIEEOHEIA != FAGMGGJEEDO.BMNIEEOHEIA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HDMOGEFCEMI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HDMOGEFCEMI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.AJPBLNCEMNJ != null)
		{
			if (AJPBLNCEMNJ == null)
			{
				FLCMLPBODFC = new KODIKFKHDEP();
			}
			FLCMLPBODFC.MergeFrom(FAGMGGJEEDO.FLCMLPBODFC);
		}
		MJOHDLJGANJ.Add(FAGMGGJEEDO.MJOHDLJGANJ);
		PGJOODCMFJK.Add(FAGMGGJEEDO.PGJOODCMFJK);
		if (FAGMGGJEEDO.MHJOIOLCJBK != null)
		{
			if (MHJOIOLCJBK == null)
			{
				DCLAJKEOCMC = new LOFHGBGKOJO();
			}
			DCLAJKEOCMC.MergeFrom(FAGMGGJEEDO.DCLAJKEOCMC);
		}
		if (FAGMGGJEEDO.PEMGFIPJFAB != 0)
		{
			PEMGFIPJFAB = FAGMGGJEEDO.PEMGFIPJFAB;
		}
		AOHPPLAKPBB.Add(FAGMGGJEEDO.AOHPPLAKPBB);
		if (FAGMGGJEEDO.PLGJGJFGKAP != 0)
		{
			PLGJGJFGKAP = FAGMGGJEEDO.PLGJGJFGKAP;
		}
		if (FAGMGGJEEDO.OHAAPMNAEPF)
		{
			OHAAPMNAEPF = FAGMGGJEEDO.OHAAPMNAEPF;
		}
		KGGGEJDDANI.Add(FAGMGGJEEDO.KGGGEJDDANI);
		CCMAAJAIOOJ.Add(FAGMGGJEEDO.CCMAAJAIOOJ);
		CNCLHLMFIGE.Add(FAGMGGJEEDO.CNCLHLMFIGE);
		MDKONPBFCBG.Add(FAGMGGJEEDO.MDKONPBFCBG);
		if (FAGMGGJEEDO.ONGGIKBGKIO != null)
		{
			if (ONGGIKBGKIO == null)
			{
				MHEDDFIOEOM = new LCPAEHNOAIH();
			}
			MHEDDFIOEOM.MergeFrom(FAGMGGJEEDO.MHEDDFIOEOM);
		}
		CAKCPBMDFOF.Add(FAGMGGJEEDO.CAKCPBMDFOF);
		CEKPPEOMIBI.Add(FAGMGGJEEDO.CEKPPEOMIBI);
		KAKHNAILPHK.Add(FAGMGGJEEDO.KAKHNAILPHK);
		if (FAGMGGJEEDO.AEICEFFJCMP)
		{
			AEICEFFJCMP = FAGMGGJEEDO.AEICEFFJCMP;
		}
		if (FAGMGGJEEDO.KCAALKFBMFI != 0L)
		{
			KCAALKFBMFI = FAGMGGJEEDO.KCAALKFBMFI;
		}
		if (FAGMGGJEEDO.BNFAMKLNEBE != 0L)
		{
			BNFAMKLNEBE = FAGMGGJEEDO.BNFAMKLNEBE;
		}
		if (FAGMGGJEEDO.DIBDDOCPDFF != 0)
		{
			DIBDDOCPDFF = FAGMGGJEEDO.DIBDDOCPDFF;
		}
		DNJFJIKLFDI.Add(FAGMGGJEEDO.DNJFJIKLFDI);
		if (FAGMGGJEEDO.ODLBILOMDMJ)
		{
			ODLBILOMDMJ = FAGMGGJEEDO.ODLBILOMDMJ;
		}
		if (FAGMGGJEEDO.COBJHKGCLJC != 0)
		{
			COBJHKGCLJC = FAGMGGJEEDO.COBJHKGCLJC;
		}
		if (FAGMGGJEEDO.LEGJNCLMJMN != 0)
		{
			LEGJNCLMJMN = FAGMGGJEEDO.LEGJNCLMJMN;
		}
		MLDFLGMJOCJ.Add(FAGMGGJEEDO.MLDFLGMJOCJ);
		KIPCJHAKBLO.Add(FAGMGGJEEDO.KIPCJHAKBLO);
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case LFMDPNHHEIK.Enemy:
			if (DMDLFEDPPDD == null)
			{
				DMDLFEDPPDD = new CMDBCCHBLFP();
			}
			DMDLFEDPPDD.MergeFrom(FAGMGGJEEDO.DMDLFEDPPDD);
			break;
		case LFMDPNHHEIK.Player:
			if (NEPGIDBICHN == null)
			{
				NEPGIDBICHN = new OFHBGHGAILP();
			}
			NEPGIDBICHN.MergeFrom(FAGMGGJEEDO.NEPGIDBICHN);
			break;
		case LFMDPNHHEIK.Mirage:
			if (BLJCCFNKEKI == null)
			{
				BLJCCFNKEKI = new CLIPCMHDIHF();
			}
			BLJCCFNKEKI.MergeFrom(FAGMGGJEEDO.BLJCCFNKEKI);
			break;
		case LFMDPNHHEIK.Summoned:
			if (MIPDEAGPMJL == null)
			{
				MIPDEAGPMJL = new OOIEGLOIPCN();
			}
			MIPDEAGPMJL.MergeFrom(FAGMGGJEEDO.MIPDEAGPMJL);
			break;
		case LFMDPNHHEIK.Support:
			if (NPEBCGMOLHB == null)
			{
				NPEBCGMOLHB = new MDBINPBBLCA();
			}
			NPEBCGMOLHB.MergeFrom(FAGMGGJEEDO.NPEBCGMOLHB);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (AJPBLNCEMNJ != null)
		{
			num ^= FLCMLPBODFC.GetHashCode();
		}
		num ^= MJOHDLJGANJ.GetHashCode();
		num ^= PGJOODCMFJK.GetHashCode();
		if (MHJOIOLCJBK != null)
		{
			num ^= DCLAJKEOCMC.GetHashCode();
		}
		if (PEMGFIPJFAB != 0)
		{
			num ^= PEMGFIPJFAB.GetHashCode();
		}
		num ^= LAIAPLIFKDN.GetHashCode();
		if (PLGJGJFGKAP != 0)
		{
			num ^= PLGJGJFGKAP.GetHashCode();
		}
		if (OHAAPMNAEPF)
		{
			num ^= OHAAPMNAEPF.GetHashCode();
		}
		num ^= KGGGEJDDANI.GetHashCode();
		num ^= EKKFOBFIFMC.GetHashCode();
		num ^= DMNOIIOKILB.GetHashCode();
		num ^= LHEKHBBMGKE.GetHashCode();
		if (ONGGIKBGKIO != null)
		{
			num ^= MHEDDFIOEOM.GetHashCode();
		}
		num ^= CAKCPBMDFOF.GetHashCode();
		num ^= CEKPPEOMIBI.GetHashCode();
		num ^= OKCICFGCHML.GetHashCode();
		if (AEICEFFJCMP)
		{
			num ^= AEICEFFJCMP.GetHashCode();
		}
		if (KCAALKFBMFI != 0L)
		{
			num ^= KCAALKFBMFI.GetHashCode();
		}
		if (BNFAMKLNEBE != 0L)
		{
			num ^= BNFAMKLNEBE.GetHashCode();
		}
		if (DIBDDOCPDFF != 0)
		{
			num ^= DIBDDOCPDFF.GetHashCode();
		}
		num ^= PLAHLFJCFLH.GetHashCode();
		if (ODLBILOMDMJ)
		{
			num ^= ODLBILOMDMJ.GetHashCode();
		}
		if (COBJHKGCLJC != 0)
		{
			num ^= COBJHKGCLJC.GetHashCode();
		}
		if (LEGJNCLMJMN != 0)
		{
			num ^= LEGJNCLMJMN.GetHashCode();
		}
		num ^= MLDFLGMJOCJ.GetHashCode();
		num ^= KIPCJHAKBLO.GetHashCode();
		if (NFMKFPDAPIK == LFMDPNHHEIK.Enemy)
		{
			num ^= DMDLFEDPPDD.GetHashCode();
		}
		if (NFMKFPDAPIK == LFMDPNHHEIK.Player)
		{
			num ^= NEPGIDBICHN.GetHashCode();
		}
		if (NFMKFPDAPIK == LFMDPNHHEIK.Mirage)
		{
			num ^= BLJCCFNKEKI.GetHashCode();
		}
		if (NFMKFPDAPIK == LFMDPNHHEIK.Summoned)
		{
			num ^= MIPDEAGPMJL.GetHashCode();
		}
		if (NFMKFPDAPIK == LFMDPNHHEIK.Support)
		{
			num ^= NPEBCGMOLHB.GetHashCode();
		}
		num ^= (int)NFMKFPDAPIK;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (AJPBLNCEMNJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FLCMLPBODFC);
		}
		num += MJOHDLJGANJ.CalculateSize(MHMDCOCEGBC);
		num += PGJOODCMFJK.CalculateSize(PNFOIKKENOC);
		if (MHJOIOLCJBK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DCLAJKEOCMC);
		}
		if (PEMGFIPJFAB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PEMGFIPJFAB);
		}
		num += AOHPPLAKPBB.CalculateSize(FFNPGMKFEAF);
		if (PLGJGJFGKAP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLGJGJFGKAP);
		}
		if (OHAAPMNAEPF)
		{
			num += 2;
		}
		num += KGGGEJDDANI.CalculateSize(IEDAHICOBCC);
		num += CCMAAJAIOOJ.CalculateSize(ACFNFAPIBII);
		num += CNCLHLMFIGE.CalculateSize(IEFBJLJIHGJ);
		num += MDKONPBFCBG.CalculateSize(OCKGPMJAAFL);
		if (ONGGIKBGKIO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MHEDDFIOEOM);
		}
		num += CAKCPBMDFOF.CalculateSize(AEDFDBEDNDD);
		num += CEKPPEOMIBI.CalculateSize(IBMJJACGEKH);
		num += KAKHNAILPHK.CalculateSize(IHNLKPPPJPG);
		if (AEICEFFJCMP)
		{
			num += 3;
		}
		if (KCAALKFBMFI != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(KCAALKFBMFI);
		}
		if (BNFAMKLNEBE != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(BNFAMKLNEBE);
		}
		if (DIBDDOCPDFF != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DIBDDOCPDFF);
		}
		num += DNJFJIKLFDI.CalculateSize(HPMBDECFKBG);
		if (ODLBILOMDMJ)
		{
			num += 3;
		}
		if (COBJHKGCLJC != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(COBJHKGCLJC);
		}
		if (LEGJNCLMJMN != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LEGJNCLMJMN);
		}
		num += MLDFLGMJOCJ.CalculateSize(EPNGPFAEKAG);
		num += KIPCJHAKBLO.CalculateSize(OBKBFLBGBFL);
		if (NFMKFPDAPIK == LFMDPNHHEIK.Enemy)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DMDLFEDPPDD);
		}
		if (NFMKFPDAPIK == LFMDPNHHEIK.Player)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NEPGIDBICHN);
		}
		if (NFMKFPDAPIK == LFMDPNHHEIK.Mirage)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BLJCCFNKEKI);
		}
		if (NFMKFPDAPIK == LFMDPNHHEIK.Summoned)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MIPDEAGPMJL);
		}
		if (NFMKFPDAPIK == LFMDPNHHEIK.Support)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NPEBCGMOLHB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				if (AJPBLNCEMNJ == null)
				{
					FLCMLPBODFC = new KODIKFKHDEP();
				}
				NJLELAOLJLP.ReadMessage(FLCMLPBODFC);
				break;
			case 18u:
				MJOHDLJGANJ.AddEntriesFrom(ref NJLELAOLJLP, MHMDCOCEGBC);
				break;
			case 26u:
				PGJOODCMFJK.AddEntriesFrom(ref NJLELAOLJLP, PNFOIKKENOC);
				break;
			case 34u:
				if (MHJOIOLCJBK == null)
				{
					DCLAJKEOCMC = new LOFHGBGKOJO();
				}
				NJLELAOLJLP.ReadMessage(DCLAJKEOCMC);
				break;
			case 40u:
				PEMGFIPJFAB = NJLELAOLJLP.ReadInt32();
				break;
			case 50u:
				AOHPPLAKPBB.AddEntriesFrom(ref NJLELAOLJLP, FFNPGMKFEAF);
				break;
			case 56u:
				PLGJGJFGKAP = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				OHAAPMNAEPF = NJLELAOLJLP.ReadBool();
				break;
			case 72u:
			case 74u:
				KGGGEJDDANI.AddEntriesFrom(ref NJLELAOLJLP, IEDAHICOBCC);
				break;
			case 82u:
				CCMAAJAIOOJ.AddEntriesFrom(ref NJLELAOLJLP, ACFNFAPIBII);
				break;
			case 90u:
				CNCLHLMFIGE.AddEntriesFrom(ref NJLELAOLJLP, IEFBJLJIHGJ);
				break;
			case 98u:
				MDKONPBFCBG.AddEntriesFrom(ref NJLELAOLJLP, OCKGPMJAAFL);
				break;
			case 106u:
				if (ONGGIKBGKIO == null)
				{
					MHEDDFIOEOM = new LCPAEHNOAIH();
				}
				NJLELAOLJLP.ReadMessage(MHEDDFIOEOM);
				break;
			case 112u:
			case 114u:
				CAKCPBMDFOF.AddEntriesFrom(ref NJLELAOLJLP, AEDFDBEDNDD);
				break;
			case 120u:
			case 122u:
				CEKPPEOMIBI.AddEntriesFrom(ref NJLELAOLJLP, IBMJJACGEKH);
				break;
			case 130u:
				KAKHNAILPHK.AddEntriesFrom(ref NJLELAOLJLP, IHNLKPPPJPG);
				break;
			case 136u:
				AEICEFFJCMP = NJLELAOLJLP.ReadBool();
				break;
			case 144u:
				KCAALKFBMFI = NJLELAOLJLP.ReadInt64();
				break;
			case 152u:
				BNFAMKLNEBE = NJLELAOLJLP.ReadInt64();
				break;
			case 160u:
				DIBDDOCPDFF = NJLELAOLJLP.ReadInt32();
				break;
			case 170u:
				DNJFJIKLFDI.AddEntriesFrom(ref NJLELAOLJLP, HPMBDECFKBG);
				break;
			case 176u:
				ODLBILOMDMJ = NJLELAOLJLP.ReadBool();
				break;
			case 184u:
				COBJHKGCLJC = NJLELAOLJLP.ReadInt32();
				break;
			case 192u:
				LEGJNCLMJMN = NJLELAOLJLP.ReadInt32();
				break;
			case 200u:
			case 202u:
				MLDFLGMJOCJ.AddEntriesFrom(ref NJLELAOLJLP, EPNGPFAEKAG);
				break;
			case 208u:
			case 210u:
				KIPCJHAKBLO.AddEntriesFrom(ref NJLELAOLJLP, OBKBFLBGBFL);
				break;
			case 802u:
			{
				CMDBCCHBLFP cMDBCCHBLFP = new CMDBCCHBLFP();
				if (NFMKFPDAPIK == LFMDPNHHEIK.Enemy)
				{
					cMDBCCHBLFP.MergeFrom(DMDLFEDPPDD);
				}
				NJLELAOLJLP.ReadMessage(cMDBCCHBLFP);
				DMDLFEDPPDD = cMDBCCHBLFP;
				break;
			}
			case 810u:
			{
				OFHBGHGAILP oFHBGHGAILP = new OFHBGHGAILP();
				if (NFMKFPDAPIK == LFMDPNHHEIK.Player)
				{
					oFHBGHGAILP.MergeFrom(NEPGIDBICHN);
				}
				NJLELAOLJLP.ReadMessage(oFHBGHGAILP);
				NEPGIDBICHN = oFHBGHGAILP;
				break;
			}
			case 818u:
			{
				CLIPCMHDIHF cLIPCMHDIHF = new CLIPCMHDIHF();
				if (NFMKFPDAPIK == LFMDPNHHEIK.Mirage)
				{
					cLIPCMHDIHF.MergeFrom(BLJCCFNKEKI);
				}
				NJLELAOLJLP.ReadMessage(cLIPCMHDIHF);
				BLJCCFNKEKI = cLIPCMHDIHF;
				break;
			}
			case 826u:
			{
				OOIEGLOIPCN oOIEGLOIPCN = new OOIEGLOIPCN();
				if (NFMKFPDAPIK == LFMDPNHHEIK.Summoned)
				{
					oOIEGLOIPCN.MergeFrom(MIPDEAGPMJL);
				}
				NJLELAOLJLP.ReadMessage(oOIEGLOIPCN);
				MIPDEAGPMJL = oOIEGLOIPCN;
				break;
			}
			case 834u:
			{
				MDBINPBBLCA mDBINPBBLCA = new MDBINPBBLCA();
				if (NFMKFPDAPIK == LFMDPNHHEIK.Support)
				{
					mDBINPBBLCA.MergeFrom(NPEBCGMOLHB);
				}
				NJLELAOLJLP.ReadMessage(mDBINPBBLCA);
				NPEBCGMOLHB = mDBINPBBLCA;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
