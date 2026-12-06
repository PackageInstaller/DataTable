using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JLBGPCILKJM : IMessage<JLBGPCILKJM>, IMessage, IEquatable<JLBGPCILKJM>, IDeepCloneable<JLBGPCILKJM>, IBufferMessage
{
	private static readonly MessageParser<JLBGPCILKJM> MMNJJHHIGGP = new MessageParser<JLBGPCILKJM>(() => new JLBGPCILKJM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EEGMOAAGOMA = 1;

	private uint EKLHBHHEEEM;

	public const int MCPNILBCBOL = 2;

	private uint KKEDDKKMKGM;

	public const int PMBJCBLFLMO = 3;

	private uint GIHGCFLHMCI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JLBGPCILKJM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(91);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DCPIPPLDOFG
	{
		get
		{
			return EKLHBHHEEEM;
		}
		set
		{
			EKLHBHHEEEM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GLJLBHANFMN
	{
		get
		{
			return KKEDDKKMKGM;
		}
		set
		{
			KKEDDKKMKGM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IPIELHKIDEG
	{
		get
		{
			return GIHGCFLHMCI;
		}
		set
		{
			GIHGCFLHMCI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (DCPIPPLDOFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCPIPPLDOFG);
		}
		if (GLJLBHANFMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GLJLBHANFMN);
		}
		if (IPIELHKIDEG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IPIELHKIDEG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JLBGPCILKJM);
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
				DCPIPPLDOFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GLJLBHANFMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IPIELHKIDEG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JLBGPCILKJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DCPIPPLDOFG != FAGMGGJEEDO.DCPIPPLDOFG)
		{
			return false;
		}
		if (GLJLBHANFMN != FAGMGGJEEDO.GLJLBHANFMN)
		{
			return false;
		}
		if (IPIELHKIDEG != FAGMGGJEEDO.IPIELHKIDEG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JLBGPCILKJM()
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
	public JLBGPCILKJM(JLBGPCILKJM FAGMGGJEEDO)
		: this()
	{
		EKLHBHHEEEM = FAGMGGJEEDO.EKLHBHHEEEM;
		KKEDDKKMKGM = FAGMGGJEEDO.KKEDDKKMKGM;
		GIHGCFLHMCI = FAGMGGJEEDO.GIHGCFLHMCI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JLBGPCILKJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DCPIPPLDOFG != 0)
			{
				DCPIPPLDOFG = FAGMGGJEEDO.DCPIPPLDOFG;
			}
			if (FAGMGGJEEDO.GLJLBHANFMN != 0)
			{
				GLJLBHANFMN = FAGMGGJEEDO.GLJLBHANFMN;
			}
			if (FAGMGGJEEDO.IPIELHKIDEG != 0)
			{
				IPIELHKIDEG = FAGMGGJEEDO.IPIELHKIDEG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JLBGPCILKJM Clone()
	{
		return new JLBGPCILKJM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (DCPIPPLDOFG != 0)
		{
			num ^= DCPIPPLDOFG.GetHashCode();
		}
		if (GLJLBHANFMN != 0)
		{
			num ^= GLJLBHANFMN.GetHashCode();
		}
		if (IPIELHKIDEG != 0)
		{
			num ^= IPIELHKIDEG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DCPIPPLDOFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DCPIPPLDOFG);
		}
		if (GLJLBHANFMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GLJLBHANFMN);
		}
		if (IPIELHKIDEG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IPIELHKIDEG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
