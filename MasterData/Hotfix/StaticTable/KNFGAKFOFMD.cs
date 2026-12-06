using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KNFGAKFOFMD : FNJFJGIKAEC, IMessage<KNFGAKFOFMD>, IMessage, IEquatable<KNFGAKFOFMD>, IDeepCloneable<KNFGAKFOFMD>
{
	private static readonly MessageParser<KNFGAKFOFMD> MMNJJHHIGGP = new MessageParser<KNFGAKFOFMD>(() => new KNFGAKFOFMD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LLHCMCJBDAI = 2;

	private uint MBPBDKIDDMM;

	public const int MPGMFAECONF = 3;

	private int LFEBDCIHCLK;

	public const int CNIENCLALDL = 4;

	private double NFLIBCHKOEM;

	public const int GLPHNHBFLOO = 5;

	private uint ELDNNFMOEIM;

	public const int PONOKGEPKOG = 6;

	private uint ANKENFMPIKA;

	public const int HOACLBENAHD = 7;

	private string JNMPOBCEAAI = "";

	[DebuggerNonUserCode]
	public static MessageParser<KNFGAKFOFMD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsAttributeUnitTypeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PBEHCJPOHJD
	{
		get
		{
			return MBPBDKIDDMM;
		}
		set
		{
			MBPBDKIDDMM = value;
		}
	}

	[DebuggerNonUserCode]
	public int EPNLOMLHANN
	{
		get
		{
			return LFEBDCIHCLK;
		}
		set
		{
			LFEBDCIHCLK = value;
		}
	}

	[DebuggerNonUserCode]
	public double OJCMHBFMPAM
	{
		get
		{
			return NFLIBCHKOEM;
		}
		set
		{
			NFLIBCHKOEM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CALCHKNDIEI
	{
		get
		{
			return ELDNNFMOEIM;
		}
		set
		{
			ELDNNFMOEIM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KKKCENBMFKI
	{
		get
		{
			return ANKENFMPIKA;
		}
		set
		{
			ANKENFMPIKA = value;
		}
	}

	[DebuggerNonUserCode]
	public string MHNDHHHNDFB
	{
		get
		{
			return JNMPOBCEAAI;
		}
		set
		{
			JNMPOBCEAAI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint ELGAIBBDECP => PBEHCJPOHJD;

	public int LFCJNICELOF => EPNLOMLHANN;

	public double NLEPJEHDPIN => OJCMHBFMPAM;

	public uint DKKBDOGNOON => CALCHKNDIEI;

	public uint HOLGLJJKALN => KKKCENBMFKI;

	public string BBKGLKJHKAJ => MHNDHHHNDFB;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (PBEHCJPOHJD != 0)
		{
			num ^= PBEHCJPOHJD.GetHashCode();
		}
		if (EPNLOMLHANN != 0)
		{
			num ^= EPNLOMLHANN.GetHashCode();
		}
		if (OJCMHBFMPAM != 0.0)
		{
			num ^= OJCMHBFMPAM.GetHashCode();
		}
		if (CALCHKNDIEI != 0)
		{
			num ^= CALCHKNDIEI.GetHashCode();
		}
		if (KKKCENBMFKI != 0)
		{
			num ^= KKKCENBMFKI.GetHashCode();
		}
		if (MHNDHHHNDFB.Length != 0)
		{
			num ^= MHNDHHHNDFB.GetHashCode();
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PBEHCJPOHJD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EPNLOMLHANN = NJLELAOLJLP.ReadInt32();
				break;
			case 33u:
				OJCMHBFMPAM = NJLELAOLJLP.ReadDouble();
				break;
			case 40u:
				CALCHKNDIEI = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				KKKCENBMFKI = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				MHNDHHHNDFB = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KNFGAKFOFMD FAGMGGJEEDO)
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
		if (PBEHCJPOHJD != FAGMGGJEEDO.PBEHCJPOHJD)
		{
			return false;
		}
		if (EPNLOMLHANN != FAGMGGJEEDO.EPNLOMLHANN)
		{
			return false;
		}
		if (OJCMHBFMPAM != FAGMGGJEEDO.OJCMHBFMPAM)
		{
			return false;
		}
		if (CALCHKNDIEI != FAGMGGJEEDO.CALCHKNDIEI)
		{
			return false;
		}
		if (KKKCENBMFKI != FAGMGGJEEDO.KKKCENBMFKI)
		{
			return false;
		}
		if (MHNDHHHNDFB != FAGMGGJEEDO.MHNDHHHNDFB)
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
		if (PBEHCJPOHJD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PBEHCJPOHJD);
		}
		if (EPNLOMLHANN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EPNLOMLHANN);
		}
		if (OJCMHBFMPAM != 0.0)
		{
			num += 9;
		}
		if (CALCHKNDIEI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CALCHKNDIEI);
		}
		if (KKKCENBMFKI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKKCENBMFKI);
		}
		if (MHNDHHHNDFB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MHNDHHHNDFB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KNFGAKFOFMD Clone()
	{
		return new KNFGAKFOFMD(this);
	}

	[DebuggerNonUserCode]
	public KNFGAKFOFMD()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PBEHCJPOHJD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PBEHCJPOHJD);
		}
		if (EPNLOMLHANN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(EPNLOMLHANN);
		}
		if (OJCMHBFMPAM != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(33);
			PIDKCNDGKEF.WriteDouble(OJCMHBFMPAM);
		}
		if (CALCHKNDIEI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CALCHKNDIEI);
		}
		if (KKKCENBMFKI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(KKKCENBMFKI);
		}
		if (MHNDHHHNDFB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(MHNDHHHNDFB);
		}
	}

	[DebuggerNonUserCode]
	public KNFGAKFOFMD(KNFGAKFOFMD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MBPBDKIDDMM = FAGMGGJEEDO.MBPBDKIDDMM;
		LFEBDCIHCLK = FAGMGGJEEDO.LFEBDCIHCLK;
		NFLIBCHKOEM = FAGMGGJEEDO.NFLIBCHKOEM;
		ELDNNFMOEIM = FAGMGGJEEDO.ELDNNFMOEIM;
		ANKENFMPIKA = FAGMGGJEEDO.ANKENFMPIKA;
		JNMPOBCEAAI = FAGMGGJEEDO.JNMPOBCEAAI;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KNFGAKFOFMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PBEHCJPOHJD != 0)
			{
				PBEHCJPOHJD = FAGMGGJEEDO.PBEHCJPOHJD;
			}
			if (FAGMGGJEEDO.EPNLOMLHANN != 0)
			{
				EPNLOMLHANN = FAGMGGJEEDO.EPNLOMLHANN;
			}
			if (FAGMGGJEEDO.OJCMHBFMPAM != 0.0)
			{
				OJCMHBFMPAM = FAGMGGJEEDO.OJCMHBFMPAM;
			}
			if (FAGMGGJEEDO.CALCHKNDIEI != 0)
			{
				CALCHKNDIEI = FAGMGGJEEDO.CALCHKNDIEI;
			}
			if (FAGMGGJEEDO.KKKCENBMFKI != 0)
			{
				KKKCENBMFKI = FAGMGGJEEDO.KKKCENBMFKI;
			}
			if (FAGMGGJEEDO.MHNDHHHNDFB.Length != 0)
			{
				MHNDHHHNDFB = FAGMGGJEEDO.MHNDHHHNDFB;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KNFGAKFOFMD);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
