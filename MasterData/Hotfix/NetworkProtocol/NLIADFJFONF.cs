using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NLIADFJFONF : IMessage<NLIADFJFONF>, IMessage, IEquatable<NLIADFJFONF>, IDeepCloneable<NLIADFJFONF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NLIADFJFONF> MMNJJHHIGGP = new MessageParser<NLIADFJFONF>(() => new NLIADFJFONF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LJIOILGGOFN = 1;

	private FAKAOGGEFPN.CGIHJFDIONO.JGCJKKBPNEB CHMHBPPOKDF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NLIADFJFONF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerReflection.Descriptor.MessageTypes.get_Item(19);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FAKAOGGEFPN.CGIHJFDIONO.JGCJKKBPNEB KKNPGKGLPOJ
	{
		get
		{
			return CHMHBPPOKDF;
		}
		set
		{
			CHMHBPPOKDF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NLIADFJFONF Clone()
	{
		return new NLIADFJFONF(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NLIADFJFONF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.CHMHBPPOKDF != null)
		{
			if (CHMHBPPOKDF == null)
			{
				KKNPGKGLPOJ = new FAKAOGGEFPN.CGIHJFDIONO.JGCJKKBPNEB();
			}
			KKNPGKGLPOJ.MergeFrom(FAGMGGJEEDO.KKNPGKGLPOJ);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 29609u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (CHMHBPPOKDF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KKNPGKGLPOJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NLIADFJFONF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(KKNPGKGLPOJ, FAGMGGJEEDO.KKNPGKGLPOJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NLIADFJFONF(NLIADFJFONF FAGMGGJEEDO)
		: this()
	{
		CHMHBPPOKDF = ((FAGMGGJEEDO.CHMHBPPOKDF != null) ? FAGMGGJEEDO.CHMHBPPOKDF.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
			if (CHMHBPPOKDF == null)
			{
				KKNPGKGLPOJ = new FAKAOGGEFPN.CGIHJFDIONO.JGCJKKBPNEB();
			}
			NJLELAOLJLP.ReadMessage(KKNPGKGLPOJ);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CHMHBPPOKDF != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(KKNPGKGLPOJ);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NLIADFJFONF()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NLIADFJFONF);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CHMHBPPOKDF != null)
		{
			num ^= KKNPGKGLPOJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
