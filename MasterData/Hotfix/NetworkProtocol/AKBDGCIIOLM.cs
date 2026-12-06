using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class AKBDGCIIOLM : IMessage<AKBDGCIIOLM>, IMessage, IEquatable<AKBDGCIIOLM>, IDeepCloneable<AKBDGCIIOLM>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class ELAFALNFGHH
	{
		public enum HIFEKDKIKGD
		{
			[OriginalName("Normal")]
			Normal,
			[OriginalName("ServerCalcPos")]
			ServerCalcPos,
			[OriginalName("BattlePos")]
			BattlePos,
			[OriginalName("LeveaRange")]
			LeveaRange,
			[OriginalName("Teleport")]
			Teleport,
			[OriginalName("Interact")]
			Interact
		}
	}

	private static readonly MessageParser<AKBDGCIIOLM> MMNJJHHIGGP = new MessageParser<AKBDGCIIOLM>(() => new AKBDGCIIOLM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IBDANEAIKPI = 1;

	private int JFCMEMECAFO;

	public const int FAKMHJIJPKI = 2;

	private int BAAIJAJGJBA;

	public const int CBGJOBGLCBP = 3;

	private int EFLBNONBGNB;

	public const int KBKDDJBIKGH = 4;

	private int HJIKHNFJIOP;

	public const int GJCMAMKAEBM = 5;

	private int HJOALBFPNEP;

	public const int IHILEHLCADF = 6;

	private ELAFALNFGHH.HIFEKDKIKGD AALNFNGBMLP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AKBDGCIIOLM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(20);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int JENMMJFKBCO
	{
		get
		{
			return JFCMEMECAFO;
		}
		set
		{
			JFCMEMECAFO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int IONGNCKDGBP
	{
		get
		{
			return BAAIJAJGJBA;
		}
		set
		{
			BAAIJAJGJBA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IKJFNPEOLAC
	{
		get
		{
			return EFLBNONBGNB;
		}
		set
		{
			EFLBNONBGNB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GDHJNDIODKJ
	{
		get
		{
			return HJIKHNFJIOP;
		}
		set
		{
			HJIKHNFJIOP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EBPAPNPPMIB
	{
		get
		{
			return HJOALBFPNEP;
		}
		set
		{
			HJOALBFPNEP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ELAFALNFGHH.HIFEKDKIKGD FKDGELDHGHP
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
	public AKBDGCIIOLM()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AKBDGCIIOLM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AKBDGCIIOLM(AKBDGCIIOLM FAGMGGJEEDO)
		: this()
	{
		JFCMEMECAFO = FAGMGGJEEDO.JFCMEMECAFO;
		BAAIJAJGJBA = FAGMGGJEEDO.BAAIJAJGJBA;
		EFLBNONBGNB = FAGMGGJEEDO.EFLBNONBGNB;
		HJIKHNFJIOP = FAGMGGJEEDO.HJIKHNFJIOP;
		HJOALBFPNEP = FAGMGGJEEDO.HJOALBFPNEP;
		AALNFNGBMLP = FAGMGGJEEDO.AALNFNGBMLP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AKBDGCIIOLM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JENMMJFKBCO != FAGMGGJEEDO.JENMMJFKBCO)
		{
			return false;
		}
		if (IONGNCKDGBP != FAGMGGJEEDO.IONGNCKDGBP)
		{
			return false;
		}
		if (IKJFNPEOLAC != FAGMGGJEEDO.IKJFNPEOLAC)
		{
			return false;
		}
		if (GDHJNDIODKJ != FAGMGGJEEDO.GDHJNDIODKJ)
		{
			return false;
		}
		if (EBPAPNPPMIB != FAGMGGJEEDO.EBPAPNPPMIB)
		{
			return false;
		}
		if (FKDGELDHGHP != FAGMGGJEEDO.FKDGELDHGHP)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AKBDGCIIOLM Clone()
	{
		return new AKBDGCIIOLM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JENMMJFKBCO != 0)
		{
			num ^= JENMMJFKBCO.GetHashCode();
		}
		if (IONGNCKDGBP != 0)
		{
			num ^= IONGNCKDGBP.GetHashCode();
		}
		if (IKJFNPEOLAC != 0)
		{
			num ^= IKJFNPEOLAC.GetHashCode();
		}
		if (GDHJNDIODKJ != 0)
		{
			num ^= GDHJNDIODKJ.GetHashCode();
		}
		if (EBPAPNPPMIB != 0)
		{
			num ^= EBPAPNPPMIB.GetHashCode();
		}
		if (FKDGELDHGHP != ELAFALNFGHH.HIFEKDKIKGD.Normal)
		{
			num ^= FKDGELDHGHP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AKBDGCIIOLM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JENMMJFKBCO != 0)
			{
				JENMMJFKBCO = FAGMGGJEEDO.JENMMJFKBCO;
			}
			if (FAGMGGJEEDO.IONGNCKDGBP != 0)
			{
				IONGNCKDGBP = FAGMGGJEEDO.IONGNCKDGBP;
			}
			if (FAGMGGJEEDO.IKJFNPEOLAC != 0)
			{
				IKJFNPEOLAC = FAGMGGJEEDO.IKJFNPEOLAC;
			}
			if (FAGMGGJEEDO.GDHJNDIODKJ != 0)
			{
				GDHJNDIODKJ = FAGMGGJEEDO.GDHJNDIODKJ;
			}
			if (FAGMGGJEEDO.EBPAPNPPMIB != 0)
			{
				EBPAPNPPMIB = FAGMGGJEEDO.EBPAPNPPMIB;
			}
			if (FAGMGGJEEDO.FKDGELDHGHP != ELAFALNFGHH.HIFEKDKIKGD.Normal)
			{
				FKDGELDHGHP = FAGMGGJEEDO.FKDGELDHGHP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JENMMJFKBCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JENMMJFKBCO);
		}
		if (IONGNCKDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IONGNCKDGBP);
		}
		if (IKJFNPEOLAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IKJFNPEOLAC);
		}
		if (GDHJNDIODKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GDHJNDIODKJ);
		}
		if (EBPAPNPPMIB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EBPAPNPPMIB);
		}
		if (FKDGELDHGHP != ELAFALNFGHH.HIFEKDKIKGD.Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FKDGELDHGHP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JENMMJFKBCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(JENMMJFKBCO);
		}
		if (IONGNCKDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(IONGNCKDGBP);
		}
		if (IKJFNPEOLAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(IKJFNPEOLAC);
		}
		if (GDHJNDIODKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(GDHJNDIODKJ);
		}
		if (EBPAPNPPMIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(EBPAPNPPMIB);
		}
		if (FKDGELDHGHP != ELAFALNFGHH.HIFEKDKIKGD.Normal)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteEnum((int)FKDGELDHGHP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				JENMMJFKBCO = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				IONGNCKDGBP = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				IKJFNPEOLAC = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				GDHJNDIODKJ = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				EBPAPNPPMIB = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				FKDGELDHGHP = (ELAFALNFGHH.HIFEKDKIKGD)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}
}
