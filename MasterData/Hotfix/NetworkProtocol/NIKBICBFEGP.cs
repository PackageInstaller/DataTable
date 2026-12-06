using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NIKBICBFEGP : IMessage<NIKBICBFEGP>, IMessage, IEquatable<NIKBICBFEGP>, IDeepCloneable<NIKBICBFEGP>, IBufferMessage
{
	private static readonly MessageParser<NIKBICBFEGP> MMNJJHHIGGP = new MessageParser<NIKBICBFEGP>(() => new NIKBICBFEGP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OIOIAIJKDPD = 1;

	private uint PBIAOLFIJOP;

	public const int JHIFIEFHPDC = 2;

	private int HBDHEENDADF;

	public const int EAPDOBOGBPE = 3;

	private int EFHMOEJKMAI;

	public const int EGIEGCPMKGI = 4;

	private int BDJEEDKCFIG;

	public const int HOACFIIJANL = 5;

	private HCHGLHAGGBL IFDIDKAAOJG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NIKBICBFEGP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(21);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PODMDOOAFKO
	{
		get
		{
			return HBDHEENDADF;
		}
		set
		{
			HBDHEENDADF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int MONDJBFNHCO
	{
		get
		{
			return EFHMOEJKMAI;
		}
		set
		{
			EFHMOEJKMAI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DMHBIJDDLPH
	{
		get
		{
			return BDJEEDKCFIG;
		}
		set
		{
			BDJEEDKCFIG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HCHGLHAGGBL MAAHNFPPCKM
	{
		get
		{
			return IFDIDKAAOJG;
		}
		set
		{
			IFDIDKAAOJG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NIKBICBFEGP Clone()
	{
		return new NIKBICBFEGP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (PODMDOOAFKO != 0)
		{
			num ^= PODMDOOAFKO.GetHashCode();
		}
		if (MONDJBFNHCO != 0)
		{
			num ^= MONDJBFNHCO.GetHashCode();
		}
		if (DMHBIJDDLPH != 0)
		{
			num ^= DMHBIJDDLPH.GetHashCode();
		}
		if (MAAHNFPPCKM != HCHGLHAGGBL.SystemNone)
		{
			num ^= MAAHNFPPCKM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				PODMDOOAFKO = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				MONDJBFNHCO = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				DMHBIJDDLPH = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				MAAHNFPPCKM = (HCHGLHAGGBL)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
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
		if (PODMDOOAFKO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(PODMDOOAFKO);
		}
		if (MONDJBFNHCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(MONDJBFNHCO);
		}
		if (DMHBIJDDLPH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(DMHBIJDDLPH);
		}
		if (MAAHNFPPCKM != HCHGLHAGGBL.SystemNone)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteEnum((int)MAAHNFPPCKM);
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
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (PODMDOOAFKO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PODMDOOAFKO);
		}
		if (MONDJBFNHCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MONDJBFNHCO);
		}
		if (DMHBIJDDLPH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DMHBIJDDLPH);
		}
		if (MAAHNFPPCKM != HCHGLHAGGBL.SystemNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MAAHNFPPCKM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NIKBICBFEGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			if (FAGMGGJEEDO.PODMDOOAFKO != 0)
			{
				PODMDOOAFKO = FAGMGGJEEDO.PODMDOOAFKO;
			}
			if (FAGMGGJEEDO.MONDJBFNHCO != 0)
			{
				MONDJBFNHCO = FAGMGGJEEDO.MONDJBFNHCO;
			}
			if (FAGMGGJEEDO.DMHBIJDDLPH != 0)
			{
				DMHBIJDDLPH = FAGMGGJEEDO.DMHBIJDDLPH;
			}
			if (FAGMGGJEEDO.MAAHNFPPCKM != HCHGLHAGGBL.SystemNone)
			{
				MAAHNFPPCKM = FAGMGGJEEDO.MAAHNFPPCKM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NIKBICBFEGP(NIKBICBFEGP FAGMGGJEEDO)
		: this()
	{
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		HBDHEENDADF = FAGMGGJEEDO.HBDHEENDADF;
		EFHMOEJKMAI = FAGMGGJEEDO.EFHMOEJKMAI;
		BDJEEDKCFIG = FAGMGGJEEDO.BDJEEDKCFIG;
		IFDIDKAAOJG = FAGMGGJEEDO.IFDIDKAAOJG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NIKBICBFEGP FAGMGGJEEDO)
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
		if (PODMDOOAFKO != FAGMGGJEEDO.PODMDOOAFKO)
		{
			return false;
		}
		if (MONDJBFNHCO != FAGMGGJEEDO.MONDJBFNHCO)
		{
			return false;
		}
		if (DMHBIJDDLPH != FAGMGGJEEDO.DMHBIJDDLPH)
		{
			return false;
		}
		if (MAAHNFPPCKM != FAGMGGJEEDO.MAAHNFPPCKM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NIKBICBFEGP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NIKBICBFEGP()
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
