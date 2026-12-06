using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HEPMAGOLCHF : FNJFJGIKAEC, IMessage<HEPMAGOLCHF>, IMessage, IEquatable<HEPMAGOLCHF>, IDeepCloneable<HEPMAGOLCHF>
{
	private static readonly MessageParser<HEPMAGOLCHF> MMNJJHHIGGP = new MessageParser<HEPMAGOLCHF>(() => new HEPMAGOLCHF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IFHGMNLJNEL = 2;

	private uint FPMOMFDNKNO;

	[DebuggerNonUserCode]
	public static MessageParser<HEPMAGOLCHF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovEnemyArmorConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HKIABFMBJAE
	{
		get
		{
			return FPMOMFDNKNO;
		}
		set
		{
			FPMOMFDNKNO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LKLENEPAPNF => HKIABFMBJAE;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HKIABFMBJAE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HKIABFMBJAE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(HEPMAGOLCHF FAGMGGJEEDO)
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
		if (HKIABFMBJAE != FAGMGGJEEDO.HKIABFMBJAE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public HEPMAGOLCHF()
	{
	}

	[DebuggerNonUserCode]
	public HEPMAGOLCHF(HEPMAGOLCHF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FPMOMFDNKNO = FAGMGGJEEDO.FPMOMFDNKNO;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				HKIABFMBJAE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HEPMAGOLCHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HKIABFMBJAE != 0)
			{
				HKIABFMBJAE = FAGMGGJEEDO.HKIABFMBJAE;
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
		if (HKIABFMBJAE != 0)
		{
			num ^= HKIABFMBJAE.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HEPMAGOLCHF);
	}

	[DebuggerNonUserCode]
	public HEPMAGOLCHF Clone()
	{
		return new HEPMAGOLCHF(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HKIABFMBJAE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HKIABFMBJAE);
		}
	}
}
