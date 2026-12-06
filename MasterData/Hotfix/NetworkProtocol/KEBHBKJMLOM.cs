using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KEBHBKJMLOM : IMessage<KEBHBKJMLOM>, IMessage, IEquatable<KEBHBKJMLOM>, IDeepCloneable<KEBHBKJMLOM>, IBufferMessage
{
	private static readonly MessageParser<KEBHBKJMLOM> MMNJJHHIGGP = new MessageParser<KEBHBKJMLOM>(() => new KEBHBKJMLOM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EECMJLJNNHG = 1;

	private uint JMCLNKNPHOA;

	public const int EEJIAIANDCM = 2;

	private uint OFIIOLANOMP;

	public const int OPGLOHMMIII = 3;

	private FNHMFMNANFM PCOKJCMEKPM;

	public const int EGIEGCPMKGI = 4;

	private uint BDJEEDKCFIG;

	public const int HOACFIIJANL = 5;

	private APCKDMHOCBC IFDIDKAAOJG;

	public const int BMDLKJMCBBP = 6;

	private uint ENDAHCENIBB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KEBHBKJMLOM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(170);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NEAPBHLELED
	{
		get
		{
			return JMCLNKNPHOA;
		}
		set
		{
			JMCLNKNPHOA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IGMMJGIAPCA
	{
		get
		{
			return OFIIOLANOMP;
		}
		set
		{
			OFIIOLANOMP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FNHMFMNANFM BDECDKOIEJO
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
	public uint DMHBIJDDLPH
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
	public APCKDMHOCBC MAAHNFPPCKM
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NEAPBHLELED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NEAPBHLELED);
		}
		if (IGMMJGIAPCA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IGMMJGIAPCA);
		}
		if (BDECDKOIEJO != FNHMFMNANFM.Consumption)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)BDECDKOIEJO);
		}
		if (DMHBIJDDLPH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DMHBIJDDLPH);
		}
		if (MAAHNFPPCKM != APCKDMHOCBC.None)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteEnum((int)MAAHNFPPCKM);
		}
		if (NOHGJOLBDLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NOHGJOLBDLP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KEBHBKJMLOM Clone()
	{
		return new KEBHBKJMLOM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NEAPBHLELED != 0)
		{
			num ^= NEAPBHLELED.GetHashCode();
		}
		if (IGMMJGIAPCA != 0)
		{
			num ^= IGMMJGIAPCA.GetHashCode();
		}
		if (BDECDKOIEJO != FNHMFMNANFM.Consumption)
		{
			num ^= BDECDKOIEJO.GetHashCode();
		}
		if (DMHBIJDDLPH != 0)
		{
			num ^= DMHBIJDDLPH.GetHashCode();
		}
		if (MAAHNFPPCKM != APCKDMHOCBC.None)
		{
			num ^= MAAHNFPPCKM.GetHashCode();
		}
		if (NOHGJOLBDLP != 0)
		{
			num ^= NOHGJOLBDLP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KEBHBKJMLOM(KEBHBKJMLOM FAGMGGJEEDO)
		: this()
	{
		JMCLNKNPHOA = FAGMGGJEEDO.JMCLNKNPHOA;
		OFIIOLANOMP = FAGMGGJEEDO.OFIIOLANOMP;
		PCOKJCMEKPM = FAGMGGJEEDO.PCOKJCMEKPM;
		BDJEEDKCFIG = FAGMGGJEEDO.BDJEEDKCFIG;
		IFDIDKAAOJG = FAGMGGJEEDO.IFDIDKAAOJG;
		ENDAHCENIBB = FAGMGGJEEDO.ENDAHCENIBB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KEBHBKJMLOM()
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
	public bool Equals(KEBHBKJMLOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NEAPBHLELED != FAGMGGJEEDO.NEAPBHLELED)
		{
			return false;
		}
		if (IGMMJGIAPCA != FAGMGGJEEDO.IGMMJGIAPCA)
		{
			return false;
		}
		if (BDECDKOIEJO != FAGMGGJEEDO.BDECDKOIEJO)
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
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KEBHBKJMLOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NEAPBHLELED != 0)
			{
				NEAPBHLELED = FAGMGGJEEDO.NEAPBHLELED;
			}
			if (FAGMGGJEEDO.IGMMJGIAPCA != 0)
			{
				IGMMJGIAPCA = FAGMGGJEEDO.IGMMJGIAPCA;
			}
			if (FAGMGGJEEDO.BDECDKOIEJO != FNHMFMNANFM.Consumption)
			{
				BDECDKOIEJO = FAGMGGJEEDO.BDECDKOIEJO;
			}
			if (FAGMGGJEEDO.DMHBIJDDLPH != 0)
			{
				DMHBIJDDLPH = FAGMGGJEEDO.DMHBIJDDLPH;
			}
			if (FAGMGGJEEDO.MAAHNFPPCKM != APCKDMHOCBC.None)
			{
				MAAHNFPPCKM = FAGMGGJEEDO.MAAHNFPPCKM;
			}
			if (FAGMGGJEEDO.NOHGJOLBDLP != 0)
			{
				NOHGJOLBDLP = FAGMGGJEEDO.NOHGJOLBDLP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KEBHBKJMLOM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NEAPBHLELED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEAPBHLELED);
		}
		if (IGMMJGIAPCA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGMMJGIAPCA);
		}
		if (BDECDKOIEJO != FNHMFMNANFM.Consumption)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BDECDKOIEJO);
		}
		if (DMHBIJDDLPH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMHBIJDDLPH);
		}
		if (MAAHNFPPCKM != APCKDMHOCBC.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MAAHNFPPCKM);
		}
		if (NOHGJOLBDLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NOHGJOLBDLP);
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
				NEAPBHLELED = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				IGMMJGIAPCA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BDECDKOIEJO = (FNHMFMNANFM)NJLELAOLJLP.ReadEnum();
				break;
			case 32u:
				DMHBIJDDLPH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MAAHNFPPCKM = (APCKDMHOCBC)NJLELAOLJLP.ReadEnum();
				break;
			case 48u:
				NOHGJOLBDLP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
