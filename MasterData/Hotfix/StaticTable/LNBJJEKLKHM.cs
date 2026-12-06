using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LNBJJEKLKHM : FNJFJGIKAEC, IMessage<LNBJJEKLKHM>, IMessage, IEquatable<LNBJJEKLKHM>, IDeepCloneable<LNBJJEKLKHM>
{
	private static readonly MessageParser<LNBJJEKLKHM> MMNJJHHIGGP = new MessageParser<LNBJJEKLKHM>(() => new LNBJJEKLKHM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int IGIIALPCKFP = 3;

	private uint NCIBKMPHCCF;

	public const int GGOECJMOCLC = 4;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int IJLMKOPLJEG = 5;

	private uint FLKOADDAECH;

	public const int IGIJBPBOMPO = 6;

	private bool MNAGGCJDALA;

	public const int BCGDNBBFDLB = 7;

	private bool FFBPNLCPKME;

	public const int EMNNPPMCGNA = 8;

	private bool KNNMCIMCNFE;

	public const int ALFGILPGMCH = 9;

	private bool PCHNFGACMEM;

	public const int IFHPAMOHLEK = 10;

	private string COLLJMEPDBM = "";

	public const int HHPMAEIALNH = 11;

	private string AGHNCANGJOH = "";

	public const int KLFMELOOHKA = 12;

	private static readonly FieldCodec<uint> GKHAJAIHNMA = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> KNNHIHCMPNA = new RepeatedField<uint>();

	public const int IIKELDLOOFM = 13;

	private uint IHHBEMMENOH;

	public const int JPKHNJDDFIF = 14;

	private uint AKHGFEKJFDE;

	public const int MKCBLPAPDKH = 15;

	private static readonly MapField<uint, uint>.Codec GOMMLEBOGAB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 122u);

	private readonly MapField<uint, uint> IBKPNBOMGFP = new MapField<uint, uint>();

	public const int ILGNCEKLDCI = 16;

	private uint JNLKMFNAODC;

	public const int KKMBFJPJALD = 17;

	private static readonly FieldCodec<uint> JJCCJGJCFGF = FieldCodec.ForUInt32(138u);

	private readonly RepeatedField<uint> PMNEJFPPNEK = new RepeatedField<uint>();

	public const int AJLFPEBEGAI = 18;

	private string PIHJEMADIIA = "";

	public const int EPBPKJAFNKE = 19;

	private string AHEKLDMGANL = "";

	public const int OIPMDIICELN = 20;

	private string BHIGMPIGJCF = "";

	[DebuggerNonUserCode]
	public static MessageParser<LNBJJEKLKHM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DormFormationReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HAKPFKNONAH
	{
		get
		{
			return NCIBKMPHCCF;
		}
		set
		{
			NCIBKMPHCCF = value;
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
	public uint MJIMGKGBCKN
	{
		get
		{
			return FLKOADDAECH;
		}
		set
		{
			FLKOADDAECH = value;
		}
	}

	[DebuggerNonUserCode]
	public bool ADDFODHGEGP
	{
		get
		{
			return MNAGGCJDALA;
		}
		set
		{
			MNAGGCJDALA = value;
		}
	}

	[DebuggerNonUserCode]
	public bool LALELEFBEAC
	{
		get
		{
			return FFBPNLCPKME;
		}
		set
		{
			FFBPNLCPKME = value;
		}
	}

	[DebuggerNonUserCode]
	public bool JPOCOLJJIHD
	{
		get
		{
			return KNNMCIMCNFE;
		}
		set
		{
			KNNMCIMCNFE = value;
		}
	}

	[DebuggerNonUserCode]
	public bool JLEGMNODMLB
	{
		get
		{
			return PCHNFGACMEM;
		}
		set
		{
			PCHNFGACMEM = value;
		}
	}

	[DebuggerNonUserCode]
	public string JJPJFHEJFGH
	{
		get
		{
			return COLLJMEPDBM;
		}
		set
		{
			COLLJMEPDBM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OBKCKGJBOEN
	{
		get
		{
			return AGHNCANGJOH;
		}
		set
		{
			AGHNCANGJOH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> GHBNDDGOCID => KNNHIHCMPNA;

	[DebuggerNonUserCode]
	public uint IDHNKHMOEHN
	{
		get
		{
			return IHHBEMMENOH;
		}
		set
		{
			IHHBEMMENOH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EOODMNGPLBG
	{
		get
		{
			return AKHGFEKJFDE;
		}
		set
		{
			AKHGFEKJFDE = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> DENJMOOEJNL => IBKPNBOMGFP;

	[DebuggerNonUserCode]
	public uint LCGJGHODNLB
	{
		get
		{
			return JNLKMFNAODC;
		}
		set
		{
			JNLKMFNAODC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CCBNFIFIEBC => PMNEJFPPNEK;

	[DebuggerNonUserCode]
	public string GBFEEHMLEKJ
	{
		get
		{
			return PIHJEMADIIA;
		}
		set
		{
			PIHJEMADIIA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ENGEFBLFFNE
	{
		get
		{
			return AHEKLDMGANL;
		}
		set
		{
			AHEKLDMGANL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GFODOAIHGKO
	{
		get
		{
			return BHIGMPIGJCF;
		}
		set
		{
			BHIGMPIGJCF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint PGIOCCOBJJG => HAKPFKNONAH;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint DFLIAOLCMKP => MJIMGKGBCKN;

	public bool GHGCCFOPMOP => ADDFODHGEGP;

	public bool KKPKEIPIJCC => LALELEFBEAC;

	public bool KKGCFGNFJLN => JPOCOLJJIHD;

	public bool FOANJMGGJEJ => JLEGMNODMLB;

	public string LPGLJLFKGKP => JJPJFHEJFGH;

	public string LBCPPBDNACI => OBKCKGJBOEN;

	public RepeatedField<uint> LJEMAIMNAII => GHBNDDGOCID;

	public uint AKJFLNJEBCF => IDHNKHMOEHN;

	public uint GCGALJKGBCI => EOODMNGPLBG;

	public MapField<uint, uint> GOHLAPNFOGC => DENJMOOEJNL;

	public uint NFNNCOGKONI => LCGJGHODNLB;

	public RepeatedField<uint> KDDKGNIMBPP => CCBNFIFIEBC;

	public string EPCKPLOPGOM => GBFEEHMLEKJ;

	public string GPFGNHLPBMN => ENGEFBLFFNE;

	public string OODJDKBOKJD => GFODOAIHGKO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (HAKPFKNONAH != 0)
		{
			num ^= HAKPFKNONAH.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (MJIMGKGBCKN != 0)
		{
			num ^= MJIMGKGBCKN.GetHashCode();
		}
		if (ADDFODHGEGP)
		{
			num ^= ADDFODHGEGP.GetHashCode();
		}
		if (LALELEFBEAC)
		{
			num ^= LALELEFBEAC.GetHashCode();
		}
		if (JPOCOLJJIHD)
		{
			num ^= JPOCOLJJIHD.GetHashCode();
		}
		if (JLEGMNODMLB)
		{
			num ^= JLEGMNODMLB.GetHashCode();
		}
		if (JJPJFHEJFGH.Length != 0)
		{
			num ^= JJPJFHEJFGH.GetHashCode();
		}
		if (OBKCKGJBOEN.Length != 0)
		{
			num ^= OBKCKGJBOEN.GetHashCode();
		}
		num ^= KNNHIHCMPNA.GetHashCode();
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		if (EOODMNGPLBG != 0)
		{
			num ^= EOODMNGPLBG.GetHashCode();
		}
		num ^= DENJMOOEJNL.GetHashCode();
		if (LCGJGHODNLB != 0)
		{
			num ^= LCGJGHODNLB.GetHashCode();
		}
		num ^= PMNEJFPPNEK.GetHashCode();
		if (GBFEEHMLEKJ.Length != 0)
		{
			num ^= GBFEEHMLEKJ.GetHashCode();
		}
		if (ENGEFBLFFNE.Length != 0)
		{
			num ^= ENGEFBLFFNE.GetHashCode();
		}
		if (GFODOAIHGKO.Length != 0)
		{
			num ^= GFODOAIHGKO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (HAKPFKNONAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HAKPFKNONAH);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (MJIMGKGBCKN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJIMGKGBCKN);
		}
		if (ADDFODHGEGP)
		{
			num += 2;
		}
		if (LALELEFBEAC)
		{
			num += 2;
		}
		if (JPOCOLJJIHD)
		{
			num += 2;
		}
		if (JLEGMNODMLB)
		{
			num += 2;
		}
		if (JJPJFHEJFGH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JJPJFHEJFGH);
		}
		if (OBKCKGJBOEN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OBKCKGJBOEN);
		}
		num += KNNHIHCMPNA.CalculateSize(GKHAJAIHNMA);
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDHNKHMOEHN);
		}
		if (EOODMNGPLBG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EOODMNGPLBG);
		}
		num += IBKPNBOMGFP.CalculateSize(GOMMLEBOGAB);
		if (LCGJGHODNLB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LCGJGHODNLB);
		}
		num += PMNEJFPPNEK.CalculateSize(JJCCJGJCFGF);
		if (GBFEEHMLEKJ.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(GBFEEHMLEKJ);
		}
		if (ENGEFBLFFNE.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ENGEFBLFFNE);
		}
		if (GFODOAIHGKO.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(GFODOAIHGKO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LNBJJEKLKHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.HAKPFKNONAH != 0)
		{
			HAKPFKNONAH = FAGMGGJEEDO.HAKPFKNONAH;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.MJIMGKGBCKN != 0)
		{
			MJIMGKGBCKN = FAGMGGJEEDO.MJIMGKGBCKN;
		}
		if (FAGMGGJEEDO.ADDFODHGEGP)
		{
			ADDFODHGEGP = FAGMGGJEEDO.ADDFODHGEGP;
		}
		if (FAGMGGJEEDO.LALELEFBEAC)
		{
			LALELEFBEAC = FAGMGGJEEDO.LALELEFBEAC;
		}
		if (FAGMGGJEEDO.JPOCOLJJIHD)
		{
			JPOCOLJJIHD = FAGMGGJEEDO.JPOCOLJJIHD;
		}
		if (FAGMGGJEEDO.JLEGMNODMLB)
		{
			JLEGMNODMLB = FAGMGGJEEDO.JLEGMNODMLB;
		}
		if (FAGMGGJEEDO.JJPJFHEJFGH.Length != 0)
		{
			JJPJFHEJFGH = FAGMGGJEEDO.JJPJFHEJFGH;
		}
		if (FAGMGGJEEDO.OBKCKGJBOEN.Length != 0)
		{
			OBKCKGJBOEN = FAGMGGJEEDO.OBKCKGJBOEN;
		}
		KNNHIHCMPNA.Add(FAGMGGJEEDO.KNNHIHCMPNA);
		if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
		if (FAGMGGJEEDO.EOODMNGPLBG != 0)
		{
			EOODMNGPLBG = FAGMGGJEEDO.EOODMNGPLBG;
		}
		IBKPNBOMGFP.Add(FAGMGGJEEDO.IBKPNBOMGFP);
		if (FAGMGGJEEDO.LCGJGHODNLB != 0)
		{
			LCGJGHODNLB = FAGMGGJEEDO.LCGJGHODNLB;
		}
		PMNEJFPPNEK.Add(FAGMGGJEEDO.PMNEJFPPNEK);
		if (FAGMGGJEEDO.GBFEEHMLEKJ.Length != 0)
		{
			GBFEEHMLEKJ = FAGMGGJEEDO.GBFEEHMLEKJ;
		}
		if (FAGMGGJEEDO.ENGEFBLFFNE.Length != 0)
		{
			ENGEFBLFFNE = FAGMGGJEEDO.ENGEFBLFFNE;
		}
		if (FAGMGGJEEDO.GFODOAIHGKO.Length != 0)
		{
			GFODOAIHGKO = FAGMGGJEEDO.GFODOAIHGKO;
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
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (HAKPFKNONAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HAKPFKNONAH);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (MJIMGKGBCKN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MJIMGKGBCKN);
		}
		if (ADDFODHGEGP)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(ADDFODHGEGP);
		}
		if (LALELEFBEAC)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(LALELEFBEAC);
		}
		if (JPOCOLJJIHD)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(JPOCOLJJIHD);
		}
		if (JLEGMNODMLB)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(JLEGMNODMLB);
		}
		if (JJPJFHEJFGH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(JJPJFHEJFGH);
		}
		if (OBKCKGJBOEN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(OBKCKGJBOEN);
		}
		KNNHIHCMPNA.WriteTo(PIDKCNDGKEF, GKHAJAIHNMA);
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(IDHNKHMOEHN);
		}
		if (EOODMNGPLBG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(EOODMNGPLBG);
		}
		IBKPNBOMGFP.WriteTo(PIDKCNDGKEF, GOMMLEBOGAB);
		if (LCGJGHODNLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(LCGJGHODNLB);
		}
		PMNEJFPPNEK.WriteTo(PIDKCNDGKEF, JJCCJGJCFGF);
		if (GBFEEHMLEKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteString(GBFEEHMLEKJ);
		}
		if (ENGEFBLFFNE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(154, 1);
			PIDKCNDGKEF.WriteString(ENGEFBLFFNE);
		}
		if (GFODOAIHGKO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
			PIDKCNDGKEF.WriteString(GFODOAIHGKO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LNBJJEKLKHM);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public LNBJJEKLKHM Clone()
	{
		return new LNBJJEKLKHM(this);
	}

	[DebuggerNonUserCode]
	public LNBJJEKLKHM(LNBJJEKLKHM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		NCIBKMPHCCF = FAGMGGJEEDO.NCIBKMPHCCF;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		FLKOADDAECH = FAGMGGJEEDO.FLKOADDAECH;
		MNAGGCJDALA = FAGMGGJEEDO.MNAGGCJDALA;
		FFBPNLCPKME = FAGMGGJEEDO.FFBPNLCPKME;
		KNNMCIMCNFE = FAGMGGJEEDO.KNNMCIMCNFE;
		PCHNFGACMEM = FAGMGGJEEDO.PCHNFGACMEM;
		COLLJMEPDBM = FAGMGGJEEDO.COLLJMEPDBM;
		AGHNCANGJOH = FAGMGGJEEDO.AGHNCANGJOH;
		KNNHIHCMPNA = FAGMGGJEEDO.KNNHIHCMPNA.Clone();
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		AKHGFEKJFDE = FAGMGGJEEDO.AKHGFEKJFDE;
		IBKPNBOMGFP = FAGMGGJEEDO.IBKPNBOMGFP.Clone();
		JNLKMFNAODC = FAGMGGJEEDO.JNLKMFNAODC;
		PMNEJFPPNEK = FAGMGGJEEDO.PMNEJFPPNEK.Clone();
		PIHJEMADIIA = FAGMGGJEEDO.PIHJEMADIIA;
		AHEKLDMGANL = FAGMGGJEEDO.AHEKLDMGANL;
		BHIGMPIGJCF = FAGMGGJEEDO.BHIGMPIGJCF;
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HAKPFKNONAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 40u:
				MJIMGKGBCKN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				ADDFODHGEGP = NJLELAOLJLP.ReadBool();
				break;
			case 56u:
				LALELEFBEAC = NJLELAOLJLP.ReadBool();
				break;
			case 64u:
				JPOCOLJJIHD = NJLELAOLJLP.ReadBool();
				break;
			case 72u:
				JLEGMNODMLB = NJLELAOLJLP.ReadBool();
				break;
			case 82u:
				JJPJFHEJFGH = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				OBKCKGJBOEN = NJLELAOLJLP.ReadString();
				break;
			case 96u:
			case 98u:
				KNNHIHCMPNA.AddEntriesFrom(NJLELAOLJLP, GKHAJAIHNMA);
				break;
			case 104u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				EOODMNGPLBG = NJLELAOLJLP.ReadUInt32();
				break;
			case 122u:
				IBKPNBOMGFP.AddEntriesFrom(NJLELAOLJLP, GOMMLEBOGAB);
				break;
			case 128u:
				LCGJGHODNLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
			case 138u:
				PMNEJFPPNEK.AddEntriesFrom(NJLELAOLJLP, JJCCJGJCFGF);
				break;
			case 146u:
				GBFEEHMLEKJ = NJLELAOLJLP.ReadString();
				break;
			case 154u:
				ENGEFBLFFNE = NJLELAOLJLP.ReadString();
				break;
			case 162u:
				GFODOAIHGKO = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LNBJJEKLKHM FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (HAKPFKNONAH != FAGMGGJEEDO.HAKPFKNONAH)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (MJIMGKGBCKN != FAGMGGJEEDO.MJIMGKGBCKN)
		{
			return false;
		}
		if (ADDFODHGEGP != FAGMGGJEEDO.ADDFODHGEGP)
		{
			return false;
		}
		if (LALELEFBEAC != FAGMGGJEEDO.LALELEFBEAC)
		{
			return false;
		}
		if (JPOCOLJJIHD != FAGMGGJEEDO.JPOCOLJJIHD)
		{
			return false;
		}
		if (JLEGMNODMLB != FAGMGGJEEDO.JLEGMNODMLB)
		{
			return false;
		}
		if (JJPJFHEJFGH != FAGMGGJEEDO.JJPJFHEJFGH)
		{
			return false;
		}
		if (OBKCKGJBOEN != FAGMGGJEEDO.OBKCKGJBOEN)
		{
			return false;
		}
		if (!KNNHIHCMPNA.Equals(FAGMGGJEEDO.KNNHIHCMPNA))
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (EOODMNGPLBG != FAGMGGJEEDO.EOODMNGPLBG)
		{
			return false;
		}
		if (!DENJMOOEJNL.Equals(FAGMGGJEEDO.DENJMOOEJNL))
		{
			return false;
		}
		if (LCGJGHODNLB != FAGMGGJEEDO.LCGJGHODNLB)
		{
			return false;
		}
		if (!PMNEJFPPNEK.Equals(FAGMGGJEEDO.PMNEJFPPNEK))
		{
			return false;
		}
		if (GBFEEHMLEKJ != FAGMGGJEEDO.GBFEEHMLEKJ)
		{
			return false;
		}
		if (ENGEFBLFFNE != FAGMGGJEEDO.ENGEFBLFFNE)
		{
			return false;
		}
		if (GFODOAIHGKO != FAGMGGJEEDO.GFODOAIHGKO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LNBJJEKLKHM()
	{
	}
}
