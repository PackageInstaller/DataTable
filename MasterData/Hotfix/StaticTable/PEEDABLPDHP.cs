using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PEEDABLPDHP : FNJFJGIKAEC, IMessage<PEEDABLPDHP>, IMessage, IEquatable<PEEDABLPDHP>, IDeepCloneable<PEEDABLPDHP>
{
	private static readonly MessageParser<PEEDABLPDHP> MMNJJHHIGGP = new MessageParser<PEEDABLPDHP>(() => new PEEDABLPDHP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HPPFJBPGPAB = 2;

	private uint BEHHFNLHDMC;

	[DebuggerNonUserCode]
	public static MessageParser<PEEDABLPDHP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsAisysDefenderCommonReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BMMFCNALDGM
	{
		get
		{
			return BEHHFNLHDMC;
		}
		set
		{
			BEHHFNLHDMC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JDIPBLFEOGD => BMMFCNALDGM;

	[DebuggerNonUserCode]
	public PEEDABLPDHP()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BMMFCNALDGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMMFCNALDGM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(PEEDABLPDHP FAGMGGJEEDO)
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
		if (BMMFCNALDGM != FAGMGGJEEDO.BMMFCNALDGM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PEEDABLPDHP);
	}

	[DebuggerNonUserCode]
	public PEEDABLPDHP Clone()
	{
		return new PEEDABLPDHP(this);
	}

	[DebuggerNonUserCode]
	public PEEDABLPDHP(PEEDABLPDHP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BEHHFNLHDMC = FAGMGGJEEDO.BEHHFNLHDMC;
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BMMFCNALDGM != 0)
		{
			num ^= BMMFCNALDGM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PEEDABLPDHP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BMMFCNALDGM != 0)
			{
				BMMFCNALDGM = FAGMGGJEEDO.BMMFCNALDGM;
			}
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
				BMMFCNALDGM = NJLELAOLJLP.ReadUInt32();
				break;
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
		if (BMMFCNALDGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BMMFCNALDGM);
		}
	}
}
