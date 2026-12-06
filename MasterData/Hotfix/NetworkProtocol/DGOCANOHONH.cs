using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DGOCANOHONH : IMessage<DGOCANOHONH>, IMessage, IEquatable<DGOCANOHONH>, IDeepCloneable<DGOCANOHONH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DGOCANOHONH> MMNJJHHIGGP = new MessageParser<DGOCANOHONH>(() => new DGOCANOHONH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CPJIKGBHLBE = 1;

	private CFNIAJOAJFP JDLLMJHCMNI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DGOCANOHONH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(108);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CFNIAJOAJFP NFIFCDIGJBP
	{
		get
		{
			return JDLLMJHCMNI;
		}
		set
		{
			JDLLMJHCMNI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JDLLMJHCMNI != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(NFIFCDIGJBP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DGOCANOHONH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(NFIFCDIGJBP, FAGMGGJEEDO.NFIFCDIGJBP))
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
		if (JDLLMJHCMNI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NFIFCDIGJBP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DGOCANOHONH()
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
	public void MergeFrom(DGOCANOHONH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JDLLMJHCMNI != null)
		{
			if (JDLLMJHCMNI == null)
			{
				NFIFCDIGJBP = new CFNIAJOAJFP();
			}
			NFIFCDIGJBP.MergeFrom(FAGMGGJEEDO.NFIFCDIGJBP);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DGOCANOHONH(DGOCANOHONH FAGMGGJEEDO)
		: this()
	{
		JDLLMJHCMNI = ((FAGMGGJEEDO.JDLLMJHCMNI != null) ? FAGMGGJEEDO.JDLLMJHCMNI.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DGOCANOHONH);
	}

	public uint KGGCAEPMFHB()
	{
		return 22311u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JDLLMJHCMNI != null)
		{
			num ^= NFIFCDIGJBP.GetHashCode();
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
				continue;
			}
			if (JDLLMJHCMNI == null)
			{
				NFIFCDIGJBP = new CFNIAJOAJFP();
			}
			NJLELAOLJLP.ReadMessage(NFIFCDIGJBP);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DGOCANOHONH Clone()
	{
		return new DGOCANOHONH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
