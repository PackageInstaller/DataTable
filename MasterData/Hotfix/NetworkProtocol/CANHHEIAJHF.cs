using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CANHHEIAJHF : IMessage<CANHHEIAJHF>, IMessage, IEquatable<CANHHEIAJHF>, IDeepCloneable<CANHHEIAJHF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CANHHEIAJHF> MMNJJHHIGGP = new MessageParser<CANHHEIAJHF>(() => new CANHHEIAJHF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AKKEFFMBFKG = 1;

	private uint PPGIDNMIKCH;

	public const int DDIJNHBNMIE = 2;

	private uint NECJGKJGDDP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CANHHEIAJHF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(60);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BLLGIOPEADJ
	{
		get
		{
			return PPGIDNMIKCH;
		}
		set
		{
			PPGIDNMIKCH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DCJEEPFNCAC
	{
		get
		{
			return NECJGKJGDDP;
		}
		set
		{
			NECJGKJGDDP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CANHHEIAJHF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CANHHEIAJHF()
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

	public uint KGGCAEPMFHB()
	{
		return 10337u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CANHHEIAJHF Clone()
	{
		return new CANHHEIAJHF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CANHHEIAJHF(CANHHEIAJHF FAGMGGJEEDO)
		: this()
	{
		PPGIDNMIKCH = FAGMGGJEEDO.PPGIDNMIKCH;
		NECJGKJGDDP = FAGMGGJEEDO.NECJGKJGDDP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BLLGIOPEADJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLLGIOPEADJ);
		}
		if (DCJEEPFNCAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCJEEPFNCAC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CANHHEIAJHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BLLGIOPEADJ != 0)
			{
				BLLGIOPEADJ = FAGMGGJEEDO.BLLGIOPEADJ;
			}
			if (FAGMGGJEEDO.DCJEEPFNCAC != 0)
			{
				DCJEEPFNCAC = FAGMGGJEEDO.DCJEEPFNCAC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				BLLGIOPEADJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DCJEEPFNCAC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CANHHEIAJHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BLLGIOPEADJ != FAGMGGJEEDO.BLLGIOPEADJ)
		{
			return false;
		}
		if (DCJEEPFNCAC != FAGMGGJEEDO.DCJEEPFNCAC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BLLGIOPEADJ != 0)
		{
			num ^= BLLGIOPEADJ.GetHashCode();
		}
		if (DCJEEPFNCAC != 0)
		{
			num ^= DCJEEPFNCAC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BLLGIOPEADJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BLLGIOPEADJ);
		}
		if (DCJEEPFNCAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DCJEEPFNCAC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
