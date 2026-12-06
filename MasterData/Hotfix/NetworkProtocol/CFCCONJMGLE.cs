using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CFCCONJMGLE : IMessage<CFCCONJMGLE>, IMessage, IEquatable<CFCCONJMGLE>, IDeepCloneable<CFCCONJMGLE>, IBufferMessage
{
	private static readonly MessageParser<CFCCONJMGLE> MMNJJHHIGGP = new MessageParser<CFCCONJMGLE>(() => new CFCCONJMGLE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LHJBCCHLLHB = 1;

	private static readonly MapField<uint, JIDDLINOJBO>.Codec KOPEEOBOAOH = new MapField<uint, JIDDLINOJBO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForEnum<JIDDLINOJBO>(16u, (JIDDLINOJBO x) =>
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}, (int x) =>
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}, JIDDLINOJBO.Normal), 10u);

	private readonly MapField<uint, JIDDLINOJBO> OABFILPBLDD = new MapField<uint, JIDDLINOJBO>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CFCCONJMGLE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, JIDDLINOJBO> BFNMHCFDELN => OABFILPBLDD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CFCCONJMGLE(CFCCONJMGLE FAGMGGJEEDO)
		: this()
	{
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CFCCONJMGLE()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CFCCONJMGLE);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CFCCONJMGLE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			OABFILPBLDD.Add(FAGMGGJEEDO.OABFILPBLDD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += OABFILPBLDD.CalculateSize(KOPEEOBOAOH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				OABFILPBLDD.AddEntriesFrom(ref NJLELAOLJLP, KOPEEOBOAOH);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BFNMHCFDELN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CFCCONJMGLE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BFNMHCFDELN.Equals(FAGMGGJEEDO.BFNMHCFDELN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		OABFILPBLDD.WriteTo(ref PIDKCNDGKEF, KOPEEOBOAOH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CFCCONJMGLE Clone()
	{
		return new CFCCONJMGLE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
