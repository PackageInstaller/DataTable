using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AAINJJBBNDM : FNJFJGIKAEC, IMessage<AAINJJBBNDM>, IMessage, IEquatable<AAINJJBBNDM>, IDeepCloneable<AAINJJBBNDM>
{
	private static readonly MessageParser<AAINJJBBNDM> MMNJJHHIGGP = new MessageParser<AAINJJBBNDM>(() => new AAINJJBBNDM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MIOENIJNIGK = 2;

	private string BCHLBDDAAAK = "";

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int EKPCGKEENHI = 4;

	private uint ENJAAFALDIG;

	public const int NLNLEDAPLCD = 5;

	private uint LEJHEOIAFBA;

	public const int MBKDANLEPDK = 6;

	private uint GCMIOPOCHGH;

	public const int KIMGIBOPKNH = 7;

	private uint IAFEAACLHCK;

	public const int AELPPABBHLH = 8;

	private uint LIIFMGHAJHF;

	public const int FLIFBGGFLLF = 9;

	private uint KIHBDDJDDFK;

	public const int NJOJEJPFJPD = 10;

	private uint FAELBIJCKKN;

	public const int MOLIDOOIMFN = 11;

	private uint ECBLOIBHIGK;

	public const int AHONNCLMKDC = 12;

	private JPKBLHJDOAI PCPFMOOIDEM;

	public const int EBPKCGOHPKD = 13;

	private uint ADIGBNCLOPB;

	public const int JFCJNGHFEIH = 14;

	private uint HACMNCHHEEC;

	public const int GGKFBHKANLA = 15;

	private uint ANIGEPFCIAD;

	public const int IIKELDLOOFM = 16;

	private static readonly FieldCodec<uint> NHAOMPPICKB = FieldCodec.ForUInt32(130u);

	private readonly RepeatedField<uint> IHHBEMMENOH = new RepeatedField<uint>();

	public const int MMCDNJLAAGL = 17;

	private string NGJEEAGLOIG = "";

	public const int CPDONDGIBKH = 18;

	private static readonly FieldCodec<uint> CBFJFIOOEMA = FieldCodec.ForUInt32(146u);

	private readonly RepeatedField<uint> ENPLLCPENOF = new RepeatedField<uint>();

	public const int DOEGHHMALIE = 19;

	private static readonly MapField<uint, uint>.Codec LFIIOAOADGO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 154u);

	private readonly MapField<uint, uint> KPFCHJAKOIB = new MapField<uint, uint>();

	public const int KBIAANKKLMJ = 20;

	private static readonly MapField<uint, uint>.Codec OGLMIGPFNMC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 162u);

	private readonly MapField<uint, uint> PJCCJFGDFNM = new MapField<uint, uint>();

	public const int AFOAGINNMCJ = 21;

	private static readonly MapField<uint, uint>.Codec NEFMALBBNBF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 170u);

	private readonly MapField<uint, uint> EJPJOGOBCBC = new MapField<uint, uint>();

	public const int BPEDFFHMHCP = 22;

	private static readonly FieldCodec<uint> GOEFGOLFFFC = FieldCodec.ForUInt32(178u);

	private readonly RepeatedField<uint> HIBHFHCIEID = new RepeatedField<uint>();

	public const int OJONEPDEICC = 23;

	private JPKBLHJDOAI KJIENNDJNNL;

	public const int NEFNFDJALIN = 24;

	private string KJPNKEBDNPE = "";

	public const int GEKMCDOHOIH = 25;

	private string GECMHAOOKJP = "";

	public const int AKGNOPHPPBG = 26;

	private string LPANKBOPCEP = "";

	public const int HLPOBEDCNCH = 27;

	private string EOKAKJIBIJJ = "";

	public const int AEJJFKKJLFO = 28;

	private static readonly MapField<uint, uint>.Codec LKJPJCHKNMP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 226u);

	private readonly MapField<uint, uint> KHPDCIJNPMK = new MapField<uint, uint>();

	public const int PDCKALFOFBB = 29;

	private string BKKMLHOEOIJ = "";

	public const int KJHBGDILBAP = 30;

	private uint ECNGOEAFOEC;

	public const int DHDIJFGOBKN = 31;

	private uint IOFKOIDOOPD;

	public const int HGGGOHCANCF = 32;

	private uint KMJENMFPABO;

	public const int LGANOAGPLMG = 33;

	private static readonly FieldCodec<uint> AJBPMKJMJHP = FieldCodec.ForUInt32(266u);

	private readonly RepeatedField<uint> GJJOKABKOJE = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<AAINJJBBNDM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChapterReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string LOODGNLKIJB
	{
		get
		{
			return BCHLBDDAAAK;
		}
		set
		{
			BCHLBDDAAAK = ProtoPreconditions.CheckNotNull(value, "value");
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
	public uint IBHFENKJCOL
	{
		get
		{
			return ENJAAFALDIG;
		}
		set
		{
			ENJAAFALDIG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PLGKAFHKBCB
	{
		get
		{
			return LEJHEOIAFBA;
		}
		set
		{
			LEJHEOIAFBA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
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
	public uint EKHBJHLEMNL
	{
		get
		{
			return IAFEAACLHCK;
		}
		set
		{
			IAFEAACLHCK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ILMHHMIHCFL
	{
		get
		{
			return LIIFMGHAJHF;
		}
		set
		{
			LIIFMGHAJHF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MIMMCHNFEFH
	{
		get
		{
			return KIHBDDJDDFK;
		}
		set
		{
			KIHBDDJDDFK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GOCHLPJNPIF
	{
		get
		{
			return FAELBIJCKKN;
		}
		set
		{
			FAELBIJCKKN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JHBANJAIPGC
	{
		get
		{
			return ECBLOIBHIGK;
		}
		set
		{
			ECBLOIBHIGK = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OOMPMKEGHFJ
	{
		get
		{
			return PCPFMOOIDEM;
		}
		set
		{
			PCPFMOOIDEM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MJHJPAEOLMP
	{
		get
		{
			return HACMNCHHEEC;
		}
		set
		{
			HACMNCHHEEC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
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
	public RepeatedField<uint> IDHNKHMOEHN => IHHBEMMENOH;

	[DebuggerNonUserCode]
	public string JHEDICMCNEB
	{
		get
		{
			return NGJEEAGLOIG;
		}
		set
		{
			NGJEEAGLOIG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> FMKJGOBEIFK => ENPLLCPENOF;

	[DebuggerNonUserCode]
	public MapField<uint, uint> HCEMJKLCMLF => KPFCHJAKOIB;

	[DebuggerNonUserCode]
	public MapField<uint, uint> AOCHOGFPFPH => PJCCJFGDFNM;

	[DebuggerNonUserCode]
	public MapField<uint, uint> EBBAMMFEDOP => EJPJOGOBCBC;

	[DebuggerNonUserCode]
	public RepeatedField<uint> FKAHOJPNCNE => HIBHFHCIEID;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NOMHJAEGCDP
	{
		get
		{
			return KJIENNDJNNL;
		}
		set
		{
			KJIENNDJNNL = value;
		}
	}

	[DebuggerNonUserCode]
	public string IENFAKKIPEM
	{
		get
		{
			return KJPNKEBDNPE;
		}
		set
		{
			KJPNKEBDNPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MHBCLONAGEE
	{
		get
		{
			return GECMHAOOKJP;
		}
		set
		{
			GECMHAOOKJP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FPODAKJFJNE
	{
		get
		{
			return LPANKBOPCEP;
		}
		set
		{
			LPANKBOPCEP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JEPNCEMPIPJ
	{
		get
		{
			return EOKAKJIBIJJ;
		}
		set
		{
			EOKAKJIBIJJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NIGIHFHGOOG => KHPDCIJNPMK;

	[DebuggerNonUserCode]
	public string AFMEPJCNMBN
	{
		get
		{
			return BKKMLHOEOIJ;
		}
		set
		{
			BKKMLHOEOIJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint JBALMEAODIK
	{
		get
		{
			return ECNGOEAFOEC;
		}
		set
		{
			ECNGOEAFOEC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FJEIALIGHOM
	{
		get
		{
			return IOFKOIDOOPD;
		}
		set
		{
			IOFKOIDOOPD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HJIPGJONPLG
	{
		get
		{
			return KMJENMFPABO;
		}
		set
		{
			KMJENMFPABO = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CLMPCBMMKCJ => GJJOKABKOJE;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string ABIGFFAGJOP => LOODGNLKIJB;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint LLCFCPHDLLG => IBHFENKJCOL;

	public uint OAKHFBNLBDF => PLGKAFHKBCB;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint MGKMNPILIHJ => EKHBJHLEMNL;

	public uint LAFOAACMBMJ => ILMHHMIHCFL;

	public uint FOCMHLKGOKE => MIMMCHNFEFH;

	public uint IEILGMKCPBD => GOCHLPJNPIF;

	public uint LFBPGBOGMCF => JHBANJAIPGC;

	public JPKBLHJDOAI DDBPIHKDGCM => OOMPMKEGHFJ;

	public uint JCBIJCJMMHJ => PFINJNBFBFG;

	public uint PJJHLCENELN => MJHJPAEOLMP;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public RepeatedField<uint> AKJFLNJEBCF => IDHNKHMOEHN;

	public string PGDJCAMPOBP => JHEDICMCNEB;

	public RepeatedField<uint> INJMNEOMHJB => FMKJGOBEIFK;

	public MapField<uint, uint> CBOGILECBOI => HCEMJKLCMLF;

	public MapField<uint, uint> MBILBGKPBFC => AOCHOGFPFPH;

	public MapField<uint, uint> PABOGICINJO => EBBAMMFEDOP;

	public RepeatedField<uint> BBFLKCKKNBP => FKAHOJPNCNE;

	public JPKBLHJDOAI DEIOHALBKDG => NOMHJAEGCDP;

	public string GMMOMGEMNBG => IENFAKKIPEM;

	public string GIMDECGEJFN => MHBCLONAGEE;

	public string DCFFJDDEPBI => FPODAKJFJNE;

	public string PECHCGIGDGI => JEPNCEMPIPJ;

	public MapField<uint, uint> OMDHGEBCLDK => NIGIHFHGOOG;

	public string IOPGMMMFOBC => AFMEPJCNMBN;

	public uint CCPAKCDCOGK => JBALMEAODIK;

	public uint IPHJBJOICJD => FJEIALIGHOM;

	public uint CJFJOPHNDBB => HJIPGJONPLG;

	public RepeatedField<uint> GKNKONNLLKB => CLMPCBMMKCJ;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LOODGNLKIJB.Length != 0)
		{
			num ^= LOODGNLKIJB.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (IBHFENKJCOL != 0)
		{
			num ^= IBHFENKJCOL.GetHashCode();
		}
		if (PLGKAFHKBCB != 0)
		{
			num ^= PLGKAFHKBCB.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (EKHBJHLEMNL != 0)
		{
			num ^= EKHBJHLEMNL.GetHashCode();
		}
		if (ILMHHMIHCFL != 0)
		{
			num ^= ILMHHMIHCFL.GetHashCode();
		}
		if (MIMMCHNFEFH != 0)
		{
			num ^= MIMMCHNFEFH.GetHashCode();
		}
		if (GOCHLPJNPIF != 0)
		{
			num ^= GOCHLPJNPIF.GetHashCode();
		}
		if (JHBANJAIPGC != 0)
		{
			num ^= JHBANJAIPGC.GetHashCode();
		}
		if (PCPFMOOIDEM != null)
		{
			num ^= OOMPMKEGHFJ.GetHashCode();
		}
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (MJHJPAEOLMP != 0)
		{
			num ^= MJHJPAEOLMP.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		num ^= IHHBEMMENOH.GetHashCode();
		if (JHEDICMCNEB.Length != 0)
		{
			num ^= JHEDICMCNEB.GetHashCode();
		}
		num ^= ENPLLCPENOF.GetHashCode();
		num ^= HCEMJKLCMLF.GetHashCode();
		num ^= AOCHOGFPFPH.GetHashCode();
		num ^= EBBAMMFEDOP.GetHashCode();
		num ^= HIBHFHCIEID.GetHashCode();
		if (KJIENNDJNNL != null)
		{
			num ^= NOMHJAEGCDP.GetHashCode();
		}
		if (IENFAKKIPEM.Length != 0)
		{
			num ^= IENFAKKIPEM.GetHashCode();
		}
		if (MHBCLONAGEE.Length != 0)
		{
			num ^= MHBCLONAGEE.GetHashCode();
		}
		if (FPODAKJFJNE.Length != 0)
		{
			num ^= FPODAKJFJNE.GetHashCode();
		}
		if (JEPNCEMPIPJ.Length != 0)
		{
			num ^= JEPNCEMPIPJ.GetHashCode();
		}
		num ^= NIGIHFHGOOG.GetHashCode();
		if (AFMEPJCNMBN.Length != 0)
		{
			num ^= AFMEPJCNMBN.GetHashCode();
		}
		if (JBALMEAODIK != 0)
		{
			num ^= JBALMEAODIK.GetHashCode();
		}
		if (FJEIALIGHOM != 0)
		{
			num ^= FJEIALIGHOM.GetHashCode();
		}
		if (HJIPGJONPLG != 0)
		{
			num ^= HJIPGJONPLG.GetHashCode();
		}
		return num ^ GJJOKABKOJE.GetHashCode();
	}

	[DebuggerNonUserCode]
	public AAINJJBBNDM Clone()
	{
		return new AAINJJBBNDM(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (LOODGNLKIJB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(LOODGNLKIJB);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (IBHFENKJCOL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IBHFENKJCOL);
		}
		if (PLGKAFHKBCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PLGKAFHKBCB);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (EKHBJHLEMNL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(EKHBJHLEMNL);
		}
		if (ILMHHMIHCFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(ILMHHMIHCFL);
		}
		if (MIMMCHNFEFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(MIMMCHNFEFH);
		}
		if (GOCHLPJNPIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(GOCHLPJNPIF);
		}
		if (JHBANJAIPGC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(JHBANJAIPGC);
		}
		if (PCPFMOOIDEM != null)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(OOMPMKEGHFJ);
		}
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		if (MJHJPAEOLMP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(MJHJPAEOLMP);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		IHHBEMMENOH.WriteTo(PIDKCNDGKEF, NHAOMPPICKB);
		if (JHEDICMCNEB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteString(JHEDICMCNEB);
		}
		ENPLLCPENOF.WriteTo(PIDKCNDGKEF, CBFJFIOOEMA);
		KPFCHJAKOIB.WriteTo(PIDKCNDGKEF, LFIIOAOADGO);
		PJCCJFGDFNM.WriteTo(PIDKCNDGKEF, OGLMIGPFNMC);
		EJPJOGOBCBC.WriteTo(PIDKCNDGKEF, NEFMALBBNBF);
		HIBHFHCIEID.WriteTo(PIDKCNDGKEF, GOEFGOLFFFC);
		if (KJIENNDJNNL != null)
		{
			PIDKCNDGKEF.WriteRawTag(186, 1);
			PIDKCNDGKEF.WriteMessage(NOMHJAEGCDP);
		}
		if (IENFAKKIPEM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(194, 1);
			PIDKCNDGKEF.WriteString(IENFAKKIPEM);
		}
		if (MHBCLONAGEE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(202, 1);
			PIDKCNDGKEF.WriteString(MHBCLONAGEE);
		}
		if (FPODAKJFJNE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(210, 1);
			PIDKCNDGKEF.WriteString(FPODAKJFJNE);
		}
		if (JEPNCEMPIPJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(218, 1);
			PIDKCNDGKEF.WriteString(JEPNCEMPIPJ);
		}
		KHPDCIJNPMK.WriteTo(PIDKCNDGKEF, LKJPJCHKNMP);
		if (AFMEPJCNMBN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(234, 1);
			PIDKCNDGKEF.WriteString(AFMEPJCNMBN);
		}
		if (JBALMEAODIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(240, 1);
			PIDKCNDGKEF.WriteUInt32(JBALMEAODIK);
		}
		if (FJEIALIGHOM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(248, 1);
			PIDKCNDGKEF.WriteUInt32(FJEIALIGHOM);
		}
		if (HJIPGJONPLG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 2);
			PIDKCNDGKEF.WriteUInt32(HJIPGJONPLG);
		}
		GJJOKABKOJE.WriteTo(PIDKCNDGKEF, AJBPMKJMJHP);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LOODGNLKIJB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LOODGNLKIJB);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (IBHFENKJCOL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IBHFENKJCOL);
		}
		if (PLGKAFHKBCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLGKAFHKBCB);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (EKHBJHLEMNL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EKHBJHLEMNL);
		}
		if (ILMHHMIHCFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ILMHHMIHCFL);
		}
		if (MIMMCHNFEFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIMMCHNFEFH);
		}
		if (GOCHLPJNPIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GOCHLPJNPIF);
		}
		if (JHBANJAIPGC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JHBANJAIPGC);
		}
		if (PCPFMOOIDEM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OOMPMKEGHFJ);
		}
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		if (MJHJPAEOLMP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJHJPAEOLMP);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		num += IHHBEMMENOH.CalculateSize(NHAOMPPICKB);
		if (JHEDICMCNEB.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(JHEDICMCNEB);
		}
		num += ENPLLCPENOF.CalculateSize(CBFJFIOOEMA);
		num += KPFCHJAKOIB.CalculateSize(LFIIOAOADGO);
		num += PJCCJFGDFNM.CalculateSize(OGLMIGPFNMC);
		num += EJPJOGOBCBC.CalculateSize(NEFMALBBNBF);
		num += HIBHFHCIEID.CalculateSize(GOEFGOLFFFC);
		if (KJIENNDJNNL != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NOMHJAEGCDP);
		}
		if (IENFAKKIPEM.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(IENFAKKIPEM);
		}
		if (MHBCLONAGEE.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(MHBCLONAGEE);
		}
		if (FPODAKJFJNE.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(FPODAKJFJNE);
		}
		if (JEPNCEMPIPJ.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(JEPNCEMPIPJ);
		}
		num += KHPDCIJNPMK.CalculateSize(LKJPJCHKNMP);
		if (AFMEPJCNMBN.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(AFMEPJCNMBN);
		}
		if (JBALMEAODIK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JBALMEAODIK);
		}
		if (FJEIALIGHOM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FJEIALIGHOM);
		}
		if (HJIPGJONPLG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HJIPGJONPLG);
		}
		return num + GJJOKABKOJE.CalculateSize(AJBPMKJMJHP);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AAINJJBBNDM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.LOODGNLKIJB.Length != 0)
		{
			LOODGNLKIJB = FAGMGGJEEDO.LOODGNLKIJB;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.IBHFENKJCOL != 0)
		{
			IBHFENKJCOL = FAGMGGJEEDO.IBHFENKJCOL;
		}
		if (FAGMGGJEEDO.PLGKAFHKBCB != 0)
		{
			PLGKAFHKBCB = FAGMGGJEEDO.PLGKAFHKBCB;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.EKHBJHLEMNL != 0)
		{
			EKHBJHLEMNL = FAGMGGJEEDO.EKHBJHLEMNL;
		}
		if (FAGMGGJEEDO.ILMHHMIHCFL != 0)
		{
			ILMHHMIHCFL = FAGMGGJEEDO.ILMHHMIHCFL;
		}
		if (FAGMGGJEEDO.MIMMCHNFEFH != 0)
		{
			MIMMCHNFEFH = FAGMGGJEEDO.MIMMCHNFEFH;
		}
		if (FAGMGGJEEDO.GOCHLPJNPIF != 0)
		{
			GOCHLPJNPIF = FAGMGGJEEDO.GOCHLPJNPIF;
		}
		if (FAGMGGJEEDO.JHBANJAIPGC != 0)
		{
			JHBANJAIPGC = FAGMGGJEEDO.JHBANJAIPGC;
		}
		if (FAGMGGJEEDO.PCPFMOOIDEM != null)
		{
			if (PCPFMOOIDEM == null)
			{
				PCPFMOOIDEM = new JPKBLHJDOAI();
			}
			OOMPMKEGHFJ.MergeFrom(FAGMGGJEEDO.OOMPMKEGHFJ);
		}
		if (FAGMGGJEEDO.PFINJNBFBFG != 0)
		{
			PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
		}
		if (FAGMGGJEEDO.MJHJPAEOLMP != 0)
		{
			MJHJPAEOLMP = FAGMGGJEEDO.MJHJPAEOLMP;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		IHHBEMMENOH.Add(FAGMGGJEEDO.IHHBEMMENOH);
		if (FAGMGGJEEDO.JHEDICMCNEB.Length != 0)
		{
			JHEDICMCNEB = FAGMGGJEEDO.JHEDICMCNEB;
		}
		ENPLLCPENOF.Add(FAGMGGJEEDO.ENPLLCPENOF);
		KPFCHJAKOIB.Add(FAGMGGJEEDO.KPFCHJAKOIB);
		PJCCJFGDFNM.Add(FAGMGGJEEDO.PJCCJFGDFNM);
		EJPJOGOBCBC.Add(FAGMGGJEEDO.EJPJOGOBCBC);
		HIBHFHCIEID.Add(FAGMGGJEEDO.HIBHFHCIEID);
		if (FAGMGGJEEDO.KJIENNDJNNL != null)
		{
			if (KJIENNDJNNL == null)
			{
				KJIENNDJNNL = new JPKBLHJDOAI();
			}
			NOMHJAEGCDP.MergeFrom(FAGMGGJEEDO.NOMHJAEGCDP);
		}
		if (FAGMGGJEEDO.IENFAKKIPEM.Length != 0)
		{
			IENFAKKIPEM = FAGMGGJEEDO.IENFAKKIPEM;
		}
		if (FAGMGGJEEDO.MHBCLONAGEE.Length != 0)
		{
			MHBCLONAGEE = FAGMGGJEEDO.MHBCLONAGEE;
		}
		if (FAGMGGJEEDO.FPODAKJFJNE.Length != 0)
		{
			FPODAKJFJNE = FAGMGGJEEDO.FPODAKJFJNE;
		}
		if (FAGMGGJEEDO.JEPNCEMPIPJ.Length != 0)
		{
			JEPNCEMPIPJ = FAGMGGJEEDO.JEPNCEMPIPJ;
		}
		KHPDCIJNPMK.Add(FAGMGGJEEDO.KHPDCIJNPMK);
		if (FAGMGGJEEDO.AFMEPJCNMBN.Length != 0)
		{
			AFMEPJCNMBN = FAGMGGJEEDO.AFMEPJCNMBN;
		}
		if (FAGMGGJEEDO.JBALMEAODIK != 0)
		{
			JBALMEAODIK = FAGMGGJEEDO.JBALMEAODIK;
		}
		if (FAGMGGJEEDO.FJEIALIGHOM != 0)
		{
			FJEIALIGHOM = FAGMGGJEEDO.FJEIALIGHOM;
		}
		if (FAGMGGJEEDO.HJIPGJONPLG != 0)
		{
			HJIPGJONPLG = FAGMGGJEEDO.HJIPGJONPLG;
		}
		GJJOKABKOJE.Add(FAGMGGJEEDO.GJJOKABKOJE);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AAINJJBBNDM);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public AAINJJBBNDM(AAINJJBBNDM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BCHLBDDAAAK = FAGMGGJEEDO.BCHLBDDAAAK;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		ENJAAFALDIG = FAGMGGJEEDO.ENJAAFALDIG;
		LEJHEOIAFBA = FAGMGGJEEDO.LEJHEOIAFBA;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		IAFEAACLHCK = FAGMGGJEEDO.IAFEAACLHCK;
		LIIFMGHAJHF = FAGMGGJEEDO.LIIFMGHAJHF;
		KIHBDDJDDFK = FAGMGGJEEDO.KIHBDDJDDFK;
		FAELBIJCKKN = FAGMGGJEEDO.FAELBIJCKKN;
		ECBLOIBHIGK = FAGMGGJEEDO.ECBLOIBHIGK;
		OOMPMKEGHFJ = ((FAGMGGJEEDO.PCPFMOOIDEM != null) ? FAGMGGJEEDO.OOMPMKEGHFJ.Clone() : null);
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		HACMNCHHEEC = FAGMGGJEEDO.HACMNCHHEEC;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH.Clone();
		NGJEEAGLOIG = FAGMGGJEEDO.NGJEEAGLOIG;
		ENPLLCPENOF = FAGMGGJEEDO.ENPLLCPENOF.Clone();
		KPFCHJAKOIB = FAGMGGJEEDO.KPFCHJAKOIB.Clone();
		PJCCJFGDFNM = FAGMGGJEEDO.PJCCJFGDFNM.Clone();
		EJPJOGOBCBC = FAGMGGJEEDO.EJPJOGOBCBC.Clone();
		HIBHFHCIEID = FAGMGGJEEDO.HIBHFHCIEID.Clone();
		NOMHJAEGCDP = ((FAGMGGJEEDO.KJIENNDJNNL != null) ? FAGMGGJEEDO.NOMHJAEGCDP.Clone() : null);
		KJPNKEBDNPE = FAGMGGJEEDO.KJPNKEBDNPE;
		GECMHAOOKJP = FAGMGGJEEDO.GECMHAOOKJP;
		LPANKBOPCEP = FAGMGGJEEDO.LPANKBOPCEP;
		EOKAKJIBIJJ = FAGMGGJEEDO.EOKAKJIBIJJ;
		KHPDCIJNPMK = FAGMGGJEEDO.KHPDCIJNPMK.Clone();
		BKKMLHOEOIJ = FAGMGGJEEDO.BKKMLHOEOIJ;
		ECNGOEAFOEC = FAGMGGJEEDO.ECNGOEAFOEC;
		IOFKOIDOOPD = FAGMGGJEEDO.IOFKOIDOOPD;
		KMJENMFPABO = FAGMGGJEEDO.KMJENMFPABO;
		GJJOKABKOJE = FAGMGGJEEDO.GJJOKABKOJE.Clone();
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
				LOODGNLKIJB = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 32u:
				IBHFENKJCOL = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				PLGKAFHKBCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				EKHBJHLEMNL = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				ILMHHMIHCFL = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				MIMMCHNFEFH = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				GOCHLPJNPIF = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				JHBANJAIPGC = NJLELAOLJLP.ReadUInt32();
				break;
			case 98u:
				if (PCPFMOOIDEM == null)
				{
					PCPFMOOIDEM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PCPFMOOIDEM);
				break;
			case 104u:
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				MJHJPAEOLMP = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
			case 130u:
				IHHBEMMENOH.AddEntriesFrom(NJLELAOLJLP, NHAOMPPICKB);
				break;
			case 138u:
				JHEDICMCNEB = NJLELAOLJLP.ReadString();
				break;
			case 144u:
			case 146u:
				ENPLLCPENOF.AddEntriesFrom(NJLELAOLJLP, CBFJFIOOEMA);
				break;
			case 154u:
				KPFCHJAKOIB.AddEntriesFrom(NJLELAOLJLP, LFIIOAOADGO);
				break;
			case 162u:
				PJCCJFGDFNM.AddEntriesFrom(NJLELAOLJLP, OGLMIGPFNMC);
				break;
			case 170u:
				EJPJOGOBCBC.AddEntriesFrom(NJLELAOLJLP, NEFMALBBNBF);
				break;
			case 176u:
			case 178u:
				HIBHFHCIEID.AddEntriesFrom(NJLELAOLJLP, GOEFGOLFFFC);
				break;
			case 186u:
				if (KJIENNDJNNL == null)
				{
					KJIENNDJNNL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KJIENNDJNNL);
				break;
			case 194u:
				IENFAKKIPEM = NJLELAOLJLP.ReadString();
				break;
			case 202u:
				MHBCLONAGEE = NJLELAOLJLP.ReadString();
				break;
			case 210u:
				FPODAKJFJNE = NJLELAOLJLP.ReadString();
				break;
			case 218u:
				JEPNCEMPIPJ = NJLELAOLJLP.ReadString();
				break;
			case 226u:
				KHPDCIJNPMK.AddEntriesFrom(NJLELAOLJLP, LKJPJCHKNMP);
				break;
			case 234u:
				AFMEPJCNMBN = NJLELAOLJLP.ReadString();
				break;
			case 240u:
				JBALMEAODIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 248u:
				FJEIALIGHOM = NJLELAOLJLP.ReadUInt32();
				break;
			case 256u:
				HJIPGJONPLG = NJLELAOLJLP.ReadUInt32();
				break;
			case 264u:
			case 266u:
				GJJOKABKOJE.AddEntriesFrom(NJLELAOLJLP, AJBPMKJMJHP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(AAINJJBBNDM FAGMGGJEEDO)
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
		if (LOODGNLKIJB != FAGMGGJEEDO.LOODGNLKIJB)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (IBHFENKJCOL != FAGMGGJEEDO.IBHFENKJCOL)
		{
			return false;
		}
		if (PLGKAFHKBCB != FAGMGGJEEDO.PLGKAFHKBCB)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (EKHBJHLEMNL != FAGMGGJEEDO.EKHBJHLEMNL)
		{
			return false;
		}
		if (ILMHHMIHCFL != FAGMGGJEEDO.ILMHHMIHCFL)
		{
			return false;
		}
		if (MIMMCHNFEFH != FAGMGGJEEDO.MIMMCHNFEFH)
		{
			return false;
		}
		if (GOCHLPJNPIF != FAGMGGJEEDO.GOCHLPJNPIF)
		{
			return false;
		}
		if (JHBANJAIPGC != FAGMGGJEEDO.JHBANJAIPGC)
		{
			return false;
		}
		if (!object.Equals(OOMPMKEGHFJ, FAGMGGJEEDO.OOMPMKEGHFJ))
		{
			return false;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (MJHJPAEOLMP != FAGMGGJEEDO.MJHJPAEOLMP)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (!IHHBEMMENOH.Equals(FAGMGGJEEDO.IHHBEMMENOH))
		{
			return false;
		}
		if (JHEDICMCNEB != FAGMGGJEEDO.JHEDICMCNEB)
		{
			return false;
		}
		if (!ENPLLCPENOF.Equals(FAGMGGJEEDO.ENPLLCPENOF))
		{
			return false;
		}
		if (!HCEMJKLCMLF.Equals(FAGMGGJEEDO.HCEMJKLCMLF))
		{
			return false;
		}
		if (!AOCHOGFPFPH.Equals(FAGMGGJEEDO.AOCHOGFPFPH))
		{
			return false;
		}
		if (!EBBAMMFEDOP.Equals(FAGMGGJEEDO.EBBAMMFEDOP))
		{
			return false;
		}
		if (!HIBHFHCIEID.Equals(FAGMGGJEEDO.HIBHFHCIEID))
		{
			return false;
		}
		if (!object.Equals(NOMHJAEGCDP, FAGMGGJEEDO.NOMHJAEGCDP))
		{
			return false;
		}
		if (IENFAKKIPEM != FAGMGGJEEDO.IENFAKKIPEM)
		{
			return false;
		}
		if (MHBCLONAGEE != FAGMGGJEEDO.MHBCLONAGEE)
		{
			return false;
		}
		if (FPODAKJFJNE != FAGMGGJEEDO.FPODAKJFJNE)
		{
			return false;
		}
		if (JEPNCEMPIPJ != FAGMGGJEEDO.JEPNCEMPIPJ)
		{
			return false;
		}
		if (!NIGIHFHGOOG.Equals(FAGMGGJEEDO.NIGIHFHGOOG))
		{
			return false;
		}
		if (AFMEPJCNMBN != FAGMGGJEEDO.AFMEPJCNMBN)
		{
			return false;
		}
		if (JBALMEAODIK != FAGMGGJEEDO.JBALMEAODIK)
		{
			return false;
		}
		if (FJEIALIGHOM != FAGMGGJEEDO.FJEIALIGHOM)
		{
			return false;
		}
		if (HJIPGJONPLG != FAGMGGJEEDO.HJIPGJONPLG)
		{
			return false;
		}
		if (!GJJOKABKOJE.Equals(FAGMGGJEEDO.GJJOKABKOJE))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public AAINJJBBNDM()
	{
	}
}
