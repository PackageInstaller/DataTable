using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IBMJMCGFLHG : FNJFJGIKAEC, IMessage<IBMJMCGFLHG>, IMessage, IEquatable<IBMJMCGFLHG>, IDeepCloneable<IBMJMCGFLHG>
{
	private static readonly MessageParser<IBMJMCGFLHG> MMNJJHHIGGP = new MessageParser<IBMJMCGFLHG>(() => new IBMJMCGFLHG());

	public const int KFDMBOGKPAG = 1;

	private uint FLBKMPHKMMK;

	public const int OLKBFIGCHCP = 2;

	private string CCODHGKAEHK = "";

	public const int FMPIBHLABBL = 3;

	private string CPEFDPAHJKL = "";

	public const int EHOCPPFDKOG = 4;

	private string EMMPNKLLHMN = "";

	[DebuggerNonUserCode]
	public static MessageParser<IBMJMCGFLHG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MultiWaveGradeShowReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OCIDOHDCKOC
	{
		get
		{
			return FLBKMPHKMMK;
		}
		set
		{
			FLBKMPHKMMK = value;
		}
	}

	[DebuggerNonUserCode]
	public string DJABACCPEIB
	{
		get
		{
			return CCODHGKAEHK;
		}
		set
		{
			CCODHGKAEHK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MLGDDLNOKAI
	{
		get
		{
			return CPEFDPAHJKL;
		}
		set
		{
			CPEFDPAHJKL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GOLFJGOOBHC
	{
		get
		{
			return EMMPNKLLHMN;
		}
		set
		{
			EMMPNKLLHMN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint HBAJGBJBAAD => OCIDOHDCKOC;

	public string LBAHFFPMGPP => DJABACCPEIB;

	public string HEKAPLDLAML => MLGDDLNOKAI;

	public string PLEPNHLPONK => GOLFJGOOBHC;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OCIDOHDCKOC != 0)
		{
			num ^= OCIDOHDCKOC.GetHashCode();
		}
		if (DJABACCPEIB.Length != 0)
		{
			num ^= DJABACCPEIB.GetHashCode();
		}
		if (MLGDDLNOKAI.Length != 0)
		{
			num ^= MLGDDLNOKAI.GetHashCode();
		}
		if (GOLFJGOOBHC.Length != 0)
		{
			num ^= GOLFJGOOBHC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OCIDOHDCKOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OCIDOHDCKOC);
		}
		if (DJABACCPEIB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(DJABACCPEIB);
		}
		if (MLGDDLNOKAI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MLGDDLNOKAI);
		}
		if (GOLFJGOOBHC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(GOLFJGOOBHC);
		}
	}

	[DebuggerNonUserCode]
	public IBMJMCGFLHG()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IBMJMCGFLHG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OCIDOHDCKOC != 0)
			{
				OCIDOHDCKOC = FAGMGGJEEDO.OCIDOHDCKOC;
			}
			if (FAGMGGJEEDO.DJABACCPEIB.Length != 0)
			{
				DJABACCPEIB = FAGMGGJEEDO.DJABACCPEIB;
			}
			if (FAGMGGJEEDO.MLGDDLNOKAI.Length != 0)
			{
				MLGDDLNOKAI = FAGMGGJEEDO.MLGDDLNOKAI;
			}
			if (FAGMGGJEEDO.GOLFJGOOBHC.Length != 0)
			{
				GOLFJGOOBHC = FAGMGGJEEDO.GOLFJGOOBHC;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OCIDOHDCKOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCIDOHDCKOC);
		}
		if (DJABACCPEIB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DJABACCPEIB);
		}
		if (MLGDDLNOKAI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MLGDDLNOKAI);
		}
		if (GOLFJGOOBHC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GOLFJGOOBHC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(IBMJMCGFLHG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OCIDOHDCKOC != FAGMGGJEEDO.OCIDOHDCKOC)
		{
			return false;
		}
		if (DJABACCPEIB != FAGMGGJEEDO.DJABACCPEIB)
		{
			return false;
		}
		if (MLGDDLNOKAI != FAGMGGJEEDO.MLGDDLNOKAI)
		{
			return false;
		}
		if (GOLFJGOOBHC != FAGMGGJEEDO.GOLFJGOOBHC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public IBMJMCGFLHG(IBMJMCGFLHG FAGMGGJEEDO)
		: this()
	{
		FLBKMPHKMMK = FAGMGGJEEDO.FLBKMPHKMMK;
		CCODHGKAEHK = FAGMGGJEEDO.CCODHGKAEHK;
		CPEFDPAHJKL = FAGMGGJEEDO.CPEFDPAHJKL;
		EMMPNKLLHMN = FAGMGGJEEDO.EMMPNKLLHMN;
	}

	public override long GetID()
	{
		return OCIDOHDCKOC;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				OCIDOHDCKOC = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				DJABACCPEIB = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				MLGDDLNOKAI = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				GOLFJGOOBHC = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IBMJMCGFLHG Clone()
	{
		return new IBMJMCGFLHG(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IBMJMCGFLHG);
	}
}
