using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JFMMLKABKLD : IMessage<JFMMLKABKLD>, IMessage, IEquatable<JFMMLKABKLD>, IDeepCloneable<JFMMLKABKLD>, IBufferMessage
{
	private static readonly MessageParser<JFMMLKABKLD> MMNJJHHIGGP = new MessageParser<JFMMLKABKLD>(() => new JFMMLKABKLD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KBHPGFBDDED = 1;

	private uint FNEHFJCJEDJ;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int MDFKNMELKPJ = 3;

	private BNDOBNBJFBP DOAIPJOLGCB;

	public const int ELDMKJIAGHP = 4;

	private int JLJDLMODJOM;

	public const int KOENEGJIOAN = 5;

	private int CIPICLEAFIA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JFMMLKABKLD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovCombatReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OEGEIPJPMFH
	{
		get
		{
			return FNEHFJCJEDJ;
		}
		set
		{
			FNEHFJCJEDJ = value;
		}
	}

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BNDOBNBJFBP EPAKOPAEEKK
	{
		get
		{
			return DOAIPJOLGCB;
		}
		set
		{
			DOAIPJOLGCB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LJNFKBBOJOI
	{
		get
		{
			return JLJDLMODJOM;
		}
		set
		{
			JLJDLMODJOM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int KJIAAEAEOKF
	{
		get
		{
			return CIPICLEAFIA;
		}
		set
		{
			CIPICLEAFIA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OEGEIPJPMFH != 0)
		{
			num ^= OEGEIPJPMFH.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (DOAIPJOLGCB != null)
		{
			num ^= EPAKOPAEEKK.GetHashCode();
		}
		if (LJNFKBBOJOI != 0)
		{
			num ^= LJNFKBBOJOI.GetHashCode();
		}
		if (KJIAAEAEOKF != 0)
		{
			num ^= KJIAAEAEOKF.GetHashCode();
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
		if (OEGEIPJPMFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OEGEIPJPMFH);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (DOAIPJOLGCB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EPAKOPAEEKK);
		}
		if (LJNFKBBOJOI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LJNFKBBOJOI);
		}
		if (KJIAAEAEOKF != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KJIAAEAEOKF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JFMMLKABKLD(JFMMLKABKLD FAGMGGJEEDO)
		: this()
	{
		FNEHFJCJEDJ = FAGMGGJEEDO.FNEHFJCJEDJ;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		DOAIPJOLGCB = ((FAGMGGJEEDO.DOAIPJOLGCB != null) ? FAGMGGJEEDO.DOAIPJOLGCB.Clone() : null);
		JLJDLMODJOM = FAGMGGJEEDO.JLJDLMODJOM;
		CIPICLEAFIA = FAGMGGJEEDO.CIPICLEAFIA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JFMMLKABKLD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JFMMLKABKLD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OEGEIPJPMFH != 0)
		{
			OEGEIPJPMFH = FAGMGGJEEDO.OEGEIPJPMFH;
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		if (FAGMGGJEEDO.DOAIPJOLGCB != null)
		{
			if (DOAIPJOLGCB == null)
			{
				EPAKOPAEEKK = new BNDOBNBJFBP();
			}
			EPAKOPAEEKK.MergeFrom(FAGMGGJEEDO.EPAKOPAEEKK);
		}
		if (FAGMGGJEEDO.LJNFKBBOJOI != 0)
		{
			LJNFKBBOJOI = FAGMGGJEEDO.LJNFKBBOJOI;
		}
		if (FAGMGGJEEDO.KJIAAEAEOKF != 0)
		{
			KJIAAEAEOKF = FAGMGGJEEDO.KJIAAEAEOKF;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				OEGEIPJPMFH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (DOAIPJOLGCB == null)
				{
					EPAKOPAEEKK = new BNDOBNBJFBP();
				}
				NJLELAOLJLP.ReadMessage(EPAKOPAEEKK);
				break;
			case 32u:
				LJNFKBBOJOI = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				KJIAAEAEOKF = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JFMMLKABKLD Clone()
	{
		return new JFMMLKABKLD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OEGEIPJPMFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OEGEIPJPMFH);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (DOAIPJOLGCB != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(EPAKOPAEEKK);
		}
		if (LJNFKBBOJOI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(LJNFKBBOJOI);
		}
		if (KJIAAEAEOKF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(KJIAAEAEOKF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JFMMLKABKLD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OEGEIPJPMFH != FAGMGGJEEDO.OEGEIPJPMFH)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (!object.Equals(EPAKOPAEEKK, FAGMGGJEEDO.EPAKOPAEEKK))
		{
			return false;
		}
		if (LJNFKBBOJOI != FAGMGGJEEDO.LJNFKBBOJOI)
		{
			return false;
		}
		if (KJIAAEAEOKF != FAGMGGJEEDO.KJIAAEAEOKF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JFMMLKABKLD()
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
