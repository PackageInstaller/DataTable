using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AGKJJGJODAL : FNJFJGIKAEC, IMessage<AGKJJGJODAL>, IMessage, IEquatable<AGKJJGJODAL>, IDeepCloneable<AGKJJGJODAL>
{
	private static readonly MessageParser<AGKJJGJODAL> MMNJJHHIGGP = new MessageParser<AGKJJGJODAL>(() => new AGKJJGJODAL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int AMGKKNJMAGM = 3;

	private IPBGBDMFBMG JLJFIODDLKH;

	public const int KPKNHBOFNKJ = 4;

	private string ICBMAKDANBF = "";

	[DebuggerNonUserCode]
	public static MessageParser<AGKJJGJODAL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzStageEventReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public IPBGBDMFBMG OLGDGFKCDHD
	{
		get
		{
			return JLJFIODDLKH;
		}
		set
		{
			JLJFIODDLKH = value;
		}
	}

	[DebuggerNonUserCode]
	public string JJJJFNFNCAI
	{
		get
		{
			return ICBMAKDANBF;
		}
		set
		{
			ICBMAKDANBF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public IPBGBDMFBMG GLOMABFJPLO => OLGDGFKCDHD;

	public string FJOHFBDLKDH => JJJJFNFNCAI;

	[DebuggerNonUserCode]
	public AGKJJGJODAL Clone()
	{
		return new AGKJJGJODAL(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AGKJJGJODAL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.OLGDGFKCDHD != IPBGBDMFBMG.DzsetTrigger)
			{
				OLGDGFKCDHD = FAGMGGJEEDO.OLGDGFKCDHD;
			}
			if (FAGMGGJEEDO.JJJJFNFNCAI.Length != 0)
			{
				JJJJFNFNCAI = FAGMGGJEEDO.JJJJFNFNCAI;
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
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (OLGDGFKCDHD != IPBGBDMFBMG.DzsetTrigger)
		{
			num ^= OLGDGFKCDHD.GetHashCode();
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			num ^= JJJJFNFNCAI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (OLGDGFKCDHD != IPBGBDMFBMG.DzsetTrigger)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)OLGDGFKCDHD);
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(JJJJFNFNCAI);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AGKJJGJODAL);
	}

	[DebuggerNonUserCode]
	public AGKJJGJODAL(AGKJJGJODAL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		JLJFIODDLKH = FAGMGGJEEDO.JLJFIODDLKH;
		ICBMAKDANBF = FAGMGGJEEDO.ICBMAKDANBF;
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
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				JLJFIODDLKH = (IPBGBDMFBMG)NJLELAOLJLP.ReadEnum();
				break;
			case 34u:
				JJJJFNFNCAI = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public AGKJJGJODAL()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(AGKJJGJODAL FAGMGGJEEDO)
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
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (OLGDGFKCDHD != FAGMGGJEEDO.OLGDGFKCDHD)
		{
			return false;
		}
		if (JJJJFNFNCAI != FAGMGGJEEDO.JJJJFNFNCAI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (OLGDGFKCDHD != IPBGBDMFBMG.DzsetTrigger)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OLGDGFKCDHD);
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JJJJFNFNCAI);
		}
		return num;
	}
}
