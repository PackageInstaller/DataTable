using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KDLAEFGBEME : IMessage<KDLAEFGBEME>, IMessage, IEquatable<KDLAEFGBEME>, IDeepCloneable<KDLAEFGBEME>, IBufferMessage
{
	private static readonly MessageParser<KDLAEFGBEME> MMNJJHHIGGP = new MessageParser<KDLAEFGBEME>(() => new KDLAEFGBEME());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KHNKJFHHPAO = 1;

	private uint JPEACKOPFCP;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int NEFNFDJALIN = 3;

	private uint KJPNKEBDNPE;

	public const int NKALOLGINHF = 4;

	private uint FKIPDFFGANG;

	public const int DGJHFKKNDNK = 5;

	private uint LGHEAOCKPBM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KDLAEFGBEME> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GCOIMLPPGIH
	{
		get
		{
			return JPEACKOPFCP;
		}
		set
		{
			JPEACKOPFCP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IENFAKKIPEM
	{
		get
		{
			return KJPNKEBDNPE;
		}
		set
		{
			KJPNKEBDNPE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EOKMEBKMKNC
	{
		get
		{
			return FKIPDFFGANG;
		}
		set
		{
			FKIPDFFGANG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FBOOJDLKFMK
	{
		get
		{
			return LGHEAOCKPBM;
		}
		set
		{
			LGHEAOCKPBM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KDLAEFGBEME FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GCOIMLPPGIH != FAGMGGJEEDO.GCOIMLPPGIH)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (IENFAKKIPEM != FAGMGGJEEDO.IENFAKKIPEM)
		{
			return false;
		}
		if (EOKMEBKMKNC != FAGMGGJEEDO.EOKMEBKMKNC)
		{
			return false;
		}
		if (FBOOJDLKFMK != FAGMGGJEEDO.FBOOJDLKFMK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KDLAEFGBEME(KDLAEFGBEME FAGMGGJEEDO)
		: this()
	{
		JPEACKOPFCP = FAGMGGJEEDO.JPEACKOPFCP;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		KJPNKEBDNPE = FAGMGGJEEDO.KJPNKEBDNPE;
		FKIPDFFGANG = FAGMGGJEEDO.FKIPDFFGANG;
		LGHEAOCKPBM = FAGMGGJEEDO.LGHEAOCKPBM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GCOIMLPPGIH != 0)
		{
			num ^= GCOIMLPPGIH.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (IENFAKKIPEM != 0)
		{
			num ^= IENFAKKIPEM.GetHashCode();
		}
		if (EOKMEBKMKNC != 0)
		{
			num ^= EOKMEBKMKNC.GetHashCode();
		}
		if (FBOOJDLKFMK != 0)
		{
			num ^= FBOOJDLKFMK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KDLAEFGBEME Clone()
	{
		return new KDLAEFGBEME(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KDLAEFGBEME);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KDLAEFGBEME FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GCOIMLPPGIH != 0)
			{
				GCOIMLPPGIH = FAGMGGJEEDO.GCOIMLPPGIH;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.IENFAKKIPEM != 0)
			{
				IENFAKKIPEM = FAGMGGJEEDO.IENFAKKIPEM;
			}
			if (FAGMGGJEEDO.EOKMEBKMKNC != 0)
			{
				EOKMEBKMKNC = FAGMGGJEEDO.EOKMEBKMKNC;
			}
			if (FAGMGGJEEDO.FBOOJDLKFMK != 0)
			{
				FBOOJDLKFMK = FAGMGGJEEDO.FBOOJDLKFMK;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GCOIMLPPGIH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GCOIMLPPGIH);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (IENFAKKIPEM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IENFAKKIPEM);
		}
		if (EOKMEBKMKNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EOKMEBKMKNC);
		}
		if (FBOOJDLKFMK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FBOOJDLKFMK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GCOIMLPPGIH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GCOIMLPPGIH);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (IENFAKKIPEM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IENFAKKIPEM);
		}
		if (EOKMEBKMKNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EOKMEBKMKNC);
		}
		if (FBOOJDLKFMK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FBOOJDLKFMK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KDLAEFGBEME()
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
				GCOIMLPPGIH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IENFAKKIPEM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				EOKMEBKMKNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				FBOOJDLKFMK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
