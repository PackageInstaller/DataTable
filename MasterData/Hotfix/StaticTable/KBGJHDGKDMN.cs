using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KBGJHDGKDMN : FNJFJGIKAEC, IMessage<KBGJHDGKDMN>, IMessage, IEquatable<KBGJHDGKDMN>, IDeepCloneable<KBGJHDGKDMN>
{
	private static readonly MessageParser<KBGJHDGKDMN> MMNJJHHIGGP = new MessageParser<KBGJHDGKDMN>(() => new KBGJHDGKDMN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KENHHMAPJEJ = 2;

	private uint ICEGMELBLGE;

	public const int MFEIMPBPFDG = 3;

	private string DANNGMOMDMH = "";

	public const int KADEALCILOG = 4;

	private uint DECEIHBIIIP;

	public const int FPBAEPIMAGJ = 5;

	private string IIEAHJICODD = "";

	public const int NEMNFHJMPKM = 6;

	private string CPGIAHHLNNG = "";

	[DebuggerNonUserCode]
	public static MessageParser<KBGJHDGKDMN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventSigninReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BIHHJJINJJE
	{
		get
		{
			return ICEGMELBLGE;
		}
		set
		{
			ICEGMELBLGE = value;
		}
	}

	[DebuggerNonUserCode]
	public string CGGDBKDMMPF
	{
		get
		{
			return DANNGMOMDMH;
		}
		set
		{
			DANNGMOMDMH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint BMLEAEAAOPK
	{
		get
		{
			return DECEIHBIIIP;
		}
		set
		{
			DECEIHBIIIP = value;
		}
	}

	[DebuggerNonUserCode]
	public string AEMMHPNFGIK
	{
		get
		{
			return IIEAHJICODD;
		}
		set
		{
			IIEAHJICODD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EPOKELEOEAB
	{
		get
		{
			return CPGIAHHLNNG;
		}
		set
		{
			CPGIAHHLNNG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JJNNAHJCANP => BIHHJJINJJE;

	public string HOLIGFLIEDK => CGGDBKDMMPF;

	public uint EJNGLLMEPID => BMLEAEAAOPK;

	public string HEGGHEDFBOA => AEMMHPNFGIK;

	public string OFPHJILEOLP => EPOKELEOEAB;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KBGJHDGKDMN);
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIHHJJINJJE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BIHHJJINJJE);
		}
		if (CGGDBKDMMPF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(CGGDBKDMMPF);
		}
		if (BMLEAEAAOPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BMLEAEAAOPK);
		}
		if (AEMMHPNFGIK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(AEMMHPNFGIK);
		}
		if (EPOKELEOEAB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(EPOKELEOEAB);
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
		if (BIHHJJINJJE != 0)
		{
			num ^= BIHHJJINJJE.GetHashCode();
		}
		if (CGGDBKDMMPF.Length != 0)
		{
			num ^= CGGDBKDMMPF.GetHashCode();
		}
		if (BMLEAEAAOPK != 0)
		{
			num ^= BMLEAEAAOPK.GetHashCode();
		}
		if (AEMMHPNFGIK.Length != 0)
		{
			num ^= AEMMHPNFGIK.GetHashCode();
		}
		if (EPOKELEOEAB.Length != 0)
		{
			num ^= EPOKELEOEAB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(KBGJHDGKDMN FAGMGGJEEDO)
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
		if (BIHHJJINJJE != FAGMGGJEEDO.BIHHJJINJJE)
		{
			return false;
		}
		if (CGGDBKDMMPF != FAGMGGJEEDO.CGGDBKDMMPF)
		{
			return false;
		}
		if (BMLEAEAAOPK != FAGMGGJEEDO.BMLEAEAAOPK)
		{
			return false;
		}
		if (AEMMHPNFGIK != FAGMGGJEEDO.AEMMHPNFGIK)
		{
			return false;
		}
		if (EPOKELEOEAB != FAGMGGJEEDO.EPOKELEOEAB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KBGJHDGKDMN Clone()
	{
		return new KBGJHDGKDMN(this);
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
				BIHHJJINJJE = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				CGGDBKDMMPF = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				BMLEAEAAOPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				AEMMHPNFGIK = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				EPOKELEOEAB = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public KBGJHDGKDMN(KBGJHDGKDMN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ICEGMELBLGE = FAGMGGJEEDO.ICEGMELBLGE;
		DANNGMOMDMH = FAGMGGJEEDO.DANNGMOMDMH;
		DECEIHBIIIP = FAGMGGJEEDO.DECEIHBIIIP;
		IIEAHJICODD = FAGMGGJEEDO.IIEAHJICODD;
		CPGIAHHLNNG = FAGMGGJEEDO.CPGIAHHLNNG;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KBGJHDGKDMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BIHHJJINJJE != 0)
			{
				BIHHJJINJJE = FAGMGGJEEDO.BIHHJJINJJE;
			}
			if (FAGMGGJEEDO.CGGDBKDMMPF.Length != 0)
			{
				CGGDBKDMMPF = FAGMGGJEEDO.CGGDBKDMMPF;
			}
			if (FAGMGGJEEDO.BMLEAEAAOPK != 0)
			{
				BMLEAEAAOPK = FAGMGGJEEDO.BMLEAEAAOPK;
			}
			if (FAGMGGJEEDO.AEMMHPNFGIK.Length != 0)
			{
				AEMMHPNFGIK = FAGMGGJEEDO.AEMMHPNFGIK;
			}
			if (FAGMGGJEEDO.EPOKELEOEAB.Length != 0)
			{
				EPOKELEOEAB = FAGMGGJEEDO.EPOKELEOEAB;
			}
		}
	}

	[DebuggerNonUserCode]
	public KBGJHDGKDMN()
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
		if (BIHHJJINJJE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BIHHJJINJJE);
		}
		if (CGGDBKDMMPF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CGGDBKDMMPF);
		}
		if (BMLEAEAAOPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMLEAEAAOPK);
		}
		if (AEMMHPNFGIK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AEMMHPNFGIK);
		}
		if (EPOKELEOEAB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EPOKELEOEAB);
		}
		return num;
	}
}
