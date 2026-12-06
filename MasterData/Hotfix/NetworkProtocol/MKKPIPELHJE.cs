using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MKKPIPELHJE : IMessage<MKKPIPELHJE>, IMessage, IEquatable<MKKPIPELHJE>, IDeepCloneable<MKKPIPELHJE>, IBufferMessage
{
	private static readonly MessageParser<MKKPIPELHJE> MMNJJHHIGGP = new MessageParser<MKKPIPELHJE>(() => new MKKPIPELHJE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IIAGGADAOGG = 1;

	private long CFAEOJCHKFF;

	public const int DFAOPCIEPAD = 2;

	private int PDHLCCCAFCA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MKKPIPELHJE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MPBGKOFLLMF.AJBGJDMNCDO.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public int FFCLOAENFID
	{
		get
		{
			return PDHLCCCAFCA;
		}
		set
		{
			PDHLCCCAFCA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IEBJBCIMBDM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(IEBJBCIMBDM);
		}
		if (FFCLOAENFID != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(FFCLOAENFID);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				FFCLOAENFID = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MKKPIPELHJE()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MKKPIPELHJE);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
		if (FFCLOAENFID != 0)
		{
			num ^= FFCLOAENFID.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MKKPIPELHJE(MKKPIPELHJE FAGMGGJEEDO)
		: this()
	{
		CFAEOJCHKFF = FAGMGGJEEDO.CFAEOJCHKFF;
		PDHLCCCAFCA = FAGMGGJEEDO.PDHLCCCAFCA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (FFCLOAENFID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FFCLOAENFID);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MKKPIPELHJE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IEBJBCIMBDM != 0L)
			{
				IEBJBCIMBDM = FAGMGGJEEDO.IEBJBCIMBDM;
			}
			if (FAGMGGJEEDO.FFCLOAENFID != 0)
			{
				FFCLOAENFID = FAGMGGJEEDO.FFCLOAENFID;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MKKPIPELHJE FAGMGGJEEDO)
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
		if (FFCLOAENFID != FAGMGGJEEDO.FFCLOAENFID)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MKKPIPELHJE Clone()
	{
		return new MKKPIPELHJE(this);
	}
}
