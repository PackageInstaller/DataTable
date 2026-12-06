using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HFMAAHBEEMP : IMessage<HFMAAHBEEMP>, IMessage, IEquatable<HFMAAHBEEMP>, IDeepCloneable<HFMAAHBEEMP>, IBufferMessage
{
	private static readonly MessageParser<HFMAAHBEEMP> MMNJJHHIGGP = new MessageParser<HFMAAHBEEMP>(() => new HFMAAHBEEMP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LKMFBFFEDAK = 1;

	private uint JIBLHLBHOCC;

	public const int GBLDNEGNLKC = 2;

	private static readonly MapField<uint, uint>.Codec DAGDGLPBOFH = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> AIDMAMOJCMA = new MapField<uint, uint>();

	public const int DGKFGMBHAKN = 3;

	private uint NMODLCLKJMJ;

	public const int KLAANMKOLPK = 4;

	private static readonly FieldCodec<uint> CAOCHEPMKKM = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> IDHAPENNOEF = new RepeatedField<uint>();

	public const int MPLBLKGKNOO = 5;

	private long DHCMLNDHLOD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HFMAAHBEEMP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(107);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> CFKPKJKGIBH => AIDMAMOJCMA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> HFHMDPPDHMH => IDHAPENNOEF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FKNCLGAKINJ
	{
		get
		{
			return DHCMLNDHLOD;
		}
		set
		{
			DHCMLNDHLOD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HFMAAHBEEMP Clone()
	{
		return new HFMAAHBEEMP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HFMAAHBEEMP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			AIDMAMOJCMA.Add(FAGMGGJEEDO.AIDMAMOJCMA);
			if (FAGMGGJEEDO.LPCLHAAFECG != 0)
			{
				LPCLHAAFECG = FAGMGGJEEDO.LPCLHAAFECG;
			}
			IDHAPENNOEF.Add(FAGMGGJEEDO.IDHAPENNOEF);
			if (FAGMGGJEEDO.FKNCLGAKINJ != 0L)
			{
				FKNCLGAKINJ = FAGMGGJEEDO.FKNCLGAKINJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		num += AIDMAMOJCMA.CalculateSize(DAGDGLPBOFH);
		if (LPCLHAAFECG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPCLHAAFECG);
		}
		num += IDHAPENNOEF.CalculateSize(CAOCHEPMKKM);
		if (FKNCLGAKINJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FKNCLGAKINJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HFMAAHBEEMP(HFMAAHBEEMP FAGMGGJEEDO)
		: this()
	{
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		AIDMAMOJCMA = FAGMGGJEEDO.AIDMAMOJCMA.Clone();
		NMODLCLKJMJ = FAGMGGJEEDO.NMODLCLKJMJ;
		IDHAPENNOEF = FAGMGGJEEDO.IDHAPENNOEF.Clone();
		DHCMLNDHLOD = FAGMGGJEEDO.DHCMLNDHLOD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HFMAAHBEEMP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		AIDMAMOJCMA.WriteTo(ref PIDKCNDGKEF, DAGDGLPBOFH);
		if (LPCLHAAFECG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LPCLHAAFECG);
		}
		IDHAPENNOEF.WriteTo(ref PIDKCNDGKEF, CAOCHEPMKKM);
		if (FKNCLGAKINJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(FKNCLGAKINJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				AIDMAMOJCMA.AddEntriesFrom(ref NJLELAOLJLP, DAGDGLPBOFH);
				break;
			case 24u:
				LPCLHAAFECG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				IDHAPENNOEF.AddEntriesFrom(ref NJLELAOLJLP, CAOCHEPMKKM);
				break;
			case 40u:
				FKNCLGAKINJ = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HFMAAHBEEMP()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		num ^= CFKPKJKGIBH.GetHashCode();
		if (LPCLHAAFECG != 0)
		{
			num ^= LPCLHAAFECG.GetHashCode();
		}
		num ^= IDHAPENNOEF.GetHashCode();
		if (FKNCLGAKINJ != 0L)
		{
			num ^= FKNCLGAKINJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HFMAAHBEEMP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (!CFKPKJKGIBH.Equals(FAGMGGJEEDO.CFKPKJKGIBH))
		{
			return false;
		}
		if (LPCLHAAFECG != FAGMGGJEEDO.LPCLHAAFECG)
		{
			return false;
		}
		if (!IDHAPENNOEF.Equals(FAGMGGJEEDO.IDHAPENNOEF))
		{
			return false;
		}
		if (FKNCLGAKINJ != FAGMGGJEEDO.FKNCLGAKINJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
