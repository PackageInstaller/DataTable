using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NIACKOMFEFG : IMessage<NIACKOMFEFG>, IMessage, IEquatable<NIACKOMFEFG>, IDeepCloneable<NIACKOMFEFG>, IBufferMessage
{
	private static readonly MessageParser<NIACKOMFEFG> MMNJJHHIGGP = new MessageParser<NIACKOMFEFG>(() => new NIACKOMFEFG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AEBCDAKGILL = 1;

	private int JJIFHKAGNKE;

	public const int KEMEAHHNBMG = 2;

	private bool CHPHAMFICEJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NIACKOMFEFG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ECMLJLBICPK.AJBGJDMNCDO.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MBKFGKEGDKO
	{
		get
		{
			return JJIFHKAGNKE;
		}
		set
		{
			JJIFHKAGNKE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CLJGAJIEIFP
	{
		get
		{
			return CHPHAMFICEJ;
		}
		set
		{
			CHPHAMFICEJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MBKFGKEGDKO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(MBKFGKEGDKO);
		}
		if (CLJGAJIEIFP)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(CLJGAJIEIFP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NIACKOMFEFG Clone()
	{
		return new NIACKOMFEFG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NIACKOMFEFG()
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
				MBKFGKEGDKO = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				CLJGAJIEIFP = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NIACKOMFEFG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MBKFGKEGDKO != FAGMGGJEEDO.MBKFGKEGDKO)
		{
			return false;
		}
		if (CLJGAJIEIFP != FAGMGGJEEDO.CLJGAJIEIFP)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NIACKOMFEFG(NIACKOMFEFG FAGMGGJEEDO)
		: this()
	{
		JJIFHKAGNKE = FAGMGGJEEDO.JJIFHKAGNKE;
		CHPHAMFICEJ = FAGMGGJEEDO.CHPHAMFICEJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MBKFGKEGDKO != 0)
		{
			num ^= MBKFGKEGDKO.GetHashCode();
		}
		if (CLJGAJIEIFP)
		{
			num ^= CLJGAJIEIFP.GetHashCode();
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
		if (MBKFGKEGDKO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MBKFGKEGDKO);
		}
		if (CLJGAJIEIFP)
		{
			num += 2;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NIACKOMFEFG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NIACKOMFEFG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MBKFGKEGDKO != 0)
			{
				MBKFGKEGDKO = FAGMGGJEEDO.MBKFGKEGDKO;
			}
			if (FAGMGGJEEDO.CLJGAJIEIFP)
			{
				CLJGAJIEIFP = FAGMGGJEEDO.CLJGAJIEIFP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
