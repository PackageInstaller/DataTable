using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class EOMPKNCEJDL : IMessage<EOMPKNCEJDL>, IMessage, IEquatable<EOMPKNCEJDL>, IDeepCloneable<EOMPKNCEJDL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<EOMPKNCEJDL> MMNJJHHIGGP = new MessageParser<EOMPKNCEJDL>(() => new EOMPKNCEJDL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PBANLOLIHBA = 1;

	private uint DDPIBCGKNPO;

	public const int LMCKPKHFNHA = 2;

	private uint OCPCBPOGIEK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EOMPKNCEJDL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => CommandRoomReflection.Descriptor.MessageTypes.get_Item(23);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public uint GMEBEJJFBAI
	{
		get
		{
			return OCPCBPOGIEK;
		}
		set
		{
			OCPCBPOGIEK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EOMPKNCEJDL(EOMPKNCEJDL FAGMGGJEEDO)
		: this()
	{
		DDPIBCGKNPO = FAGMGGJEEDO.DDPIBCGKNPO;
		OCPCBPOGIEK = FAGMGGJEEDO.OCPCBPOGIEK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EOMPKNCEJDL()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (LIIDPALFCAF != 0)
		{
			num ^= LIIDPALFCAF.GetHashCode();
		}
		if (GMEBEJJFBAI != 0)
		{
			num ^= GMEBEJJFBAI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 12202u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EOMPKNCEJDL Clone()
	{
		return new EOMPKNCEJDL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LIIDPALFCAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LIIDPALFCAF);
		}
		if (GMEBEJJFBAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMEBEJJFBAI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				LIIDPALFCAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GMEBEJJFBAI = NJLELAOLJLP.ReadUInt32();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EOMPKNCEJDL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EOMPKNCEJDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LIIDPALFCAF != FAGMGGJEEDO.LIIDPALFCAF)
		{
			return false;
		}
		if (GMEBEJJFBAI != FAGMGGJEEDO.GMEBEJJFBAI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LIIDPALFCAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LIIDPALFCAF);
		}
		if (GMEBEJJFBAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GMEBEJJFBAI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EOMPKNCEJDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LIIDPALFCAF != 0)
			{
				LIIDPALFCAF = FAGMGGJEEDO.LIIDPALFCAF;
			}
			if (FAGMGGJEEDO.GMEBEJJFBAI != 0)
			{
				GMEBEJJFBAI = FAGMGGJEEDO.GMEBEJJFBAI;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
