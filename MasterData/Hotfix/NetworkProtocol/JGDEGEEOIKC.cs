using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JGDEGEEOIKC : IMessage<JGDEGEEOIKC>, IMessage, IEquatable<JGDEGEEOIKC>, IDeepCloneable<JGDEGEEOIKC>, IBufferMessage, DJNHOCIIBMF
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class CMBGNGIDOAN
	{
		public enum HIPNIICNNCB
		{
			[OriginalName("opType_None")]
			None,
			[OriginalName("opType_Pick")]
			Pick,
			[OriginalName("opType_Giveup")]
			Giveup,
			[OriginalName("opType_Refresh")]
			Refresh
		}

		public enum OPDLKECHFLG
		{
			[OriginalName("opTarget_None")]
			None,
			[OriginalName("opTarget_Chip")]
			Chip,
			[OriginalName("opTarget_Gun")]
			Gun
		}
	}

	private static readonly MessageParser<JGDEGEEOIKC> MMNJJHHIGGP = new MessageParser<JGDEGEEOIKC>(() => new JGDEGEEOIKC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DJKFPGGEHGG = 1;

	private CMBGNGIDOAN.HIPNIICNNCB KPINFJPHDIM;

	public const int JPCOGPAMFJK = 2;

	private CMBGNGIDOAN.OPDLKECHFLG DGFKDPIPNOM;

	public const int FPHOAPANIHC = 3;

	private int POPDACDONAC;

	public const int EBPKCGOHPKD = 4;

	private uint ADIGBNCLOPB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JGDEGEEOIKC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(28);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CMBGNGIDOAN.HIPNIICNNCB DGLKPNPFLJJ
	{
		get
		{
			return KPINFJPHDIM;
		}
		set
		{
			KPINFJPHDIM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CMBGNGIDOAN.OPDLKECHFLG EOCFONFLPMF
	{
		get
		{
			return DGFKDPIPNOM;
		}
		set
		{
			DGFKDPIPNOM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int EIJHCFIFEOE
	{
		get
		{
			return POPDACDONAC;
		}
		set
		{
			POPDACDONAC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (DGLKPNPFLJJ != CMBGNGIDOAN.HIPNIICNNCB.None)
		{
			num ^= DGLKPNPFLJJ.GetHashCode();
		}
		if (EOCFONFLPMF != CMBGNGIDOAN.OPDLKECHFLG.None)
		{
			num ^= EOCFONFLPMF.GetHashCode();
		}
		if (EIJHCFIFEOE != 0)
		{
			num ^= EIJHCFIFEOE.GetHashCode();
		}
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JGDEGEEOIKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DGLKPNPFLJJ != FAGMGGJEEDO.DGLKPNPFLJJ)
		{
			return false;
		}
		if (EOCFONFLPMF != FAGMGGJEEDO.EOCFONFLPMF)
		{
			return false;
		}
		if (EIJHCFIFEOE != FAGMGGJEEDO.EIJHCFIFEOE)
		{
			return false;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGDEGEEOIKC()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DGLKPNPFLJJ != CMBGNGIDOAN.HIPNIICNNCB.None)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)DGLKPNPFLJJ);
		}
		if (EOCFONFLPMF != CMBGNGIDOAN.OPDLKECHFLG.None)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)EOCFONFLPMF);
		}
		if (EIJHCFIFEOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(EIJHCFIFEOE);
		}
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGDEGEEOIKC Clone()
	{
		return new JGDEGEEOIKC(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 23099u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DGLKPNPFLJJ != CMBGNGIDOAN.HIPNIICNNCB.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DGLKPNPFLJJ);
		}
		if (EOCFONFLPMF != CMBGNGIDOAN.OPDLKECHFLG.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EOCFONFLPMF);
		}
		if (EIJHCFIFEOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EIJHCFIFEOE);
		}
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				DGLKPNPFLJJ = (CMBGNGIDOAN.HIPNIICNNCB)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				EOCFONFLPMF = (CMBGNGIDOAN.OPDLKECHFLG)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
				EIJHCFIFEOE = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGDEGEEOIKC(JGDEGEEOIKC FAGMGGJEEDO)
		: this()
	{
		KPINFJPHDIM = FAGMGGJEEDO.KPINFJPHDIM;
		DGFKDPIPNOM = FAGMGGJEEDO.DGFKDPIPNOM;
		POPDACDONAC = FAGMGGJEEDO.POPDACDONAC;
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JGDEGEEOIKC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JGDEGEEOIKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DGLKPNPFLJJ != CMBGNGIDOAN.HIPNIICNNCB.None)
			{
				DGLKPNPFLJJ = FAGMGGJEEDO.DGLKPNPFLJJ;
			}
			if (FAGMGGJEEDO.EOCFONFLPMF != CMBGNGIDOAN.OPDLKECHFLG.None)
			{
				EOCFONFLPMF = FAGMGGJEEDO.EOCFONFLPMF;
			}
			if (FAGMGGJEEDO.EIJHCFIFEOE != 0)
			{
				EIJHCFIFEOE = FAGMGGJEEDO.EIJHCFIFEOE;
			}
			if (FAGMGGJEEDO.PFINJNBFBFG != 0)
			{
				PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
