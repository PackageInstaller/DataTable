using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PFDHHENFIFB : FNJFJGIKAEC, IMessage<PFDHHENFIFB>, IMessage, IEquatable<PFDHHENFIFB>, IDeepCloneable<PFDHHENFIFB>
{
	private static readonly MessageParser<PFDHHENFIFB> MMNJJHHIGGP = new MessageParser<PFDHHENFIFB>(() => new PFDHHENFIFB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OKJPPINEAMP = 2;

	private uint CCICKBLGEAL;

	public const int ANMKIKNCPPE = 3;

	private uint BMILEGCFBPK;

	public const int HCADNPFCBOA = 4;

	private int KJHDPMEKIEL;

	[DebuggerNonUserCode]
	public static MessageParser<PFDHHENFIFB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModCalibrationAttributeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint FHPABOCNDOP
	{
		get
		{
			return CCICKBLGEAL;
		}
		set
		{
			CCICKBLGEAL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DJACODCMKOE
	{
		get
		{
			return BMILEGCFBPK;
		}
		set
		{
			BMILEGCFBPK = value;
		}
	}

	[DebuggerNonUserCode]
	public int NHPBMHOLNIJ
	{
		get
		{
			return KJHDPMEKIEL;
		}
		set
		{
			KJHDPMEKIEL = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KBILMFCHLBG => FHPABOCNDOP;

	public uint LHGKJNNJAEI => DJACODCMKOE;

	public int CJNEODFGAGP => NHPBMHOLNIJ;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (FHPABOCNDOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FHPABOCNDOP);
		}
		if (DJACODCMKOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DJACODCMKOE);
		}
		if (NHPBMHOLNIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(NHPBMHOLNIJ);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PFDHHENFIFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FHPABOCNDOP != 0)
			{
				FHPABOCNDOP = FAGMGGJEEDO.FHPABOCNDOP;
			}
			if (FAGMGGJEEDO.DJACODCMKOE != 0)
			{
				DJACODCMKOE = FAGMGGJEEDO.DJACODCMKOE;
			}
			if (FAGMGGJEEDO.NHPBMHOLNIJ != 0)
			{
				NHPBMHOLNIJ = FAGMGGJEEDO.NHPBMHOLNIJ;
			}
		}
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
		if (FHPABOCNDOP != 0)
		{
			num ^= FHPABOCNDOP.GetHashCode();
		}
		if (DJACODCMKOE != 0)
		{
			num ^= DJACODCMKOE.GetHashCode();
		}
		if (NHPBMHOLNIJ != 0)
		{
			num ^= NHPBMHOLNIJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PFDHHENFIFB(PFDHHENFIFB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CCICKBLGEAL = FAGMGGJEEDO.CCICKBLGEAL;
		BMILEGCFBPK = FAGMGGJEEDO.BMILEGCFBPK;
		KJHDPMEKIEL = FAGMGGJEEDO.KJHDPMEKIEL;
	}

	[DebuggerNonUserCode]
	public bool Equals(PFDHHENFIFB FAGMGGJEEDO)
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
		if (FHPABOCNDOP != FAGMGGJEEDO.FHPABOCNDOP)
		{
			return false;
		}
		if (DJACODCMKOE != FAGMGGJEEDO.DJACODCMKOE)
		{
			return false;
		}
		if (NHPBMHOLNIJ != FAGMGGJEEDO.NHPBMHOLNIJ)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public PFDHHENFIFB()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PFDHHENFIFB);
	}

	[DebuggerNonUserCode]
	public PFDHHENFIFB Clone()
	{
		return new PFDHHENFIFB(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (FHPABOCNDOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHPABOCNDOP);
		}
		if (DJACODCMKOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DJACODCMKOE);
		}
		if (NHPBMHOLNIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NHPBMHOLNIJ);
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
				FHPABOCNDOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DJACODCMKOE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NHPBMHOLNIJ = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}
}
