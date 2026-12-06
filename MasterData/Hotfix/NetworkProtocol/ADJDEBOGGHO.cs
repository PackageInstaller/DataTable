using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ADJDEBOGGHO : IMessage<ADJDEBOGGHO>, IMessage, IEquatable<ADJDEBOGGHO>, IDeepCloneable<ADJDEBOGGHO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ADJDEBOGGHO> MMNJJHHIGGP = new MessageParser<ADJDEBOGGHO>(() => new ADJDEBOGGHO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BJLKPLNFNCF = 1;

	private uint CHEOGCEDCOC;

	public const int ANCKBDDLBAH = 2;

	private bool HCPDBCCPBPA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ADJDEBOGGHO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(53);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HLGOBEKGCCA
	{
		get
		{
			return CHEOGCEDCOC;
		}
		set
		{
			CHEOGCEDCOC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool PGGIPMNNIKI
	{
		get
		{
			return HCPDBCCPBPA;
		}
		set
		{
			HCPDBCCPBPA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ADJDEBOGGHO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HLGOBEKGCCA != FAGMGGJEEDO.HLGOBEKGCCA)
		{
			return false;
		}
		if (PGGIPMNNIKI != FAGMGGJEEDO.PGGIPMNNIKI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ADJDEBOGGHO(ADJDEBOGGHO FAGMGGJEEDO)
		: this()
	{
		CHEOGCEDCOC = FAGMGGJEEDO.CHEOGCEDCOC;
		HCPDBCCPBPA = FAGMGGJEEDO.HCPDBCCPBPA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 10328u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HLGOBEKGCCA != 0)
		{
			num ^= HLGOBEKGCCA.GetHashCode();
		}
		if (PGGIPMNNIKI)
		{
			num ^= PGGIPMNNIKI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ADJDEBOGGHO Clone()
	{
		return new ADJDEBOGGHO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ADJDEBOGGHO()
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
		return Equals(FAGMGGJEEDO as ADJDEBOGGHO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HLGOBEKGCCA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HLGOBEKGCCA);
		}
		if (PGGIPMNNIKI)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(PGGIPMNNIKI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HLGOBEKGCCA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HLGOBEKGCCA);
		}
		if (PGGIPMNNIKI)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ADJDEBOGGHO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HLGOBEKGCCA != 0)
			{
				HLGOBEKGCCA = FAGMGGJEEDO.HLGOBEKGCCA;
			}
			if (FAGMGGJEEDO.PGGIPMNNIKI)
			{
				PGGIPMNNIKI = FAGMGGJEEDO.PGGIPMNNIKI;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				HLGOBEKGCCA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PGGIPMNNIKI = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}
}
