using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KJGOIADBFBH : FNJFJGIKAEC, IMessage<KJGOIADBFBH>, IMessage, IEquatable<KJGOIADBFBH>, IDeepCloneable<KJGOIADBFBH>
{
	private static readonly MessageParser<KJGOIADBFBH> MMNJJHHIGGP = new MessageParser<KJGOIADBFBH>(() => new KJGOIADBFBH());

	public const int KFDMBOGKPAG = 1;

	private uint FLBKMPHKMMK;

	public const int OLKBFIGCHCP = 2;

	private JPKBLHJDOAI CCODHGKAEHK;

	public const int FMPIBHLABBL = 3;

	private string CPEFDPAHJKL = "";

	public const int EHOCPPFDKOG = 4;

	private string EMMPNKLLHMN = "";

	[DebuggerNonUserCode]
	public static MessageParser<KJGOIADBFBH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GradeShowReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI DJABACCPEIB
	{
		get
		{
			return CCODHGKAEHK;
		}
		set
		{
			CCODHGKAEHK = value;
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

	public JPKBLHJDOAI LBAHFFPMGPP => DJABACCPEIB;

	public string HEKAPLDLAML => MLGDDLNOKAI;

	public string PLEPNHLPONK => GOLFJGOOBHC;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KJGOIADBFBH);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KJGOIADBFBH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OCIDOHDCKOC != 0)
		{
			OCIDOHDCKOC = FAGMGGJEEDO.OCIDOHDCKOC;
		}
		if (FAGMGGJEEDO.CCODHGKAEHK != null)
		{
			if (CCODHGKAEHK == null)
			{
				CCODHGKAEHK = new JPKBLHJDOAI();
			}
			DJABACCPEIB.MergeFrom(FAGMGGJEEDO.DJABACCPEIB);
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

	[DebuggerNonUserCode]
	public KJGOIADBFBH()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OCIDOHDCKOC != 0)
		{
			num ^= OCIDOHDCKOC.GetHashCode();
		}
		if (CCODHGKAEHK != null)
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
	public KJGOIADBFBH Clone()
	{
		return new KJGOIADBFBH(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OCIDOHDCKOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OCIDOHDCKOC);
		}
		if (CCODHGKAEHK != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(DJABACCPEIB);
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
	public KJGOIADBFBH(KJGOIADBFBH FAGMGGJEEDO)
		: this()
	{
		FLBKMPHKMMK = FAGMGGJEEDO.FLBKMPHKMMK;
		DJABACCPEIB = ((FAGMGGJEEDO.CCODHGKAEHK != null) ? FAGMGGJEEDO.DJABACCPEIB.Clone() : null);
		CPEFDPAHJKL = FAGMGGJEEDO.CPEFDPAHJKL;
		EMMPNKLLHMN = FAGMGGJEEDO.EMMPNKLLHMN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return OCIDOHDCKOC;
	}

	[DebuggerNonUserCode]
	public bool Equals(KJGOIADBFBH FAGMGGJEEDO)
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
		if (!object.Equals(DJABACCPEIB, FAGMGGJEEDO.DJABACCPEIB))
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
	public int CalculateSize()
	{
		int num = 0;
		if (OCIDOHDCKOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCIDOHDCKOC);
		}
		if (CCODHGKAEHK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DJABACCPEIB);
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
				if (CCODHGKAEHK == null)
				{
					CCODHGKAEHK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CCODHGKAEHK);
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
}
