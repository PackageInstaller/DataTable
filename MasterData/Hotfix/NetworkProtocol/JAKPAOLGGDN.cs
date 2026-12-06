using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JAKPAOLGGDN : IMessage<JAKPAOLGGDN>, IMessage, IEquatable<JAKPAOLGGDN>, IDeepCloneable<JAKPAOLGGDN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JAKPAOLGGDN> MMNJJHHIGGP = new MessageParser<JAKPAOLGGDN>(() => new JAKPAOLGGDN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EAHHLJDAFEA = 1;

	private ulong MIBNDIKLGOF;

	public const int FEJFEAGIMNC = 2;

	private bool CPHCHKPMNEA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JAKPAOLGGDN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(40);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong GAHPMJJMKDD
	{
		get
		{
			return MIBNDIKLGOF;
		}
		set
		{
			MIBNDIKLGOF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IGFGNFPOPFL
	{
		get
		{
			return CPHCHKPMNEA;
		}
		set
		{
			CPHCHKPMNEA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GAHPMJJMKDD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(GAHPMJJMKDD);
		}
		if (IGFGNFPOPFL)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(IGFGNFPOPFL);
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
	public int CalculateSize()
	{
		int num = 0;
		if (GAHPMJJMKDD != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GAHPMJJMKDD);
		}
		if (IGFGNFPOPFL)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JAKPAOLGGDN);
	}

	public uint KGGCAEPMFHB()
	{
		return 21938u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JAKPAOLGGDN Clone()
	{
		return new JAKPAOLGGDN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JAKPAOLGGDN(JAKPAOLGGDN FAGMGGJEEDO)
		: this()
	{
		MIBNDIKLGOF = FAGMGGJEEDO.MIBNDIKLGOF;
		CPHCHKPMNEA = FAGMGGJEEDO.CPHCHKPMNEA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				GAHPMJJMKDD = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				IGFGNFPOPFL = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JAKPAOLGGDN()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (GAHPMJJMKDD != 0L)
		{
			num ^= GAHPMJJMKDD.GetHashCode();
		}
		if (IGFGNFPOPFL)
		{
			num ^= IGFGNFPOPFL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
	public bool Equals(JAKPAOLGGDN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GAHPMJJMKDD != FAGMGGJEEDO.GAHPMJJMKDD)
		{
			return false;
		}
		if (IGFGNFPOPFL != FAGMGGJEEDO.IGFGNFPOPFL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JAKPAOLGGDN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GAHPMJJMKDD != 0L)
			{
				GAHPMJJMKDD = FAGMGGJEEDO.GAHPMJJMKDD;
			}
			if (FAGMGGJEEDO.IGFGNFPOPFL)
			{
				IGFGNFPOPFL = FAGMGGJEEDO.IGFGNFPOPFL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
