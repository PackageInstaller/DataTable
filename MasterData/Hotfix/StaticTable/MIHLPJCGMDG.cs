using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MIHLPJCGMDG : FNJFJGIKAEC, IMessage<MIHLPJCGMDG>, IMessage, IEquatable<MIHLPJCGMDG>, IDeepCloneable<MIHLPJCGMDG>
{
	private static readonly MessageParser<MIHLPJCGMDG> MMNJJHHIGGP = new MessageParser<MIHLPJCGMDG>(() => new MIHLPJCGMDG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GIEAIGOJGJL = 2;

	private int PJIMHHHNNNO;

	[DebuggerNonUserCode]
	public static MessageParser<MIHLPJCGMDG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WithdrawOpenReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int PLCMEBDCNEK
	{
		get
		{
			return PJIMHHHNNNO;
		}
		set
		{
			PJIMHHHNNNO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int KBJHJGLDBND => PLCMEBDCNEK;

	[DebuggerNonUserCode]
	public MIHLPJCGMDG Clone()
	{
		return new MIHLPJCGMDG(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MIHLPJCGMDG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PLCMEBDCNEK != 0)
			{
				PLCMEBDCNEK = FAGMGGJEEDO.PLCMEBDCNEK;
			}
		}
	}

	[DebuggerNonUserCode]
	public MIHLPJCGMDG()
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
		if (PLCMEBDCNEK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(PLCMEBDCNEK);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MIHLPJCGMDG FAGMGGJEEDO)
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
		if (PLCMEBDCNEK != FAGMGGJEEDO.PLCMEBDCNEK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public MIHLPJCGMDG(MIHLPJCGMDG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PJIMHHHNNNO = FAGMGGJEEDO.PJIMHHHNNNO;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (PLCMEBDCNEK != 0)
		{
			num ^= PLCMEBDCNEK.GetHashCode();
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
				PLCMEBDCNEK = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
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
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (PLCMEBDCNEK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PLCMEBDCNEK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MIHLPJCGMDG);
	}
}
