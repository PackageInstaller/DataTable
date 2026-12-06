using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DCIHPCCOFOJ : IMessage<DCIHPCCOFOJ>, IMessage, IEquatable<DCIHPCCOFOJ>, IDeepCloneable<DCIHPCCOFOJ>, IBufferMessage
{
	private static readonly MessageParser<DCIHPCCOFOJ> MMNJJHHIGGP = new MessageParser<DCIHPCCOFOJ>(() => new DCIHPCCOFOJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LGGHMEGCALN = 1;

	private uint MJLALMLBKDN;

	public const int EDLGMNOGDFB = 2;

	private static readonly FieldCodec<DGJLFHADLFC> OHEEJACHDHF = FieldCodec.ForMessage(18u, DGJLFHADLFC.IDHIIDONIOL);

	private readonly RepeatedField<DGJLFHADLFC> GFFALPCOPBO = new RepeatedField<DGJLFHADLFC>();

	public const int AMOCCCIOJBP = 3;

	private static readonly FieldCodec<FOPMBLPLGEG> OMHFPHMNNIJ = FieldCodec.ForMessage(26u, FOPMBLPLGEG.IDHIIDONIOL);

	private readonly RepeatedField<FOPMBLPLGEG> BHOMGNFOJEG = new RepeatedField<FOPMBLPLGEG>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DCIHPCCOFOJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneDbReflection.Descriptor.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<DGJLFHADLFC> KFNMHJOJCOP => GFFALPCOPBO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<FOPMBLPLGEG> BLEEPHPJDJO => BHOMGNFOJEG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		num ^= GFFALPCOPBO.GetHashCode();
		num ^= BHOMGNFOJEG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
			case 8u:
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				GFFALPCOPBO.AddEntriesFrom(ref NJLELAOLJLP, OHEEJACHDHF);
				break;
			case 26u:
				BHOMGNFOJEG.AddEntriesFrom(ref NJLELAOLJLP, OMHFPHMNNIJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		GFFALPCOPBO.WriteTo(ref PIDKCNDGKEF, OHEEJACHDHF);
		BHOMGNFOJEG.WriteTo(ref PIDKCNDGKEF, OMHFPHMNNIJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DCIHPCCOFOJ()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DCIHPCCOFOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (!GFFALPCOPBO.Equals(FAGMGGJEEDO.GFFALPCOPBO))
		{
			return false;
		}
		if (!BHOMGNFOJEG.Equals(FAGMGGJEEDO.BHOMGNFOJEG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DCIHPCCOFOJ(DCIHPCCOFOJ FAGMGGJEEDO)
		: this()
	{
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		GFFALPCOPBO = FAGMGGJEEDO.GFFALPCOPBO.Clone();
		BHOMGNFOJEG = FAGMGGJEEDO.BHOMGNFOJEG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		num += GFFALPCOPBO.CalculateSize(OHEEJACHDHF);
		num += BHOMGNFOJEG.CalculateSize(OMHFPHMNNIJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DCIHPCCOFOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OBABGIKACIM != 0)
			{
				OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
			}
			GFFALPCOPBO.Add(FAGMGGJEEDO.GFFALPCOPBO);
			BHOMGNFOJEG.Add(FAGMGGJEEDO.BHOMGNFOJEG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DCIHPCCOFOJ Clone()
	{
		return new DCIHPCCOFOJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DCIHPCCOFOJ);
	}
}
