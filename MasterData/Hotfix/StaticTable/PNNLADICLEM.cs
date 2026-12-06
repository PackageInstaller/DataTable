using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PNNLADICLEM : FNJFJGIKAEC, IMessage<PNNLADICLEM>, IMessage, IEquatable<PNNLADICLEM>, IDeepCloneable<PNNLADICLEM>
{
	private static readonly MessageParser<PNNLADICLEM> MMNJJHHIGGP = new MessageParser<PNNLADICLEM>(() => new PNNLADICLEM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int DOBONPOHPKE = 3;

	private long OLGEKMIJDJJ;

	public const int LJBIJJGOFLL = 4;

	private long OMAJABJDNOB;

	public const int IOJOMONJDCD = 5;

	private static readonly FieldCodec<uint> NDAMHAOHPGE = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> CLBEPEAOGDP = new RepeatedField<uint>();

	public const int LOJINFEPFFL = 6;

	private uint JGACNLKAAMA;

	public const int GLHONFEJBBL = 7;

	private string NOPFMDLNNMH = "";

	public const int LFKLMKOBMMG = 8;

	private uint JAPDEHDAHED;

	public const int NAMLFPOBGJI = 9;

	private string KAKHODMGIMN = "";

	public const int ICMIHABAJAL = 10;

	private uint CHADMEMBJBC;

	public const int CBNHHFFBNAF = 11;

	private string FOIPNALGODJ = "";

	public const int MABILIIMHJK = 12;

	private uint IMANNAPJEKO;

	public const int JECDHLOPBIB = 13;

	private string FFKJKHAFAJC = "";

	public const int KKPBJGKGPBG = 14;

	private uint DAOEPAPOMBH;

	public const int ONFFKLMFMKK = 15;

	private string OLAOBCHPFEF = "";

	public const int LPLEFNNJIKJ = 16;

	private string CAJNDFDGHLO = "";

	public const int DGBDNODLHHN = 17;

	private string BACCFAGOGJK = "";

	public const int FCFBBILDLAI = 18;

	private string OGMIKLCENOF = "";

	public const int BDOGFHHFMED = 19;

	private string CIOILKBOBDF = "";

	public const int NEFNFDJALIN = 20;

	private string KJPNKEBDNPE = "";

	public const int MBKDANLEPDK = 21;

	private uint GCMIOPOCHGH;

	public const int IDLLMHLIGGB = 22;

	private static readonly FieldCodec<uint> JIMCLCALPGJ = FieldCodec.ForUInt32(178u);

	private readonly RepeatedField<uint> IHNHKKPGNIC = new RepeatedField<uint>();

	public const int HFNEDOLDPOE = 23;

	private uint JCJCNHJNLHA;

	public const int JHHLCJGFGFF = 24;

	private uint IJLIEBBKJNC;

	public const int OANJDNCLLAM = 25;

	private uint PHNGNDPCFFA;

	[DebuggerNonUserCode]
	public static MessageParser<PNNLADICLEM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarWorldquestReflection.Descriptor.MessageTypes.get_Item(0);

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
	public long OLHCEDOOEKK
	{
		get
		{
			return OMAJABJDNOB;
		}
		set
		{
			OMAJABJDNOB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> FMLKKADCBBE => CLBEPEAOGDP;

	[DebuggerNonUserCode]
	public uint IPPEOAOGHOA
	{
		get
		{
			return JGACNLKAAMA;
		}
		set
		{
			JGACNLKAAMA = value;
		}
	}

	[DebuggerNonUserCode]
	public string AGDPHGOIHJB
	{
		get
		{
			return NOPFMDLNNMH;
		}
		set
		{
			NOPFMDLNNMH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint JDCMHCEOLGC
	{
		get
		{
			return JAPDEHDAHED;
		}
		set
		{
			JAPDEHDAHED = value;
		}
	}

	[DebuggerNonUserCode]
	public string HLKMMKKOKMF
	{
		get
		{
			return KAKHODMGIMN;
		}
		set
		{
			KAKHODMGIMN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint CKEBNBHKACD
	{
		get
		{
			return CHADMEMBJBC;
		}
		set
		{
			CHADMEMBJBC = value;
		}
	}

	[DebuggerNonUserCode]
	public string GDAIMHDNFAB
	{
		get
		{
			return FOIPNALGODJ;
		}
		set
		{
			FOIPNALGODJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint GMHBKAOMOMN
	{
		get
		{
			return IMANNAPJEKO;
		}
		set
		{
			IMANNAPJEKO = value;
		}
	}

	[DebuggerNonUserCode]
	public string JLMMHPPIBOA
	{
		get
		{
			return FFKJKHAFAJC;
		}
		set
		{
			FFKJKHAFAJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint FHJIJEDBFFJ
	{
		get
		{
			return DAOEPAPOMBH;
		}
		set
		{
			DAOEPAPOMBH = value;
		}
	}

	[DebuggerNonUserCode]
	public string LAJNMEEFGED
	{
		get
		{
			return OLAOBCHPFEF;
		}
		set
		{
			OLAOBCHPFEF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IKAKKICGGHF
	{
		get
		{
			return CAJNDFDGHLO;
		}
		set
		{
			CAJNDFDGHLO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KMKKPPIPBCC
	{
		get
		{
			return BACCFAGOGJK;
		}
		set
		{
			BACCFAGOGJK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JGKBFCOAPEB
	{
		get
		{
			return OGMIKLCENOF;
		}
		set
		{
			OGMIKLCENOF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AHODMKNEHKI
	{
		get
		{
			return CIOILKBOBDF;
		}
		set
		{
			CIOILKBOBDF = ProtoPreconditions.CheckNotNull(value, "value");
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
	public RepeatedField<uint> FDHPEDPDPII => IHNHKKPGNIC;

	[DebuggerNonUserCode]
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IGEMMEMEMEC
	{
		get
		{
			return IJLIEBBKJNC;
		}
		set
		{
			IJLIEBBKJNC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint APDEAGJFCDI
	{
		get
		{
			return PHNGNDPCFFA;
		}
		set
		{
			PHNGNDPCFFA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public long ACFFDNHHDGH => OLFFCCHBKAN;

	public long GINCOJIAGKC => OLHCEDOOEKK;

	public RepeatedField<uint> DOKDIDPJEKI => FMLKKADCBBE;

	public uint DGGAMPLJNPD => IPPEOAOGHOA;

	public string FDOIOMELPJK => AGDPHGOIHJB;

	public uint BCGIFDMLMHD => JDCMHCEOLGC;

	public string KNAPPOIOCJC => HLKMMKKOKMF;

	public uint PJMBNHJDAJN => CKEBNBHKACD;

	public string BEHIDLJNABC => GDAIMHDNFAB;

	public uint JBPAPOGIEDA => GMHBKAOMOMN;

	public string EKOOGNGGEKK => JLMMHPPIBOA;

	public uint BBPJBHIFJMJ => FHJIJEDBFFJ;

	public string APOIKLLIAOP => LAJNMEEFGED;

	public string HJHIHHGOHDG => IKAKKICGGHF;

	public string DFIPPKOLGFJ => KMKKPPIPBCC;

	public string KEJCDDIFOIN => JGKBFCOAPEB;

	public string FJDKJMEGKMA => AHODMKNEHKI;

	public string GMMOMGEMNBG => IENFAKKIPEM;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<uint> AMCINFDGPOO => FDHPEDPDPII;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint KOIOGLNOFPH => IGEMMEMEMEC;

	public uint GEGHENLENEF => APDEAGJFCDI;

	[DebuggerNonUserCode]
	public PNNLADICLEM()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public PNNLADICLEM Clone()
	{
		return new PNNLADICLEM(this);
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
		if (OLFFCCHBKAN != 0L)
		{
			num ^= OLFFCCHBKAN.GetHashCode();
		}
		if (OLHCEDOOEKK != 0L)
		{
			num ^= OLHCEDOOEKK.GetHashCode();
		}
		num ^= CLBEPEAOGDP.GetHashCode();
		if (IPPEOAOGHOA != 0)
		{
			num ^= IPPEOAOGHOA.GetHashCode();
		}
		if (AGDPHGOIHJB.Length != 0)
		{
			num ^= AGDPHGOIHJB.GetHashCode();
		}
		if (JDCMHCEOLGC != 0)
		{
			num ^= JDCMHCEOLGC.GetHashCode();
		}
		if (HLKMMKKOKMF.Length != 0)
		{
			num ^= HLKMMKKOKMF.GetHashCode();
		}
		if (CKEBNBHKACD != 0)
		{
			num ^= CKEBNBHKACD.GetHashCode();
		}
		if (GDAIMHDNFAB.Length != 0)
		{
			num ^= GDAIMHDNFAB.GetHashCode();
		}
		if (GMHBKAOMOMN != 0)
		{
			num ^= GMHBKAOMOMN.GetHashCode();
		}
		if (JLMMHPPIBOA.Length != 0)
		{
			num ^= JLMMHPPIBOA.GetHashCode();
		}
		if (FHJIJEDBFFJ != 0)
		{
			num ^= FHJIJEDBFFJ.GetHashCode();
		}
		if (LAJNMEEFGED.Length != 0)
		{
			num ^= LAJNMEEFGED.GetHashCode();
		}
		if (IKAKKICGGHF.Length != 0)
		{
			num ^= IKAKKICGGHF.GetHashCode();
		}
		if (KMKKPPIPBCC.Length != 0)
		{
			num ^= KMKKPPIPBCC.GetHashCode();
		}
		if (JGKBFCOAPEB.Length != 0)
		{
			num ^= JGKBFCOAPEB.GetHashCode();
		}
		if (AHODMKNEHKI.Length != 0)
		{
			num ^= AHODMKNEHKI.GetHashCode();
		}
		if (IENFAKKIPEM.Length != 0)
		{
			num ^= IENFAKKIPEM.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= IHNHKKPGNIC.GetHashCode();
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (IGEMMEMEMEC != 0)
		{
			num ^= IGEMMEMEMEC.GetHashCode();
		}
		if (APDEAGJFCDI != 0)
		{
			num ^= APDEAGJFCDI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PNNLADICLEM(PNNLADICLEM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OLGEKMIJDJJ = FAGMGGJEEDO.OLGEKMIJDJJ;
		OMAJABJDNOB = FAGMGGJEEDO.OMAJABJDNOB;
		CLBEPEAOGDP = FAGMGGJEEDO.CLBEPEAOGDP.Clone();
		JGACNLKAAMA = FAGMGGJEEDO.JGACNLKAAMA;
		NOPFMDLNNMH = FAGMGGJEEDO.NOPFMDLNNMH;
		JAPDEHDAHED = FAGMGGJEEDO.JAPDEHDAHED;
		KAKHODMGIMN = FAGMGGJEEDO.KAKHODMGIMN;
		CHADMEMBJBC = FAGMGGJEEDO.CHADMEMBJBC;
		FOIPNALGODJ = FAGMGGJEEDO.FOIPNALGODJ;
		IMANNAPJEKO = FAGMGGJEEDO.IMANNAPJEKO;
		FFKJKHAFAJC = FAGMGGJEEDO.FFKJKHAFAJC;
		DAOEPAPOMBH = FAGMGGJEEDO.DAOEPAPOMBH;
		OLAOBCHPFEF = FAGMGGJEEDO.OLAOBCHPFEF;
		CAJNDFDGHLO = FAGMGGJEEDO.CAJNDFDGHLO;
		BACCFAGOGJK = FAGMGGJEEDO.BACCFAGOGJK;
		OGMIKLCENOF = FAGMGGJEEDO.OGMIKLCENOF;
		CIOILKBOBDF = FAGMGGJEEDO.CIOILKBOBDF;
		KJPNKEBDNPE = FAGMGGJEEDO.KJPNKEBDNPE;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		IHNHKKPGNIC = FAGMGGJEEDO.IHNHKKPGNIC.Clone();
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		IJLIEBBKJNC = FAGMGGJEEDO.IJLIEBBKJNC;
		PHNGNDPCFFA = FAGMGGJEEDO.PHNGNDPCFFA;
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
				OLFFCCHBKAN = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				OLHCEDOOEKK = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
			case 42u:
				CLBEPEAOGDP.AddEntriesFrom(NJLELAOLJLP, NDAMHAOHPGE);
				break;
			case 48u:
				IPPEOAOGHOA = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				AGDPHGOIHJB = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				JDCMHCEOLGC = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				HLKMMKKOKMF = NJLELAOLJLP.ReadString();
				break;
			case 80u:
				CKEBNBHKACD = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				GDAIMHDNFAB = NJLELAOLJLP.ReadString();
				break;
			case 96u:
				GMHBKAOMOMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 106u:
				JLMMHPPIBOA = NJLELAOLJLP.ReadString();
				break;
			case 112u:
				FHJIJEDBFFJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 122u:
				LAJNMEEFGED = NJLELAOLJLP.ReadString();
				break;
			case 130u:
				IKAKKICGGHF = NJLELAOLJLP.ReadString();
				break;
			case 138u:
				KMKKPPIPBCC = NJLELAOLJLP.ReadString();
				break;
			case 146u:
				JGKBFCOAPEB = NJLELAOLJLP.ReadString();
				break;
			case 154u:
				AHODMKNEHKI = NJLELAOLJLP.ReadString();
				break;
			case 162u:
				IENFAKKIPEM = NJLELAOLJLP.ReadString();
				break;
			case 168u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 176u:
			case 178u:
				IHNHKKPGNIC.AddEntriesFrom(NJLELAOLJLP, JIMCLCALPGJ);
				break;
			case 184u:
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 192u:
				IGEMMEMEMEC = NJLELAOLJLP.ReadUInt32();
				break;
			case 200u:
				APDEAGJFCDI = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
		if (OLFFCCHBKAN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(OLFFCCHBKAN);
		}
		if (OLHCEDOOEKK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(OLHCEDOOEKK);
		}
		CLBEPEAOGDP.WriteTo(PIDKCNDGKEF, NDAMHAOHPGE);
		if (IPPEOAOGHOA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IPPEOAOGHOA);
		}
		if (AGDPHGOIHJB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(AGDPHGOIHJB);
		}
		if (JDCMHCEOLGC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JDCMHCEOLGC);
		}
		if (HLKMMKKOKMF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(HLKMMKKOKMF);
		}
		if (CKEBNBHKACD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(CKEBNBHKACD);
		}
		if (GDAIMHDNFAB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(GDAIMHDNFAB);
		}
		if (GMHBKAOMOMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(GMHBKAOMOMN);
		}
		if (JLMMHPPIBOA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(JLMMHPPIBOA);
		}
		if (FHJIJEDBFFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(FHJIJEDBFFJ);
		}
		if (LAJNMEEFGED.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteString(LAJNMEEFGED);
		}
		if (IKAKKICGGHF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteString(IKAKKICGGHF);
		}
		if (KMKKPPIPBCC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteString(KMKKPPIPBCC);
		}
		if (JGKBFCOAPEB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteString(JGKBFCOAPEB);
		}
		if (AHODMKNEHKI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(154, 1);
			PIDKCNDGKEF.WriteString(AHODMKNEHKI);
		}
		if (IENFAKKIPEM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
			PIDKCNDGKEF.WriteString(IENFAKKIPEM);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		IHNHKKPGNIC.WriteTo(PIDKCNDGKEF, JIMCLCALPGJ);
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (IGEMMEMEMEC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteUInt32(IGEMMEMEMEC);
		}
		if (APDEAGJFCDI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(200, 1);
			PIDKCNDGKEF.WriteUInt32(APDEAGJFCDI);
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
		if (OLFFCCHBKAN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLFFCCHBKAN);
		}
		if (OLHCEDOOEKK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLHCEDOOEKK);
		}
		num += CLBEPEAOGDP.CalculateSize(NDAMHAOHPGE);
		if (IPPEOAOGHOA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IPPEOAOGHOA);
		}
		if (AGDPHGOIHJB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AGDPHGOIHJB);
		}
		if (JDCMHCEOLGC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JDCMHCEOLGC);
		}
		if (HLKMMKKOKMF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HLKMMKKOKMF);
		}
		if (CKEBNBHKACD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CKEBNBHKACD);
		}
		if (GDAIMHDNFAB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GDAIMHDNFAB);
		}
		if (GMHBKAOMOMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMHBKAOMOMN);
		}
		if (JLMMHPPIBOA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JLMMHPPIBOA);
		}
		if (FHJIJEDBFFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHJIJEDBFFJ);
		}
		if (LAJNMEEFGED.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LAJNMEEFGED);
		}
		if (IKAKKICGGHF.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(IKAKKICGGHF);
		}
		if (KMKKPPIPBCC.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(KMKKPPIPBCC);
		}
		if (JGKBFCOAPEB.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(JGKBFCOAPEB);
		}
		if (AHODMKNEHKI.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(AHODMKNEHKI);
		}
		if (IENFAKKIPEM.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(IENFAKKIPEM);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		num += IHNHKKPGNIC.CalculateSize(JIMCLCALPGJ);
		if (BJHCINKIEBB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (IGEMMEMEMEC != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IGEMMEMEMEC);
		}
		if (APDEAGJFCDI != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(APDEAGJFCDI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(PNNLADICLEM FAGMGGJEEDO)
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
		if (OLFFCCHBKAN != FAGMGGJEEDO.OLFFCCHBKAN)
		{
			return false;
		}
		if (OLHCEDOOEKK != FAGMGGJEEDO.OLHCEDOOEKK)
		{
			return false;
		}
		if (!CLBEPEAOGDP.Equals(FAGMGGJEEDO.CLBEPEAOGDP))
		{
			return false;
		}
		if (IPPEOAOGHOA != FAGMGGJEEDO.IPPEOAOGHOA)
		{
			return false;
		}
		if (AGDPHGOIHJB != FAGMGGJEEDO.AGDPHGOIHJB)
		{
			return false;
		}
		if (JDCMHCEOLGC != FAGMGGJEEDO.JDCMHCEOLGC)
		{
			return false;
		}
		if (HLKMMKKOKMF != FAGMGGJEEDO.HLKMMKKOKMF)
		{
			return false;
		}
		if (CKEBNBHKACD != FAGMGGJEEDO.CKEBNBHKACD)
		{
			return false;
		}
		if (GDAIMHDNFAB != FAGMGGJEEDO.GDAIMHDNFAB)
		{
			return false;
		}
		if (GMHBKAOMOMN != FAGMGGJEEDO.GMHBKAOMOMN)
		{
			return false;
		}
		if (JLMMHPPIBOA != FAGMGGJEEDO.JLMMHPPIBOA)
		{
			return false;
		}
		if (FHJIJEDBFFJ != FAGMGGJEEDO.FHJIJEDBFFJ)
		{
			return false;
		}
		if (LAJNMEEFGED != FAGMGGJEEDO.LAJNMEEFGED)
		{
			return false;
		}
		if (IKAKKICGGHF != FAGMGGJEEDO.IKAKKICGGHF)
		{
			return false;
		}
		if (KMKKPPIPBCC != FAGMGGJEEDO.KMKKPPIPBCC)
		{
			return false;
		}
		if (JGKBFCOAPEB != FAGMGGJEEDO.JGKBFCOAPEB)
		{
			return false;
		}
		if (AHODMKNEHKI != FAGMGGJEEDO.AHODMKNEHKI)
		{
			return false;
		}
		if (IENFAKKIPEM != FAGMGGJEEDO.IENFAKKIPEM)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!IHNHKKPGNIC.Equals(FAGMGGJEEDO.IHNHKKPGNIC))
		{
			return false;
		}
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (IGEMMEMEMEC != FAGMGGJEEDO.IGEMMEMEMEC)
		{
			return false;
		}
		if (APDEAGJFCDI != FAGMGGJEEDO.APDEAGJFCDI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PNNLADICLEM FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.OLFFCCHBKAN != 0L)
		{
			OLFFCCHBKAN = FAGMGGJEEDO.OLFFCCHBKAN;
		}
		if (FAGMGGJEEDO.OLHCEDOOEKK != 0L)
		{
			OLHCEDOOEKK = FAGMGGJEEDO.OLHCEDOOEKK;
		}
		CLBEPEAOGDP.Add(FAGMGGJEEDO.CLBEPEAOGDP);
		if (FAGMGGJEEDO.IPPEOAOGHOA != 0)
		{
			IPPEOAOGHOA = FAGMGGJEEDO.IPPEOAOGHOA;
		}
		if (FAGMGGJEEDO.AGDPHGOIHJB.Length != 0)
		{
			AGDPHGOIHJB = FAGMGGJEEDO.AGDPHGOIHJB;
		}
		if (FAGMGGJEEDO.JDCMHCEOLGC != 0)
		{
			JDCMHCEOLGC = FAGMGGJEEDO.JDCMHCEOLGC;
		}
		if (FAGMGGJEEDO.HLKMMKKOKMF.Length != 0)
		{
			HLKMMKKOKMF = FAGMGGJEEDO.HLKMMKKOKMF;
		}
		if (FAGMGGJEEDO.CKEBNBHKACD != 0)
		{
			CKEBNBHKACD = FAGMGGJEEDO.CKEBNBHKACD;
		}
		if (FAGMGGJEEDO.GDAIMHDNFAB.Length != 0)
		{
			GDAIMHDNFAB = FAGMGGJEEDO.GDAIMHDNFAB;
		}
		if (FAGMGGJEEDO.GMHBKAOMOMN != 0)
		{
			GMHBKAOMOMN = FAGMGGJEEDO.GMHBKAOMOMN;
		}
		if (FAGMGGJEEDO.JLMMHPPIBOA.Length != 0)
		{
			JLMMHPPIBOA = FAGMGGJEEDO.JLMMHPPIBOA;
		}
		if (FAGMGGJEEDO.FHJIJEDBFFJ != 0)
		{
			FHJIJEDBFFJ = FAGMGGJEEDO.FHJIJEDBFFJ;
		}
		if (FAGMGGJEEDO.LAJNMEEFGED.Length != 0)
		{
			LAJNMEEFGED = FAGMGGJEEDO.LAJNMEEFGED;
		}
		if (FAGMGGJEEDO.IKAKKICGGHF.Length != 0)
		{
			IKAKKICGGHF = FAGMGGJEEDO.IKAKKICGGHF;
		}
		if (FAGMGGJEEDO.KMKKPPIPBCC.Length != 0)
		{
			KMKKPPIPBCC = FAGMGGJEEDO.KMKKPPIPBCC;
		}
		if (FAGMGGJEEDO.JGKBFCOAPEB.Length != 0)
		{
			JGKBFCOAPEB = FAGMGGJEEDO.JGKBFCOAPEB;
		}
		if (FAGMGGJEEDO.AHODMKNEHKI.Length != 0)
		{
			AHODMKNEHKI = FAGMGGJEEDO.AHODMKNEHKI;
		}
		if (FAGMGGJEEDO.IENFAKKIPEM.Length != 0)
		{
			IENFAKKIPEM = FAGMGGJEEDO.IENFAKKIPEM;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		IHNHKKPGNIC.Add(FAGMGGJEEDO.IHNHKKPGNIC);
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.IGEMMEMEMEC != 0)
		{
			IGEMMEMEMEC = FAGMGGJEEDO.IGEMMEMEMEC;
		}
		if (FAGMGGJEEDO.APDEAGJFCDI != 0)
		{
			APDEAGJFCDI = FAGMGGJEEDO.APDEAGJFCDI;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PNNLADICLEM);
	}
}
