using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HDOIFOOLPOP : IMessage<HDOIFOOLPOP>, IMessage, IEquatable<HDOIFOOLPOP>, IDeepCloneable<HDOIFOOLPOP>, IBufferMessage
{
	private static readonly MessageParser<HDOIFOOLPOP> MMNJJHHIGGP = new MessageParser<HDOIFOOLPOP>(() => new HDOIFOOLPOP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NKPBEELGDOC = 1;

	private uint DLMAGDAGBEE;

	public const int JGOICMCDHMI = 2;

	private uint BJCPCBAENBL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HDOIFOOLPOP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(32);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GJFKAOAFPGN
	{
		get
		{
			return DLMAGDAGBEE;
		}
		set
		{
			DLMAGDAGBEE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IHKLFBDIPGC
	{
		get
		{
			return BJCPCBAENBL;
		}
		set
		{
			BJCPCBAENBL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GJFKAOAFPGN != 0)
		{
			num ^= GJFKAOAFPGN.GetHashCode();
		}
		if (IHKLFBDIPGC != 0)
		{
			num ^= IHKLFBDIPGC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GJFKAOAFPGN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GJFKAOAFPGN);
		}
		if (IHKLFBDIPGC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IHKLFBDIPGC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HDOIFOOLPOP Clone()
	{
		return new HDOIFOOLPOP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HDOIFOOLPOP(HDOIFOOLPOP FAGMGGJEEDO)
		: this()
	{
		DLMAGDAGBEE = FAGMGGJEEDO.DLMAGDAGBEE;
		BJCPCBAENBL = FAGMGGJEEDO.BJCPCBAENBL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HDOIFOOLPOP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GJFKAOAFPGN != 0)
			{
				GJFKAOAFPGN = FAGMGGJEEDO.GJFKAOAFPGN;
			}
			if (FAGMGGJEEDO.IHKLFBDIPGC != 0)
			{
				IHKLFBDIPGC = FAGMGGJEEDO.IHKLFBDIPGC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 8u:
				GJFKAOAFPGN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				IHKLFBDIPGC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HDOIFOOLPOP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GJFKAOAFPGN != FAGMGGJEEDO.GJFKAOAFPGN)
		{
			return false;
		}
		if (IHKLFBDIPGC != FAGMGGJEEDO.IHKLFBDIPGC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GJFKAOAFPGN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GJFKAOAFPGN);
		}
		if (IHKLFBDIPGC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHKLFBDIPGC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HDOIFOOLPOP()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HDOIFOOLPOP);
	}
}
