using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HFNGFKHEJMG : FNJFJGIKAEC, IMessage<HFNGFKHEJMG>, IMessage, IEquatable<HFNGFKHEJMG>, IDeepCloneable<HFNGFKHEJMG>
{
	private static readonly MessageParser<HFNGFKHEJMG> MMNJJHHIGGP = new MessageParser<HFNGFKHEJMG>(() => new HFNGFKHEJMG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IPAMNNKGIHJ = 2;

	private JPKBLHJDOAI AMKJFACAGPA;

	public const int HBGOFNHFGNK = 3;

	private string IJLNFFBALJC = "";

	public const int NIILLGPAOBK = 4;

	private uint AGIBLFAGMEA;

	[DebuggerNonUserCode]
	public static MessageParser<HFNGFKHEJMG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AchievementTagReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI GNJJIDLEOAK
	{
		get
		{
			return AMKJFACAGPA;
		}
		set
		{
			AMKJFACAGPA = value;
		}
	}

	[DebuggerNonUserCode]
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint DOLOPKDOINC
	{
		get
		{
			return AGIBLFAGMEA;
		}
		set
		{
			AGIBLFAGMEA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI BDIIAODMIIM => GNJJIDLEOAK;

	public string HJANMMINPGN => GPCAEFFCAME;

	public uint MBNFGOEKDCB => DOLOPKDOINC;

	[DebuggerNonUserCode]
	public bool Equals(HFNGFKHEJMG FAGMGGJEEDO)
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
		if (!object.Equals(GNJJIDLEOAK, FAGMGGJEEDO.GNJJIDLEOAK))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (DOLOPKDOINC != FAGMGGJEEDO.DOLOPKDOINC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public HFNGFKHEJMG()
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
		if (AMKJFACAGPA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GNJJIDLEOAK);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (DOLOPKDOINC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DOLOPKDOINC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HFNGFKHEJMG(HFNGFKHEJMG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GNJJIDLEOAK = ((FAGMGGJEEDO.AMKJFACAGPA != null) ? FAGMGGJEEDO.GNJJIDLEOAK.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		AGIBLFAGMEA = FAGMGGJEEDO.AGIBLFAGMEA;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HFNGFKHEJMG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.AMKJFACAGPA != null)
		{
			if (AMKJFACAGPA == null)
			{
				AMKJFACAGPA = new JPKBLHJDOAI();
			}
			GNJJIDLEOAK.MergeFrom(FAGMGGJEEDO.GNJJIDLEOAK);
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.DOLOPKDOINC != 0)
		{
			DOLOPKDOINC = FAGMGGJEEDO.DOLOPKDOINC;
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (AMKJFACAGPA != null)
		{
			num ^= GNJJIDLEOAK.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (DOLOPKDOINC != 0)
		{
			num ^= DOLOPKDOINC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HFNGFKHEJMG);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (AMKJFACAGPA != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(GNJJIDLEOAK);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (DOLOPKDOINC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DOLOPKDOINC);
		}
	}

	[DebuggerNonUserCode]
	public HFNGFKHEJMG Clone()
	{
		return new HFNGFKHEJMG(this);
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
				if (AMKJFACAGPA == null)
				{
					AMKJFACAGPA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(AMKJFACAGPA);
				break;
			case 26u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				DOLOPKDOINC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
