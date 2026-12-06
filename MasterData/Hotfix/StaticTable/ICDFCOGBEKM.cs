using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ICDFCOGBEKM : FNJFJGIKAEC, IMessage<ICDFCOGBEKM>, IMessage, IEquatable<ICDFCOGBEKM>, IDeepCloneable<ICDFCOGBEKM>
{
	private static readonly MessageParser<ICDFCOGBEKM> MMNJJHHIGGP = new MessageParser<ICDFCOGBEKM>(() => new ICDFCOGBEKM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MJOJOCCODOF = 2;

	private uint OKCIGEFNANL;

	public const int DEPAJMLFFJD = 3;

	private uint OBAEIKJIDOH;

	public const int LFOIHLCFNDJ = 4;

	private uint JGLMOFMOGAH;

	public const int LCDIHNNMOBD = 5;

	private double AHOHOOGLIEA;

	public const int BMOIPCCPLMI = 6;

	private uint LCJDBCFEJFK;

	public const int OBKLCNDHEBC = 7;

	private uint AFDAKIJFIGB;

	public const int MCPBMCPLAFF = 8;

	private static readonly FieldCodec<uint> MOLIGEDBNKK = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> JNPOCJIHDBL = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<ICDFCOGBEKM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspStageReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MKFKIGOPDGB
	{
		get
		{
			return OKCIGEFNANL;
		}
		set
		{
			OKCIGEFNANL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DCEBFJAJFME
	{
		get
		{
			return OBAEIKJIDOH;
		}
		set
		{
			OBAEIKJIDOH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FEMODDLOBEC
	{
		get
		{
			return JGLMOFMOGAH;
		}
		set
		{
			JGLMOFMOGAH = value;
		}
	}

	[DebuggerNonUserCode]
	public double ELPMPHMDBCO
	{
		get
		{
			return AHOHOOGLIEA;
		}
		set
		{
			AHOHOOGLIEA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FJMLGHKEKDK
	{
		get
		{
			return LCJDBCFEJFK;
		}
		set
		{
			LCJDBCFEJFK = value;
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
	public RepeatedField<uint> OMDGCBEDBJH => JNPOCJIHDBL;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FGFDEEDIBAO => MKFKIGOPDGB;

	public uint GKMGBNOHFFP => DCEBFJAJFME;

	public uint GKICLIKDBFA => FEMODDLOBEC;

	public double JJBGBNHILAD => ELPMPHMDBCO;

	public uint LFFELFDLGPE => FJMLGHKEKDK;

	public uint GEEGCDFMLFE => JMMBCAFFMFE;

	public RepeatedField<uint> DLLLLOEMJAI => OMDGCBEDBJH;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public ICDFCOGBEKM(ICDFCOGBEKM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OKCIGEFNANL = FAGMGGJEEDO.OKCIGEFNANL;
		OBAEIKJIDOH = FAGMGGJEEDO.OBAEIKJIDOH;
		JGLMOFMOGAH = FAGMGGJEEDO.JGLMOFMOGAH;
		AHOHOOGLIEA = FAGMGGJEEDO.AHOHOOGLIEA;
		LCJDBCFEJFK = FAGMGGJEEDO.LCJDBCFEJFK;
		AFDAKIJFIGB = FAGMGGJEEDO.AFDAKIJFIGB;
		JNPOCJIHDBL = FAGMGGJEEDO.JNPOCJIHDBL.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MKFKIGOPDGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MKFKIGOPDGB);
		}
		if (DCEBFJAJFME != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DCEBFJAJFME);
		}
		if (FEMODDLOBEC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FEMODDLOBEC);
		}
		if (ELPMPHMDBCO != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(41);
			PIDKCNDGKEF.WriteDouble(ELPMPHMDBCO);
		}
		if (FJMLGHKEKDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FJMLGHKEKDK);
		}
		if (JMMBCAFFMFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JMMBCAFFMFE);
		}
		JNPOCJIHDBL.WriteTo(PIDKCNDGKEF, MOLIGEDBNKK);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ICDFCOGBEKM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MKFKIGOPDGB != 0)
			{
				MKFKIGOPDGB = FAGMGGJEEDO.MKFKIGOPDGB;
			}
			if (FAGMGGJEEDO.DCEBFJAJFME != 0)
			{
				DCEBFJAJFME = FAGMGGJEEDO.DCEBFJAJFME;
			}
			if (FAGMGGJEEDO.FEMODDLOBEC != 0)
			{
				FEMODDLOBEC = FAGMGGJEEDO.FEMODDLOBEC;
			}
			if (FAGMGGJEEDO.ELPMPHMDBCO != 0.0)
			{
				ELPMPHMDBCO = FAGMGGJEEDO.ELPMPHMDBCO;
			}
			if (FAGMGGJEEDO.FJMLGHKEKDK != 0)
			{
				FJMLGHKEKDK = FAGMGGJEEDO.FJMLGHKEKDK;
			}
			if (FAGMGGJEEDO.JMMBCAFFMFE != 0)
			{
				JMMBCAFFMFE = FAGMGGJEEDO.JMMBCAFFMFE;
			}
			JNPOCJIHDBL.Add(FAGMGGJEEDO.JNPOCJIHDBL);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(ICDFCOGBEKM FAGMGGJEEDO)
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
		if (MKFKIGOPDGB != FAGMGGJEEDO.MKFKIGOPDGB)
		{
			return false;
		}
		if (DCEBFJAJFME != FAGMGGJEEDO.DCEBFJAJFME)
		{
			return false;
		}
		if (FEMODDLOBEC != FAGMGGJEEDO.FEMODDLOBEC)
		{
			return false;
		}
		if (ELPMPHMDBCO != FAGMGGJEEDO.ELPMPHMDBCO)
		{
			return false;
		}
		if (FJMLGHKEKDK != FAGMGGJEEDO.FJMLGHKEKDK)
		{
			return false;
		}
		if (JMMBCAFFMFE != FAGMGGJEEDO.JMMBCAFFMFE)
		{
			return false;
		}
		if (!JNPOCJIHDBL.Equals(FAGMGGJEEDO.JNPOCJIHDBL))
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
		if (MKFKIGOPDGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MKFKIGOPDGB);
		}
		if (DCEBFJAJFME != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCEBFJAJFME);
		}
		if (FEMODDLOBEC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FEMODDLOBEC);
		}
		if (ELPMPHMDBCO != 0.0)
		{
			num += 9;
		}
		if (FJMLGHKEKDK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJMLGHKEKDK);
		}
		if (JMMBCAFFMFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JMMBCAFFMFE);
		}
		return num + JNPOCJIHDBL.CalculateSize(MOLIGEDBNKK);
	}

	[DebuggerNonUserCode]
	public ICDFCOGBEKM Clone()
	{
		return new ICDFCOGBEKM(this);
	}

	[DebuggerNonUserCode]
	public ICDFCOGBEKM()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MKFKIGOPDGB != 0)
		{
			num ^= MKFKIGOPDGB.GetHashCode();
		}
		if (DCEBFJAJFME != 0)
		{
			num ^= DCEBFJAJFME.GetHashCode();
		}
		if (FEMODDLOBEC != 0)
		{
			num ^= FEMODDLOBEC.GetHashCode();
		}
		if (ELPMPHMDBCO != 0.0)
		{
			num ^= ELPMPHMDBCO.GetHashCode();
		}
		if (FJMLGHKEKDK != 0)
		{
			num ^= FJMLGHKEKDK.GetHashCode();
		}
		if (JMMBCAFFMFE != 0)
		{
			num ^= JMMBCAFFMFE.GetHashCode();
		}
		return num ^ JNPOCJIHDBL.GetHashCode();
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
				MKFKIGOPDGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DCEBFJAJFME = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				FEMODDLOBEC = NJLELAOLJLP.ReadUInt32();
				break;
			case 41u:
				ELPMPHMDBCO = NJLELAOLJLP.ReadDouble();
				break;
			case 48u:
				FJMLGHKEKDK = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JMMBCAFFMFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
			case 66u:
				JNPOCJIHDBL.AddEntriesFrom(NJLELAOLJLP, MOLIGEDBNKK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ICDFCOGBEKM);
	}
}
