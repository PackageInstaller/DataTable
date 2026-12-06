using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OOKDHKGILDA : FNJFJGIKAEC, IMessage<OOKDHKGILDA>, IMessage, IEquatable<OOKDHKGILDA>, IDeepCloneable<OOKDHKGILDA>
{
	private static readonly MessageParser<OOKDHKGILDA> MMNJJHHIGGP = new MessageParser<OOKDHKGILDA>(() => new OOKDHKGILDA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int LKMFBFFEDAK = 3;

	private uint JIBLHLBHOCC;

	public const int OBKLCNDHEBC = 4;

	private uint AFDAKIJFIGB;

	public const int OAGMJJIGLHF = 5;

	private static readonly FieldCodec<uint> HCEKGPLPKOF = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> EMPOALIKOMG = new RepeatedField<uint>();

	public const int OBIJNEEFBCA = 6;

	private uint JOOMKMPGJND;

	[DebuggerNonUserCode]
	public static MessageParser<OOKDHKGILDA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventWorldbossMissionReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JMMBCAFFMFE
	{
		get
		{
			return AFDAKIJFIGB;
		}
		set
		{
			AFDAKIJFIGB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MCECGOJNAPA => EMPOALIKOMG;

	[DebuggerNonUserCode]
	public uint EAFGFACGJOP
	{
		get
		{
			return JOOMKMPGJND;
		}
		set
		{
			JOOMKMPGJND = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public uint GEEGCDFMLFE => JMMBCAFFMFE;

	public RepeatedField<uint> MOELFJNGPDD => MCECGOJNAPA;

	public uint AONOBFFFPFK => EAFGFACGJOP;

	[DebuggerNonUserCode]
	public void MergeFrom(OOKDHKGILDA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.JMMBCAFFMFE != 0)
			{
				JMMBCAFFMFE = FAGMGGJEEDO.JMMBCAFFMFE;
			}
			EMPOALIKOMG.Add(FAGMGGJEEDO.EMPOALIKOMG);
			if (FAGMGGJEEDO.EAFGFACGJOP != 0)
			{
				EAFGFACGJOP = FAGMGGJEEDO.EAFGFACGJOP;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public OOKDHKGILDA(OOKDHKGILDA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		AFDAKIJFIGB = FAGMGGJEEDO.AFDAKIJFIGB;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG.Clone();
		JOOMKMPGJND = FAGMGGJEEDO.JOOMKMPGJND;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (JMMBCAFFMFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JMMBCAFFMFE);
		}
		num += EMPOALIKOMG.CalculateSize(HCEKGPLPKOF);
		if (EAFGFACGJOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EAFGFACGJOP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(OOKDHKGILDA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (JMMBCAFFMFE != FAGMGGJEEDO.JMMBCAFFMFE)
		{
			return false;
		}
		if (!EMPOALIKOMG.Equals(FAGMGGJEEDO.EMPOALIKOMG))
		{
			return false;
		}
		if (EAFGFACGJOP != FAGMGGJEEDO.EAFGFACGJOP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (JMMBCAFFMFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JMMBCAFFMFE);
		}
		EMPOALIKOMG.WriteTo(PIDKCNDGKEF, HCEKGPLPKOF);
		if (EAFGFACGJOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(EAFGFACGJOP);
		}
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JMMBCAFFMFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				EMPOALIKOMG.AddEntriesFrom(NJLELAOLJLP, HCEKGPLPKOF);
				break;
			case 48u:
				EAFGFACGJOP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public OOKDHKGILDA Clone()
	{
		return new OOKDHKGILDA(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OOKDHKGILDA);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (JMMBCAFFMFE != 0)
		{
			num ^= JMMBCAFFMFE.GetHashCode();
		}
		num ^= EMPOALIKOMG.GetHashCode();
		if (EAFGFACGJOP != 0)
		{
			num ^= EAFGFACGJOP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public OOKDHKGILDA()
	{
	}
}
