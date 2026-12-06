using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PDBIGJABHBL : FNJFJGIKAEC, IMessage<PDBIGJABHBL>, IMessage, IEquatable<PDBIGJABHBL>, IDeepCloneable<PDBIGJABHBL>, OCKHJIPBLAO, GBOCJAFKBJN
{
	private static readonly MessageParser<PDBIGJABHBL> MMNJJHHIGGP = new MessageParser<PDBIGJABHBL>(() => new PDBIGJABHBL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KOHCCCAAIAP = 2;

	private uint FFGEFDMLLHK;

	public const int LKLGFFBMGNN = 3;

	private uint BLBHJKJBAKM;

	public const int EGJONBJCNDG = 4;

	private string OMJBBCEGOFA = "";

	public const int OAGMJJIGLHF = 5;

	private string EMPOALIKOMG = "";

	[DebuggerNonUserCode]
	public static MessageParser<PDBIGJABHBL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2PreciousSkillReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint EMJEPGKGGCF
	{
		get
		{
			return FFGEFDMLLHK;
		}
		set
		{
			FFGEFDMLLHK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AMOOGBFOCCJ
	{
		get
		{
			return BLBHJKJBAKM;
		}
		set
		{
			BLBHJKJBAKM = value;
		}
	}

	[DebuggerNonUserCode]
	public string JOGIIONLBAD
	{
		get
		{
			return OMJBBCEGOFA;
		}
		set
		{
			OMJBBCEGOFA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MCECGOJNAPA
	{
		get
		{
			return EMPOALIKOMG;
		}
		set
		{
			EMPOALIKOMG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KLNPBCDHMEH => EMJEPGKGGCF;

	public uint PAICNDDONKG => AMOOGBFOCCJ;

	public string LAPDJNJBCBK => JOGIIONLBAD;

	public string MOELFJNGPDD => MCECGOJNAPA;

	[DebuggerNonUserCode]
	public PDBIGJABHBL Clone()
	{
		return new PDBIGJABHBL(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(PDBIGJABHBL FAGMGGJEEDO)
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
		if (EMJEPGKGGCF != FAGMGGJEEDO.EMJEPGKGGCF)
		{
			return false;
		}
		if (AMOOGBFOCCJ != FAGMGGJEEDO.AMOOGBFOCCJ)
		{
			return false;
		}
		if (JOGIIONLBAD != FAGMGGJEEDO.JOGIIONLBAD)
		{
			return false;
		}
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PDBIGJABHBL);
	}

	public void Init()
	{
		JOLPLDKCLNG.CPANKKGFGFG(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				EMJEPGKGGCF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				AMOOGBFOCCJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				JOGIIONLBAD = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				MCECGOJNAPA = NJLELAOLJLP.ReadString();
				break;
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
		if (EMJEPGKGGCF != 0)
		{
			num ^= EMJEPGKGGCF.GetHashCode();
		}
		if (AMOOGBFOCCJ != 0)
		{
			num ^= AMOOGBFOCCJ.GetHashCode();
		}
		if (JOGIIONLBAD.Length != 0)
		{
			num ^= JOGIIONLBAD.GetHashCode();
		}
		if (MCECGOJNAPA.Length != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PDBIGJABHBL(PDBIGJABHBL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FFGEFDMLLHK = FAGMGGJEEDO.FFGEFDMLLHK;
		BLBHJKJBAKM = FAGMGGJEEDO.BLBHJKJBAKM;
		OMJBBCEGOFA = FAGMGGJEEDO.OMJBBCEGOFA;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (EMJEPGKGGCF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EMJEPGKGGCF);
		}
		if (AMOOGBFOCCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(AMOOGBFOCCJ);
		}
		if (JOGIIONLBAD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(JOGIIONLBAD);
		}
		if (MCECGOJNAPA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(MCECGOJNAPA);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PDBIGJABHBL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.EMJEPGKGGCF != 0)
			{
				EMJEPGKGGCF = FAGMGGJEEDO.EMJEPGKGGCF;
			}
			if (FAGMGGJEEDO.AMOOGBFOCCJ != 0)
			{
				AMOOGBFOCCJ = FAGMGGJEEDO.AMOOGBFOCCJ;
			}
			if (FAGMGGJEEDO.JOGIIONLBAD.Length != 0)
			{
				JOGIIONLBAD = FAGMGGJEEDO.JOGIIONLBAD;
			}
			if (FAGMGGJEEDO.MCECGOJNAPA.Length != 0)
			{
				MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (EMJEPGKGGCF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EMJEPGKGGCF);
		}
		if (AMOOGBFOCCJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AMOOGBFOCCJ);
		}
		if (JOGIIONLBAD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JOGIIONLBAD);
		}
		if (MCECGOJNAPA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MCECGOJNAPA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PDBIGJABHBL()
	{
	}
}
