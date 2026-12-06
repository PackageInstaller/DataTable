using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class MAHBBKMLKKF : IMessage<MAHBBKMLKKF>, IMessage, IEquatable<MAHBBKMLKKF>, IDeepCloneable<MAHBBKMLKKF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MAHBBKMLKKF> MMNJJHHIGGP = new MessageParser<MAHBBKMLKKF>(() => new MAHBBKMLKKF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FDELAJOIECE = 1;

	private NNLLOONEAJN BFPNPOCNICF;

	public const int EBPKCGOHPKD = 2;

	private uint ADIGBNCLOPB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MAHBBKMLKKF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(9);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NNLLOONEAJN FFAHJOPCPBL
	{
		get
		{
			return BFPNPOCNICF;
		}
		set
		{
			BFPNPOCNICF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BFPNPOCNICF != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(FFAHJOPCPBL);
		}
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MAHBBKMLKKF Clone()
	{
		return new MAHBBKMLKKF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MAHBBKMLKKF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BFPNPOCNICF != null)
		{
			if (BFPNPOCNICF == null)
			{
				FFAHJOPCPBL = new NNLLOONEAJN();
			}
			FFAHJOPCPBL.MergeFrom(FAGMGGJEEDO.FFAHJOPCPBL);
		}
		if (FAGMGGJEEDO.PFINJNBFBFG != 0)
		{
			PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BFPNPOCNICF != null)
		{
			num ^= FFAHJOPCPBL.GetHashCode();
		}
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MAHBBKMLKKF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(FFAHJOPCPBL, FAGMGGJEEDO.FFAHJOPCPBL))
		{
			return false;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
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
			case 10u:
				if (BFPNPOCNICF == null)
				{
					FFAHJOPCPBL = new NNLLOONEAJN();
				}
				NJLELAOLJLP.ReadMessage(FFAHJOPCPBL);
				break;
			case 16u:
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MAHBBKMLKKF()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 23104u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BFPNPOCNICF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FFAHJOPCPBL);
		}
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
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
		return Equals(FAGMGGJEEDO as MAHBBKMLKKF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MAHBBKMLKKF(MAHBBKMLKKF FAGMGGJEEDO)
		: this()
	{
		BFPNPOCNICF = ((FAGMGGJEEDO.BFPNPOCNICF != null) ? FAGMGGJEEDO.BFPNPOCNICF.Clone() : null);
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
