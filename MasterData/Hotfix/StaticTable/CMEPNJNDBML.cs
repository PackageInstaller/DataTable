using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CMEPNJNDBML : FNJFJGIKAEC, IMessage<CMEPNJNDBML>, IMessage, IEquatable<CMEPNJNDBML>, IDeepCloneable<CMEPNJNDBML>
{
	private static readonly MessageParser<CMEPNJNDBML> MMNJJHHIGGP = new MessageParser<CMEPNJNDBML>(() => new CMEPNJNDBML());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GCDPNIAGFDI = 2;

	private string OFPHJABODPE = "";

	public const int CNIENCLALDL = 3;

	private double NFLIBCHKOEM;

	public const int JCPFIHABGJF = 4;

	private string EBCFFIJJPBG = "";

	[DebuggerNonUserCode]
	public static MessageParser<CMEPNJNDBML> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsEnemyEffectReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string BCOCAKLHABK
	{
		get
		{
			return OFPHJABODPE;
		}
		set
		{
			OFPHJABODPE = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string FMGBEOFMIDM
	{
		get
		{
			return EBCFFIJJPBG;
		}
		set
		{
			EBCFFIJJPBG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string DHFDLIIJLKP => BCOCAKLHABK;

	public double NLEPJEHDPIN => OJCMHBFMPAM;

	public string PLBJLNMMDCI => FMGBEOFMIDM;

	[DebuggerNonUserCode]
	public void MergeFrom(CMEPNJNDBML FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BCOCAKLHABK.Length != 0)
			{
				BCOCAKLHABK = FAGMGGJEEDO.BCOCAKLHABK;
			}
			if (FAGMGGJEEDO.OJCMHBFMPAM != 0.0)
			{
				OJCMHBFMPAM = FAGMGGJEEDO.OJCMHBFMPAM;
			}
			if (FAGMGGJEEDO.FMGBEOFMIDM.Length != 0)
			{
				FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
			}
		}
	}

	[DebuggerNonUserCode]
	public CMEPNJNDBML(CMEPNJNDBML FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OFPHJABODPE = FAGMGGJEEDO.OFPHJABODPE;
		NFLIBCHKOEM = FAGMGGJEEDO.NFLIBCHKOEM;
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CMEPNJNDBML);
	}

	[DebuggerNonUserCode]
	public CMEPNJNDBML()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BCOCAKLHABK);
		}
		if (OJCMHBFMPAM != 0.0)
		{
			num += 9;
		}
		if (FMGBEOFMIDM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FMGBEOFMIDM);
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
		if (BCOCAKLHABK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(BCOCAKLHABK);
		}
		if (OJCMHBFMPAM != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(25);
			PIDKCNDGKEF.WriteDouble(OJCMHBFMPAM);
		}
		if (FMGBEOFMIDM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(FMGBEOFMIDM);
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
			case 18u:
				BCOCAKLHABK = NJLELAOLJLP.ReadString();
				break;
			case 25u:
				OJCMHBFMPAM = NJLELAOLJLP.ReadDouble();
				break;
			case 34u:
				FMGBEOFMIDM = NJLELAOLJLP.ReadString();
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
		if (BCOCAKLHABK.Length != 0)
		{
			num ^= BCOCAKLHABK.GetHashCode();
		}
		if (OJCMHBFMPAM != 0.0)
		{
			num ^= OJCMHBFMPAM.GetHashCode();
		}
		if (FMGBEOFMIDM.Length != 0)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(CMEPNJNDBML FAGMGGJEEDO)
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
		if (BCOCAKLHABK != FAGMGGJEEDO.BCOCAKLHABK)
		{
			return false;
		}
		if (OJCMHBFMPAM != FAGMGGJEEDO.OJCMHBFMPAM)
		{
			return false;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public CMEPNJNDBML Clone()
	{
		return new CMEPNJNDBML(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
