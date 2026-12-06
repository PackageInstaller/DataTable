using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OAOLOOMPNEL : IMessage<OAOLOOMPNEL>, IMessage, IEquatable<OAOLOOMPNEL>, IDeepCloneable<OAOLOOMPNEL>, IBufferMessage
{
	private static readonly MessageParser<OAOLOOMPNEL> MMNJJHHIGGP = new MessageParser<OAOLOOMPNEL>(() => new OAOLOOMPNEL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IIAGGADAOGG = 1;

	private long CFAEOJCHKFF;

	public const int OJOKFLIAPCI = 2;

	private DNIKLFOGMDC GOBKOAIMDCB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OAOLOOMPNEL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(60);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long IEBJBCIMBDM
	{
		get
		{
			return CFAEOJCHKFF;
		}
		set
		{
			CFAEOJCHKFF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DNIKLFOGMDC BNKLLNBDGGH
	{
		get
		{
			return GOBKOAIMDCB;
		}
		set
		{
			GOBKOAIMDCB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OAOLOOMPNEL()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OAOLOOMPNEL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OAOLOOMPNEL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IEBJBCIMBDM != 0L)
		{
			IEBJBCIMBDM = FAGMGGJEEDO.IEBJBCIMBDM;
		}
		if (FAGMGGJEEDO.GOBKOAIMDCB != null)
		{
			if (GOBKOAIMDCB == null)
			{
				BNKLLNBDGGH = new DNIKLFOGMDC();
			}
			BNKLLNBDGGH.MergeFrom(FAGMGGJEEDO.BNKLLNBDGGH);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IEBJBCIMBDM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(IEBJBCIMBDM);
		}
		if (GOBKOAIMDCB != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(BNKLLNBDGGH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OAOLOOMPNEL Clone()
	{
		return new OAOLOOMPNEL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IEBJBCIMBDM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IEBJBCIMBDM);
		}
		if (GOBKOAIMDCB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BNKLLNBDGGH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OAOLOOMPNEL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IEBJBCIMBDM != FAGMGGJEEDO.IEBJBCIMBDM)
		{
			return false;
		}
		if (!object.Equals(BNKLLNBDGGH, FAGMGGJEEDO.BNKLLNBDGGH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OAOLOOMPNEL(OAOLOOMPNEL FAGMGGJEEDO)
		: this()
	{
		CFAEOJCHKFF = FAGMGGJEEDO.CFAEOJCHKFF;
		GOBKOAIMDCB = ((FAGMGGJEEDO.GOBKOAIMDCB != null) ? FAGMGGJEEDO.GOBKOAIMDCB.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				IEBJBCIMBDM = NJLELAOLJLP.ReadInt64();
				break;
			case 18u:
				if (GOBKOAIMDCB == null)
				{
					BNKLLNBDGGH = new DNIKLFOGMDC();
				}
				NJLELAOLJLP.ReadMessage(BNKLLNBDGGH);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IEBJBCIMBDM != 0L)
		{
			num ^= IEBJBCIMBDM.GetHashCode();
		}
		if (GOBKOAIMDCB != null)
		{
			num ^= BNKLLNBDGGH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
