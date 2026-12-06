using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JMPDKMGJHGP : IMessage<JMPDKMGJHGP>, IMessage, IEquatable<JMPDKMGJHGP>, IDeepCloneable<JMPDKMGJHGP>, IBufferMessage
{
	private static readonly MessageParser<JMPDKMGJHGP> MMNJJHHIGGP = new MessageParser<JMPDKMGJHGP>(() => new JMPDKMGJHGP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MKIKFMOOHKM = 1;

	private CAEGLBFAMDG PKICACDCCIK;

	public const int PFLHKMKEIPJ = 2;

	private MOLNKINBMCI NIHGCGJIOPB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JMPDKMGJHGP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(23);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CAEGLBFAMDG JBGLLFEKJMH
	{
		get
		{
			return PKICACDCCIK;
		}
		set
		{
			PKICACDCCIK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MOLNKINBMCI NMDEIGADJOP
	{
		get
		{
			return NIHGCGJIOPB;
		}
		set
		{
			NIHGCGJIOPB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JMPDKMGJHGP Clone()
	{
		return new JMPDKMGJHGP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMPDKMGJHGP()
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
				if (PKICACDCCIK == null)
				{
					JBGLLFEKJMH = new CAEGLBFAMDG();
				}
				NJLELAOLJLP.ReadMessage(JBGLLFEKJMH);
				break;
			case 18u:
				if (NIHGCGJIOPB == null)
				{
					NMDEIGADJOP = new MOLNKINBMCI();
				}
				NJLELAOLJLP.ReadMessage(NMDEIGADJOP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JMPDKMGJHGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PKICACDCCIK != null)
		{
			if (PKICACDCCIK == null)
			{
				JBGLLFEKJMH = new CAEGLBFAMDG();
			}
			JBGLLFEKJMH.MergeFrom(FAGMGGJEEDO.JBGLLFEKJMH);
		}
		if (FAGMGGJEEDO.NIHGCGJIOPB != null)
		{
			if (NIHGCGJIOPB == null)
			{
				NMDEIGADJOP = new MOLNKINBMCI();
			}
			NMDEIGADJOP.MergeFrom(FAGMGGJEEDO.NMDEIGADJOP);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PKICACDCCIK != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(JBGLLFEKJMH);
		}
		if (NIHGCGJIOPB != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(NMDEIGADJOP);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JMPDKMGJHGP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JMPDKMGJHGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(JBGLLFEKJMH, FAGMGGJEEDO.JBGLLFEKJMH))
		{
			return false;
		}
		if (!object.Equals(NMDEIGADJOP, FAGMGGJEEDO.NMDEIGADJOP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMPDKMGJHGP(JMPDKMGJHGP FAGMGGJEEDO)
		: this()
	{
		PKICACDCCIK = ((FAGMGGJEEDO.PKICACDCCIK != null) ? FAGMGGJEEDO.PKICACDCCIK.Clone() : null);
		NIHGCGJIOPB = ((FAGMGGJEEDO.NIHGCGJIOPB != null) ? FAGMGGJEEDO.NIHGCGJIOPB.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PKICACDCCIK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JBGLLFEKJMH);
		}
		if (NIHGCGJIOPB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NMDEIGADJOP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PKICACDCCIK != null)
		{
			num ^= JBGLLFEKJMH.GetHashCode();
		}
		if (NIHGCGJIOPB != null)
		{
			num ^= NMDEIGADJOP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
