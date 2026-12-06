using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CBJEGDLDCPL : IMessage<CBJEGDLDCPL>, IMessage, IEquatable<CBJEGDLDCPL>, IDeepCloneable<CBJEGDLDCPL>, IBufferMessage
{
	private static readonly MessageParser<CBJEGDLDCPL> MMNJJHHIGGP = new MessageParser<CBJEGDLDCPL>(() => new CBJEGDLDCPL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EGNDMCDAJJF = 1;

	private static readonly MapField<uint, uint>.Codec KNIJEIDKHKC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<uint, uint> MFELLHDBEPA = new MapField<uint, uint>();

	public const int BFHDDDGDBGL = 2;

	private uint ADHAECMGENO;

	public const int FKKBMMKKOCK = 3;

	private static readonly MapField<uint, uint>.Codec GPIELFGLFNC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> DCFLHGBOAEA = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CBJEGDLDCPL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(25);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> ADJEJKOFBGN => MFELLHDBEPA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FLFJDMCBBGO
	{
		get
		{
			return ADHAECMGENO;
		}
		set
		{
			ADHAECMGENO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> BKKODDKHKKB => DCFLHGBOAEA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CBJEGDLDCPL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CBJEGDLDCPL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MFELLHDBEPA.Add(FAGMGGJEEDO.MFELLHDBEPA);
			if (FAGMGGJEEDO.FLFJDMCBBGO != 0)
			{
				FLFJDMCBBGO = FAGMGGJEEDO.FLFJDMCBBGO;
			}
			DCFLHGBOAEA.Add(FAGMGGJEEDO.DCFLHGBOAEA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public int CalculateSize()
	{
		int num = 0;
		num += MFELLHDBEPA.CalculateSize(KNIJEIDKHKC);
		if (FLFJDMCBBGO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FLFJDMCBBGO);
		}
		num += DCFLHGBOAEA.CalculateSize(GPIELFGLFNC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CBJEGDLDCPL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!ADJEJKOFBGN.Equals(FAGMGGJEEDO.ADJEJKOFBGN))
		{
			return false;
		}
		if (FLFJDMCBBGO != FAGMGGJEEDO.FLFJDMCBBGO)
		{
			return false;
		}
		if (!BKKODDKHKKB.Equals(FAGMGGJEEDO.BKKODDKHKKB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ADJEJKOFBGN.GetHashCode();
		if (FLFJDMCBBGO != 0)
		{
			num ^= FLFJDMCBBGO.GetHashCode();
		}
		num ^= BKKODDKHKKB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CBJEGDLDCPL Clone()
	{
		return new CBJEGDLDCPL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CBJEGDLDCPL(CBJEGDLDCPL FAGMGGJEEDO)
		: this()
	{
		MFELLHDBEPA = FAGMGGJEEDO.MFELLHDBEPA.Clone();
		ADHAECMGENO = FAGMGGJEEDO.ADHAECMGENO;
		DCFLHGBOAEA = FAGMGGJEEDO.DCFLHGBOAEA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CBJEGDLDCPL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MFELLHDBEPA.WriteTo(ref PIDKCNDGKEF, KNIJEIDKHKC);
		if (FLFJDMCBBGO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FLFJDMCBBGO);
		}
		DCFLHGBOAEA.WriteTo(ref PIDKCNDGKEF, GPIELFGLFNC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
			case 10u:
				MFELLHDBEPA.AddEntriesFrom(ref NJLELAOLJLP, KNIJEIDKHKC);
				break;
			case 16u:
				FLFJDMCBBGO = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				DCFLHGBOAEA.AddEntriesFrom(ref NJLELAOLJLP, GPIELFGLFNC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
