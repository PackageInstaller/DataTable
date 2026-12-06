using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OIJFLKHENML : FNJFJGIKAEC, IMessage<OIJFLKHENML>, IMessage, IEquatable<OIJFLKHENML>, IDeepCloneable<OIJFLKHENML>, OCKHJIPBLAO
{
	private static readonly MessageParser<OIJFLKHENML> MMNJJHHIGGP = new MessageParser<OIJFLKHENML>(() => new OIJFLKHENML());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int FFKBOLNJFON = 3;

	private bool OHAENNEEOLC;

	public const int PMCFAKPFBLO = 4;

	private JPKBLHJDOAI KAHJPDECKEL;

	public const int DCNILFMJKJN = 5;

	private string LBMHDAOMMEB = "";

	public const int MBKDANLEPDK = 6;

	private int GCMIOPOCHGH;

	public const int MGOBGABJPAH = 7;

	private uint ECDFHGINCPC;

	public const int HBGOFNHFGNK = 8;

	private string IJLNFFBALJC = "";

	public const int LAJALFJENKH = 9;

	private int PIHDDFKBLJN;

	public const int KHJLDEGMBPK = 10;

	private uint NONADLJIBJH;

	public const int HDCDJGKHGGL = 11;

	private string KDAIFDBEDHO = "";

	public const int LMOEFFKKDOO = 12;

	private string JEOFKAJEPFM = "";

	public const int EANENHDECFO = 13;

	private uint CKPDLLNMFJJ;

	public const int LHGPHGCBADB = 14;

	private uint JOOJFPNGENP;

	public const int DMFFENMEJFH = 15;

	private int JDJDIMCELOD;

	public const int IPMDEMNPDLP = 16;

	private uint AADMAEEFNCD;

	public const int KPKNHBOFNKJ = 17;

	private static readonly FieldCodec<int> MDGGMFNOPBC = FieldCodec.ForInt32(138u);

	private readonly RepeatedField<int> ICBMAKDANBF = new RepeatedField<int>();

	public const int HECJMMANJOC = 18;

	private string BECIIMABMDK = "";

	public const int HKDOMPLDFIC = 19;

	private long JPLOHDEPKAA;

	public const int BDEDCELHFID = 20;

	private string CMDGFFPBJKP = "";

	public const int BKHIEJNCENH = 21;

	private string BPMPMBDFPCO = "";

	public const int JGJLJDFNPGM = 22;

	private uint GDGIIKNEGGB;

	public const int IIEKGHOMOFE = 23;

	private static readonly MapField<uint, uint>.Codec DIENCKAJLCB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 186u);

	private readonly MapField<uint, uint> EEFKEAMLIMO = new MapField<uint, uint>();

	public const int EKIKEFIKCAJ = 24;

	private uint GAFCECJMPLB;

	public const int PLGODPPHKIH = 25;

	private static readonly FieldCodec<string> FPICEBNFBBD = FieldCodec.ForString(202u);

	private readonly RepeatedField<string> EGEBFBIFDLJ = new RepeatedField<string>();

	public const int GIFPPLHPLCJ = 26;

	private static readonly MapField<uint, uint>.Codec JLCOLKHAMHP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 210u);

	private readonly MapField<uint, uint> PHENGACECHF = new MapField<uint, uint>();

	public const int IDNIMGMMLML = 27;

	private static readonly FieldCodec<uint> LBPMBEJFOKO = FieldCodec.ForUInt32(218u);

	private readonly RepeatedField<uint> EKKCBLAEGKM = new RepeatedField<uint>();

	public const int NJCMKLNBAMG = 28;

	private string FOIMNJLEJHF = "";

	public const int HLHEHFAJGOG = 29;

	private bool PCNOOPLCHHK;

	public const int BEHEHIIKEOF = 30;

	private bool CCNHAMPHNBF;

	[DebuggerNonUserCode]
	public static MessageParser<OIJFLKHENML> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ItemReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool CCILKFBNPFE
	{
		get
		{
			return OHAENNEEOLC;
		}
		set
		{
			OHAENNEEOLC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BDMPMGPJDOH
	{
		get
		{
			return KAHJPDECKEL;
		}
		set
		{
			KAHJPDECKEL = value;
		}
	}

	[DebuggerNonUserCode]
	public string CBKAMNBKFLA
	{
		get
		{
			return LBMHDAOMMEB;
		}
		set
		{
			LBMHDAOMMEB = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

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
	public uint IEHIOEDNFAH
	{
		get
		{
			return NONADLJIBJH;
		}
		set
		{
			NONADLJIBJH = value;
		}
	}

	[DebuggerNonUserCode]
	public string OBJFKPKGGAB
	{
		get
		{
			return KDAIFDBEDHO;
		}
		set
		{
			KDAIFDBEDHO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JEBLGNEJBOK
	{
		get
		{
			return JEOFKAJEPFM;
		}
		set
		{
			JEOFKAJEPFM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint FMFODJFEMHP
	{
		get
		{
			return CKPDLLNMFJJ;
		}
		set
		{
			CKPDLLNMFJJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LHDBHFGNLEJ
	{
		get
		{
			return JOOJFPNGENP;
		}
		set
		{
			JOOJFPNGENP = value;
		}
	}

	[DebuggerNonUserCode]
	public int CJGBAJODGEC
	{
		get
		{
			return JDJDIMCELOD;
		}
		set
		{
			JDJDIMCELOD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IHJENHLIOPJ
	{
		get
		{
			return AADMAEEFNCD;
		}
		set
		{
			AADMAEEFNCD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> JJJJFNFNCAI => ICBMAKDANBF;

	[DebuggerNonUserCode]
	public string DPPENLJMBCA
	{
		get
		{
			return BECIIMABMDK;
		}
		set
		{
			BECIIMABMDK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public long BIGINJNKIPA
	{
		get
		{
			return JPLOHDEPKAA;
		}
		set
		{
			JPLOHDEPKAA = value;
		}
	}

	[DebuggerNonUserCode]
	public string MHEOFPKFHEI
	{
		get
		{
			return CMDGFFPBJKP;
		}
		set
		{
			CMDGFFPBJKP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CODHMHNIDOL
	{
		get
		{
			return BPMPMBDFPCO;
		}
		set
		{
			BPMPMBDFPCO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint GACGPJBCCED
	{
		get
		{
			return GDGIIKNEGGB;
		}
		set
		{
			GDGIIKNEGGB = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> DMOMLFBJJHO => EEFKEAMLIMO;

	[DebuggerNonUserCode]
	public uint NHOIFJNFBBJ
	{
		get
		{
			return GAFCECJMPLB;
		}
		set
		{
			GAFCECJMPLB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> ECJJLKNIFHK => EGEBFBIFDLJ;

	[DebuggerNonUserCode]
	public MapField<uint, uint> FDENMFLKEEK => PHENGACECHF;

	[DebuggerNonUserCode]
	public RepeatedField<uint> MPKBOCMHDFK => EKKCBLAEGKM;

	[DebuggerNonUserCode]
	public string FDKEAEGJICC
	{
		get
		{
			return FOIMNJLEJHF;
		}
		set
		{
			FOIMNJLEJHF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool HMJEEJDNLAI
	{
		get
		{
			return PCNOOPLCHHK;
		}
		set
		{
			PCNOOPLCHHK = value;
		}
	}

	[DebuggerNonUserCode]
	public bool EOBPKNJPFEM
	{
		get
		{
			return CCNHAMPHNBF;
		}
		set
		{
			CCNHAMPHNBF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public bool NLBCEFGOJFL => CCILKFBNPFE;

	public JPKBLHJDOAI HPIFBBHAPHL => BDMPMGPJDOH;

	public string JNKJGPLPKNN => CBKAMNBKFLA;

	public int PAPJDGEPNMB => NLCEOGLCJCH;

	public uint GOLBJICPKEE => LDGIGHCJCIM;

	public string HJANMMINPGN => GPCAEFFCAME;

	public int LLHOLOLDGHL => IILPPJKCLIO;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public string LOJFGIKBHAF => OBJFKPKGGAB;

	public string OANPEGLCBNJ => JEBLGNEJBOK;

	public uint CGAJBPEBJML => FMFODJFEMHP;

	public uint PEHPKKFOKGN => LHDBHFGNLEJ;

	public int AGDCCJNJECG => CJGBAJODGEC;

	public uint AOIFMAHIKKK => IHJENHLIOPJ;

	public RepeatedField<int> FJOHFBDLKDH => JJJJFNFNCAI;

	public string GEBMKHDCGCH => DPPENLJMBCA;

	public long MIBCGNGAJNJ => BIGINJNKIPA;

	public string BOBFHGFNCKJ => MHEOFPKFHEI;

	public string HMMBCKMODMO => CODHMHNIDOL;

	public uint FFMKEKKIEJE => GACGPJBCCED;

	public MapField<uint, uint> OAEOELPJMJF => DMOMLFBJJHO;

	public uint CIFGCLAPDHI => NHOIFJNFBBJ;

	public RepeatedField<string> AIBAJAILNNK => ECJJLKNIFHK;

	public MapField<uint, uint> NALNEPHBGGI => FDENMFLKEEK;

	public RepeatedField<uint> AEGDNCGFHCD => MPKBOCMHDFK;

	public string FPCPNNEOFJP => FDKEAEGJICC;

	public bool FLJAJAOAMPJ => HMJEEJDNLAI;

	public bool KOPKOLPNIKG => EOBPKNJPFEM;

	public bool BGGEFGGENIO => !string.IsNullOrEmpty(LOJFGIKBHAF);

	[DebuggerNonUserCode]
	public bool Equals(OIJFLKHENML FAGMGGJEEDO)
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
		if (CCILKFBNPFE != FAGMGGJEEDO.CCILKFBNPFE)
		{
			return false;
		}
		if (!object.Equals(BDMPMGPJDOH, FAGMGGJEEDO.BDMPMGPJDOH))
		{
			return false;
		}
		if (CBKAMNBKFLA != FAGMGGJEEDO.CBKAMNBKFLA)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (OBJFKPKGGAB != FAGMGGJEEDO.OBJFKPKGGAB)
		{
			return false;
		}
		if (JEBLGNEJBOK != FAGMGGJEEDO.JEBLGNEJBOK)
		{
			return false;
		}
		if (FMFODJFEMHP != FAGMGGJEEDO.FMFODJFEMHP)
		{
			return false;
		}
		if (LHDBHFGNLEJ != FAGMGGJEEDO.LHDBHFGNLEJ)
		{
			return false;
		}
		if (CJGBAJODGEC != FAGMGGJEEDO.CJGBAJODGEC)
		{
			return false;
		}
		if (IHJENHLIOPJ != FAGMGGJEEDO.IHJENHLIOPJ)
		{
			return false;
		}
		if (!ICBMAKDANBF.Equals(FAGMGGJEEDO.ICBMAKDANBF))
		{
			return false;
		}
		if (DPPENLJMBCA != FAGMGGJEEDO.DPPENLJMBCA)
		{
			return false;
		}
		if (BIGINJNKIPA != FAGMGGJEEDO.BIGINJNKIPA)
		{
			return false;
		}
		if (MHEOFPKFHEI != FAGMGGJEEDO.MHEOFPKFHEI)
		{
			return false;
		}
		if (CODHMHNIDOL != FAGMGGJEEDO.CODHMHNIDOL)
		{
			return false;
		}
		if (GACGPJBCCED != FAGMGGJEEDO.GACGPJBCCED)
		{
			return false;
		}
		if (!DMOMLFBJJHO.Equals(FAGMGGJEEDO.DMOMLFBJJHO))
		{
			return false;
		}
		if (NHOIFJNFBBJ != FAGMGGJEEDO.NHOIFJNFBBJ)
		{
			return false;
		}
		if (!EGEBFBIFDLJ.Equals(FAGMGGJEEDO.EGEBFBIFDLJ))
		{
			return false;
		}
		if (!FDENMFLKEEK.Equals(FAGMGGJEEDO.FDENMFLKEEK))
		{
			return false;
		}
		if (!EKKCBLAEGKM.Equals(FAGMGGJEEDO.EKKCBLAEGKM))
		{
			return false;
		}
		if (FDKEAEGJICC != FAGMGGJEEDO.FDKEAEGJICC)
		{
			return false;
		}
		if (HMJEEJDNLAI != FAGMGGJEEDO.HMJEEJDNLAI)
		{
			return false;
		}
		if (EOBPKNJPFEM != FAGMGGJEEDO.EOBPKNJPFEM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public OIJFLKHENML(OIJFLKHENML FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OHAENNEEOLC = FAGMGGJEEDO.OHAENNEEOLC;
		BDMPMGPJDOH = ((FAGMGGJEEDO.KAHJPDECKEL != null) ? FAGMGGJEEDO.BDMPMGPJDOH.Clone() : null);
		LBMHDAOMMEB = FAGMGGJEEDO.LBMHDAOMMEB;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		KDAIFDBEDHO = FAGMGGJEEDO.KDAIFDBEDHO;
		JEOFKAJEPFM = FAGMGGJEEDO.JEOFKAJEPFM;
		CKPDLLNMFJJ = FAGMGGJEEDO.CKPDLLNMFJJ;
		JOOJFPNGENP = FAGMGGJEEDO.JOOJFPNGENP;
		JDJDIMCELOD = FAGMGGJEEDO.JDJDIMCELOD;
		AADMAEEFNCD = FAGMGGJEEDO.AADMAEEFNCD;
		ICBMAKDANBF = FAGMGGJEEDO.ICBMAKDANBF.Clone();
		BECIIMABMDK = FAGMGGJEEDO.BECIIMABMDK;
		JPLOHDEPKAA = FAGMGGJEEDO.JPLOHDEPKAA;
		CMDGFFPBJKP = FAGMGGJEEDO.CMDGFFPBJKP;
		BPMPMBDFPCO = FAGMGGJEEDO.BPMPMBDFPCO;
		GDGIIKNEGGB = FAGMGGJEEDO.GDGIIKNEGGB;
		EEFKEAMLIMO = FAGMGGJEEDO.EEFKEAMLIMO.Clone();
		GAFCECJMPLB = FAGMGGJEEDO.GAFCECJMPLB;
		EGEBFBIFDLJ = FAGMGGJEEDO.EGEBFBIFDLJ.Clone();
		PHENGACECHF = FAGMGGJEEDO.PHENGACECHF.Clone();
		EKKCBLAEGKM = FAGMGGJEEDO.EKKCBLAEGKM.Clone();
		FOIMNJLEJHF = FAGMGGJEEDO.FOIMNJLEJHF;
		PCNOOPLCHHK = FAGMGGJEEDO.PCNOOPLCHHK;
		CCNHAMPHNBF = FAGMGGJEEDO.CCNHAMPHNBF;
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
				CCILKFBNPFE = NJLELAOLJLP.ReadBool();
				break;
			case 34u:
				if (KAHJPDECKEL == null)
				{
					KAHJPDECKEL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KAHJPDECKEL);
				break;
			case 42u:
				CBKAMNBKFLA = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				IILPPJKCLIO = NJLELAOLJLP.ReadInt32();
				break;
			case 80u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				OBJFKPKGGAB = NJLELAOLJLP.ReadString();
				break;
			case 98u:
				JEBLGNEJBOK = NJLELAOLJLP.ReadString();
				break;
			case 104u:
				FMFODJFEMHP = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				LHDBHFGNLEJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				CJGBAJODGEC = NJLELAOLJLP.ReadInt32();
				break;
			case 128u:
				IHJENHLIOPJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
			case 138u:
				ICBMAKDANBF.AddEntriesFrom(NJLELAOLJLP, MDGGMFNOPBC);
				break;
			case 146u:
				DPPENLJMBCA = NJLELAOLJLP.ReadString();
				break;
			case 152u:
				BIGINJNKIPA = NJLELAOLJLP.ReadInt64();
				break;
			case 162u:
				MHEOFPKFHEI = NJLELAOLJLP.ReadString();
				break;
			case 170u:
				CODHMHNIDOL = NJLELAOLJLP.ReadString();
				break;
			case 176u:
				GACGPJBCCED = NJLELAOLJLP.ReadUInt32();
				break;
			case 186u:
				EEFKEAMLIMO.AddEntriesFrom(NJLELAOLJLP, DIENCKAJLCB);
				break;
			case 192u:
				NHOIFJNFBBJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 202u:
				EGEBFBIFDLJ.AddEntriesFrom(NJLELAOLJLP, FPICEBNFBBD);
				break;
			case 210u:
				PHENGACECHF.AddEntriesFrom(NJLELAOLJLP, JLCOLKHAMHP);
				break;
			case 216u:
			case 218u:
				EKKCBLAEGKM.AddEntriesFrom(NJLELAOLJLP, LBPMBEJFOKO);
				break;
			case 226u:
				FDKEAEGJICC = NJLELAOLJLP.ReadString();
				break;
			case 232u:
				HMJEEJDNLAI = NJLELAOLJLP.ReadBool();
				break;
			case 240u:
				EOBPKNJPFEM = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OIJFLKHENML);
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
		if (CCILKFBNPFE)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(CCILKFBNPFE);
		}
		if (KAHJPDECKEL != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(BDMPMGPJDOH);
		}
		if (CBKAMNBKFLA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(CBKAMNBKFLA);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(NLCEOGLCJCH);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt32(IILPPJKCLIO);
		}
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		if (OBJFKPKGGAB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(OBJFKPKGGAB);
		}
		if (JEBLGNEJBOK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(JEBLGNEJBOK);
		}
		if (FMFODJFEMHP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(FMFODJFEMHP);
		}
		if (LHDBHFGNLEJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(LHDBHFGNLEJ);
		}
		if (CJGBAJODGEC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteInt32(CJGBAJODGEC);
		}
		if (IHJENHLIOPJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(IHJENHLIOPJ);
		}
		ICBMAKDANBF.WriteTo(PIDKCNDGKEF, MDGGMFNOPBC);
		if (DPPENLJMBCA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteString(DPPENLJMBCA);
		}
		if (BIGINJNKIPA != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteInt64(BIGINJNKIPA);
		}
		if (MHEOFPKFHEI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
			PIDKCNDGKEF.WriteString(MHEOFPKFHEI);
		}
		if (CODHMHNIDOL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteString(CODHMHNIDOL);
		}
		if (GACGPJBCCED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteUInt32(GACGPJBCCED);
		}
		EEFKEAMLIMO.WriteTo(PIDKCNDGKEF, DIENCKAJLCB);
		if (NHOIFJNFBBJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteUInt32(NHOIFJNFBBJ);
		}
		EGEBFBIFDLJ.WriteTo(PIDKCNDGKEF, FPICEBNFBBD);
		PHENGACECHF.WriteTo(PIDKCNDGKEF, JLCOLKHAMHP);
		EKKCBLAEGKM.WriteTo(PIDKCNDGKEF, LBPMBEJFOKO);
		if (FDKEAEGJICC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(226, 1);
			PIDKCNDGKEF.WriteString(FDKEAEGJICC);
		}
		if (HMJEEJDNLAI)
		{
			PIDKCNDGKEF.WriteRawTag(232, 1);
			PIDKCNDGKEF.WriteBool(HMJEEJDNLAI);
		}
		if (EOBPKNJPFEM)
		{
			PIDKCNDGKEF.WriteRawTag(240, 1);
			PIDKCNDGKEF.WriteBool(EOBPKNJPFEM);
		}
	}

	[DebuggerNonUserCode]
	public OIJFLKHENML()
	{
	}

	[DebuggerNonUserCode]
	public OIJFLKHENML Clone()
	{
		return new OIJFLKHENML(this);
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
		if (CCILKFBNPFE)
		{
			num += 2;
		}
		if (KAHJPDECKEL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BDMPMGPJDOH);
		}
		if (CBKAMNBKFLA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CBKAMNBKFLA);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NLCEOGLCJCH);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IILPPJKCLIO);
		}
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		if (OBJFKPKGGAB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OBJFKPKGGAB);
		}
		if (JEBLGNEJBOK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JEBLGNEJBOK);
		}
		if (FMFODJFEMHP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMFODJFEMHP);
		}
		if (LHDBHFGNLEJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHDBHFGNLEJ);
		}
		if (CJGBAJODGEC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CJGBAJODGEC);
		}
		if (IHJENHLIOPJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IHJENHLIOPJ);
		}
		num += ICBMAKDANBF.CalculateSize(MDGGMFNOPBC);
		if (DPPENLJMBCA.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DPPENLJMBCA);
		}
		if (BIGINJNKIPA != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(BIGINJNKIPA);
		}
		if (MHEOFPKFHEI.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(MHEOFPKFHEI);
		}
		if (CODHMHNIDOL.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(CODHMHNIDOL);
		}
		if (GACGPJBCCED != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GACGPJBCCED);
		}
		num += EEFKEAMLIMO.CalculateSize(DIENCKAJLCB);
		if (NHOIFJNFBBJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NHOIFJNFBBJ);
		}
		num += EGEBFBIFDLJ.CalculateSize(FPICEBNFBBD);
		num += PHENGACECHF.CalculateSize(JLCOLKHAMHP);
		num += EKKCBLAEGKM.CalculateSize(LBPMBEJFOKO);
		if (FDKEAEGJICC.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(FDKEAEGJICC);
		}
		if (HMJEEJDNLAI)
		{
			num += 3;
		}
		if (EOBPKNJPFEM)
		{
			num += 3;
		}
		return num;
	}

	public void Init()
	{
		FJOHFBDLKDH.Clear();
		if (GEBMKHDCGCH.Contains(";"))
		{
			string text = GEBMKHDCGCH;
			text = text.Substring(0, text.Length - 1);
			FJOHFBDLKDH.Add(CICBDNJLIBA.KPHHGDBFBEB(text));
		}
		else if (GEBMKHDCGCH.Contains(":"))
		{
			string cPFMCLAGOKB = GEBMKHDCGCH;
			FJOHFBDLKDH.Add(CICBDNJLIBA.KPHHGDBFBEB(cPFMCLAGOKB, ':'));
		}
		else
		{
			FJOHFBDLKDH.Add(CICBDNJLIBA.KPHHGDBFBEB(GEBMKHDCGCH));
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OIJFLKHENML FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.CCILKFBNPFE)
		{
			CCILKFBNPFE = FAGMGGJEEDO.CCILKFBNPFE;
		}
		if (FAGMGGJEEDO.KAHJPDECKEL != null)
		{
			if (KAHJPDECKEL == null)
			{
				KAHJPDECKEL = new JPKBLHJDOAI();
			}
			BDMPMGPJDOH.MergeFrom(FAGMGGJEEDO.BDMPMGPJDOH);
		}
		if (FAGMGGJEEDO.CBKAMNBKFLA.Length != 0)
		{
			CBKAMNBKFLA = FAGMGGJEEDO.CBKAMNBKFLA;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
		{
			LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
		{
			IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
		}
		if (FAGMGGJEEDO.OBJFKPKGGAB.Length != 0)
		{
			OBJFKPKGGAB = FAGMGGJEEDO.OBJFKPKGGAB;
		}
		if (FAGMGGJEEDO.JEBLGNEJBOK.Length != 0)
		{
			JEBLGNEJBOK = FAGMGGJEEDO.JEBLGNEJBOK;
		}
		if (FAGMGGJEEDO.FMFODJFEMHP != 0)
		{
			FMFODJFEMHP = FAGMGGJEEDO.FMFODJFEMHP;
		}
		if (FAGMGGJEEDO.LHDBHFGNLEJ != 0)
		{
			LHDBHFGNLEJ = FAGMGGJEEDO.LHDBHFGNLEJ;
		}
		if (FAGMGGJEEDO.CJGBAJODGEC != 0)
		{
			CJGBAJODGEC = FAGMGGJEEDO.CJGBAJODGEC;
		}
		if (FAGMGGJEEDO.IHJENHLIOPJ != 0)
		{
			IHJENHLIOPJ = FAGMGGJEEDO.IHJENHLIOPJ;
		}
		ICBMAKDANBF.Add(FAGMGGJEEDO.ICBMAKDANBF);
		if (FAGMGGJEEDO.DPPENLJMBCA.Length != 0)
		{
			DPPENLJMBCA = FAGMGGJEEDO.DPPENLJMBCA;
		}
		if (FAGMGGJEEDO.BIGINJNKIPA != 0L)
		{
			BIGINJNKIPA = FAGMGGJEEDO.BIGINJNKIPA;
		}
		if (FAGMGGJEEDO.MHEOFPKFHEI.Length != 0)
		{
			MHEOFPKFHEI = FAGMGGJEEDO.MHEOFPKFHEI;
		}
		if (FAGMGGJEEDO.CODHMHNIDOL.Length != 0)
		{
			CODHMHNIDOL = FAGMGGJEEDO.CODHMHNIDOL;
		}
		if (FAGMGGJEEDO.GACGPJBCCED != 0)
		{
			GACGPJBCCED = FAGMGGJEEDO.GACGPJBCCED;
		}
		EEFKEAMLIMO.Add(FAGMGGJEEDO.EEFKEAMLIMO);
		if (FAGMGGJEEDO.NHOIFJNFBBJ != 0)
		{
			NHOIFJNFBBJ = FAGMGGJEEDO.NHOIFJNFBBJ;
		}
		EGEBFBIFDLJ.Add(FAGMGGJEEDO.EGEBFBIFDLJ);
		PHENGACECHF.Add(FAGMGGJEEDO.PHENGACECHF);
		EKKCBLAEGKM.Add(FAGMGGJEEDO.EKKCBLAEGKM);
		if (FAGMGGJEEDO.FDKEAEGJICC.Length != 0)
		{
			FDKEAEGJICC = FAGMGGJEEDO.FDKEAEGJICC;
		}
		if (FAGMGGJEEDO.HMJEEJDNLAI)
		{
			HMJEEJDNLAI = FAGMGGJEEDO.HMJEEJDNLAI;
		}
		if (FAGMGGJEEDO.EOBPKNJPFEM)
		{
			EOBPKNJPFEM = FAGMGGJEEDO.EOBPKNJPFEM;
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
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (CCILKFBNPFE)
		{
			num ^= CCILKFBNPFE.GetHashCode();
		}
		if (KAHJPDECKEL != null)
		{
			num ^= BDMPMGPJDOH.GetHashCode();
		}
		if (CBKAMNBKFLA.Length != 0)
		{
			num ^= CBKAMNBKFLA.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		if (OBJFKPKGGAB.Length != 0)
		{
			num ^= OBJFKPKGGAB.GetHashCode();
		}
		if (JEBLGNEJBOK.Length != 0)
		{
			num ^= JEBLGNEJBOK.GetHashCode();
		}
		if (FMFODJFEMHP != 0)
		{
			num ^= FMFODJFEMHP.GetHashCode();
		}
		if (LHDBHFGNLEJ != 0)
		{
			num ^= LHDBHFGNLEJ.GetHashCode();
		}
		if (CJGBAJODGEC != 0)
		{
			num ^= CJGBAJODGEC.GetHashCode();
		}
		if (IHJENHLIOPJ != 0)
		{
			num ^= IHJENHLIOPJ.GetHashCode();
		}
		num ^= ICBMAKDANBF.GetHashCode();
		if (DPPENLJMBCA.Length != 0)
		{
			num ^= DPPENLJMBCA.GetHashCode();
		}
		if (BIGINJNKIPA != 0L)
		{
			num ^= BIGINJNKIPA.GetHashCode();
		}
		if (MHEOFPKFHEI.Length != 0)
		{
			num ^= MHEOFPKFHEI.GetHashCode();
		}
		if (CODHMHNIDOL.Length != 0)
		{
			num ^= CODHMHNIDOL.GetHashCode();
		}
		if (GACGPJBCCED != 0)
		{
			num ^= GACGPJBCCED.GetHashCode();
		}
		num ^= DMOMLFBJJHO.GetHashCode();
		if (NHOIFJNFBBJ != 0)
		{
			num ^= NHOIFJNFBBJ.GetHashCode();
		}
		num ^= EGEBFBIFDLJ.GetHashCode();
		num ^= FDENMFLKEEK.GetHashCode();
		num ^= EKKCBLAEGKM.GetHashCode();
		if (FDKEAEGJICC.Length != 0)
		{
			num ^= FDKEAEGJICC.GetHashCode();
		}
		if (HMJEEJDNLAI)
		{
			num ^= HMJEEJDNLAI.GetHashCode();
		}
		if (EOBPKNJPFEM)
		{
			num ^= EOBPKNJPFEM.GetHashCode();
		}
		return num;
	}
}
