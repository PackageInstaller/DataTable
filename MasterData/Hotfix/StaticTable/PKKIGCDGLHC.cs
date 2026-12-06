using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PKKIGCDGLHC : FNJFJGIKAEC, IMessage<PKKIGCDGLHC>, IMessage, IEquatable<PKKIGCDGLHC>, IDeepCloneable<PKKIGCDGLHC>
{
	private static readonly MessageParser<PKKIGCDGLHC> MMNJJHHIGGP = new MessageParser<PKKIGCDGLHC>(() => new PKKIGCDGLHC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BEGBLHENJHM = 2;

	private uint LOFIGDBOIND;

	public const int CONELAJNFDA = 3;

	private uint ACPLPFPFBJK;

	[DebuggerNonUserCode]
	public static MessageParser<PKKIGCDGLHC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovAttributeStateMapReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint AEBGIGLHENM
	{
		get
		{
			return LOFIGDBOIND;
		}
		set
		{
			LOFIGDBOIND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PAKDHHKCHMA
	{
		get
		{
			return ACPLPFPFBJK;
		}
		set
		{
			ACPLPFPFBJK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PBCFNHDFBKI => AEBGIGLHENM;

	public uint AGAOPFLJEKG => PAKDHHKCHMA;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (AEBGIGLHENM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AEBGIGLHENM);
		}
		if (PAKDHHKCHMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PAKDHHKCHMA);
		}
	}

	[DebuggerNonUserCode]
	public PKKIGCDGLHC()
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
				AEBGIGLHENM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PAKDHHKCHMA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public PKKIGCDGLHC Clone()
	{
		return new PKKIGCDGLHC(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(PKKIGCDGLHC FAGMGGJEEDO)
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
		if (AEBGIGLHENM != FAGMGGJEEDO.AEBGIGLHENM)
		{
			return false;
		}
		if (PAKDHHKCHMA != FAGMGGJEEDO.PAKDHHKCHMA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public PKKIGCDGLHC(PKKIGCDGLHC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LOFIGDBOIND = FAGMGGJEEDO.LOFIGDBOIND;
		ACPLPFPFBJK = FAGMGGJEEDO.ACPLPFPFBJK;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PKKIGCDGLHC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.AEBGIGLHENM != 0)
			{
				AEBGIGLHENM = FAGMGGJEEDO.AEBGIGLHENM;
			}
			if (FAGMGGJEEDO.PAKDHHKCHMA != 0)
			{
				PAKDHHKCHMA = FAGMGGJEEDO.PAKDHHKCHMA;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PKKIGCDGLHC);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (AEBGIGLHENM != 0)
		{
			num ^= AEBGIGLHENM.GetHashCode();
		}
		if (PAKDHHKCHMA != 0)
		{
			num ^= PAKDHHKCHMA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (AEBGIGLHENM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AEBGIGLHENM);
		}
		if (PAKDHHKCHMA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PAKDHHKCHMA);
		}
		return num;
	}
}
