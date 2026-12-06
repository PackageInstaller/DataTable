using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JFADOEODIDF : IMessage<JFADOEODIDF>, IMessage, IEquatable<JFADOEODIDF>, IDeepCloneable<JFADOEODIDF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JFADOEODIDF> MMNJJHHIGGP = new MessageParser<JFADOEODIDF>(() => new JFADOEODIDF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CDJDGFICLKB = 1;

	private uint DODDBMOHJEM;

	public const int BBICPNCOGBJ = 2;

	private uint OKPDGAFFNMG;

	public const int BMIABGJJNEL = 3;

	private BGGGDFAODBO EHBCMLGKNOP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JFADOEODIDF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreReflection.Descriptor.MessageTypes.get_Item(10);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LKOFFGEAJNJ
	{
		get
		{
			return DODDBMOHJEM;
		}
		set
		{
			DODDBMOHJEM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GPEFCCCFACL
	{
		get
		{
			return OKPDGAFFNMG;
		}
		set
		{
			OKPDGAFFNMG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BGGGDFAODBO NJJDECHJMIH
	{
		get
		{
			return EHBCMLGKNOP;
		}
		set
		{
			EHBCMLGKNOP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JFADOEODIDF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LKOFFGEAJNJ != FAGMGGJEEDO.LKOFFGEAJNJ)
		{
			return false;
		}
		if (GPEFCCCFACL != FAGMGGJEEDO.GPEFCCCFACL)
		{
			return false;
		}
		if (!object.Equals(NJJDECHJMIH, FAGMGGJEEDO.NJJDECHJMIH))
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
				LKOFFGEAJNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GPEFCCCFACL = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (EHBCMLGKNOP == null)
				{
					NJJDECHJMIH = new BGGGDFAODBO();
				}
				NJLELAOLJLP.ReadMessage(NJJDECHJMIH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JFADOEODIDF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LKOFFGEAJNJ != 0)
		{
			LKOFFGEAJNJ = FAGMGGJEEDO.LKOFFGEAJNJ;
		}
		if (FAGMGGJEEDO.GPEFCCCFACL != 0)
		{
			GPEFCCCFACL = FAGMGGJEEDO.GPEFCCCFACL;
		}
		if (FAGMGGJEEDO.EHBCMLGKNOP != null)
		{
			if (EHBCMLGKNOP == null)
			{
				NJJDECHJMIH = new BGGGDFAODBO();
			}
			NJJDECHJMIH.MergeFrom(FAGMGGJEEDO.NJJDECHJMIH);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JFADOEODIDF Clone()
	{
		return new JFADOEODIDF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (LKOFFGEAJNJ != 0)
		{
			num ^= LKOFFGEAJNJ.GetHashCode();
		}
		if (GPEFCCCFACL != 0)
		{
			num ^= GPEFCCCFACL.GetHashCode();
		}
		if (EHBCMLGKNOP != null)
		{
			num ^= NJJDECHJMIH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 10507u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (LKOFFGEAJNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LKOFFGEAJNJ);
		}
		if (GPEFCCCFACL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GPEFCCCFACL);
		}
		if (EHBCMLGKNOP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NJJDECHJMIH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JFADOEODIDF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JFADOEODIDF(JFADOEODIDF FAGMGGJEEDO)
		: this()
	{
		DODDBMOHJEM = FAGMGGJEEDO.DODDBMOHJEM;
		OKPDGAFFNMG = FAGMGGJEEDO.OKPDGAFFNMG;
		EHBCMLGKNOP = ((FAGMGGJEEDO.EHBCMLGKNOP != null) ? FAGMGGJEEDO.EHBCMLGKNOP.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LKOFFGEAJNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LKOFFGEAJNJ);
		}
		if (GPEFCCCFACL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GPEFCCCFACL);
		}
		if (EHBCMLGKNOP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(NJJDECHJMIH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JFADOEODIDF()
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
}
