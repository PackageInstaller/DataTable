using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PFBGCEMMBHO : FNJFJGIKAEC, IMessage<PFBGCEMMBHO>, IMessage, IEquatable<PFBGCEMMBHO>, IDeepCloneable<PFBGCEMMBHO>
{
	private static readonly MessageParser<PFBGCEMMBHO> MMNJJHHIGGP = new MessageParser<PFBGCEMMBHO>(() => new PFBGCEMMBHO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int HFOEIADPFPG = 4;

	private string DBNFABEGFGN = "";

	public const int NJDEIOOJMFH = 5;

	private string PNPIOCLPHAB = "";

	public const int IIKELDLOOFM = 6;

	private uint IHHBEMMENOH;

	public const int KPKNHBOFNKJ = 7;

	private uint ICBMAKDANBF;

	public const int ENKEAJJFBOI = 8;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int CCBOBJKIHAN = 9;

	private bool HMELEGPDAPJ;

	public const int KIKFNFNMGKB = 10;

	private string JMFOEKLGFCI = "";

	public const int BJCKCOFBAMA = 11;

	private uint GDDLNKIHDMF;

	public const int LPDMKABEHLJ = 12;

	private uint PPEKMLDDNND;

	public const int LAJALFJENKH = 13;

	private uint PIHDDFKBLJN;

	public const int DLGLBMACAME = 14;

	private uint IFAKBLDOLDK;

	public const int ILGNCEKLDCI = 15;

	private uint JNLKMFNAODC;

	[DebuggerNonUserCode]
	public static MessageParser<PFBGCEMMBHO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CommandBackgroundReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string OAHHPBPBHIC
	{
		get
		{
			return DBNFABEGFGN;
		}
		set
		{
			DBNFABEGFGN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BHCLGMLKKGF
	{
		get
		{
			return PNPIOCLPHAB;
		}
		set
		{
			PNPIOCLPHAB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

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
	public uint JJJJFNFNCAI
	{
		get
		{
			return ICBMAKDANBF;
		}
		set
		{
			ICBMAKDANBF = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = value;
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
	public string DFIBHFFIEDF
	{
		get
		{
			return JMFOEKLGFCI;
		}
		set
		{
			JMFOEKLGFCI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint PPJGGGLALGK
	{
		get
		{
			return GDDLNKIHDMF;
		}
		set
		{
			GDDLNKIHDMF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IILPPJKCLIO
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
	public uint FADINEAEJPI
	{
		get
		{
			return IFAKBLDOLDK;
		}
		set
		{
			IFAKBLDOLDK = value;
		}
	}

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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string KOEOHACHIOF => OAHHPBPBHIC;

	public string OFCGONAHHGK => BHCLGMLKKGF;

	public uint AKJFLNJEBCF => IDHNKHMOEHN;

	public uint FJOHFBDLKDH => JJJJFNFNCAI;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public bool BDOACHPHOKE => PGFBCNEONGP;

	public string HKPFCJPBJHF => DFIBHFFIEDF;

	public uint DMFDMABPBEI => PPJGGGLALGK;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public uint LLHOLOLDGHL => IILPPJKCLIO;

	public uint DDKHAEIMHFF => FADINEAEJPI;

	public uint NFNNCOGKONI => LCGJGHODNLB;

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
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (OAHHPBPBHIC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(OAHHPBPBHIC);
		}
		if (BHCLGMLKKGF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(BHCLGMLKKGF);
		}
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IDHNKHMOEHN);
		}
		if (JJJJFNFNCAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JJJJFNFNCAI);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (PGFBCNEONGP)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(PGFBCNEONGP);
		}
		if (DFIBHFFIEDF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(DFIBHFFIEDF);
		}
		if (PPJGGGLALGK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(PPJGGGLALGK);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (FADINEAEJPI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(FADINEAEJPI);
		}
		if (LCGJGHODNLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(LCGJGHODNLB);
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
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (OAHHPBPBHIC.Length != 0)
		{
			num ^= OAHHPBPBHIC.GetHashCode();
		}
		if (BHCLGMLKKGF.Length != 0)
		{
			num ^= BHCLGMLKKGF.GetHashCode();
		}
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		if (JJJJFNFNCAI != 0)
		{
			num ^= JJJJFNFNCAI.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (PGFBCNEONGP)
		{
			num ^= PGFBCNEONGP.GetHashCode();
		}
		if (DFIBHFFIEDF.Length != 0)
		{
			num ^= DFIBHFFIEDF.GetHashCode();
		}
		if (PPJGGGLALGK != 0)
		{
			num ^= PPJGGGLALGK.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (FADINEAEJPI != 0)
		{
			num ^= FADINEAEJPI.GetHashCode();
		}
		if (LCGJGHODNLB != 0)
		{
			num ^= LCGJGHODNLB.GetHashCode();
		}
		return num;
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
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (OAHHPBPBHIC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OAHHPBPBHIC);
		}
		if (BHCLGMLKKGF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BHCLGMLKKGF);
		}
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDHNKHMOEHN);
		}
		if (JJJJFNFNCAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JJJJFNFNCAI);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (PGFBCNEONGP)
		{
			num += 2;
		}
		if (DFIBHFFIEDF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DFIBHFFIEDF);
		}
		if (PPJGGGLALGK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPJGGGLALGK);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (FADINEAEJPI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FADINEAEJPI);
		}
		if (LCGJGHODNLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LCGJGHODNLB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(PFBGCEMMBHO FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (OAHHPBPBHIC != FAGMGGJEEDO.OAHHPBPBHIC)
		{
			return false;
		}
		if (BHCLGMLKKGF != FAGMGGJEEDO.BHCLGMLKKGF)
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (JJJJFNFNCAI != FAGMGGJEEDO.JJJJFNFNCAI)
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (PGFBCNEONGP != FAGMGGJEEDO.PGFBCNEONGP)
		{
			return false;
		}
		if (DFIBHFFIEDF != FAGMGGJEEDO.DFIBHFFIEDF)
		{
			return false;
		}
		if (PPJGGGLALGK != FAGMGGJEEDO.PPJGGGLALGK)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (FADINEAEJPI != FAGMGGJEEDO.FADINEAEJPI)
		{
			return false;
		}
		if (LCGJGHODNLB != FAGMGGJEEDO.LCGJGHODNLB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public PFBGCEMMBHO()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PFBGCEMMBHO);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PFBGCEMMBHO FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.OAHHPBPBHIC.Length != 0)
		{
			OAHHPBPBHIC = FAGMGGJEEDO.OAHHPBPBHIC;
		}
		if (FAGMGGJEEDO.BHCLGMLKKGF.Length != 0)
		{
			BHCLGMLKKGF = FAGMGGJEEDO.BHCLGMLKKGF;
		}
		if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
		if (FAGMGGJEEDO.JJJJFNFNCAI != 0)
		{
			JJJJFNFNCAI = FAGMGGJEEDO.JJJJFNFNCAI;
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.PGFBCNEONGP)
		{
			PGFBCNEONGP = FAGMGGJEEDO.PGFBCNEONGP;
		}
		if (FAGMGGJEEDO.DFIBHFFIEDF.Length != 0)
		{
			DFIBHFFIEDF = FAGMGGJEEDO.DFIBHFFIEDF;
		}
		if (FAGMGGJEEDO.PPJGGGLALGK != 0)
		{
			PPJGGGLALGK = FAGMGGJEEDO.PPJGGGLALGK;
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.FADINEAEJPI != 0)
		{
			FADINEAEJPI = FAGMGGJEEDO.FADINEAEJPI;
		}
		if (FAGMGGJEEDO.LCGJGHODNLB != 0)
		{
			LCGJGHODNLB = FAGMGGJEEDO.LCGJGHODNLB;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public PFBGCEMMBHO(PFBGCEMMBHO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		DBNFABEGFGN = FAGMGGJEEDO.DBNFABEGFGN;
		PNPIOCLPHAB = FAGMGGJEEDO.PNPIOCLPHAB;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		ICBMAKDANBF = FAGMGGJEEDO.ICBMAKDANBF;
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		HMELEGPDAPJ = FAGMGGJEEDO.HMELEGPDAPJ;
		JMFOEKLGFCI = FAGMGGJEEDO.JMFOEKLGFCI;
		GDDLNKIHDMF = FAGMGGJEEDO.GDDLNKIHDMF;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		IFAKBLDOLDK = FAGMGGJEEDO.IFAKBLDOLDK;
		JNLKMFNAODC = FAGMGGJEEDO.JNLKMFNAODC;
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
			case 26u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 34u:
				OAHHPBPBHIC = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				BHCLGMLKKGF = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JJJJFNFNCAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 72u:
				PGFBCNEONGP = NJLELAOLJLP.ReadBool();
				break;
			case 82u:
				DFIBHFFIEDF = NJLELAOLJLP.ReadString();
				break;
			case 88u:
				PPJGGGLALGK = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				FADINEAEJPI = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				LCGJGHODNLB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public PFBGCEMMBHO Clone()
	{
		return new PFBGCEMMBHO(this);
	}
}
