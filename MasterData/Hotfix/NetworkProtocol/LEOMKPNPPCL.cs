using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LEOMKPNPPCL : IMessage<LEOMKPNPPCL>, IMessage, IEquatable<LEOMKPNPPCL>, IDeepCloneable<LEOMKPNPPCL>, IBufferMessage
{
	private static readonly MessageParser<LEOMKPNPPCL> MMNJJHHIGGP = new MessageParser<LEOMKPNPPCL>(() => new LEOMKPNPPCL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int APPCNHIAOOB = 1;

	private uint CHLPEMACGHG;

	public const int NODEIGFCJKJ = 2;

	private uint BKOOKBMNLEK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LEOMKPNPPCL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(195);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DOCGCHJBFPP
	{
		get
		{
			return CHLPEMACGHG;
		}
		set
		{
			CHLPEMACGHG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EPPHJOFLFOC
	{
		get
		{
			return BKOOKBMNLEK;
		}
		set
		{
			BKOOKBMNLEK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (DOCGCHJBFPP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DOCGCHJBFPP);
		}
		if (EPPHJOFLFOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EPPHJOFLFOC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LEOMKPNPPCL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DOCGCHJBFPP != FAGMGGJEEDO.DOCGCHJBFPP)
		{
			return false;
		}
		if (EPPHJOFLFOC != FAGMGGJEEDO.EPPHJOFLFOC)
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
				DOCGCHJBFPP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				EPPHJOFLFOC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DOCGCHJBFPP != 0)
		{
			num ^= DOCGCHJBFPP.GetHashCode();
		}
		if (EPPHJOFLFOC != 0)
		{
			num ^= EPPHJOFLFOC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LEOMKPNPPCL()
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LEOMKPNPPCL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DOCGCHJBFPP != 0)
			{
				DOCGCHJBFPP = FAGMGGJEEDO.DOCGCHJBFPP;
			}
			if (FAGMGGJEEDO.EPPHJOFLFOC != 0)
			{
				EPPHJOFLFOC = FAGMGGJEEDO.EPPHJOFLFOC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LEOMKPNPPCL Clone()
	{
		return new LEOMKPNPPCL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LEOMKPNPPCL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DOCGCHJBFPP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DOCGCHJBFPP);
		}
		if (EPPHJOFLFOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EPPHJOFLFOC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LEOMKPNPPCL(LEOMKPNPPCL FAGMGGJEEDO)
		: this()
	{
		CHLPEMACGHG = FAGMGGJEEDO.CHLPEMACGHG;
		BKOOKBMNLEK = FAGMGGJEEDO.BKOOKBMNLEK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
