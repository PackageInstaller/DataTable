using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GNKIPJANNLL : IMessage<GNKIPJANNLL>, IMessage, IEquatable<GNKIPJANNLL>, IDeepCloneable<GNKIPJANNLL>, IBufferMessage
{
	private static readonly MessageParser<GNKIPJANNLL> MMNJJHHIGGP = new MessageParser<GNKIPJANNLL>(() => new GNKIPJANNLL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int CFIKHIBCKCI = 2;

	private uint LOJNGGLGEEC;

	public const int CIHDJPOEAEL = 3;

	private bool MMBJGPEKMKG;

	public const int EALJIOMGELD = 4;

	private bool AACAKKHAFIB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GNKIPJANNLL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(37);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NAEJIDJEDKH
	{
		get
		{
			return LOJNGGLGEEC;
		}
		set
		{
			LOJNGGLGEEC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CHBHOPHEGHL
	{
		get
		{
			return MMBJGPEKMKG;
		}
		set
		{
			MMBJGPEKMKG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool BCFBEMOGGHD
	{
		get
		{
			return AACAKKHAFIB;
		}
		set
		{
			AACAKKHAFIB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GNKIPJANNLL()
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
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (NAEJIDJEDKH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NAEJIDJEDKH);
		}
		if (CHBHOPHEGHL)
		{
			num += 2;
		}
		if (BCFBEMOGGHD)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GNKIPJANNLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (NAEJIDJEDKH != FAGMGGJEEDO.NAEJIDJEDKH)
		{
			return false;
		}
		if (CHBHOPHEGHL != FAGMGGJEEDO.CHBHOPHEGHL)
		{
			return false;
		}
		if (BCFBEMOGGHD != FAGMGGJEEDO.BCFBEMOGGHD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (NAEJIDJEDKH != 0)
		{
			num ^= NAEJIDJEDKH.GetHashCode();
		}
		if (CHBHOPHEGHL)
		{
			num ^= CHBHOPHEGHL.GetHashCode();
		}
		if (BCFBEMOGGHD)
		{
			num ^= BCFBEMOGGHD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GNKIPJANNLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			if (FAGMGGJEEDO.NAEJIDJEDKH != 0)
			{
				NAEJIDJEDKH = FAGMGGJEEDO.NAEJIDJEDKH;
			}
			if (FAGMGGJEEDO.CHBHOPHEGHL)
			{
				CHBHOPHEGHL = FAGMGGJEEDO.CHBHOPHEGHL;
			}
			if (FAGMGGJEEDO.BCFBEMOGGHD)
			{
				BCFBEMOGGHD = FAGMGGJEEDO.BCFBEMOGGHD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public GNKIPJANNLL Clone()
	{
		return new GNKIPJANNLL(this);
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				NAEJIDJEDKH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CHBHOPHEGHL = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				BCFBEMOGGHD = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GNKIPJANNLL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (NAEJIDJEDKH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NAEJIDJEDKH);
		}
		if (CHBHOPHEGHL)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(CHBHOPHEGHL);
		}
		if (BCFBEMOGGHD)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(BCFBEMOGGHD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GNKIPJANNLL(GNKIPJANNLL FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		LOJNGGLGEEC = FAGMGGJEEDO.LOJNGGLGEEC;
		MMBJGPEKMKG = FAGMGGJEEDO.MMBJGPEKMKG;
		AACAKKHAFIB = FAGMGGJEEDO.AACAKKHAFIB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
