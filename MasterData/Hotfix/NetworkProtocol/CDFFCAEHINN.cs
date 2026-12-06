using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CDFFCAEHINN : IMessage<CDFFCAEHINN>, IMessage, IEquatable<CDFFCAEHINN>, IDeepCloneable<CDFFCAEHINN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CDFFCAEHINN> MMNJJHHIGGP = new MessageParser<CDFFCAEHINN>(() => new CDFFCAEHINN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MBKDANLEPDK = 1;

	private INCOCGJCMFI GCMIOPOCHGH;

	public const int DDAKOEAKPGI = 2;

	private uint KFFBMACOLHD;

	public const int GHGIAGMAJBI = 4;

	private uint BEBKFMCBDDE;

	public const int NIHNOCKBDPG = 5;

	private HBDLCJFLECG JMBBMBOMCKB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CDFFCAEHINN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattlepassReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public INCOCGJCMFI NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BPFEPODOAGF
	{
		get
		{
			return KFFBMACOLHD;
		}
		set
		{
			KFFBMACOLHD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JOGOJKHFGPD
	{
		get
		{
			return BEBKFMCBDDE;
		}
		set
		{
			BEBKFMCBDDE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HBDLCJFLECG MJCJGJMKAGE
	{
		get
		{
			return JMBBMBOMCKB;
		}
		set
		{
			JMBBMBOMCKB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NLCEOGLCJCH != INCOCGJCMFI.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		if (BPFEPODOAGF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BPFEPODOAGF);
		}
		if (JOGOJKHFGPD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOGOJKHFGPD);
		}
		if (MJCJGJMKAGE != HBDLCJFLECG.GetTypeNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MJCJGJMKAGE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CDFFCAEHINN Clone()
	{
		return new CDFFCAEHINN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CDFFCAEHINN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (BPFEPODOAGF != FAGMGGJEEDO.BPFEPODOAGF)
		{
			return false;
		}
		if (JOGOJKHFGPD != FAGMGGJEEDO.JOGOJKHFGPD)
		{
			return false;
		}
		if (MJCJGJMKAGE != FAGMGGJEEDO.MJCJGJMKAGE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				NLCEOGLCJCH = (INCOCGJCMFI)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				BPFEPODOAGF = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JOGOJKHFGPD = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MJCJGJMKAGE = (HBDLCJFLECG)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CDFFCAEHINN(CDFFCAEHINN FAGMGGJEEDO)
		: this()
	{
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		KFFBMACOLHD = FAGMGGJEEDO.KFFBMACOLHD;
		BEBKFMCBDDE = FAGMGGJEEDO.BEBKFMCBDDE;
		JMBBMBOMCKB = FAGMGGJEEDO.JMBBMBOMCKB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NLCEOGLCJCH != INCOCGJCMFI.None)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (BPFEPODOAGF != 0)
		{
			num ^= BPFEPODOAGF.GetHashCode();
		}
		if (JOGOJKHFGPD != 0)
		{
			num ^= JOGOJKHFGPD.GetHashCode();
		}
		if (MJCJGJMKAGE != HBDLCJFLECG.GetTypeNone)
		{
			num ^= MJCJGJMKAGE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CDFFCAEHINN()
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
	public void MergeFrom(CDFFCAEHINN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NLCEOGLCJCH != INCOCGJCMFI.None)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.BPFEPODOAGF != 0)
			{
				BPFEPODOAGF = FAGMGGJEEDO.BPFEPODOAGF;
			}
			if (FAGMGGJEEDO.JOGOJKHFGPD != 0)
			{
				JOGOJKHFGPD = FAGMGGJEEDO.JOGOJKHFGPD;
			}
			if (FAGMGGJEEDO.MJCJGJMKAGE != HBDLCJFLECG.GetTypeNone)
			{
				MJCJGJMKAGE = FAGMGGJEEDO.MJCJGJMKAGE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NLCEOGLCJCH != INCOCGJCMFI.None)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (BPFEPODOAGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BPFEPODOAGF);
		}
		if (JOGOJKHFGPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JOGOJKHFGPD);
		}
		if (MJCJGJMKAGE != HBDLCJFLECG.GetTypeNone)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteEnum((int)MJCJGJMKAGE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	public uint KGGCAEPMFHB()
	{
		return 12303u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CDFFCAEHINN);
	}
}
