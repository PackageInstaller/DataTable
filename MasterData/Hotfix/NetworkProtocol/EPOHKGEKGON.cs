using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EPOHKGEKGON : IMessage<EPOHKGEKGON>, IMessage, IEquatable<EPOHKGEKGON>, IDeepCloneable<EPOHKGEKGON>, IBufferMessage
{
	private static readonly MessageParser<EPOHKGEKGON> MMNJJHHIGGP = new MessageParser<EPOHKGEKGON>(() => new EPOHKGEKGON());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MNLOIAOFKCJ = 1;

	private long CDOIJJHONIP;

	public const int DOOBCMMNEGD = 2;

	private long GECJFGCMPJG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EPOHKGEKGON> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DbReflection.Descriptor.MessageTypes.get_Item(11);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long DCFDAJIJFHB
	{
		get
		{
			return CDOIJJHONIP;
		}
		set
		{
			CDOIJJHONIP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long IAOOMKHPKAL
	{
		get
		{
			return GECJFGCMPJG;
		}
		set
		{
			GECJFGCMPJG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EPOHKGEKGON Clone()
	{
		return new EPOHKGEKGON(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EPOHKGEKGON FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DCFDAJIJFHB != FAGMGGJEEDO.DCFDAJIJFHB)
		{
			return false;
		}
		if (IAOOMKHPKAL != FAGMGGJEEDO.IAOOMKHPKAL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EPOHKGEKGON()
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
			case 8u:
				DCFDAJIJFHB = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				IAOOMKHPKAL = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DCFDAJIJFHB != 0L)
		{
			num ^= DCFDAJIJFHB.GetHashCode();
		}
		if (IAOOMKHPKAL != 0L)
		{
			num ^= IAOOMKHPKAL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EPOHKGEKGON FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DCFDAJIJFHB != 0L)
			{
				DCFDAJIJFHB = FAGMGGJEEDO.DCFDAJIJFHB;
			}
			if (FAGMGGJEEDO.IAOOMKHPKAL != 0L)
			{
				IAOOMKHPKAL = FAGMGGJEEDO.IAOOMKHPKAL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EPOHKGEKGON(EPOHKGEKGON FAGMGGJEEDO)
		: this()
	{
		CDOIJJHONIP = FAGMGGJEEDO.CDOIJJHONIP;
		GECJFGCMPJG = FAGMGGJEEDO.GECJFGCMPJG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DCFDAJIJFHB != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(DCFDAJIJFHB);
		}
		if (IAOOMKHPKAL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(IAOOMKHPKAL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EPOHKGEKGON);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DCFDAJIJFHB != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DCFDAJIJFHB);
		}
		if (IAOOMKHPKAL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IAOOMKHPKAL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
