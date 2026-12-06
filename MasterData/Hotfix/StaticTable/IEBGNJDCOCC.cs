using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IEBGNJDCOCC : FNJFJGIKAEC, IMessage<IEBGNJDCOCC>, IMessage, IEquatable<IEBGNJDCOCC>, IDeepCloneable<IEBGNJDCOCC>
{
	private static readonly MessageParser<IEBGNJDCOCC> MMNJJHHIGGP = new MessageParser<IEBGNJDCOCC>(() => new IEBGNJDCOCC());

	public const int MIEOHHEGMIH = 1;

	private int NAJBBPEDLOM;

	public const int IPAMNNKGIHJ = 2;

	private JPKBLHJDOAI AMKJFACAGPA;

	public const int EBNOCMOEAIK = 3;

	private string KGLCELKPPAP = "";

	[DebuggerNonUserCode]
	public static MessageParser<IEBGNJDCOCC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportGuildTagReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public int BJHIGAPDGBP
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
	public string OKBKLKCKPGJ
	{
		get
		{
			return KGLCELKPPAP;
		}
		set
		{
			KGLCELKPPAP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public int IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI BDIIAODMIIM => GNJJIDLEOAK;

	public string LDEIOEHPNFG => OKBKLKCKPGJ;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(BJHIGAPDGBP);
		}
		if (AMKJFACAGPA != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(GNJJIDLEOAK);
		}
		if (OKBKLKCKPGJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(OKBKLKCKPGJ);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BJHIGAPDGBP);
		}
		if (AMKJFACAGPA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GNJJIDLEOAK);
		}
		if (OKBKLKCKPGJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OKBKLKCKPGJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IEBGNJDCOCC(IEBGNJDCOCC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GNJJIDLEOAK = ((FAGMGGJEEDO.AMKJFACAGPA != null) ? FAGMGGJEEDO.GNJJIDLEOAK.Clone() : null);
		KGLCELKPPAP = FAGMGGJEEDO.KGLCELKPPAP;
	}

	[DebuggerNonUserCode]
	public IEBGNJDCOCC()
	{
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
		if (OKBKLKCKPGJ.Length != 0)
		{
			num ^= OKBKLKCKPGJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IEBGNJDCOCC FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.OKBKLKCKPGJ.Length != 0)
		{
			OKBKLKCKPGJ = FAGMGGJEEDO.OKBKLKCKPGJ;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IEBGNJDCOCC);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadInt32();
				break;
			case 18u:
				if (AMKJFACAGPA == null)
				{
					AMKJFACAGPA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(AMKJFACAGPA);
				break;
			case 26u:
				OKBKLKCKPGJ = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public IEBGNJDCOCC Clone()
	{
		return new IEBGNJDCOCC(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(IEBGNJDCOCC FAGMGGJEEDO)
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
		if (OKBKLKCKPGJ != FAGMGGJEEDO.OKBKLKCKPGJ)
		{
			return false;
		}
		return true;
	}
}
