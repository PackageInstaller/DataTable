using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GBEINAFAJOJ : FNJFJGIKAEC, IMessage<GBEINAFAJOJ>, IMessage, IEquatable<GBEINAFAJOJ>, IDeepCloneable<GBEINAFAJOJ>
{
	private static readonly MessageParser<GBEINAFAJOJ> MMNJJHHIGGP = new MessageParser<GBEINAFAJOJ>(() => new GBEINAFAJOJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OEJODKMGLDO = 2;

	private uint LOPEJALLJGG;

	public const int OAGMJJIGLHF = 3;

	private uint EMPOALIKOMG;

	public const int DCLMEINOKFL = 4;

	private uint GJCEAPCLNBB;

	public const int GOJFFCDLNFD = 5;

	private string IBNJABGEMHM = "";

	public const int MDOLPDPPFEO = 6;

	private string KMMNEOIDNEL = "";

	public const int OCIGOELIEGE = 7;

	private string MFPHHOOKBBH = "";

	public const int HBGOFNHFGNK = 8;

	private string IJLNFFBALJC = "";

	[DebuggerNonUserCode]
	public static MessageParser<GBEINAFAJOJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleBulletReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint FHNOPIJEJMA
	{
		get
		{
			return LOPEJALLJGG;
		}
		set
		{
			LOPEJALLJGG = value;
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
	public uint LIEODHMIBFK
	{
		get
		{
			return GJCEAPCLNBB;
		}
		set
		{
			GJCEAPCLNBB = value;
		}
	}

	[DebuggerNonUserCode]
	public string IGPFHNLFAPE
	{
		get
		{
			return IBNJABGEMHM;
		}
		set
		{
			IBNJABGEMHM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LBFFHLHDPHF
	{
		get
		{
			return KMMNEOIDNEL;
		}
		set
		{
			KMMNEOIDNEL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NAOOALFNBBD
	{
		get
		{
			return MFPHHOOKBBH;
		}
		set
		{
			MFPHHOOKBBH = ProtoPreconditions.CheckNotNull(value, "value");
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

	public uint FBGGANHPOHP => FHNOPIJEJMA;

	public uint MOELFJNGPDD => MCECGOJNAPA;

	public uint HMPGHHBPOPI => LIEODHMIBFK;

	public string BLLIHLPKDIG => IGPFHNLFAPE;

	public string KAFHEPNCPKM => LBFFHLHDPHF;

	public string FCFGBGMLMBO => NAOOALFNBBD;

	public string HJANMMINPGN => GPCAEFFCAME;

	[DebuggerNonUserCode]
	public GBEINAFAJOJ Clone()
	{
		return new GBEINAFAJOJ(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (FHNOPIJEJMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FHNOPIJEJMA);
		}
		if (MCECGOJNAPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
		}
		if (LIEODHMIBFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LIEODHMIBFK);
		}
		if (IGPFHNLFAPE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(IGPFHNLFAPE);
		}
		if (LBFFHLHDPHF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(LBFFHLHDPHF);
		}
		if (NAOOALFNBBD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(NAOOALFNBBD);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GBEINAFAJOJ FAGMGGJEEDO)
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
		if (FHNOPIJEJMA != FAGMGGJEEDO.FHNOPIJEJMA)
		{
			return false;
		}
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
		{
			return false;
		}
		if (LIEODHMIBFK != FAGMGGJEEDO.LIEODHMIBFK)
		{
			return false;
		}
		if (IGPFHNLFAPE != FAGMGGJEEDO.IGPFHNLFAPE)
		{
			return false;
		}
		if (LBFFHLHDPHF != FAGMGGJEEDO.LBFFHLHDPHF)
		{
			return false;
		}
		if (NAOOALFNBBD != FAGMGGJEEDO.NAOOALFNBBD)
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
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (FHNOPIJEJMA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHNOPIJEJMA);
		}
		if (MCECGOJNAPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
		}
		if (LIEODHMIBFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LIEODHMIBFK);
		}
		if (IGPFHNLFAPE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IGPFHNLFAPE);
		}
		if (LBFFHLHDPHF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LBFFHLHDPHF);
		}
		if (NAOOALFNBBD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NAOOALFNBBD);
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
	public GBEINAFAJOJ()
	{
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
				FHNOPIJEJMA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LIEODHMIBFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				IGPFHNLFAPE = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				LBFFHLHDPHF = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				NAOOALFNBBD = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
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
		if (FHNOPIJEJMA != 0)
		{
			num ^= FHNOPIJEJMA.GetHashCode();
		}
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		if (LIEODHMIBFK != 0)
		{
			num ^= LIEODHMIBFK.GetHashCode();
		}
		if (IGPFHNLFAPE.Length != 0)
		{
			num ^= IGPFHNLFAPE.GetHashCode();
		}
		if (LBFFHLHDPHF.Length != 0)
		{
			num ^= LBFFHLHDPHF.GetHashCode();
		}
		if (NAOOALFNBBD.Length != 0)
		{
			num ^= NAOOALFNBBD.GetHashCode();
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
		return Equals(FAGMGGJEEDO as GBEINAFAJOJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GBEINAFAJOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FHNOPIJEJMA != 0)
			{
				FHNOPIJEJMA = FAGMGGJEEDO.FHNOPIJEJMA;
			}
			if (FAGMGGJEEDO.MCECGOJNAPA != 0)
			{
				MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
			}
			if (FAGMGGJEEDO.LIEODHMIBFK != 0)
			{
				LIEODHMIBFK = FAGMGGJEEDO.LIEODHMIBFK;
			}
			if (FAGMGGJEEDO.IGPFHNLFAPE.Length != 0)
			{
				IGPFHNLFAPE = FAGMGGJEEDO.IGPFHNLFAPE;
			}
			if (FAGMGGJEEDO.LBFFHLHDPHF.Length != 0)
			{
				LBFFHLHDPHF = FAGMGGJEEDO.LBFFHLHDPHF;
			}
			if (FAGMGGJEEDO.NAOOALFNBBD.Length != 0)
			{
				NAOOALFNBBD = FAGMGGJEEDO.NAOOALFNBBD;
			}
			if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
			{
				GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GBEINAFAJOJ(GBEINAFAJOJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LOPEJALLJGG = FAGMGGJEEDO.LOPEJALLJGG;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		GJCEAPCLNBB = FAGMGGJEEDO.GJCEAPCLNBB;
		IBNJABGEMHM = FAGMGGJEEDO.IBNJABGEMHM;
		KMMNEOIDNEL = FAGMGGJEEDO.KMMNEOIDNEL;
		MFPHHOOKBBH = FAGMGGJEEDO.MFPHHOOKBBH;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
	}
}
