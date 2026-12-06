using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LFCIOMCHGAK : IMessage<LFCIOMCHGAK>, IMessage, IEquatable<LFCIOMCHGAK>, IDeepCloneable<LFCIOMCHGAK>, IBufferMessage
{
	private static readonly MessageParser<LFCIOMCHGAK> MMNJJHHIGGP = new MessageParser<LFCIOMCHGAK>(() => new LFCIOMCHGAK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CNIPODJKHHP = 1;

	private uint JBIJDBGMFDG;

	public const int JIKLCHCLMCD = 2;

	private ulong GPPIGNMINGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LFCIOMCHGAK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(39);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LHLFAGFGPJG
	{
		get
		{
			return JBIJDBGMFDG;
		}
		set
		{
			JBIJDBGMFDG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong IFHJCGMKEPH
	{
		get
		{
			return GPPIGNMINGP;
		}
		set
		{
			GPPIGNMINGP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				LHLFAGFGPJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				IFHJCGMKEPH = NJLELAOLJLP.ReadUInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (LHLFAGFGPJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHLFAGFGPJG);
		}
		if (IFHJCGMKEPH != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IFHJCGMKEPH);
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
		if (LHLFAGFGPJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LHLFAGFGPJG);
		}
		if (IFHJCGMKEPH != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(IFHJCGMKEPH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LFCIOMCHGAK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LHLFAGFGPJG != 0)
			{
				LHLFAGFGPJG = FAGMGGJEEDO.LHLFAGFGPJG;
			}
			if (FAGMGGJEEDO.IFHJCGMKEPH != 0L)
			{
				IFHJCGMKEPH = FAGMGGJEEDO.IFHJCGMKEPH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LFCIOMCHGAK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LFCIOMCHGAK Clone()
	{
		return new LFCIOMCHGAK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (LHLFAGFGPJG != 0)
		{
			num ^= LHLFAGFGPJG.GetHashCode();
		}
		if (IFHJCGMKEPH != 0L)
		{
			num ^= IFHJCGMKEPH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LFCIOMCHGAK()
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
	public LFCIOMCHGAK(LFCIOMCHGAK FAGMGGJEEDO)
		: this()
	{
		JBIJDBGMFDG = FAGMGGJEEDO.JBIJDBGMFDG;
		GPPIGNMINGP = FAGMGGJEEDO.GPPIGNMINGP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LFCIOMCHGAK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LHLFAGFGPJG != FAGMGGJEEDO.LHLFAGFGPJG)
		{
			return false;
		}
		if (IFHJCGMKEPH != FAGMGGJEEDO.IFHJCGMKEPH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
