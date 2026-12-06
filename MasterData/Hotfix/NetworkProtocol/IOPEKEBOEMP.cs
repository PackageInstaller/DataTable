using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IOPEKEBOEMP : IMessage<IOPEKEBOEMP>, IMessage, IEquatable<IOPEKEBOEMP>, IDeepCloneable<IOPEKEBOEMP>, IBufferMessage
{
	private static readonly MessageParser<IOPEKEBOEMP> MMNJJHHIGGP = new MessageParser<IOPEKEBOEMP>(() => new IOPEKEBOEMP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OEMNBEAJAHI = 2;

	private uint JIBDBINBDPO;

	public const int OIOIAIJKDPD = 3;

	private uint PBIAOLFIJOP;

	public const int MKMIEHJIGBP = 5;

	private long HHFICMPJDMC;

	public const int DMBLANODMLL = 6;

	private uint AKOBLLEIPPI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IOPEKEBOEMP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RecordsReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BCHKCJMBCJF
	{
		get
		{
			return JIBDBINBDPO;
		}
		set
		{
			JIBDBINBDPO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public long JAJFKGGLGEN
	{
		get
		{
			return HHFICMPJDMC;
		}
		set
		{
			HHFICMPJDMC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MBDABOECGJH
	{
		get
		{
			return AKOBLLEIPPI;
		}
		set
		{
			AKOBLLEIPPI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BCHKCJMBCJF != 0)
		{
			num ^= BCHKCJMBCJF.GetHashCode();
		}
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (JAJFKGGLGEN != 0L)
		{
			num ^= JAJFKGGLGEN.GetHashCode();
		}
		if (MBDABOECGJH != 0)
		{
			num ^= MBDABOECGJH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IOPEKEBOEMP Clone()
	{
		return new IOPEKEBOEMP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IOPEKEBOEMP(IOPEKEBOEMP FAGMGGJEEDO)
		: this()
	{
		JIBDBINBDPO = FAGMGGJEEDO.JIBDBINBDPO;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		HHFICMPJDMC = FAGMGGJEEDO.HHFICMPJDMC;
		AKOBLLEIPPI = FAGMGGJEEDO.AKOBLLEIPPI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 16u:
				BCHKCJMBCJF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				JAJFKGGLGEN = NJLELAOLJLP.ReadInt64();
				break;
			case 48u:
				MBDABOECGJH = NJLELAOLJLP.ReadUInt32();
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
	public int CalculateSize()
	{
		int num = 0;
		if (BCHKCJMBCJF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BCHKCJMBCJF);
		}
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (JAJFKGGLGEN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(JAJFKGGLGEN);
		}
		if (MBDABOECGJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBDABOECGJH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IOPEKEBOEMP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BCHKCJMBCJF != 0)
			{
				BCHKCJMBCJF = FAGMGGJEEDO.BCHKCJMBCJF;
			}
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			if (FAGMGGJEEDO.JAJFKGGLGEN != 0L)
			{
				JAJFKGGLGEN = FAGMGGJEEDO.JAJFKGGLGEN;
			}
			if (FAGMGGJEEDO.MBDABOECGJH != 0)
			{
				MBDABOECGJH = FAGMGGJEEDO.MBDABOECGJH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IOPEKEBOEMP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IOPEKEBOEMP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BCHKCJMBCJF != FAGMGGJEEDO.BCHKCJMBCJF)
		{
			return false;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (JAJFKGGLGEN != FAGMGGJEEDO.JAJFKGGLGEN)
		{
			return false;
		}
		if (MBDABOECGJH != FAGMGGJEEDO.MBDABOECGJH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BCHKCJMBCJF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BCHKCJMBCJF);
		}
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (JAJFKGGLGEN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(JAJFKGGLGEN);
		}
		if (MBDABOECGJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(MBDABOECGJH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IOPEKEBOEMP()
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
