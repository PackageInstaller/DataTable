using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JLLDGNGINGB : FNJFJGIKAEC, IMessage<JLLDGNGINGB>, IMessage, IEquatable<JLLDGNGINGB>, IDeepCloneable<JLLDGNGINGB>
{
	private static readonly MessageParser<JLLDGNGINGB> MMNJJHHIGGP = new MessageParser<JLLDGNGINGB>(() => new JLLDGNGINGB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OEBIIDBBNPF = 2;

	private uint MFILALJJJKA;

	public const int LFPMLBGHMFL = 3;

	private uint AGDDFHDMLIL;

	public const int CCBNAFCODNB = 4;

	private uint EAGHOAJIIFB;

	[DebuggerNonUserCode]
	public static MessageParser<JLLDGNGINGB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityBingoTaskReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint ELGIOJOHDDO
	{
		get
		{
			return MFILALJJJKA;
		}
		set
		{
			MFILALJJJKA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IHBKKFIIBPA
	{
		get
		{
			return AGDDFHDMLIL;
		}
		set
		{
			AGDDFHDMLIL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ACHCCCDNPPM
	{
		get
		{
			return EAGHOAJIIFB;
		}
		set
		{
			EAGHOAJIIFB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NGEHIDBKHIP => ELGIOJOHDDO;

	public uint CMHKDCBILLE => IHBKKFIIBPA;

	public uint OLJNLKIMMFB => ACHCCCDNPPM;

	[DebuggerNonUserCode]
	public void MergeFrom(JLLDGNGINGB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.ELGIOJOHDDO != 0)
			{
				ELGIOJOHDDO = FAGMGGJEEDO.ELGIOJOHDDO;
			}
			if (FAGMGGJEEDO.IHBKKFIIBPA != 0)
			{
				IHBKKFIIBPA = FAGMGGJEEDO.IHBKKFIIBPA;
			}
			if (FAGMGGJEEDO.ACHCCCDNPPM != 0)
			{
				ACHCCCDNPPM = FAGMGGJEEDO.ACHCCCDNPPM;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (ELGIOJOHDDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ELGIOJOHDDO);
		}
		if (IHBKKFIIBPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IHBKKFIIBPA);
		}
		if (ACHCCCDNPPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(ACHCCCDNPPM);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JLLDGNGINGB FAGMGGJEEDO)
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
		if (ELGIOJOHDDO != FAGMGGJEEDO.ELGIOJOHDDO)
		{
			return false;
		}
		if (IHBKKFIIBPA != FAGMGGJEEDO.IHBKKFIIBPA)
		{
			return false;
		}
		if (ACHCCCDNPPM != FAGMGGJEEDO.ACHCCCDNPPM)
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
		if (ELGIOJOHDDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ELGIOJOHDDO);
		}
		if (IHBKKFIIBPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHBKKFIIBPA);
		}
		if (ACHCCCDNPPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACHCCCDNPPM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JLLDGNGINGB Clone()
	{
		return new JLLDGNGINGB(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JLLDGNGINGB);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JLLDGNGINGB(JLLDGNGINGB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MFILALJJJKA = FAGMGGJEEDO.MFILALJJJKA;
		AGDDFHDMLIL = FAGMGGJEEDO.AGDDFHDMLIL;
		EAGHOAJIIFB = FAGMGGJEEDO.EAGHOAJIIFB;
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
				ELGIOJOHDDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IHBKKFIIBPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				ACHCCCDNPPM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public JLLDGNGINGB()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (ELGIOJOHDDO != 0)
		{
			num ^= ELGIOJOHDDO.GetHashCode();
		}
		if (IHBKKFIIBPA != 0)
		{
			num ^= IHBKKFIIBPA.GetHashCode();
		}
		if (ACHCCCDNPPM != 0)
		{
			num ^= ACHCCCDNPPM.GetHashCode();
		}
		return num;
	}
}
