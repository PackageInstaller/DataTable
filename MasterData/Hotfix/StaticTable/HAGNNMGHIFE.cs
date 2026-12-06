using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HAGNNMGHIFE : FNJFJGIKAEC, IMessage<HAGNNMGHIFE>, IMessage, IEquatable<HAGNNMGHIFE>, IDeepCloneable<HAGNNMGHIFE>
{
	private static readonly MessageParser<HAGNNMGHIFE> MMNJJHHIGGP = new MessageParser<HAGNNMGHIFE>(() => new HAGNNMGHIFE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MHMKHLLBLAG = 2;

	private int BBFMEGMPIEK;

	public const int OAGMJJIGLHF = 3;

	private uint EMPOALIKOMG;

	public const int BCEMFIKPEOD = 4;

	private uint GCPEBAMHEKD;

	public const int ILODPIGIPJP = 5;

	private string APMJGIGHIMF = "";

	[DebuggerNonUserCode]
	public static MessageParser<HAGNNMGHIFE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimulationAutoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int KKGEHCPMFDC
	{
		get
		{
			return BBFMEGMPIEK;
		}
		set
		{
			BBFMEGMPIEK = value;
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
	public uint EMNKEDHCHKD
	{
		get
		{
			return GCPEBAMHEKD;
		}
		set
		{
			GCPEBAMHEKD = value;
		}
	}

	[DebuggerNonUserCode]
	public string JKHLOJHBMDD
	{
		get
		{
			return APMJGIGHIMF;
		}
		set
		{
			APMJGIGHIMF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int IEELGIJIDAL => KKGEHCPMFDC;

	public uint MOELFJNGPDD => MCECGOJNAPA;

	public uint OLBLNEDFCPE => EMNKEDHCHKD;

	public string MFDGJNDEAPN => JKHLOJHBMDD;

	[DebuggerNonUserCode]
	public HAGNNMGHIFE(HAGNNMGHIFE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BBFMEGMPIEK = FAGMGGJEEDO.BBFMEGMPIEK;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		GCPEBAMHEKD = FAGMGGJEEDO.GCPEBAMHEKD;
		APMJGIGHIMF = FAGMGGJEEDO.APMJGIGHIMF;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public HAGNNMGHIFE()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(HAGNNMGHIFE FAGMGGJEEDO)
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
		if (KKGEHCPMFDC != FAGMGGJEEDO.KKGEHCPMFDC)
		{
			return false;
		}
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
		{
			return false;
		}
		if (EMNKEDHCHKD != FAGMGGJEEDO.EMNKEDHCHKD)
		{
			return false;
		}
		if (JKHLOJHBMDD != FAGMGGJEEDO.JKHLOJHBMDD)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public HAGNNMGHIFE Clone()
	{
		return new HAGNNMGHIFE(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (KKGEHCPMFDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KKGEHCPMFDC);
		}
		if (MCECGOJNAPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
		}
		if (EMNKEDHCHKD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EMNKEDHCHKD);
		}
		if (JKHLOJHBMDD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JKHLOJHBMDD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HAGNNMGHIFE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.KKGEHCPMFDC != 0)
			{
				KKGEHCPMFDC = FAGMGGJEEDO.KKGEHCPMFDC;
			}
			if (FAGMGGJEEDO.MCECGOJNAPA != 0)
			{
				MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
			}
			if (FAGMGGJEEDO.EMNKEDHCHKD != 0)
			{
				EMNKEDHCHKD = FAGMGGJEEDO.EMNKEDHCHKD;
			}
			if (FAGMGGJEEDO.JKHLOJHBMDD.Length != 0)
			{
				JKHLOJHBMDD = FAGMGGJEEDO.JKHLOJHBMDD;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HAGNNMGHIFE);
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
				KKGEHCPMFDC = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				EMNKEDHCHKD = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				JKHLOJHBMDD = NJLELAOLJLP.ReadString();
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
		if (KKGEHCPMFDC != 0)
		{
			num ^= KKGEHCPMFDC.GetHashCode();
		}
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		if (EMNKEDHCHKD != 0)
		{
			num ^= EMNKEDHCHKD.GetHashCode();
		}
		if (JKHLOJHBMDD.Length != 0)
		{
			num ^= JKHLOJHBMDD.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (KKGEHCPMFDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(KKGEHCPMFDC);
		}
		if (MCECGOJNAPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
		}
		if (EMNKEDHCHKD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EMNKEDHCHKD);
		}
		if (JKHLOJHBMDD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(JKHLOJHBMDD);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
