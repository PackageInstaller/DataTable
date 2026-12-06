using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class AEFGFHKAMFO : IMessage<AEFGFHKAMFO>, IMessage, IEquatable<AEFGFHKAMFO>, IDeepCloneable<AEFGFHKAMFO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<AEFGFHKAMFO> MMNJJHHIGGP = new MessageParser<AEFGFHKAMFO>(() => new AEFGFHKAMFO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int JFCJNGHFEIH = 2;

	private uint HACMNCHHEEC;

	public const int DGKFGMBHAKN = 3;

	private uint NMODLCLKJMJ;

	public const int LEPEBGPPIHA = 4;

	private uint PHGIBNINHOG;

	public const int LGJGEALGIBK = 5;

	private uint JCGGNJMJEHE;

	public const int KNNJDAMHEAA = 6;

	private static readonly MapField<uint, uint>.Codec KGBFCOGPLPI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 50u);

	private readonly MapField<uint, uint> ALCPMOPEMEJ = new MapField<uint, uint>();

	public const int KPNJFDKHMCP = 7;

	private uint PMCJALLLINC;

	public const int NHBMOGAJCNI = 8;

	private uint DANKGOEODED;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AEFGFHKAMFO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(99);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	[GeneratedCode("protoc", null)]
	public uint LPCLHAAFECG
	{
		get
		{
			return NMODLCLKJMJ;
		}
		set
		{
			NMODLCLKJMJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JPHBINHCMEL
	{
		get
		{
			return PHGIBNINHOG;
		}
		set
		{
			PHGIBNINHOG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> OJBEPKNKBBD => ALCPMOPEMEJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CBNAOOBEJIA
	{
		get
		{
			return PMCJALLLINC;
		}
		set
		{
			PMCJALLLINC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DHJGDEJOFCP
	{
		get
		{
			return DANKGOEODED;
		}
		set
		{
			DANKGOEODED = value;
		}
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
			case 8u:
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MJHJPAEOLMP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LPCLHAAFECG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JPHBINHCMEL = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				ALCPMOPEMEJ.AddEntriesFrom(ref NJLELAOLJLP, KGBFCOGPLPI);
				break;
			case 56u:
				CBNAOOBEJIA = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				DHJGDEJOFCP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AEFGFHKAMFO Clone()
	{
		return new AEFGFHKAMFO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (MJHJPAEOLMP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MJHJPAEOLMP);
		}
		if (LPCLHAAFECG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LPCLHAAFECG);
		}
		if (JPHBINHCMEL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JPHBINHCMEL);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		ALCPMOPEMEJ.WriteTo(ref PIDKCNDGKEF, KGBFCOGPLPI);
		if (CBNAOOBEJIA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(CBNAOOBEJIA);
		}
		if (DHJGDEJOFCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(DHJGDEJOFCP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(AEFGFHKAMFO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
			{
				FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
			}
			if (FAGMGGJEEDO.MJHJPAEOLMP != 0)
			{
				MJHJPAEOLMP = FAGMGGJEEDO.MJHJPAEOLMP;
			}
			if (FAGMGGJEEDO.LPCLHAAFECG != 0)
			{
				LPCLHAAFECG = FAGMGGJEEDO.LPCLHAAFECG;
			}
			if (FAGMGGJEEDO.JPHBINHCMEL != 0)
			{
				JPHBINHCMEL = FAGMGGJEEDO.JPHBINHCMEL;
			}
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
			ALCPMOPEMEJ.Add(FAGMGGJEEDO.ALCPMOPEMEJ);
			if (FAGMGGJEEDO.CBNAOOBEJIA != 0)
			{
				CBNAOOBEJIA = FAGMGGJEEDO.CBNAOOBEJIA;
			}
			if (FAGMGGJEEDO.DHJGDEJOFCP != 0)
			{
				DHJGDEJOFCP = FAGMGGJEEDO.DHJGDEJOFCP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (MJHJPAEOLMP != 0)
		{
			num ^= MJHJPAEOLMP.GetHashCode();
		}
		if (LPCLHAAFECG != 0)
		{
			num ^= LPCLHAAFECG.GetHashCode();
		}
		if (JPHBINHCMEL != 0)
		{
			num ^= JPHBINHCMEL.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		num ^= OJBEPKNKBBD.GetHashCode();
		if (CBNAOOBEJIA != 0)
		{
			num ^= CBNAOOBEJIA.GetHashCode();
		}
		if (DHJGDEJOFCP != 0)
		{
			num ^= DHJGDEJOFCP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AEFGFHKAMFO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (MJHJPAEOLMP != FAGMGGJEEDO.MJHJPAEOLMP)
		{
			return false;
		}
		if (LPCLHAAFECG != FAGMGGJEEDO.LPCLHAAFECG)
		{
			return false;
		}
		if (JPHBINHCMEL != FAGMGGJEEDO.JPHBINHCMEL)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (!OJBEPKNKBBD.Equals(FAGMGGJEEDO.OJBEPKNKBBD))
		{
			return false;
		}
		if (CBNAOOBEJIA != FAGMGGJEEDO.CBNAOOBEJIA)
		{
			return false;
		}
		if (DHJGDEJOFCP != FAGMGGJEEDO.DHJGDEJOFCP)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AEFGFHKAMFO(AEFGFHKAMFO FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		HACMNCHHEEC = FAGMGGJEEDO.HACMNCHHEEC;
		NMODLCLKJMJ = FAGMGGJEEDO.NMODLCLKJMJ;
		PHGIBNINHOG = FAGMGGJEEDO.PHGIBNINHOG;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		ALCPMOPEMEJ = FAGMGGJEEDO.ALCPMOPEMEJ.Clone();
		PMCJALLLINC = FAGMGGJEEDO.PMCJALLLINC;
		DANKGOEODED = FAGMGGJEEDO.DANKGOEODED;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AEFGFHKAMFO()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 21766u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AEFGFHKAMFO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (MJHJPAEOLMP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJHJPAEOLMP);
		}
		if (LPCLHAAFECG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPCLHAAFECG);
		}
		if (JPHBINHCMEL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPHBINHCMEL);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		num += ALCPMOPEMEJ.CalculateSize(KGBFCOGPLPI);
		if (CBNAOOBEJIA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBNAOOBEJIA);
		}
		if (DHJGDEJOFCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHJGDEJOFCP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
