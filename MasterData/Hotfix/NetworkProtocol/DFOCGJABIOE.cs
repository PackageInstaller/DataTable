using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class DFOCGJABIOE : IMessage<DFOCGJABIOE>, IMessage, IEquatable<DFOCGJABIOE>, IDeepCloneable<DFOCGJABIOE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DFOCGJABIOE> MMNJJHHIGGP = new MessageParser<DFOCGJABIOE>(() => new DFOCGJABIOE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OIOIAIJKDPD = 1;

	private uint PBIAOLFIJOP;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int NEFNFDJALIN = 3;

	private uint KJPNKEBDNPE;

	public const int NKALOLGINHF = 4;

	private uint FKIPDFFGANG;

	public const int DGJHFKKNDNK = 5;

	private uint LGHEAOCKPBM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DFOCGJABIOE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(209);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DFOCGJABIOE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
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
	public DFOCGJABIOE(DFOCGJABIOE FAGMGGJEEDO)
		: this()
	{
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		KJPNKEBDNPE = FAGMGGJEEDO.KJPNKEBDNPE;
		FKIPDFFGANG = FAGMGGJEEDO.FKIPDFFGANG;
		LGHEAOCKPBM = FAGMGGJEEDO.LGHEAOCKPBM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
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
	public int CalculateSize()
	{
		int num = 0;
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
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

	public uint KGGCAEPMFHB()
	{
		return 29422u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DFOCGJABIOE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DFOCGJABIOE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DFOCGJABIOE Clone()
	{
		return new DFOCGJABIOE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DFOCGJABIOE()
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
}
