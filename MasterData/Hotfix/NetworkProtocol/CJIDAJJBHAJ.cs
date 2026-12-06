using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CJIDAJJBHAJ : IMessage<CJIDAJJBHAJ>, IMessage, IEquatable<CJIDAJJBHAJ>, IDeepCloneable<CJIDAJJBHAJ>, IBufferMessage
{
	private static readonly MessageParser<CJIDAJJBHAJ> MMNJJHHIGGP = new MessageParser<CJIDAJJBHAJ>(() => new CJIDAJJBHAJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BBNEFFIGHID = 1;

	private uint BEHLCBFKKAP;

	public const int CKFGOBHNFGL = 2;

	private uint FPHELHMBNEG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CJIDAJJBHAJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(4);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FLJIBJPOFDB
	{
		get
		{
			return BEHLCBFKKAP;
		}
		set
		{
			BEHLCBFKKAP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OEDCLDEPJEG
	{
		get
		{
			return FPHELHMBNEG;
		}
		set
		{
			FPHELHMBNEG = value;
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
	public CJIDAJJBHAJ(CJIDAJJBHAJ FAGMGGJEEDO)
		: this()
	{
		BEHLCBFKKAP = FAGMGGJEEDO.BEHLCBFKKAP;
		FPHELHMBNEG = FAGMGGJEEDO.FPHELHMBNEG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CJIDAJJBHAJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FLJIBJPOFDB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FLJIBJPOFDB);
		}
		if (OEDCLDEPJEG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OEDCLDEPJEG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CJIDAJJBHAJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FLJIBJPOFDB != 0)
			{
				FLJIBJPOFDB = FAGMGGJEEDO.FLJIBJPOFDB;
			}
			if (FAGMGGJEEDO.OEDCLDEPJEG != 0)
			{
				OEDCLDEPJEG = FAGMGGJEEDO.OEDCLDEPJEG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CJIDAJJBHAJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FLJIBJPOFDB != FAGMGGJEEDO.FLJIBJPOFDB)
		{
			return false;
		}
		if (OEDCLDEPJEG != FAGMGGJEEDO.OEDCLDEPJEG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FLJIBJPOFDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FLJIBJPOFDB);
		}
		if (OEDCLDEPJEG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OEDCLDEPJEG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FLJIBJPOFDB != 0)
		{
			num ^= FLJIBJPOFDB.GetHashCode();
		}
		if (OEDCLDEPJEG != 0)
		{
			num ^= OEDCLDEPJEG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CJIDAJJBHAJ()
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
	public CJIDAJJBHAJ Clone()
	{
		return new CJIDAJJBHAJ(this);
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
				FLJIBJPOFDB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OEDCLDEPJEG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
