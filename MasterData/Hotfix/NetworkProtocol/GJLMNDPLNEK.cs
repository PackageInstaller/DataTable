using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GJLMNDPLNEK : IMessage<GJLMNDPLNEK>, IMessage, IEquatable<GJLMNDPLNEK>, IDeepCloneable<GJLMNDPLNEK>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GJLMNDPLNEK> MMNJJHHIGGP = new MessageParser<GJLMNDPLNEK>(() => new GJLMNDPLNEK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AFIFDJNJODJ = 1;

	private uint IOKAECFPEIB;

	public const int BANAKEDLOEA = 2;

	private uint PLLLACDKHNI;

	public const int DLJPFLFEDKG = 3;

	private uint OJLHHNOMNFO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GJLMNDPLNEK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(180);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MJBLFKOOPJB
	{
		get
		{
			return IOKAECFPEIB;
		}
		set
		{
			IOKAECFPEIB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DMHCKOJOPNN
	{
		get
		{
			return PLLLACDKHNI;
		}
		set
		{
			PLLLACDKHNI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HJFGHNAKGIA
	{
		get
		{
			return OJLHHNOMNFO;
		}
		set
		{
			OJLHHNOMNFO = value;
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 29309u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MJBLFKOOPJB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJBLFKOOPJB);
		}
		if (DMHCKOJOPNN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMHCKOJOPNN);
		}
		if (HJFGHNAKGIA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HJFGHNAKGIA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GJLMNDPLNEK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MJBLFKOOPJB != 0)
			{
				MJBLFKOOPJB = FAGMGGJEEDO.MJBLFKOOPJB;
			}
			if (FAGMGGJEEDO.DMHCKOJOPNN != 0)
			{
				DMHCKOJOPNN = FAGMGGJEEDO.DMHCKOJOPNN;
			}
			if (FAGMGGJEEDO.HJFGHNAKGIA != 0)
			{
				HJFGHNAKGIA = FAGMGGJEEDO.HJFGHNAKGIA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MJBLFKOOPJB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MJBLFKOOPJB);
		}
		if (DMHCKOJOPNN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DMHCKOJOPNN);
		}
		if (HJFGHNAKGIA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HJFGHNAKGIA);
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
		return Equals(FAGMGGJEEDO as GJLMNDPLNEK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GJLMNDPLNEK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MJBLFKOOPJB != FAGMGGJEEDO.MJBLFKOOPJB)
		{
			return false;
		}
		if (DMHCKOJOPNN != FAGMGGJEEDO.DMHCKOJOPNN)
		{
			return false;
		}
		if (HJFGHNAKGIA != FAGMGGJEEDO.HJFGHNAKGIA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GJLMNDPLNEK(GJLMNDPLNEK FAGMGGJEEDO)
		: this()
	{
		IOKAECFPEIB = FAGMGGJEEDO.IOKAECFPEIB;
		PLLLACDKHNI = FAGMGGJEEDO.PLLLACDKHNI;
		OJLHHNOMNFO = FAGMGGJEEDO.OJLHHNOMNFO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GJLMNDPLNEK()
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
	public GJLMNDPLNEK Clone()
	{
		return new GJLMNDPLNEK(this);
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
				MJBLFKOOPJB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DMHCKOJOPNN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HJFGHNAKGIA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MJBLFKOOPJB != 0)
		{
			num ^= MJBLFKOOPJB.GetHashCode();
		}
		if (DMHCKOJOPNN != 0)
		{
			num ^= DMHCKOJOPNN.GetHashCode();
		}
		if (HJFGHNAKGIA != 0)
		{
			num ^= HJFGHNAKGIA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
