using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IAFLLAANEHK : IMessage<IAFLLAANEHK>, IMessage, IEquatable<IAFLLAANEHK>, IDeepCloneable<IAFLLAANEHK>, IBufferMessage
{
	private static readonly MessageParser<IAFLLAANEHK> MMNJJHHIGGP = new MessageParser<IAFLLAANEHK>(() => new IAFLLAANEHK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GDDFJECGCPK = 1;

	private uint AAFIMEPEPNO;

	public const int HJDDPEEEFAL = 2;

	private uint OIKOMPNLDFO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IAFLLAANEHK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(19);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PGMOIKJCLIL
	{
		get
		{
			return AAFIMEPEPNO;
		}
		set
		{
			AAFIMEPEPNO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JLDPDJBKKDH
	{
		get
		{
			return OIKOMPNLDFO;
		}
		set
		{
			OIKOMPNLDFO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PGMOIKJCLIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PGMOIKJCLIL);
		}
		if (JLDPDJBKKDH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JLDPDJBKKDH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IAFLLAANEHK Clone()
	{
		return new IAFLLAANEHK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IAFLLAANEHK()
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
	public IAFLLAANEHK(IAFLLAANEHK FAGMGGJEEDO)
		: this()
	{
		AAFIMEPEPNO = FAGMGGJEEDO.AAFIMEPEPNO;
		OIKOMPNLDFO = FAGMGGJEEDO.OIKOMPNLDFO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PGMOIKJCLIL != 0)
		{
			num ^= PGMOIKJCLIL.GetHashCode();
		}
		if (JLDPDJBKKDH != 0)
		{
			num ^= JLDPDJBKKDH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IAFLLAANEHK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PGMOIKJCLIL != FAGMGGJEEDO.PGMOIKJCLIL)
		{
			return false;
		}
		if (JLDPDJBKKDH != FAGMGGJEEDO.JLDPDJBKKDH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				PGMOIKJCLIL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JLDPDJBKKDH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PGMOIKJCLIL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PGMOIKJCLIL);
		}
		if (JLDPDJBKKDH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JLDPDJBKKDH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IAFLLAANEHK);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IAFLLAANEHK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PGMOIKJCLIL != 0)
			{
				PGMOIKJCLIL = FAGMGGJEEDO.PGMOIKJCLIL;
			}
			if (FAGMGGJEEDO.JLDPDJBKKDH != 0)
			{
				JLDPDJBKKDH = FAGMGGJEEDO.JLDPDJBKKDH;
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
}
