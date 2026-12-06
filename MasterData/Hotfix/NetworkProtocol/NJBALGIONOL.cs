using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NJBALGIONOL : IMessage<NJBALGIONOL>, IMessage, IEquatable<NJBALGIONOL>, IDeepCloneable<NJBALGIONOL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NJBALGIONOL> MMNJJHHIGGP = new MessageParser<NJBALGIONOL>(() => new NJBALGIONOL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FMCKGLHHKBL = 1;

	private ulong OHMJJAHNLNE;

	public const int MHILPFABHBL = 2;

	private uint BPDPAHGAMHE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NJBALGIONOL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FriendReflection.Descriptor.MessageTypes.get_Item(12);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong GOOBACAAFPH
	{
		get
		{
			return OHMJJAHNLNE;
		}
		set
		{
			OHMJJAHNLNE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HMEDAKMGFPC
	{
		get
		{
			return BPDPAHGAMHE;
		}
		set
		{
			BPDPAHGAMHE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GOOBACAAFPH != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GOOBACAAFPH);
		}
		if (HMEDAKMGFPC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HMEDAKMGFPC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NJBALGIONOL Clone()
	{
		return new NJBALGIONOL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GOOBACAAFPH != 0L)
		{
			num ^= GOOBACAAFPH.GetHashCode();
		}
		if (HMEDAKMGFPC != 0)
		{
			num ^= HMEDAKMGFPC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NJBALGIONOL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GOOBACAAFPH != FAGMGGJEEDO.GOOBACAAFPH)
		{
			return false;
		}
		if (HMEDAKMGFPC != FAGMGGJEEDO.HMEDAKMGFPC)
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
	public NJBALGIONOL(NJBALGIONOL FAGMGGJEEDO)
		: this()
	{
		OHMJJAHNLNE = FAGMGGJEEDO.OHMJJAHNLNE;
		BPDPAHGAMHE = FAGMGGJEEDO.BPDPAHGAMHE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 10609u;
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
				GOOBACAAFPH = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				HMEDAKMGFPC = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GOOBACAAFPH != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(GOOBACAAFPH);
		}
		if (HMEDAKMGFPC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HMEDAKMGFPC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NJBALGIONOL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GOOBACAAFPH != 0L)
			{
				GOOBACAAFPH = FAGMGGJEEDO.GOOBACAAFPH;
			}
			if (FAGMGGJEEDO.HMEDAKMGFPC != 0)
			{
				HMEDAKMGFPC = FAGMGGJEEDO.HMEDAKMGFPC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NJBALGIONOL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NJBALGIONOL()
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
}
