using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JHHAHMDBFDO : IMessage<JHHAHMDBFDO>, IMessage, IEquatable<JHHAHMDBFDO>, IDeepCloneable<JHHAHMDBFDO>, IBufferMessage
{
	private static readonly MessageParser<JHHAHMDBFDO> MMNJJHHIGGP = new MessageParser<JHHAHMDBFDO>(() => new JHHAHMDBFDO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PLOHHEAIELE = 1;

	private uint LHKACMNAAFJ;

	public const int JPJMELAOKAH = 2;

	private uint EHJAEKKELBB;

	public const int NNCOGHCKDGP = 3;

	private bool BPBHFEONPJI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JHHAHMDBFDO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(165);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BMFHMIGDEGP
	{
		get
		{
			return LHKACMNAAFJ;
		}
		set
		{
			LHKACMNAAFJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JDBGOFKDANJ
	{
		get
		{
			return EHJAEKKELBB;
		}
		set
		{
			EHJAEKKELBB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool CHBJNOKBBNG
	{
		get
		{
			return BPBHFEONPJI;
		}
		set
		{
			BPBHFEONPJI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JHHAHMDBFDO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BMFHMIGDEGP != 0)
			{
				BMFHMIGDEGP = FAGMGGJEEDO.BMFHMIGDEGP;
			}
			if (FAGMGGJEEDO.JDBGOFKDANJ != 0)
			{
				JDBGOFKDANJ = FAGMGGJEEDO.JDBGOFKDANJ;
			}
			if (FAGMGGJEEDO.CHBJNOKBBNG)
			{
				CHBJNOKBBNG = FAGMGGJEEDO.CHBJNOKBBNG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BMFHMIGDEGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMFHMIGDEGP);
		}
		if (JDBGOFKDANJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JDBGOFKDANJ);
		}
		if (CHBJNOKBBNG)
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BMFHMIGDEGP != 0)
		{
			num ^= BMFHMIGDEGP.GetHashCode();
		}
		if (JDBGOFKDANJ != 0)
		{
			num ^= JDBGOFKDANJ.GetHashCode();
		}
		if (CHBJNOKBBNG)
		{
			num ^= CHBJNOKBBNG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BMFHMIGDEGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BMFHMIGDEGP);
		}
		if (JDBGOFKDANJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JDBGOFKDANJ);
		}
		if (CHBJNOKBBNG)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(CHBJNOKBBNG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JHHAHMDBFDO()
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
	public bool Equals(JHHAHMDBFDO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BMFHMIGDEGP != FAGMGGJEEDO.BMFHMIGDEGP)
		{
			return false;
		}
		if (JDBGOFKDANJ != FAGMGGJEEDO.JDBGOFKDANJ)
		{
			return false;
		}
		if (CHBJNOKBBNG != FAGMGGJEEDO.CHBJNOKBBNG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JHHAHMDBFDO Clone()
	{
		return new JHHAHMDBFDO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JHHAHMDBFDO(JHHAHMDBFDO FAGMGGJEEDO)
		: this()
	{
		LHKACMNAAFJ = FAGMGGJEEDO.LHKACMNAAFJ;
		EHJAEKKELBB = FAGMGGJEEDO.EHJAEKKELBB;
		BPBHFEONPJI = FAGMGGJEEDO.BPBHFEONPJI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JHHAHMDBFDO);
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
				BMFHMIGDEGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JDBGOFKDANJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CHBJNOKBBNG = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}
}
