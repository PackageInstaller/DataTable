using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HJIHCKOALGH : IMessage<HJIHCKOALGH>, IMessage, IEquatable<HJIHCKOALGH>, IDeepCloneable<HJIHCKOALGH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HJIHCKOALGH> MMNJJHHIGGP = new MessageParser<HJIHCKOALGH>(() => new HJIHCKOALGH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int MPKIHENHNJL = 2;

	private uint MDLNFMENDOM;

	public const int DGKELINAJGE = 3;

	private uint EGBOHIFPMME;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HJIHCKOALGH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LoveReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FAPKFNKKECK
	{
		get
		{
			return MDLNFMENDOM;
		}
		set
		{
			MDLNFMENDOM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AOOEAKNIMKB
	{
		get
		{
			return EGBOHIFPMME;
		}
		set
		{
			EGBOHIFPMME = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HJIHCKOALGH()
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
	public void MergeFrom(HJIHCKOALGH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.FAPKFNKKECK != 0)
			{
				FAPKFNKKECK = FAGMGGJEEDO.FAPKFNKKECK;
			}
			if (FAGMGGJEEDO.AOOEAKNIMKB != 0)
			{
				AOOEAKNIMKB = FAGMGGJEEDO.AOOEAKNIMKB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (FAPKFNKKECK != 0)
		{
			num ^= FAPKFNKKECK.GetHashCode();
		}
		if (AOOEAKNIMKB != 0)
		{
			num ^= AOOEAKNIMKB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (FAPKFNKKECK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FAPKFNKKECK);
		}
		if (AOOEAKNIMKB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AOOEAKNIMKB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HJIHCKOALGH Clone()
	{
		return new HJIHCKOALGH(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 21805u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HJIHCKOALGH(HJIHCKOALGH FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		MDLNFMENDOM = FAGMGGJEEDO.MDLNFMENDOM;
		EGBOHIFPMME = FAGMGGJEEDO.EGBOHIFPMME;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HJIHCKOALGH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (FAPKFNKKECK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FAPKFNKKECK);
		}
		if (AOOEAKNIMKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(AOOEAKNIMKB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public bool Equals(HJIHCKOALGH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (FAPKFNKKECK != FAGMGGJEEDO.FAPKFNKKECK)
		{
			return false;
		}
		if (AOOEAKNIMKB != FAGMGGJEEDO.AOOEAKNIMKB)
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FAPKFNKKECK = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				AOOEAKNIMKB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
