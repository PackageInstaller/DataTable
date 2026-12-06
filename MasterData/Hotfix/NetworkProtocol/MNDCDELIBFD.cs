using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class MNDCDELIBFD : IMessage<MNDCDELIBFD>, IMessage, IEquatable<MNDCDELIBFD>, IDeepCloneable<MNDCDELIBFD>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MNDCDELIBFD> MMNJJHHIGGP = new MessageParser<MNDCDELIBFD>(() => new MNDCDELIBFD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NOFOOCMELHL = 1;

	private AMJELKLFJNE.FJENOBPJDDE.NAEGJNMKPDH GBGPLEHNEID;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MNDCDELIBFD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AMJELKLFJNE.FJENOBPJDDE.NAEGJNMKPDH NEPGIDBICHN
	{
		get
		{
			return GBGPLEHNEID;
		}
		set
		{
			GBGPLEHNEID = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MNDCDELIBFD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GBGPLEHNEID != null)
		{
			if (GBGPLEHNEID == null)
			{
				NEPGIDBICHN = new AMJELKLFJNE.FJENOBPJDDE.NAEGJNMKPDH();
			}
			NEPGIDBICHN.MergeFrom(FAGMGGJEEDO.NEPGIDBICHN);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MNDCDELIBFD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(NEPGIDBICHN, FAGMGGJEEDO.NEPGIDBICHN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 12428u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MNDCDELIBFD Clone()
	{
		return new MNDCDELIBFD(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MNDCDELIBFD(MNDCDELIBFD FAGMGGJEEDO)
		: this()
	{
		GBGPLEHNEID = ((FAGMGGJEEDO.GBGPLEHNEID != null) ? FAGMGGJEEDO.GBGPLEHNEID.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GBGPLEHNEID != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(NEPGIDBICHN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				continue;
			}
			if (GBGPLEHNEID == null)
			{
				NEPGIDBICHN = new AMJELKLFJNE.FJENOBPJDDE.NAEGJNMKPDH();
			}
			NJLELAOLJLP.ReadMessage(NEPGIDBICHN);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MNDCDELIBFD()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (GBGPLEHNEID != null)
		{
			num ^= NEPGIDBICHN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GBGPLEHNEID != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NEPGIDBICHN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MNDCDELIBFD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
