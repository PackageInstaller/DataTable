using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IJOEPJHJOFJ : IMessage<IJOEPJHJOFJ>, IMessage, IEquatable<IJOEPJHJOFJ>, IDeepCloneable<IJOEPJHJOFJ>, IBufferMessage
{
	private static readonly MessageParser<IJOEPJHJOFJ> MMNJJHHIGGP = new MessageParser<IJOEPJHJOFJ>(() => new IJOEPJHJOFJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IEAHLCIAPEL = 1;

	private uint KAFIPENOOAF;

	public const int KLKPHAFPALG = 2;

	private uint ECPBALEEJBG;

	public const int KEOJMFMLGLM = 3;

	private uint EJOBJLAPMLH;

	public const int OFCEOPAEBHC = 4;

	private uint NIBODMGGLFC;

	public const int FONLCNPNFKO = 5;

	private uint MOBOGLPGJMH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IJOEPJHJOFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => CommandRoomReflection.Descriptor.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OIOGIAAKIGN
	{
		get
		{
			return KAFIPENOOAF;
		}
		set
		{
			KAFIPENOOAF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GDDPNOKPFNF
	{
		get
		{
			return ECPBALEEJBG;
		}
		set
		{
			ECPBALEEJBG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PIKDHGJEBFJ
	{
		get
		{
			return EJOBJLAPMLH;
		}
		set
		{
			EJOBJLAPMLH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KEDGOBGNKAH
	{
		get
		{
			return NIBODMGGLFC;
		}
		set
		{
			NIBODMGGLFC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OKKOOLHAJIJ
	{
		get
		{
			return MOBOGLPGJMH;
		}
		set
		{
			MOBOGLPGJMH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IJOEPJHJOFJ(IJOEPJHJOFJ FAGMGGJEEDO)
		: this()
	{
		KAFIPENOOAF = FAGMGGJEEDO.KAFIPENOOAF;
		ECPBALEEJBG = FAGMGGJEEDO.ECPBALEEJBG;
		EJOBJLAPMLH = FAGMGGJEEDO.EJOBJLAPMLH;
		NIBODMGGLFC = FAGMGGJEEDO.NIBODMGGLFC;
		MOBOGLPGJMH = FAGMGGJEEDO.MOBOGLPGJMH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IJOEPJHJOFJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OIOGIAAKIGN != 0)
		{
			num ^= OIOGIAAKIGN.GetHashCode();
		}
		if (GDDPNOKPFNF != 0)
		{
			num ^= GDDPNOKPFNF.GetHashCode();
		}
		if (PIKDHGJEBFJ != 0)
		{
			num ^= PIKDHGJEBFJ.GetHashCode();
		}
		if (KEDGOBGNKAH != 0)
		{
			num ^= KEDGOBGNKAH.GetHashCode();
		}
		if (OKKOOLHAJIJ != 0)
		{
			num ^= OKKOOLHAJIJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IJOEPJHJOFJ()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OIOGIAAKIGN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OIOGIAAKIGN);
		}
		if (GDDPNOKPFNF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GDDPNOKPFNF);
		}
		if (PIKDHGJEBFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PIKDHGJEBFJ);
		}
		if (KEDGOBGNKAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KEDGOBGNKAH);
		}
		if (OKKOOLHAJIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OKKOOLHAJIJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IJOEPJHJOFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OIOGIAAKIGN != FAGMGGJEEDO.OIOGIAAKIGN)
		{
			return false;
		}
		if (GDDPNOKPFNF != FAGMGGJEEDO.GDDPNOKPFNF)
		{
			return false;
		}
		if (PIKDHGJEBFJ != FAGMGGJEEDO.PIKDHGJEBFJ)
		{
			return false;
		}
		if (KEDGOBGNKAH != FAGMGGJEEDO.KEDGOBGNKAH)
		{
			return false;
		}
		if (OKKOOLHAJIJ != FAGMGGJEEDO.OKKOOLHAJIJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OIOGIAAKIGN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIOGIAAKIGN);
		}
		if (GDDPNOKPFNF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GDDPNOKPFNF);
		}
		if (PIKDHGJEBFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PIKDHGJEBFJ);
		}
		if (KEDGOBGNKAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KEDGOBGNKAH);
		}
		if (OKKOOLHAJIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OKKOOLHAJIJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IJOEPJHJOFJ Clone()
	{
		return new IJOEPJHJOFJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IJOEPJHJOFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OIOGIAAKIGN != 0)
			{
				OIOGIAAKIGN = FAGMGGJEEDO.OIOGIAAKIGN;
			}
			if (FAGMGGJEEDO.GDDPNOKPFNF != 0)
			{
				GDDPNOKPFNF = FAGMGGJEEDO.GDDPNOKPFNF;
			}
			if (FAGMGGJEEDO.PIKDHGJEBFJ != 0)
			{
				PIKDHGJEBFJ = FAGMGGJEEDO.PIKDHGJEBFJ;
			}
			if (FAGMGGJEEDO.KEDGOBGNKAH != 0)
			{
				KEDGOBGNKAH = FAGMGGJEEDO.KEDGOBGNKAH;
			}
			if (FAGMGGJEEDO.OKKOOLHAJIJ != 0)
			{
				OKKOOLHAJIJ = FAGMGGJEEDO.OKKOOLHAJIJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				OIOGIAAKIGN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GDDPNOKPFNF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PIKDHGJEBFJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				KEDGOBGNKAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OKKOOLHAJIJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
