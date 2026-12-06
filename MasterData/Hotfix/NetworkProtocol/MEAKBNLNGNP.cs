using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class MEAKBNLNGNP : IMessage<MEAKBNLNGNP>, IMessage, IEquatable<MEAKBNLNGNP>, IDeepCloneable<MEAKBNLNGNP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MEAKBNLNGNP> MMNJJHHIGGP = new MessageParser<MEAKBNLNGNP>(() => new MEAKBNLNGNP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFFMBDJNKKP = 1;

	private uint EACCAJKCJAG;

	public const int HJBJNINBLDH = 2;

	private uint CKJADDOFCEI;

	public const int PDLHBMFNPMA = 3;

	private uint BJMMJGDELPG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MEAKBNLNGNP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(47);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FFEKGHBPMJC
	{
		get
		{
			return CKJADDOFCEI;
		}
		set
		{
			CKJADDOFCEI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FEGGCIHBOAC
	{
		get
		{
			return BJMMJGDELPG;
		}
		set
		{
			BJMMJGDELPG = value;
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 26035u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MEAKBNLNGNP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NEHAAJCANMG != 0)
			{
				NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
			}
			if (FAGMGGJEEDO.FFEKGHBPMJC != 0)
			{
				FFEKGHBPMJC = FAGMGGJEEDO.FFEKGHBPMJC;
			}
			if (FAGMGGJEEDO.FEGGCIHBOAC != 0)
			{
				FEGGCIHBOAC = FAGMGGJEEDO.FEGGCIHBOAC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (FFEKGHBPMJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FFEKGHBPMJC);
		}
		if (FEGGCIHBOAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FEGGCIHBOAC);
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
		return Equals(FAGMGGJEEDO as MEAKBNLNGNP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MEAKBNLNGNP(MEAKBNLNGNP FAGMGGJEEDO)
		: this()
	{
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		CKJADDOFCEI = FAGMGGJEEDO.CKJADDOFCEI;
		BJMMJGDELPG = FAGMGGJEEDO.BJMMJGDELPG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MEAKBNLNGNP Clone()
	{
		return new MEAKBNLNGNP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MEAKBNLNGNP()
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
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FFEKGHBPMJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FEGGCIHBOAC = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (FFEKGHBPMJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FFEKGHBPMJC);
		}
		if (FEGGCIHBOAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FEGGCIHBOAC);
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
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (FFEKGHBPMJC != 0)
		{
			num ^= FFEKGHBPMJC.GetHashCode();
		}
		if (FEGGCIHBOAC != 0)
		{
			num ^= FEGGCIHBOAC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(MEAKBNLNGNP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (FFEKGHBPMJC != FAGMGGJEEDO.FFEKGHBPMJC)
		{
			return false;
		}
		if (FEGGCIHBOAC != FAGMGGJEEDO.FEGGCIHBOAC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
