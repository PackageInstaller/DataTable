using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KCBFBENBHFM : IMessage<KCBFBENBHFM>, IMessage, IEquatable<KCBFBENBHFM>, IDeepCloneable<KCBFBENBHFM>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class CBIDPAJAEFK
	{
		public enum GOPOKHJDGOK
		{
			[OriginalName("Default")]
			Default,
			[OriginalName("Trigger")]
			Trigger,
			[OriginalName("BattleEnd")]
			BattleEnd
		}

		public enum PNBKLFIKNBK
		{
			[OriginalName("InitState")]
			InitState,
			[OriginalName("EnterState")]
			EnterState,
			[OriginalName("EndState")]
			EndState
		}
	}

	private static readonly MessageParser<KCBFBENBHFM> MMNJJHHIGGP = new MessageParser<KCBFBENBHFM>(() => new KCBFBENBHFM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EEOGBIFIHKG = 1;

	private int IMDJFAGKMGD;

	public const int LHJBCCHLLHB = 2;

	private CBIDPAJAEFK.GOPOKHJDGOK OABFILPBLDD;

	public const int LJIMBFNGJLA = 3;

	private CBIDPAJAEFK.PNBKLFIKNBK EKBKKOJMCLC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KCBFBENBHFM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(15);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DFDLCIEFJNF
	{
		get
		{
			return IMDJFAGKMGD;
		}
		set
		{
			IMDJFAGKMGD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CBIDPAJAEFK.GOPOKHJDGOK BFNMHCFDELN
	{
		get
		{
			return OABFILPBLDD;
		}
		set
		{
			OABFILPBLDD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CBIDPAJAEFK.PNBKLFIKNBK JDPAIHJNFMI
	{
		get
		{
			return EKBKKOJMCLC;
		}
		set
		{
			EKBKKOJMCLC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KCBFBENBHFM Clone()
	{
		return new KCBFBENBHFM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KCBFBENBHFM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DFDLCIEFJNF != 0)
			{
				DFDLCIEFJNF = FAGMGGJEEDO.DFDLCIEFJNF;
			}
			if (FAGMGGJEEDO.BFNMHCFDELN != CBIDPAJAEFK.GOPOKHJDGOK.Default)
			{
				BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
			}
			if (FAGMGGJEEDO.JDPAIHJNFMI != CBIDPAJAEFK.PNBKLFIKNBK.InitState)
			{
				JDPAIHJNFMI = FAGMGGJEEDO.JDPAIHJNFMI;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KCBFBENBHFM(KCBFBENBHFM FAGMGGJEEDO)
		: this()
	{
		IMDJFAGKMGD = FAGMGGJEEDO.IMDJFAGKMGD;
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
		EKBKKOJMCLC = FAGMGGJEEDO.EKBKKOJMCLC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KCBFBENBHFM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KCBFBENBHFM()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DFDLCIEFJNF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(DFDLCIEFJNF);
		}
		if (BFNMHCFDELN != CBIDPAJAEFK.GOPOKHJDGOK.Default)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)BFNMHCFDELN);
		}
		if (JDPAIHJNFMI != CBIDPAJAEFK.PNBKLFIKNBK.InitState)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)JDPAIHJNFMI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KCBFBENBHFM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DFDLCIEFJNF != FAGMGGJEEDO.DFDLCIEFJNF)
		{
			return false;
		}
		if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
		{
			return false;
		}
		if (JDPAIHJNFMI != FAGMGGJEEDO.JDPAIHJNFMI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (DFDLCIEFJNF != 0)
		{
			num ^= DFDLCIEFJNF.GetHashCode();
		}
		if (BFNMHCFDELN != CBIDPAJAEFK.GOPOKHJDGOK.Default)
		{
			num ^= BFNMHCFDELN.GetHashCode();
		}
		if (JDPAIHJNFMI != CBIDPAJAEFK.PNBKLFIKNBK.InitState)
		{
			num ^= JDPAIHJNFMI.GetHashCode();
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
		if (DFDLCIEFJNF != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DFDLCIEFJNF);
		}
		if (BFNMHCFDELN != CBIDPAJAEFK.GOPOKHJDGOK.Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BFNMHCFDELN);
		}
		if (JDPAIHJNFMI != CBIDPAJAEFK.PNBKLFIKNBK.InitState)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)JDPAIHJNFMI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				DFDLCIEFJNF = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				BFNMHCFDELN = (CBIDPAJAEFK.GOPOKHJDGOK)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
				JDPAIHJNFMI = (CBIDPAJAEFK.PNBKLFIKNBK)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
