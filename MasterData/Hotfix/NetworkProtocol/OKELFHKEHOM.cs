using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class OKELFHKEHOM : IMessage<OKELFHKEHOM>, IMessage, IEquatable<OKELFHKEHOM>, IDeepCloneable<OKELFHKEHOM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<OKELFHKEHOM> MMNJJHHIGGP = new MessageParser<OKELFHKEHOM>(() => new OKELFHKEHOM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BJLKPLNFNCF = 1;

	private uint CHEOGCEDCOC;

	public const int PBANLOLIHBA = 2;

	private uint DDPIBCGKNPO;

	public const int DKAMLGPCAON = 3;

	private bool DFOPBLMJJKN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OKELFHKEHOM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(57);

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
	public uint LIIDPALFCAF
	{
		get
		{
			return DDPIBCGKNPO;
		}
		set
		{
			DDPIBCGKNPO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool HGOLLIJAOMA
	{
		get
		{
			return DFOPBLMJJKN;
		}
		set
		{
			DFOPBLMJJKN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OKELFHKEHOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HLGOBEKGCCA != 0)
			{
				HLGOBEKGCCA = FAGMGGJEEDO.HLGOBEKGCCA;
			}
			if (FAGMGGJEEDO.LIIDPALFCAF != 0)
			{
				LIIDPALFCAF = FAGMGGJEEDO.LIIDPALFCAF;
			}
			if (FAGMGGJEEDO.HGOLLIJAOMA)
			{
				HGOLLIJAOMA = FAGMGGJEEDO.HGOLLIJAOMA;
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

	public uint KGGCAEPMFHB()
	{
		return 10336u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HLGOBEKGCCA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HLGOBEKGCCA);
		}
		if (LIIDPALFCAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LIIDPALFCAF);
		}
		if (HGOLLIJAOMA)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(HGOLLIJAOMA);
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
	public OKELFHKEHOM(OKELFHKEHOM FAGMGGJEEDO)
		: this()
	{
		CHEOGCEDCOC = FAGMGGJEEDO.CHEOGCEDCOC;
		DDPIBCGKNPO = FAGMGGJEEDO.DDPIBCGKNPO;
		DFOPBLMJJKN = FAGMGGJEEDO.DFOPBLMJJKN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OKELFHKEHOM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OKELFHKEHOM Clone()
	{
		return new OKELFHKEHOM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HLGOBEKGCCA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HLGOBEKGCCA);
		}
		if (LIIDPALFCAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LIIDPALFCAF);
		}
		if (HGOLLIJAOMA)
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
		if (HLGOBEKGCCA != 0)
		{
			num ^= HLGOBEKGCCA.GetHashCode();
		}
		if (LIIDPALFCAF != 0)
		{
			num ^= LIIDPALFCAF.GetHashCode();
		}
		if (HGOLLIJAOMA)
		{
			num ^= HGOLLIJAOMA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OKELFHKEHOM()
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
				HLGOBEKGCCA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LIIDPALFCAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HGOLLIJAOMA = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OKELFHKEHOM FAGMGGJEEDO)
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
		if (LIIDPALFCAF != FAGMGGJEEDO.LIIDPALFCAF)
		{
			return false;
		}
		if (HGOLLIJAOMA != FAGMGGJEEDO.HGOLLIJAOMA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
