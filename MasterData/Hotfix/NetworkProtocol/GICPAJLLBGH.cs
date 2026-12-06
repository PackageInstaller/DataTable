using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GICPAJLLBGH : IMessage<GICPAJLLBGH>, IMessage, IEquatable<GICPAJLLBGH>, IDeepCloneable<GICPAJLLBGH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GICPAJLLBGH> MMNJJHHIGGP = new MessageParser<GICPAJLLBGH>(() => new GICPAJLLBGH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GKBNNDPKMEP = 1;

	private uint LEMBAAFJALC;

	public const int FCPECKDCNHM = 2;

	private static readonly FieldCodec<uint> FODMGEGAFIC = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> AMJFHEBPGDD = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GICPAJLLBGH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreReflection.Descriptor.MessageTypes.get_Item(21);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LIOAICPBFOJ
	{
		get
		{
			return LEMBAAFJALC;
		}
		set
		{
			LEMBAAFJALC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> BFOBCFFLIFK => AMJFHEBPGDD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (LIOAICPBFOJ != 0)
		{
			num ^= LIOAICPBFOJ.GetHashCode();
		}
		num ^= AMJFHEBPGDD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GICPAJLLBGH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GICPAJLLBGH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LIOAICPBFOJ != FAGMGGJEEDO.LIOAICPBFOJ)
		{
			return false;
		}
		if (!AMJFHEBPGDD.Equals(FAGMGGJEEDO.AMJFHEBPGDD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (LIOAICPBFOJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LIOAICPBFOJ);
		}
		num += AMJFHEBPGDD.CalculateSize(FODMGEGAFIC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GICPAJLLBGH(GICPAJLLBGH FAGMGGJEEDO)
		: this()
	{
		LEMBAAFJALC = FAGMGGJEEDO.LEMBAAFJALC;
		AMJFHEBPGDD = FAGMGGJEEDO.AMJFHEBPGDD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GICPAJLLBGH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LIOAICPBFOJ != 0)
			{
				LIOAICPBFOJ = FAGMGGJEEDO.LIOAICPBFOJ;
			}
			AMJFHEBPGDD.Add(FAGMGGJEEDO.AMJFHEBPGDD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GICPAJLLBGH Clone()
	{
		return new GICPAJLLBGH(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 10517u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LIOAICPBFOJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LIOAICPBFOJ);
		}
		AMJFHEBPGDD.WriteTo(ref PIDKCNDGKEF, FODMGEGAFIC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GICPAJLLBGH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				LIOAICPBFOJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				AMJFHEBPGDD.AddEntriesFrom(ref NJLELAOLJLP, FODMGEGAFIC);
				break;
			}
		}
	}
}
