using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LPLCDHKCGEJ : FNJFJGIKAEC, IMessage<LPLCDHKCGEJ>, IMessage, IEquatable<LPLCDHKCGEJ>, IDeepCloneable<LPLCDHKCGEJ>, OCKHJIPBLAO
{
	private static readonly MessageParser<LPLCDHKCGEJ> MMNJJHHIGGP = new MessageParser<LPLCDHKCGEJ>(() => new LPLCDHKCGEJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OAGMJJIGLHF = 2;

	private uint EMPOALIKOMG;

	public const int OMGIHBDPKLA = 3;

	private string HNJNDOOFJEO = "";

	public const int KEFAENENPAM = 4;

	private uint JHCFDGELPMO;

	public const int HBGOFNHFGNK = 5;

	private string IJLNFFBALJC = "";

	[DebuggerNonUserCode]
	public static MessageParser<LPLCDHKCGEJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SandboxBuffReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MCECGOJNAPA
	{
		get
		{
			return EMPOALIKOMG;
		}
		set
		{
			EMPOALIKOMG = value;
		}
	}

	[DebuggerNonUserCode]
	public string PEJHJCMIFHL
	{
		get
		{
			return HNJNDOOFJEO;
		}
		set
		{
			HNJNDOOFJEO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint BCGPELFIKIG
	{
		get
		{
			return JHCFDGELPMO;
		}
		set
		{
			JHCFDGELPMO = value;
		}
	}

	[DebuggerNonUserCode]
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint MOELFJNGPDD => MCECGOJNAPA;

	public string ENLMGGLOEFO => PEJHJCMIFHL;

	public uint KAFGIBBJCFC => BCGPELFIKIG;

	public string HJANMMINPGN => GPCAEFFCAME;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MCECGOJNAPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PEJHJCMIFHL);
		}
		if (BCGPELFIKIG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BCGPELFIKIG);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MCECGOJNAPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(PEJHJCMIFHL);
		}
		if (BCGPELFIKIG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BCGPELFIKIG);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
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
				MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				PEJHJCMIFHL = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				BCGPELFIKIG = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public LPLCDHKCGEJ Clone()
	{
		return new LPLCDHKCGEJ(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LPLCDHKCGEJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MCECGOJNAPA != 0)
			{
				MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
			}
			if (FAGMGGJEEDO.PEJHJCMIFHL.Length != 0)
			{
				PEJHJCMIFHL = FAGMGGJEEDO.PEJHJCMIFHL;
			}
			if (FAGMGGJEEDO.BCGPELFIKIG != 0)
			{
				BCGPELFIKIG = FAGMGGJEEDO.BCGPELFIKIG;
			}
			if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
			{
				GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			num ^= PEJHJCMIFHL.GetHashCode();
		}
		if (BCGPELFIKIG != 0)
		{
			num ^= BCGPELFIKIG.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LPLCDHKCGEJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(LPLCDHKCGEJ FAGMGGJEEDO)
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
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
		{
			return false;
		}
		if (PEJHJCMIFHL != FAGMGGJEEDO.PEJHJCMIFHL)
		{
			return false;
		}
		if (BCGPELFIKIG != FAGMGGJEEDO.BCGPELFIKIG)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LPLCDHKCGEJ()
	{
	}

	[DebuggerNonUserCode]
	public LPLCDHKCGEJ(LPLCDHKCGEJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		HNJNDOOFJEO = FAGMGGJEEDO.HNJNDOOFJEO;
		JHCFDGELPMO = FAGMGGJEEDO.JHCFDGELPMO;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
	}

	public void Init()
	{
		LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(MCECGOJNAPA, ignoreEmpty: true)?.MABDCINDBEB(BJHIGAPDGBP);
	}
}
