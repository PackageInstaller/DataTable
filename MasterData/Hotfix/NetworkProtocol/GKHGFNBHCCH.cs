using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GKHGFNBHCCH : IMessage<GKHGFNBHCCH>, IMessage, IEquatable<GKHGFNBHCCH>, IDeepCloneable<GKHGFNBHCCH>, IBufferMessage
{
	private static readonly MessageParser<GKHGFNBHCCH> MMNJJHHIGGP = new MessageParser<GKHGFNBHCCH>(() => new GKHGFNBHCCH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CGNBMELDHEK = 1;

	private uint HODICAJGOBB;

	public const int EEHOIBILADI = 2;

	private uint EKBLICENGPL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GKHGFNBHCCH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(34);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MLDHJPCHLNJ
	{
		get
		{
			return HODICAJGOBB;
		}
		set
		{
			HODICAJGOBB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PEEEOALCIKB
	{
		get
		{
			return EKBLICENGPL;
		}
		set
		{
			EKBLICENGPL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GKHGFNBHCCH Clone()
	{
		return new GKHGFNBHCCH(this);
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
				MLDHJPCHLNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PEEEOALCIKB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GKHGFNBHCCH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MLDHJPCHLNJ != 0)
			{
				MLDHJPCHLNJ = FAGMGGJEEDO.MLDHJPCHLNJ;
			}
			if (FAGMGGJEEDO.PEEEOALCIKB != 0)
			{
				PEEEOALCIKB = FAGMGGJEEDO.PEEEOALCIKB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GKHGFNBHCCH(GKHGFNBHCCH FAGMGGJEEDO)
		: this()
	{
		HODICAJGOBB = FAGMGGJEEDO.HODICAJGOBB;
		EKBLICENGPL = FAGMGGJEEDO.EKBLICENGPL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GKHGFNBHCCH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MLDHJPCHLNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MLDHJPCHLNJ);
		}
		if (PEEEOALCIKB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PEEEOALCIKB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MLDHJPCHLNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MLDHJPCHLNJ);
		}
		if (PEEEOALCIKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PEEEOALCIKB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GKHGFNBHCCH()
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
	public bool Equals(GKHGFNBHCCH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MLDHJPCHLNJ != FAGMGGJEEDO.MLDHJPCHLNJ)
		{
			return false;
		}
		if (PEEEOALCIKB != FAGMGGJEEDO.PEEEOALCIKB)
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
		if (MLDHJPCHLNJ != 0)
		{
			num ^= MLDHJPCHLNJ.GetHashCode();
		}
		if (PEEEOALCIKB != 0)
		{
			num ^= PEEEOALCIKB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
