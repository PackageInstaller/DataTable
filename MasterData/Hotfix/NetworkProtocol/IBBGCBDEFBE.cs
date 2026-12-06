using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IBBGCBDEFBE : IMessage<IBBGCBDEFBE>, IMessage, IEquatable<IBBGCBDEFBE>, IDeepCloneable<IBBGCBDEFBE>, IBufferMessage
{
	private static readonly MessageParser<IBBGCBDEFBE> MMNJJHHIGGP = new MessageParser<IBBGCBDEFBE>(() => new IBBGCBDEFBE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IIAGGADAOGG = 1;

	private long CFAEOJCHKFF;

	public const int ENIFAOCLBDK = 2;

	private int BJNHAMIKDAA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IBBGCBDEFBE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MPBGKOFLLMF.AJBGJDMNCDO.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public int CINAOLEKINO
	{
		get
		{
			return BJNHAMIKDAA;
		}
		set
		{
			BJNHAMIKDAA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IEBJBCIMBDM != 0L)
		{
			num ^= IEBJBCIMBDM.GetHashCode();
		}
		if (CINAOLEKINO != 0)
		{
			num ^= CINAOLEKINO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IBBGCBDEFBE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
			case 16u:
				CINAOLEKINO = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IBBGCBDEFBE FAGMGGJEEDO)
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
		if (CINAOLEKINO != FAGMGGJEEDO.CINAOLEKINO)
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
	public IBBGCBDEFBE()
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
	public int CalculateSize()
	{
		int num = 0;
		if (IEBJBCIMBDM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IEBJBCIMBDM);
		}
		if (CINAOLEKINO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CINAOLEKINO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
		if (CINAOLEKINO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(CINAOLEKINO);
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
	public void MergeFrom(IBBGCBDEFBE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IEBJBCIMBDM != 0L)
			{
				IEBJBCIMBDM = FAGMGGJEEDO.IEBJBCIMBDM;
			}
			if (FAGMGGJEEDO.CINAOLEKINO != 0)
			{
				CINAOLEKINO = FAGMGGJEEDO.CINAOLEKINO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IBBGCBDEFBE Clone()
	{
		return new IBBGCBDEFBE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IBBGCBDEFBE(IBBGCBDEFBE FAGMGGJEEDO)
		: this()
	{
		CFAEOJCHKFF = FAGMGGJEEDO.CFAEOJCHKFF;
		BJNHAMIKDAA = FAGMGGJEEDO.BJNHAMIKDAA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
