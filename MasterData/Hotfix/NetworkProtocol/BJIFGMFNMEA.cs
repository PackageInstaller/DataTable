using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BJIFGMFNMEA : IMessage<BJIFGMFNMEA>, IMessage, IEquatable<BJIFGMFNMEA>, IDeepCloneable<BJIFGMFNMEA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BJIFGMFNMEA> MMNJJHHIGGP = new MessageParser<BJIFGMFNMEA>(() => new BJIFGMFNMEA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IHILEHLCADF = 1;

	private JJEDLOEMAKI.ODHDOKDEDHE.GIINHIBKIDA AALNFNGBMLP;

	public const int KBCJEHBLHAK = 2;

	private uint DKDKIKMKAJP;

	public const int KGDGINNCFKO = 3;

	private uint DFBOOPMHEOA;

	public const int NDGBLBNDCKI = 4;

	private uint GCFHMOLACCF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BJIFGMFNMEA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(114);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JJEDLOEMAKI.ODHDOKDEDHE.GIINHIBKIDA FKDGELDHGHP
	{
		get
		{
			return AALNFNGBMLP;
		}
		set
		{
			AALNFNGBMLP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MHLBFDCIHJG
	{
		get
		{
			return DKDKIKMKAJP;
		}
		set
		{
			DKDKIKMKAJP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IDJKLDNOAAA
	{
		get
		{
			return DFBOOPMHEOA;
		}
		set
		{
			DFBOOPMHEOA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KOCHLLCBFOB
	{
		get
		{
			return GCFHMOLACCF;
		}
		set
		{
			GCFHMOLACCF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		return Equals(FAGMGGJEEDO as BJIFGMFNMEA);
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
				FKDGELDHGHP = (JJEDLOEMAKI.ODHDOKDEDHE.GIINHIBKIDA)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				MHLBFDCIHJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IDJKLDNOAAA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				KOCHLLCBFOB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FKDGELDHGHP != JJEDLOEMAKI.ODHDOKDEDHE.GIINHIBKIDA.Normal)
		{
			num ^= FKDGELDHGHP.GetHashCode();
		}
		if (MHLBFDCIHJG != 0)
		{
			num ^= MHLBFDCIHJG.GetHashCode();
		}
		if (IDJKLDNOAAA != 0)
		{
			num ^= IDJKLDNOAAA.GetHashCode();
		}
		if (KOCHLLCBFOB != 0)
		{
			num ^= KOCHLLCBFOB.GetHashCode();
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
		if (FKDGELDHGHP != JJEDLOEMAKI.ODHDOKDEDHE.GIINHIBKIDA.Normal)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)FKDGELDHGHP);
		}
		if (MHLBFDCIHJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MHLBFDCIHJG);
		}
		if (IDJKLDNOAAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IDJKLDNOAAA);
		}
		if (KOCHLLCBFOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KOCHLLCBFOB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BJIFGMFNMEA(BJIFGMFNMEA FAGMGGJEEDO)
		: this()
	{
		AALNFNGBMLP = FAGMGGJEEDO.AALNFNGBMLP;
		DKDKIKMKAJP = FAGMGGJEEDO.DKDKIKMKAJP;
		DFBOOPMHEOA = FAGMGGJEEDO.DFBOOPMHEOA;
		GCFHMOLACCF = FAGMGGJEEDO.GCFHMOLACCF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 12586u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BJIFGMFNMEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FKDGELDHGHP != FAGMGGJEEDO.FKDGELDHGHP)
		{
			return false;
		}
		if (MHLBFDCIHJG != FAGMGGJEEDO.MHLBFDCIHJG)
		{
			return false;
		}
		if (IDJKLDNOAAA != FAGMGGJEEDO.IDJKLDNOAAA)
		{
			return false;
		}
		if (KOCHLLCBFOB != FAGMGGJEEDO.KOCHLLCBFOB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BJIFGMFNMEA()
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
	public void MergeFrom(BJIFGMFNMEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FKDGELDHGHP != JJEDLOEMAKI.ODHDOKDEDHE.GIINHIBKIDA.Normal)
			{
				FKDGELDHGHP = FAGMGGJEEDO.FKDGELDHGHP;
			}
			if (FAGMGGJEEDO.MHLBFDCIHJG != 0)
			{
				MHLBFDCIHJG = FAGMGGJEEDO.MHLBFDCIHJG;
			}
			if (FAGMGGJEEDO.IDJKLDNOAAA != 0)
			{
				IDJKLDNOAAA = FAGMGGJEEDO.IDJKLDNOAAA;
			}
			if (FAGMGGJEEDO.KOCHLLCBFOB != 0)
			{
				KOCHLLCBFOB = FAGMGGJEEDO.KOCHLLCBFOB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FKDGELDHGHP != JJEDLOEMAKI.ODHDOKDEDHE.GIINHIBKIDA.Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FKDGELDHGHP);
		}
		if (MHLBFDCIHJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MHLBFDCIHJG);
		}
		if (IDJKLDNOAAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDJKLDNOAAA);
		}
		if (KOCHLLCBFOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KOCHLLCBFOB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BJIFGMFNMEA Clone()
	{
		return new BJIFGMFNMEA(this);
	}
}
