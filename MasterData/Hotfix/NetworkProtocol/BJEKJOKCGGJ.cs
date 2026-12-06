using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BJEKJOKCGGJ : IMessage<BJEKJOKCGGJ>, IMessage, IEquatable<BJEKJOKCGGJ>, IDeepCloneable<BJEKJOKCGGJ>, IBufferMessage
{
	private static readonly MessageParser<BJEKJOKCGGJ> MMNJJHHIGGP = new MessageParser<BJEKJOKCGGJ>(() => new BJEKJOKCGGJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OIOIAIJKDPD = 1;

	private uint PBIAOLFIJOP;

	public const int MMBEKDPOBDJ = 8;

	private uint DMNLGKCFFGL;

	public const int JHIFIEFHPDC = 6;

	private int HBDHEENDADF;

	public const int EAPDOBOGBPE = 7;

	private int EFHMOEJKMAI;

	public const int EGIEGCPMKGI = 2;

	private int BDJEEDKCFIG;

	public const int HOACFIIJANL = 3;

	private CKDAPIHINHK IFDIDKAAOJG;

	public const int BMDLKJMCBBP = 5;

	private uint ENDAHCENIBB;

	public const int OPGLOHMMIII = 4;

	private bool PCOKJCMEKPM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BJEKJOKCGGJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(27);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LDDHHGFEBBI
	{
		get
		{
			return DMNLGKCFFGL;
		}
		set
		{
			DMNLGKCFFGL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CKDAPIHINHK MAAHNFPPCKM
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NOHGJOLBDLP
	{
		get
		{
			return ENDAHCENIBB;
		}
		set
		{
			ENDAHCENIBB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool BDECDKOIEJO
	{
		get
		{
			return PCOKJCMEKPM;
		}
		set
		{
			PCOKJCMEKPM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BJEKJOKCGGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			if (FAGMGGJEEDO.LDDHHGFEBBI != 0)
			{
				LDDHHGFEBBI = FAGMGGJEEDO.LDDHHGFEBBI;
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
			if (FAGMGGJEEDO.MAAHNFPPCKM != CKDAPIHINHK.NoneNull)
			{
				MAAHNFPPCKM = FAGMGGJEEDO.MAAHNFPPCKM;
			}
			if (FAGMGGJEEDO.NOHGJOLBDLP != 0)
			{
				NOHGJOLBDLP = FAGMGGJEEDO.NOHGJOLBDLP;
			}
			if (FAGMGGJEEDO.BDECDKOIEJO)
			{
				BDECDKOIEJO = FAGMGGJEEDO.BDECDKOIEJO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BJEKJOKCGGJ Clone()
	{
		return new BJEKJOKCGGJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BJEKJOKCGGJ FAGMGGJEEDO)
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
		if (LDDHHGFEBBI != FAGMGGJEEDO.LDDHHGFEBBI)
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
		if (NOHGJOLBDLP != FAGMGGJEEDO.NOHGJOLBDLP)
		{
			return false;
		}
		if (BDECDKOIEJO != FAGMGGJEEDO.BDECDKOIEJO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BJEKJOKCGGJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				DMHBIJDDLPH = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				MAAHNFPPCKM = (CKDAPIHINHK)NJLELAOLJLP.ReadEnum();
				break;
			case 32u:
				BDECDKOIEJO = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				NOHGJOLBDLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				PODMDOOAFKO = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				MONDJBFNHCO = NJLELAOLJLP.ReadInt32();
				break;
			case 64u:
				LDDHHGFEBBI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (DMHBIJDDLPH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(DMHBIJDDLPH);
		}
		if (MAAHNFPPCKM != CKDAPIHINHK.NoneNull)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)MAAHNFPPCKM);
		}
		if (BDECDKOIEJO)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(BDECDKOIEJO);
		}
		if (NOHGJOLBDLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NOHGJOLBDLP);
		}
		if (PODMDOOAFKO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(PODMDOOAFKO);
		}
		if (MONDJBFNHCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(MONDJBFNHCO);
		}
		if (LDDHHGFEBBI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(LDDHHGFEBBI);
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
		if (LDDHHGFEBBI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDDHHGFEBBI);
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
		if (MAAHNFPPCKM != CKDAPIHINHK.NoneNull)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MAAHNFPPCKM);
		}
		if (NOHGJOLBDLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NOHGJOLBDLP);
		}
		if (BDECDKOIEJO)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
		if (LDDHHGFEBBI != 0)
		{
			num ^= LDDHHGFEBBI.GetHashCode();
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
		if (MAAHNFPPCKM != CKDAPIHINHK.NoneNull)
		{
			num ^= MAAHNFPPCKM.GetHashCode();
		}
		if (NOHGJOLBDLP != 0)
		{
			num ^= NOHGJOLBDLP.GetHashCode();
		}
		if (BDECDKOIEJO)
		{
			num ^= BDECDKOIEJO.GetHashCode();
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
	public BJEKJOKCGGJ(BJEKJOKCGGJ FAGMGGJEEDO)
		: this()
	{
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		DMNLGKCFFGL = FAGMGGJEEDO.DMNLGKCFFGL;
		HBDHEENDADF = FAGMGGJEEDO.HBDHEENDADF;
		EFHMOEJKMAI = FAGMGGJEEDO.EFHMOEJKMAI;
		BDJEEDKCFIG = FAGMGGJEEDO.BDJEEDKCFIG;
		IFDIDKAAOJG = FAGMGGJEEDO.IFDIDKAAOJG;
		ENDAHCENIBB = FAGMGGJEEDO.ENDAHCENIBB;
		PCOKJCMEKPM = FAGMGGJEEDO.PCOKJCMEKPM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BJEKJOKCGGJ()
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
