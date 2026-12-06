using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JACGOGHBPJJ : IMessage<JACGOGHBPJJ>, IMessage, IEquatable<JACGOGHBPJJ>, IDeepCloneable<JACGOGHBPJJ>, IBufferMessage
{
	private static readonly MessageParser<JACGOGHBPJJ> MMNJJHHIGGP = new MessageParser<JACGOGHBPJJ>(() => new JACGOGHBPJJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HCLGJPJCMBE = 1;

	private uint GCAEJBDLKCB;

	public const int HOHNPMEEPCI = 2;

	private uint LLHICHBEACF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JACGOGHBPJJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(27);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GMMGCJNJEAI
	{
		get
		{
			return GCAEJBDLKCB;
		}
		set
		{
			GCAEJBDLKCB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PAFCOOAMNJC
	{
		get
		{
			return LLHICHBEACF;
		}
		set
		{
			LLHICHBEACF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JACGOGHBPJJ Clone()
	{
		return new JACGOGHBPJJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JACGOGHBPJJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GMMGCJNJEAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GMMGCJNJEAI);
		}
		if (PAFCOOAMNJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PAFCOOAMNJC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public bool Equals(JACGOGHBPJJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GMMGCJNJEAI != FAGMGGJEEDO.GMMGCJNJEAI)
		{
			return false;
		}
		if (PAFCOOAMNJC != FAGMGGJEEDO.PAFCOOAMNJC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				GMMGCJNJEAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PAFCOOAMNJC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JACGOGHBPJJ()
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JACGOGHBPJJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GMMGCJNJEAI != 0)
			{
				GMMGCJNJEAI = FAGMGGJEEDO.GMMGCJNJEAI;
			}
			if (FAGMGGJEEDO.PAFCOOAMNJC != 0)
			{
				PAFCOOAMNJC = FAGMGGJEEDO.PAFCOOAMNJC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JACGOGHBPJJ(JACGOGHBPJJ FAGMGGJEEDO)
		: this()
	{
		GCAEJBDLKCB = FAGMGGJEEDO.GCAEJBDLKCB;
		LLHICHBEACF = FAGMGGJEEDO.LLHICHBEACF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GMMGCJNJEAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMMGCJNJEAI);
		}
		if (PAFCOOAMNJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PAFCOOAMNJC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GMMGCJNJEAI != 0)
		{
			num ^= GMMGCJNJEAI.GetHashCode();
		}
		if (PAFCOOAMNJC != 0)
		{
			num ^= PAFCOOAMNJC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
