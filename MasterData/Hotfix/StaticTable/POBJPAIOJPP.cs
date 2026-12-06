using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class POBJPAIOJPP : FNJFJGIKAEC, IMessage<POBJPAIOJPP>, IMessage, IEquatable<POBJPAIOJPP>, IDeepCloneable<POBJPAIOJPP>
{
	private static readonly MessageParser<POBJPAIOJPP> MMNJJHHIGGP = new MessageParser<POBJPAIOJPP>(() => new POBJPAIOJPP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CKJKPHMKENL = 2;

	private string FINPCMKMKLL = "";

	public const int AMGKKNJMAGM = 3;

	private KHLCCOLAELH JLJFIODDLKH;

	public const int KPKNHBOFNKJ = 4;

	private string ICBMAKDANBF = "";

	public const int AMOCCCIOJBP = 5;

	private static readonly FieldCodec<uint> OMHFPHMNNIJ = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> BHOMGNFOJEG = new RepeatedField<uint>();

	public const int NLFEIIDKOAM = 6;

	private uint ENLKCOECJGE;

	public const int LJKNJMKEHAC = 7;

	private bool HACNDGNAION;

	public const int FHHOPJIKFOC = 8;

	private bool PIDEKAEKGGC;

	[DebuggerNonUserCode]
	public static MessageParser<POBJPAIOJPP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzStageTriggerReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string DGCFBCBINGI
	{
		get
		{
			return FINPCMKMKLL;
		}
		set
		{
			FINPCMKMKLL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public KHLCCOLAELH OLGDGFKCDHD
	{
		get
		{
			return JLJFIODDLKH;
		}
		set
		{
			JLJFIODDLKH = value;
		}
	}

	[DebuggerNonUserCode]
	public string JJJJFNFNCAI
	{
		get
		{
			return ICBMAKDANBF;
		}
		set
		{
			ICBMAKDANBF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BLEEPHPJDJO => BHOMGNFOJEG;

	[DebuggerNonUserCode]
	public uint GOOADDEEPBN
	{
		get
		{
			return ENLKCOECJGE;
		}
		set
		{
			ENLKCOECJGE = value;
		}
	}

	[DebuggerNonUserCode]
	public bool JMPMDLNJKKJ
	{
		get
		{
			return HACNDGNAION;
		}
		set
		{
			HACNDGNAION = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CCMOBHOJGFE
	{
		get
		{
			return PIDEKAEKGGC;
		}
		set
		{
			PIDEKAEKGGC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string KIDPEMJHJCE => DGCFBCBINGI;

	public KHLCCOLAELH GLOMABFJPLO => OLGDGFKCDHD;

	public string FJOHFBDLKDH => JJJJFNFNCAI;

	public RepeatedField<uint> JPNKHDOIHPA => BLEEPHPJDJO;

	public uint AOHEEJPIGDD => GOOADDEEPBN;

	public bool MBGNCCMEIFC => JMPMDLNJKKJ;

	public bool CGNDAJNHPOA => CCMOBHOJGFE;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as POBJPAIOJPP);
	}

	[DebuggerNonUserCode]
	public POBJPAIOJPP Clone()
	{
		return new POBJPAIOJPP(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(POBJPAIOJPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.DGCFBCBINGI.Length != 0)
			{
				DGCFBCBINGI = FAGMGGJEEDO.DGCFBCBINGI;
			}
			if (FAGMGGJEEDO.OLGDGFKCDHD != KHLCCOLAELH.Dzcollision)
			{
				OLGDGFKCDHD = FAGMGGJEEDO.OLGDGFKCDHD;
			}
			if (FAGMGGJEEDO.JJJJFNFNCAI.Length != 0)
			{
				JJJJFNFNCAI = FAGMGGJEEDO.JJJJFNFNCAI;
			}
			BHOMGNFOJEG.Add(FAGMGGJEEDO.BHOMGNFOJEG);
			if (FAGMGGJEEDO.GOOADDEEPBN != 0)
			{
				GOOADDEEPBN = FAGMGGJEEDO.GOOADDEEPBN;
			}
			if (FAGMGGJEEDO.JMPMDLNJKKJ)
			{
				JMPMDLNJKKJ = FAGMGGJEEDO.JMPMDLNJKKJ;
			}
			if (FAGMGGJEEDO.CCMOBHOJGFE)
			{
				CCMOBHOJGFE = FAGMGGJEEDO.CCMOBHOJGFE;
			}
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
		if (DGCFBCBINGI.Length != 0)
		{
			num ^= DGCFBCBINGI.GetHashCode();
		}
		if (OLGDGFKCDHD != KHLCCOLAELH.Dzcollision)
		{
			num ^= OLGDGFKCDHD.GetHashCode();
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			num ^= JJJJFNFNCAI.GetHashCode();
		}
		num ^= BHOMGNFOJEG.GetHashCode();
		if (GOOADDEEPBN != 0)
		{
			num ^= GOOADDEEPBN.GetHashCode();
		}
		if (JMPMDLNJKKJ)
		{
			num ^= JMPMDLNJKKJ.GetHashCode();
		}
		if (CCMOBHOJGFE)
		{
			num ^= CCMOBHOJGFE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public POBJPAIOJPP(POBJPAIOJPP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FINPCMKMKLL = FAGMGGJEEDO.FINPCMKMKLL;
		JLJFIODDLKH = FAGMGGJEEDO.JLJFIODDLKH;
		ICBMAKDANBF = FAGMGGJEEDO.ICBMAKDANBF;
		BHOMGNFOJEG = FAGMGGJEEDO.BHOMGNFOJEG.Clone();
		ENLKCOECJGE = FAGMGGJEEDO.ENLKCOECJGE;
		HACNDGNAION = FAGMGGJEEDO.HACNDGNAION;
		PIDEKAEKGGC = FAGMGGJEEDO.PIDEKAEKGGC;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (DGCFBCBINGI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DGCFBCBINGI);
		}
		if (OLGDGFKCDHD != KHLCCOLAELH.Dzcollision)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OLGDGFKCDHD);
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JJJJFNFNCAI);
		}
		num += BHOMGNFOJEG.CalculateSize(OMHFPHMNNIJ);
		if (GOOADDEEPBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GOOADDEEPBN);
		}
		if (JMPMDLNJKKJ)
		{
			num += 2;
		}
		if (CCMOBHOJGFE)
		{
			num += 2;
		}
		return num;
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
				DGCFBCBINGI = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				JLJFIODDLKH = (KHLCCOLAELH)NJLELAOLJLP.ReadEnum();
				break;
			case 34u:
				JJJJFNFNCAI = NJLELAOLJLP.ReadString();
				break;
			case 40u:
			case 42u:
				BHOMGNFOJEG.AddEntriesFrom(NJLELAOLJLP, OMHFPHMNNIJ);
				break;
			case 48u:
				GOOADDEEPBN = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JMPMDLNJKKJ = NJLELAOLJLP.ReadBool();
				break;
			case 64u:
				CCMOBHOJGFE = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public POBJPAIOJPP()
	{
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
	public bool Equals(POBJPAIOJPP FAGMGGJEEDO)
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
		if (DGCFBCBINGI != FAGMGGJEEDO.DGCFBCBINGI)
		{
			return false;
		}
		if (OLGDGFKCDHD != FAGMGGJEEDO.OLGDGFKCDHD)
		{
			return false;
		}
		if (JJJJFNFNCAI != FAGMGGJEEDO.JJJJFNFNCAI)
		{
			return false;
		}
		if (!BHOMGNFOJEG.Equals(FAGMGGJEEDO.BHOMGNFOJEG))
		{
			return false;
		}
		if (GOOADDEEPBN != FAGMGGJEEDO.GOOADDEEPBN)
		{
			return false;
		}
		if (JMPMDLNJKKJ != FAGMGGJEEDO.JMPMDLNJKKJ)
		{
			return false;
		}
		if (CCMOBHOJGFE != FAGMGGJEEDO.CCMOBHOJGFE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (DGCFBCBINGI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(DGCFBCBINGI);
		}
		if (OLGDGFKCDHD != KHLCCOLAELH.Dzcollision)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)OLGDGFKCDHD);
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(JJJJFNFNCAI);
		}
		BHOMGNFOJEG.WriteTo(PIDKCNDGKEF, OMHFPHMNNIJ);
		if (GOOADDEEPBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GOOADDEEPBN);
		}
		if (JMPMDLNJKKJ)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(JMPMDLNJKKJ);
		}
		if (CCMOBHOJGFE)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(CCMOBHOJGFE);
		}
	}
}
