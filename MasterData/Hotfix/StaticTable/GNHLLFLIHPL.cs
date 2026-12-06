using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GNHLLFLIHPL : FNJFJGIKAEC, IMessage<GNHLLFLIHPL>, IMessage, IEquatable<GNHLLFLIHPL>, IDeepCloneable<GNHLLFLIHPL>
{
	private static readonly MessageParser<GNHLLFLIHPL> MMNJJHHIGGP = new MessageParser<GNHLLFLIHPL>(() => new GNHLLFLIHPL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PBNKNHNFGGJ = 2;

	private uint IEIOPDDOMMC;

	public const int JJJOLOKFCCN = 3;

	private uint MMHFOFGPKKK;

	public const int IGMPKLCLNBP = 4;

	private uint GBCGOEPJJHP;

	public const int NPKAJJOFGMC = 5;

	private string DOIFLMFAFNM = "";

	public const int BNPMIKNOMOO = 6;

	private int JKJNACFOMCH;

	[DebuggerNonUserCode]
	public static MessageParser<GNHLLFLIHPL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeakMapReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CNNKFMAENOG
	{
		get
		{
			return IEIOPDDOMMC;
		}
		set
		{
			IEIOPDDOMMC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JKFLKCJPHNA
	{
		get
		{
			return MMHFOFGPKKK;
		}
		set
		{
			MMHFOFGPKKK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MDECIIJKBMJ
	{
		get
		{
			return GBCGOEPJJHP;
		}
		set
		{
			GBCGOEPJJHP = value;
		}
	}

	[DebuggerNonUserCode]
	public string KBOAENIGFPA
	{
		get
		{
			return DOIFLMFAFNM;
		}
		set
		{
			DOIFLMFAFNM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int ELJOPMMGKAH
	{
		get
		{
			return JKJNACFOMCH;
		}
		set
		{
			JKJNACFOMCH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LCHEJHAAMKI => CNNKFMAENOG;

	public uint PHMEJEHLKFH => JKFLKCJPHNA;

	public uint HHCHMDHLKCF => MDECIIJKBMJ;

	public string JEDIBCKMIKL => KBOAENIGFPA;

	public int JOOPKFNIHKF => ELJOPMMGKAH;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CNNKFMAENOG != 0)
		{
			num ^= CNNKFMAENOG.GetHashCode();
		}
		if (JKFLKCJPHNA != 0)
		{
			num ^= JKFLKCJPHNA.GetHashCode();
		}
		if (MDECIIJKBMJ != 0)
		{
			num ^= MDECIIJKBMJ.GetHashCode();
		}
		if (KBOAENIGFPA.Length != 0)
		{
			num ^= KBOAENIGFPA.GetHashCode();
		}
		if (ELJOPMMGKAH != 0)
		{
			num ^= ELJOPMMGKAH.GetHashCode();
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
		if (CNNKFMAENOG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CNNKFMAENOG);
		}
		if (JKFLKCJPHNA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JKFLKCJPHNA);
		}
		if (MDECIIJKBMJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MDECIIJKBMJ);
		}
		if (KBOAENIGFPA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KBOAENIGFPA);
		}
		if (ELJOPMMGKAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ELJOPMMGKAH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GNHLLFLIHPL(GNHLLFLIHPL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IEIOPDDOMMC = FAGMGGJEEDO.IEIOPDDOMMC;
		MMHFOFGPKKK = FAGMGGJEEDO.MMHFOFGPKKK;
		GBCGOEPJJHP = FAGMGGJEEDO.GBCGOEPJJHP;
		DOIFLMFAFNM = FAGMGGJEEDO.DOIFLMFAFNM;
		JKJNACFOMCH = FAGMGGJEEDO.JKJNACFOMCH;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GNHLLFLIHPL);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CNNKFMAENOG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CNNKFMAENOG);
		}
		if (JKFLKCJPHNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JKFLKCJPHNA);
		}
		if (MDECIIJKBMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MDECIIJKBMJ);
		}
		if (KBOAENIGFPA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(KBOAENIGFPA);
		}
		if (ELJOPMMGKAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(ELJOPMMGKAH);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GNHLLFLIHPL()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GNHLLFLIHPL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.CNNKFMAENOG != 0)
			{
				CNNKFMAENOG = FAGMGGJEEDO.CNNKFMAENOG;
			}
			if (FAGMGGJEEDO.JKFLKCJPHNA != 0)
			{
				JKFLKCJPHNA = FAGMGGJEEDO.JKFLKCJPHNA;
			}
			if (FAGMGGJEEDO.MDECIIJKBMJ != 0)
			{
				MDECIIJKBMJ = FAGMGGJEEDO.MDECIIJKBMJ;
			}
			if (FAGMGGJEEDO.KBOAENIGFPA.Length != 0)
			{
				KBOAENIGFPA = FAGMGGJEEDO.KBOAENIGFPA;
			}
			if (FAGMGGJEEDO.ELJOPMMGKAH != 0)
			{
				ELJOPMMGKAH = FAGMGGJEEDO.ELJOPMMGKAH;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				CNNKFMAENOG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JKFLKCJPHNA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MDECIIJKBMJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				KBOAENIGFPA = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				ELJOPMMGKAH = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public GNHLLFLIHPL Clone()
	{
		return new GNHLLFLIHPL(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(GNHLLFLIHPL FAGMGGJEEDO)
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
		if (CNNKFMAENOG != FAGMGGJEEDO.CNNKFMAENOG)
		{
			return false;
		}
		if (JKFLKCJPHNA != FAGMGGJEEDO.JKFLKCJPHNA)
		{
			return false;
		}
		if (MDECIIJKBMJ != FAGMGGJEEDO.MDECIIJKBMJ)
		{
			return false;
		}
		if (KBOAENIGFPA != FAGMGGJEEDO.KBOAENIGFPA)
		{
			return false;
		}
		if (ELJOPMMGKAH != FAGMGGJEEDO.ELJOPMMGKAH)
		{
			return false;
		}
		return true;
	}
}
