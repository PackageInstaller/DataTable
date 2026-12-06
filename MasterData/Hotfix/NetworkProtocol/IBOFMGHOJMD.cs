using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IBOFMGHOJMD : IMessage<IBOFMGHOJMD>, IMessage, IEquatable<IBOFMGHOJMD>, IDeepCloneable<IBOFMGHOJMD>, IBufferMessage
{
	private static readonly MessageParser<IBOFMGHOJMD> MMNJJHHIGGP = new MessageParser<IBOFMGHOJMD>(() => new IBOFMGHOJMD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KNPLGCJIAMO = 1;

	private ulong FNBDIEJNGMI;

	public const int AHDANHEDOIG = 2;

	private uint ACHIJLKOEGO;

	public const int EBFAFJNFHHE = 3;

	private uint MKPCNFGOCHB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IBOFMGHOJMD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RoomReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong IDCDOBMGOKG
	{
		get
		{
			return FNBDIEJNGMI;
		}
		set
		{
			FNBDIEJNGMI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OFDHGCNOHGB
	{
		get
		{
			return ACHIJLKOEGO;
		}
		set
		{
			ACHIJLKOEGO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MJFKFDBMJDM
	{
		get
		{
			return MKPCNFGOCHB;
		}
		set
		{
			MKPCNFGOCHB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IBOFMGHOJMD Clone()
	{
		return new IBOFMGHOJMD(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IBOFMGHOJMD()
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
	public int CalculateSize()
	{
		int num = 0;
		if (IDCDOBMGOKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IDCDOBMGOKG);
		}
		if (OFDHGCNOHGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OFDHGCNOHGB);
		}
		if (MJFKFDBMJDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJFKFDBMJDM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				OFDHGCNOHGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MJFKFDBMJDM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IDCDOBMGOKG != 0L)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (OFDHGCNOHGB != 0)
		{
			num ^= OFDHGCNOHGB.GetHashCode();
		}
		if (MJFKFDBMJDM != 0)
		{
			num ^= MJFKFDBMJDM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IBOFMGHOJMD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IBOFMGHOJMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (OFDHGCNOHGB != FAGMGGJEEDO.OFDHGCNOHGB)
		{
			return false;
		}
		if (MJFKFDBMJDM != FAGMGGJEEDO.MJFKFDBMJDM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IDCDOBMGOKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(IDCDOBMGOKG);
		}
		if (OFDHGCNOHGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OFDHGCNOHGB);
		}
		if (MJFKFDBMJDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MJFKFDBMJDM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IBOFMGHOJMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IDCDOBMGOKG != 0L)
			{
				IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
			}
			if (FAGMGGJEEDO.OFDHGCNOHGB != 0)
			{
				OFDHGCNOHGB = FAGMGGJEEDO.OFDHGCNOHGB;
			}
			if (FAGMGGJEEDO.MJFKFDBMJDM != 0)
			{
				MJFKFDBMJDM = FAGMGGJEEDO.MJFKFDBMJDM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IBOFMGHOJMD(IBOFMGHOJMD FAGMGGJEEDO)
		: this()
	{
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		ACHIJLKOEGO = FAGMGGJEEDO.ACHIJLKOEGO;
		MKPCNFGOCHB = FAGMGGJEEDO.MKPCNFGOCHB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
