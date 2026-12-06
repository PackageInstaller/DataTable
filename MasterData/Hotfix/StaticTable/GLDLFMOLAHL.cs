using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GLDLFMOLAHL : FNJFJGIKAEC, IMessage<GLDLFMOLAHL>, IMessage, IEquatable<GLDLFMOLAHL>, IDeepCloneable<GLDLFMOLAHL>
{
	private static readonly MessageParser<GLDLFMOLAHL> MMNJJHHIGGP = new MessageParser<GLDLFMOLAHL>(() => new GLDLFMOLAHL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int IICKFJMAJPL = 3;

	private string LBCLLGCEHPF = "";

	public const int EODFDCBFGHE = 4;

	private uint KNDAJHGJFHC;

	public const int EOGJFPCMPLP = 5;

	private string ENDJIDOAEGH = "";

	[DebuggerNonUserCode]
	public static MessageParser<GLDLFMOLAHL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2SettlementReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public string IIGFHPBHOCL
	{
		get
		{
			return LBCLLGCEHPF;
		}
		set
		{
			LBCLLGCEHPF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint FDBGDLDMGMP
	{
		get
		{
			return KNDAJHGJFHC;
		}
		set
		{
			KNDAJHGJFHC = value;
		}
	}

	[DebuggerNonUserCode]
	public string EIOKJPANEOC
	{
		get
		{
			return ENDJIDOAEGH;
		}
		set
		{
			ENDJIDOAEGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string KDOFGHLOOCC => IIGFHPBHOCL;

	public uint ELGFCKOMHNK => FDBGDLDMGMP;

	public string DMEPDGJKLMO => EIOKJPANEOC;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(GLDLFMOLAHL FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (IIGFHPBHOCL != FAGMGGJEEDO.IIGFHPBHOCL)
		{
			return false;
		}
		if (FDBGDLDMGMP != FAGMGGJEEDO.FDBGDLDMGMP)
		{
			return false;
		}
		if (EIOKJPANEOC != FAGMGGJEEDO.EIOKJPANEOC)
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
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				IIGFHPBHOCL = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				FDBGDLDMGMP = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				EIOKJPANEOC = NJLELAOLJLP.ReadString();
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
	public GLDLFMOLAHL Clone()
	{
		return new GLDLFMOLAHL(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GLDLFMOLAHL);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(IIGFHPBHOCL);
		}
		if (FDBGDLDMGMP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FDBGDLDMGMP);
		}
		if (EIOKJPANEOC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(EIOKJPANEOC);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GLDLFMOLAHL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.IIGFHPBHOCL.Length != 0)
		{
			IIGFHPBHOCL = FAGMGGJEEDO.IIGFHPBHOCL;
		}
		if (FAGMGGJEEDO.FDBGDLDMGMP != 0)
		{
			FDBGDLDMGMP = FAGMGGJEEDO.FDBGDLDMGMP;
		}
		if (FAGMGGJEEDO.EIOKJPANEOC.Length != 0)
		{
			EIOKJPANEOC = FAGMGGJEEDO.EIOKJPANEOC;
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
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IIGFHPBHOCL);
		}
		if (FDBGDLDMGMP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FDBGDLDMGMP);
		}
		if (EIOKJPANEOC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EIOKJPANEOC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			num ^= IIGFHPBHOCL.GetHashCode();
		}
		if (FDBGDLDMGMP != 0)
		{
			num ^= FDBGDLDMGMP.GetHashCode();
		}
		if (EIOKJPANEOC.Length != 0)
		{
			num ^= EIOKJPANEOC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GLDLFMOLAHL()
	{
	}

	[DebuggerNonUserCode]
	public GLDLFMOLAHL(GLDLFMOLAHL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LBCLLGCEHPF = FAGMGGJEEDO.LBCLLGCEHPF;
		KNDAJHGJFHC = FAGMGGJEEDO.KNDAJHGJFHC;
		ENDJIDOAEGH = FAGMGGJEEDO.ENDJIDOAEGH;
	}
}
