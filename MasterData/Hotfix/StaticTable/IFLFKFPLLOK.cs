using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IFLFKFPLLOK : FNJFJGIKAEC, IMessage<IFLFKFPLLOK>, IMessage, IEquatable<IFLFKFPLLOK>, IDeepCloneable<IFLFKFPLLOK>
{
	private static readonly MessageParser<IFLFKFPLLOK> MMNJJHHIGGP = new MessageParser<IFLFKFPLLOK>(() => new IFLFKFPLLOK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int FBOJOEFMBEL = 3;

	private static readonly FieldCodec<uint> NKDFCHBOBOF = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> BGIJNLNIJJF = new RepeatedField<uint>();

	public const int ENLJCBCHLCJ = 4;

	private string FCNJGJDELMM = "";

	public const int HCFKJHKPKHE = 5;

	private string KCHOJNBEDGC = "";

	[DebuggerNonUserCode]
	public static MessageParser<IFLFKFPLLOK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponSlotTypeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PFDJFJODPBD => BGIJNLNIJJF;

	[DebuggerNonUserCode]
	public string KLPOCFKDKDD
	{
		get
		{
			return FCNJGJDELMM;
		}
		set
		{
			FCNJGJDELMM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FMEDOFNFLFE
	{
		get
		{
			return KCHOJNBEDGC;
		}
		set
		{
			KCHOJNBEDGC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public RepeatedField<uint> EFDIAOMJGHG => PFDJFJODPBD;

	public string BOOLJEDJCKO => KLPOCFKDKDD;

	public string PHELFMEPOAC => FMEDOFNFLFE;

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
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		BGIJNLNIJJF.WriteTo(PIDKCNDGKEF, NKDFCHBOBOF);
		if (KLPOCFKDKDD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(KLPOCFKDKDD);
		}
		if (FMEDOFNFLFE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(FMEDOFNFLFE);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IFLFKFPLLOK(IFLFKFPLLOK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		BGIJNLNIJJF = FAGMGGJEEDO.BGIJNLNIJJF.Clone();
		FCNJGJDELMM = FAGMGGJEEDO.FCNJGJDELMM;
		KCHOJNBEDGC = FAGMGGJEEDO.KCHOJNBEDGC;
	}

	[DebuggerNonUserCode]
	public bool Equals(IFLFKFPLLOK FAGMGGJEEDO)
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
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (!BGIJNLNIJJF.Equals(FAGMGGJEEDO.BGIJNLNIJJF))
		{
			return false;
		}
		if (KLPOCFKDKDD != FAGMGGJEEDO.KLPOCFKDKDD)
		{
			return false;
		}
		if (FMEDOFNFLFE != FAGMGGJEEDO.FMEDOFNFLFE)
		{
			return false;
		}
		return true;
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
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 24u:
			case 26u:
				BGIJNLNIJJF.AddEntriesFrom(NJLELAOLJLP, NKDFCHBOBOF);
				break;
			case 34u:
				KLPOCFKDKDD = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				FMEDOFNFLFE = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IFLFKFPLLOK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			BGIJNLNIJJF.Add(FAGMGGJEEDO.BGIJNLNIJJF);
			if (FAGMGGJEEDO.KLPOCFKDKDD.Length != 0)
			{
				KLPOCFKDKDD = FAGMGGJEEDO.KLPOCFKDKDD;
			}
			if (FAGMGGJEEDO.FMEDOFNFLFE.Length != 0)
			{
				FMEDOFNFLFE = FAGMGGJEEDO.FMEDOFNFLFE;
			}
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
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		num += BGIJNLNIJJF.CalculateSize(NKDFCHBOBOF);
		if (KLPOCFKDKDD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KLPOCFKDKDD);
		}
		if (FMEDOFNFLFE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FMEDOFNFLFE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IFLFKFPLLOK()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IFLFKFPLLOK);
	}

	[DebuggerNonUserCode]
	public IFLFKFPLLOK Clone()
	{
		return new IFLFKFPLLOK(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		num ^= BGIJNLNIJJF.GetHashCode();
		if (KLPOCFKDKDD.Length != 0)
		{
			num ^= KLPOCFKDKDD.GetHashCode();
		}
		if (FMEDOFNFLFE.Length != 0)
		{
			num ^= FMEDOFNFLFE.GetHashCode();
		}
		return num;
	}
}
