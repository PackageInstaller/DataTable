using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HCJPFFAJDCB : FNJFJGIKAEC, IMessage<HCJPFFAJDCB>, IMessage, IEquatable<HCJPFFAJDCB>, IDeepCloneable<HCJPFFAJDCB>
{
	private static readonly MessageParser<HCJPFFAJDCB> MMNJJHHIGGP = new MessageParser<HCJPFFAJDCB>(() => new HCJPFFAJDCB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DHNAFEIGMAC = 2;

	private uint AAIDEJODOEE;

	public const int AGKBLGODKEN = 3;

	private uint IJBCMGNFOJN;

	public const int NIMIGHJECON = 4;

	private uint CMBOOMEGFOP;

	[DebuggerNonUserCode]
	public static MessageParser<HCJPFFAJDCB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AppointmentSectionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OCNLFEICLBN
	{
		get
		{
			return AAIDEJODOEE;
		}
		set
		{
			AAIDEJODOEE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IAHPMFDCGFI
	{
		get
		{
			return IJBCMGNFOJN;
		}
		set
		{
			IJBCMGNFOJN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BAMFNOBFLNO
	{
		get
		{
			return CMBOOMEGFOP;
		}
		set
		{
			CMBOOMEGFOP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint IOFIFNKFBCA => OCNLFEICLBN;

	public uint OOAHJOONIMD => IAHPMFDCGFI;

	public uint BEABADKCDAG => BAMFNOBFLNO;

	[DebuggerNonUserCode]
	public HCJPFFAJDCB Clone()
	{
		return new HCJPFFAJDCB(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OCNLFEICLBN != 0)
		{
			num ^= OCNLFEICLBN.GetHashCode();
		}
		if (IAHPMFDCGFI != 0)
		{
			num ^= IAHPMFDCGFI.GetHashCode();
		}
		if (BAMFNOBFLNO != 0)
		{
			num ^= BAMFNOBFLNO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HCJPFFAJDCB);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OCNLFEICLBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OCNLFEICLBN);
		}
		if (IAHPMFDCGFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IAHPMFDCGFI);
		}
		if (BAMFNOBFLNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BAMFNOBFLNO);
		}
	}

	[DebuggerNonUserCode]
	public HCJPFFAJDCB()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public HCJPFFAJDCB(HCJPFFAJDCB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AAIDEJODOEE = FAGMGGJEEDO.AAIDEJODOEE;
		IJBCMGNFOJN = FAGMGGJEEDO.IJBCMGNFOJN;
		CMBOOMEGFOP = FAGMGGJEEDO.CMBOOMEGFOP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HCJPFFAJDCB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OCNLFEICLBN != 0)
			{
				OCNLFEICLBN = FAGMGGJEEDO.OCNLFEICLBN;
			}
			if (FAGMGGJEEDO.IAHPMFDCGFI != 0)
			{
				IAHPMFDCGFI = FAGMGGJEEDO.IAHPMFDCGFI;
			}
			if (FAGMGGJEEDO.BAMFNOBFLNO != 0)
			{
				BAMFNOBFLNO = FAGMGGJEEDO.BAMFNOBFLNO;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OCNLFEICLBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCNLFEICLBN);
		}
		if (IAHPMFDCGFI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IAHPMFDCGFI);
		}
		if (BAMFNOBFLNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAMFNOBFLNO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(HCJPFFAJDCB FAGMGGJEEDO)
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
		if (OCNLFEICLBN != FAGMGGJEEDO.OCNLFEICLBN)
		{
			return false;
		}
		if (IAHPMFDCGFI != FAGMGGJEEDO.IAHPMFDCGFI)
		{
			return false;
		}
		if (BAMFNOBFLNO != FAGMGGJEEDO.BAMFNOBFLNO)
		{
			return false;
		}
		return true;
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
				OCNLFEICLBN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IAHPMFDCGFI = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BAMFNOBFLNO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
