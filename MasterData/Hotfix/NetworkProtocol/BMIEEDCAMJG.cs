using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BMIEEDCAMJG : IMessage<BMIEEDCAMJG>, IMessage, IEquatable<BMIEEDCAMJG>, IDeepCloneable<BMIEEDCAMJG>, IBufferMessage
{
	private static readonly MessageParser<BMIEEDCAMJG> MMNJJHHIGGP = new MessageParser<BMIEEDCAMJG>(() => new BMIEEDCAMJG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FJANIBKDHBA = 1;

	private int LGAFCMHCDBD;

	public const int KCGCOLMJFHG = 2;

	private int EKDCACPMMNM;

	public const int JILMPIHPNEG = 3;

	private int EJDHLFIOOMB;

	public const int AGMJABOKMPD = 4;

	private int HPOOBBILFNL;

	public const int PMBLGAMGKMI = 5;

	private int LNBBHEJKPKL;

	public const int JGKDEPKAACH = 6;

	private int JIIMIMHJLAF;

	public const int MJLKMPILJLD = 7;

	private int ALBBIIFDEDN;

	public const int FGCIJLPBOJG = 8;

	private int BLIKFKDJGKL;

	public const int CJMEIGJEBID = 9;

	private int MLGOLFPDPJO;

	public const int IOCFPBFFCOB = 10;

	private int BOHPFKECEKN;

	public const int DNMMOOKCHMO = 11;

	private int EAFJDBEKIDD;

	public const int EAKKIMCACEJ = 12;

	private int GJONGDDHEJB;

	public const int HMDEGIGOBIP = 13;

	private int ICFFOIBHHHG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BMIEEDCAMJG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(69);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DHNANCGEEBB
	{
		get
		{
			return LGAFCMHCDBD;
		}
		set
		{
			LGAFCMHCDBD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int FDIDMMBKHOC
	{
		get
		{
			return EKDCACPMMNM;
		}
		set
		{
			EKDCACPMMNM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int OPAGPJNHFGA
	{
		get
		{
			return EJDHLFIOOMB;
		}
		set
		{
			EJDHLFIOOMB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BOLNHJPCGLC
	{
		get
		{
			return HPOOBBILFNL;
		}
		set
		{
			HPOOBBILFNL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int KKIHJCGCCBK
	{
		get
		{
			return LNBBHEJKPKL;
		}
		set
		{
			LNBBHEJKPKL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IKOBINILCFJ
	{
		get
		{
			return JIIMIMHJLAF;
		}
		set
		{
			JIIMIMHJLAF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int JJMFGOAMOHM
	{
		get
		{
			return ALBBIIFDEDN;
		}
		set
		{
			ALBBIIFDEDN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int GPPAHFPDDNJ
	{
		get
		{
			return BLIKFKDJGKL;
		}
		set
		{
			BLIKFKDJGKL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HKEAMNJKPDD
	{
		get
		{
			return MLGOLFPDPJO;
		}
		set
		{
			MLGOLFPDPJO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LDPFDOJCHLB
	{
		get
		{
			return BOHPFKECEKN;
		}
		set
		{
			BOHPFKECEKN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int PNGFCMLDDBE
	{
		get
		{
			return EAFJDBEKIDD;
		}
		set
		{
			EAFJDBEKIDD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int GBKDANKDBPA
	{
		get
		{
			return GJONGDDHEJB;
		}
		set
		{
			GJONGDDHEJB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int LHLJJGGJJFI
	{
		get
		{
			return ICFFOIBHHHG;
		}
		set
		{
			ICFFOIBHHHG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BMIEEDCAMJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DHNANCGEEBB != 0)
			{
				DHNANCGEEBB = FAGMGGJEEDO.DHNANCGEEBB;
			}
			if (FAGMGGJEEDO.FDIDMMBKHOC != 0)
			{
				FDIDMMBKHOC = FAGMGGJEEDO.FDIDMMBKHOC;
			}
			if (FAGMGGJEEDO.OPAGPJNHFGA != 0)
			{
				OPAGPJNHFGA = FAGMGGJEEDO.OPAGPJNHFGA;
			}
			if (FAGMGGJEEDO.BOLNHJPCGLC != 0)
			{
				BOLNHJPCGLC = FAGMGGJEEDO.BOLNHJPCGLC;
			}
			if (FAGMGGJEEDO.KKIHJCGCCBK != 0)
			{
				KKIHJCGCCBK = FAGMGGJEEDO.KKIHJCGCCBK;
			}
			if (FAGMGGJEEDO.IKOBINILCFJ != 0)
			{
				IKOBINILCFJ = FAGMGGJEEDO.IKOBINILCFJ;
			}
			if (FAGMGGJEEDO.JJMFGOAMOHM != 0)
			{
				JJMFGOAMOHM = FAGMGGJEEDO.JJMFGOAMOHM;
			}
			if (FAGMGGJEEDO.GPPAHFPDDNJ != 0)
			{
				GPPAHFPDDNJ = FAGMGGJEEDO.GPPAHFPDDNJ;
			}
			if (FAGMGGJEEDO.HKEAMNJKPDD != 0)
			{
				HKEAMNJKPDD = FAGMGGJEEDO.HKEAMNJKPDD;
			}
			if (FAGMGGJEEDO.LDPFDOJCHLB != 0)
			{
				LDPFDOJCHLB = FAGMGGJEEDO.LDPFDOJCHLB;
			}
			if (FAGMGGJEEDO.PNGFCMLDDBE != 0)
			{
				PNGFCMLDDBE = FAGMGGJEEDO.PNGFCMLDDBE;
			}
			if (FAGMGGJEEDO.GBKDANKDBPA != 0)
			{
				GBKDANKDBPA = FAGMGGJEEDO.GBKDANKDBPA;
			}
			if (FAGMGGJEEDO.LHLJJGGJJFI != 0)
			{
				LHLJJGGJJFI = FAGMGGJEEDO.LHLJJGGJJFI;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BMIEEDCAMJG(BMIEEDCAMJG FAGMGGJEEDO)
		: this()
	{
		LGAFCMHCDBD = FAGMGGJEEDO.LGAFCMHCDBD;
		EKDCACPMMNM = FAGMGGJEEDO.EKDCACPMMNM;
		EJDHLFIOOMB = FAGMGGJEEDO.EJDHLFIOOMB;
		HPOOBBILFNL = FAGMGGJEEDO.HPOOBBILFNL;
		LNBBHEJKPKL = FAGMGGJEEDO.LNBBHEJKPKL;
		JIIMIMHJLAF = FAGMGGJEEDO.JIIMIMHJLAF;
		ALBBIIFDEDN = FAGMGGJEEDO.ALBBIIFDEDN;
		BLIKFKDJGKL = FAGMGGJEEDO.BLIKFKDJGKL;
		MLGOLFPDPJO = FAGMGGJEEDO.MLGOLFPDPJO;
		BOHPFKECEKN = FAGMGGJEEDO.BOHPFKECEKN;
		EAFJDBEKIDD = FAGMGGJEEDO.EAFJDBEKIDD;
		GJONGDDHEJB = FAGMGGJEEDO.GJONGDDHEJB;
		ICFFOIBHHHG = FAGMGGJEEDO.ICFFOIBHHHG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (DHNANCGEEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DHNANCGEEBB);
		}
		if (FDIDMMBKHOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FDIDMMBKHOC);
		}
		if (OPAGPJNHFGA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OPAGPJNHFGA);
		}
		if (BOLNHJPCGLC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BOLNHJPCGLC);
		}
		if (KKIHJCGCCBK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KKIHJCGCCBK);
		}
		if (IKOBINILCFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IKOBINILCFJ);
		}
		if (JJMFGOAMOHM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JJMFGOAMOHM);
		}
		if (GPPAHFPDDNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GPPAHFPDDNJ);
		}
		if (HKEAMNJKPDD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HKEAMNJKPDD);
		}
		if (LDPFDOJCHLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LDPFDOJCHLB);
		}
		if (PNGFCMLDDBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PNGFCMLDDBE);
		}
		if (GBKDANKDBPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GBKDANKDBPA);
		}
		if (LHLJJGGJJFI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LHLJJGGJJFI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BMIEEDCAMJG Clone()
	{
		return new BMIEEDCAMJG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (DHNANCGEEBB != 0)
		{
			num ^= DHNANCGEEBB.GetHashCode();
		}
		if (FDIDMMBKHOC != 0)
		{
			num ^= FDIDMMBKHOC.GetHashCode();
		}
		if (OPAGPJNHFGA != 0)
		{
			num ^= OPAGPJNHFGA.GetHashCode();
		}
		if (BOLNHJPCGLC != 0)
		{
			num ^= BOLNHJPCGLC.GetHashCode();
		}
		if (KKIHJCGCCBK != 0)
		{
			num ^= KKIHJCGCCBK.GetHashCode();
		}
		if (IKOBINILCFJ != 0)
		{
			num ^= IKOBINILCFJ.GetHashCode();
		}
		if (JJMFGOAMOHM != 0)
		{
			num ^= JJMFGOAMOHM.GetHashCode();
		}
		if (GPPAHFPDDNJ != 0)
		{
			num ^= GPPAHFPDDNJ.GetHashCode();
		}
		if (HKEAMNJKPDD != 0)
		{
			num ^= HKEAMNJKPDD.GetHashCode();
		}
		if (LDPFDOJCHLB != 0)
		{
			num ^= LDPFDOJCHLB.GetHashCode();
		}
		if (PNGFCMLDDBE != 0)
		{
			num ^= PNGFCMLDDBE.GetHashCode();
		}
		if (GBKDANKDBPA != 0)
		{
			num ^= GBKDANKDBPA.GetHashCode();
		}
		if (LHLJJGGJJFI != 0)
		{
			num ^= LHLJJGGJJFI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DHNANCGEEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(DHNANCGEEBB);
		}
		if (FDIDMMBKHOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(FDIDMMBKHOC);
		}
		if (OPAGPJNHFGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(OPAGPJNHFGA);
		}
		if (BOLNHJPCGLC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(BOLNHJPCGLC);
		}
		if (KKIHJCGCCBK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(KKIHJCGCCBK);
		}
		if (IKOBINILCFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(IKOBINILCFJ);
		}
		if (JJMFGOAMOHM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(JJMFGOAMOHM);
		}
		if (GPPAHFPDDNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(GPPAHFPDDNJ);
		}
		if (HKEAMNJKPDD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt32(HKEAMNJKPDD);
		}
		if (LDPFDOJCHLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(LDPFDOJCHLB);
		}
		if (PNGFCMLDDBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt32(PNGFCMLDDBE);
		}
		if (GBKDANKDBPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteInt32(GBKDANKDBPA);
		}
		if (LHLJJGGJJFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteInt32(LHLJJGGJJFI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BMIEEDCAMJG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BMIEEDCAMJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DHNANCGEEBB != FAGMGGJEEDO.DHNANCGEEBB)
		{
			return false;
		}
		if (FDIDMMBKHOC != FAGMGGJEEDO.FDIDMMBKHOC)
		{
			return false;
		}
		if (OPAGPJNHFGA != FAGMGGJEEDO.OPAGPJNHFGA)
		{
			return false;
		}
		if (BOLNHJPCGLC != FAGMGGJEEDO.BOLNHJPCGLC)
		{
			return false;
		}
		if (KKIHJCGCCBK != FAGMGGJEEDO.KKIHJCGCCBK)
		{
			return false;
		}
		if (IKOBINILCFJ != FAGMGGJEEDO.IKOBINILCFJ)
		{
			return false;
		}
		if (JJMFGOAMOHM != FAGMGGJEEDO.JJMFGOAMOHM)
		{
			return false;
		}
		if (GPPAHFPDDNJ != FAGMGGJEEDO.GPPAHFPDDNJ)
		{
			return false;
		}
		if (HKEAMNJKPDD != FAGMGGJEEDO.HKEAMNJKPDD)
		{
			return false;
		}
		if (LDPFDOJCHLB != FAGMGGJEEDO.LDPFDOJCHLB)
		{
			return false;
		}
		if (PNGFCMLDDBE != FAGMGGJEEDO.PNGFCMLDDBE)
		{
			return false;
		}
		if (GBKDANKDBPA != FAGMGGJEEDO.GBKDANKDBPA)
		{
			return false;
		}
		if (LHLJJGGJJFI != FAGMGGJEEDO.LHLJJGGJJFI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BMIEEDCAMJG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				DHNANCGEEBB = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				FDIDMMBKHOC = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				OPAGPJNHFGA = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				BOLNHJPCGLC = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				KKIHJCGCCBK = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				IKOBINILCFJ = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				JJMFGOAMOHM = NJLELAOLJLP.ReadInt32();
				break;
			case 64u:
				GPPAHFPDDNJ = NJLELAOLJLP.ReadInt32();
				break;
			case 72u:
				HKEAMNJKPDD = NJLELAOLJLP.ReadInt32();
				break;
			case 80u:
				LDPFDOJCHLB = NJLELAOLJLP.ReadInt32();
				break;
			case 88u:
				PNGFCMLDDBE = NJLELAOLJLP.ReadInt32();
				break;
			case 96u:
				GBKDANKDBPA = NJLELAOLJLP.ReadInt32();
				break;
			case 104u:
				LHLJJGGJJFI = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
