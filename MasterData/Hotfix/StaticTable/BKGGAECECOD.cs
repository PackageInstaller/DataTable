using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BKGGAECECOD : FNJFJGIKAEC, IMessage<BKGGAECECOD>, IMessage, IEquatable<BKGGAECECOD>, IDeepCloneable<BKGGAECECOD>
{
	private static readonly MessageParser<BKGGAECECOD> MMNJJHHIGGP = new MessageParser<BKGGAECECOD>(() => new BKGGAECECOD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HCADNPFCBOA = 2;

	private uint KJHDPMEKIEL;

	public const int KLCEJLFCPKN = 3;

	private string EJHCIGCKKHG = "";

	public const int KLFMELOOHKA = 4;

	private uint KNNHIHCMPNA;

	[DebuggerNonUserCode]
	public static MessageParser<BKGGAECECOD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittyCafeStaffReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NHPBMHOLNIJ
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

	[DebuggerNonUserCode]
	public string LEMDDNIPBDM
	{
		get
		{
			return EJHCIGCKKHG;
		}
		set
		{
			EJHCIGCKKHG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint GHBNDDGOCID
	{
		get
		{
			return KNNHIHCMPNA;
		}
		set
		{
			KNNHIHCMPNA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CJNEODFGAGP => NHPBMHOLNIJ;

	public string PLMHMFLBDJA => LEMDDNIPBDM;

	public uint LJEMAIMNAII => GHBNDDGOCID;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NHPBMHOLNIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHPBMHOLNIJ);
		}
		if (LEMDDNIPBDM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LEMDDNIPBDM);
		}
		if (GHBNDDGOCID != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GHBNDDGOCID);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BKGGAECECOD(BKGGAECECOD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KJHDPMEKIEL = FAGMGGJEEDO.KJHDPMEKIEL;
		EJHCIGCKKHG = FAGMGGJEEDO.EJHCIGCKKHG;
		KNNHIHCMPNA = FAGMGGJEEDO.KNNHIHCMPNA;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NHPBMHOLNIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NHPBMHOLNIJ);
		}
		if (LEMDDNIPBDM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(LEMDDNIPBDM);
		}
		if (GHBNDDGOCID != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GHBNDDGOCID);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BKGGAECECOD FAGMGGJEEDO)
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
		if (NHPBMHOLNIJ != FAGMGGJEEDO.NHPBMHOLNIJ)
		{
			return false;
		}
		if (LEMDDNIPBDM != FAGMGGJEEDO.LEMDDNIPBDM)
		{
			return false;
		}
		if (GHBNDDGOCID != FAGMGGJEEDO.GHBNDDGOCID)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BKGGAECECOD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NHPBMHOLNIJ != 0)
			{
				NHPBMHOLNIJ = FAGMGGJEEDO.NHPBMHOLNIJ;
			}
			if (FAGMGGJEEDO.LEMDDNIPBDM.Length != 0)
			{
				LEMDDNIPBDM = FAGMGGJEEDO.LEMDDNIPBDM;
			}
			if (FAGMGGJEEDO.GHBNDDGOCID != 0)
			{
				GHBNDDGOCID = FAGMGGJEEDO.GHBNDDGOCID;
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
				NHPBMHOLNIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				LEMDDNIPBDM = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				GHBNDDGOCID = NJLELAOLJLP.ReadUInt32();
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
	public BKGGAECECOD()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public BKGGAECECOD Clone()
	{
		return new BKGGAECECOD(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NHPBMHOLNIJ != 0)
		{
			num ^= NHPBMHOLNIJ.GetHashCode();
		}
		if (LEMDDNIPBDM.Length != 0)
		{
			num ^= LEMDDNIPBDM.GetHashCode();
		}
		if (GHBNDDGOCID != 0)
		{
			num ^= GHBNDDGOCID.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BKGGAECECOD);
	}
}
