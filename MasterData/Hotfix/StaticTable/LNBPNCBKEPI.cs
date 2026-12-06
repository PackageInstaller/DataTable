using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LNBPNCBKEPI : FNJFJGIKAEC, IMessage<LNBPNCBKEPI>, IMessage, IEquatable<LNBPNCBKEPI>, IDeepCloneable<LNBPNCBKEPI>
{
	private static readonly MessageParser<LNBPNCBKEPI> MMNJJHHIGGP = new MessageParser<LNBPNCBKEPI>(() => new LNBPNCBKEPI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CCBNAFCODNB = 2;

	private uint EAGHOAJIIFB;

	public const int BMKCMFDCFKG = 3;

	private uint IAEBHFNHGGH;

	public const int AIGGGJDMEOC = 4;

	private uint LIPIDBCFPFH;

	public const int FJPAHNKCEKM = 5;

	private uint LNIPIJOHDJB;

	public const int LPNEAEJPIMH = 6;

	private uint HJBAMLLAFNE;

	public const int ELGIAAIFJGK = 7;

	private uint IKGLLMDLBCF;

	[DebuggerNonUserCode]
	public static MessageParser<LNBPNCBKEPI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LotteryV2MainReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint ACHCCCDNPPM
	{
		get
		{
			return EAGHOAJIIFB;
		}
		set
		{
			EAGHOAJIIFB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JLFPAAJCLDL
	{
		get
		{
			return IAEBHFNHGGH;
		}
		set
		{
			IAEBHFNHGGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IHIANBBDCIC
	{
		get
		{
			return LIPIDBCFPFH;
		}
		set
		{
			LIPIDBCFPFH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KMBNHIOOGNH
	{
		get
		{
			return LNIPIJOHDJB;
		}
		set
		{
			LNIPIJOHDJB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GGIAJDILKNE
	{
		get
		{
			return HJBAMLLAFNE;
		}
		set
		{
			HJBAMLLAFNE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KIGFAAFCCOI
	{
		get
		{
			return IKGLLMDLBCF;
		}
		set
		{
			IKGLLMDLBCF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OLJNLKIMMFB => ACHCCCDNPPM;

	public uint DLFAELDIDAA => JLFPAAJCLDL;

	public uint CHHDJOLGODE => IHIANBBDCIC;

	public uint HBKGOOCHOOC => KMBNHIOOGNH;

	public uint CEILICJGPNB => GGIAJDILKNE;

	public uint KJOHMJAAJAD => KIGFAAFCCOI;

	[DebuggerNonUserCode]
	public LNBPNCBKEPI(LNBPNCBKEPI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EAGHOAJIIFB = FAGMGGJEEDO.EAGHOAJIIFB;
		IAEBHFNHGGH = FAGMGGJEEDO.IAEBHFNHGGH;
		LIPIDBCFPFH = FAGMGGJEEDO.LIPIDBCFPFH;
		LNIPIJOHDJB = FAGMGGJEEDO.LNIPIJOHDJB;
		HJBAMLLAFNE = FAGMGGJEEDO.HJBAMLLAFNE;
		IKGLLMDLBCF = FAGMGGJEEDO.IKGLLMDLBCF;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (ACHCCCDNPPM != 0)
		{
			num ^= ACHCCCDNPPM.GetHashCode();
		}
		if (JLFPAAJCLDL != 0)
		{
			num ^= JLFPAAJCLDL.GetHashCode();
		}
		if (IHIANBBDCIC != 0)
		{
			num ^= IHIANBBDCIC.GetHashCode();
		}
		if (KMBNHIOOGNH != 0)
		{
			num ^= KMBNHIOOGNH.GetHashCode();
		}
		if (GGIAJDILKNE != 0)
		{
			num ^= GGIAJDILKNE.GetHashCode();
		}
		if (KIGFAAFCCOI != 0)
		{
			num ^= KIGFAAFCCOI.GetHashCode();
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
				ACHCCCDNPPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JLFPAAJCLDL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IHIANBBDCIC = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				KMBNHIOOGNH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				GGIAJDILKNE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				KIGFAAFCCOI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public LNBPNCBKEPI Clone()
	{
		return new LNBPNCBKEPI(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LNBPNCBKEPI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.ACHCCCDNPPM != 0)
			{
				ACHCCCDNPPM = FAGMGGJEEDO.ACHCCCDNPPM;
			}
			if (FAGMGGJEEDO.JLFPAAJCLDL != 0)
			{
				JLFPAAJCLDL = FAGMGGJEEDO.JLFPAAJCLDL;
			}
			if (FAGMGGJEEDO.IHIANBBDCIC != 0)
			{
				IHIANBBDCIC = FAGMGGJEEDO.IHIANBBDCIC;
			}
			if (FAGMGGJEEDO.KMBNHIOOGNH != 0)
			{
				KMBNHIOOGNH = FAGMGGJEEDO.KMBNHIOOGNH;
			}
			if (FAGMGGJEEDO.GGIAJDILKNE != 0)
			{
				GGIAJDILKNE = FAGMGGJEEDO.GGIAJDILKNE;
			}
			if (FAGMGGJEEDO.KIGFAAFCCOI != 0)
			{
				KIGFAAFCCOI = FAGMGGJEEDO.KIGFAAFCCOI;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(LNBPNCBKEPI FAGMGGJEEDO)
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
		if (ACHCCCDNPPM != FAGMGGJEEDO.ACHCCCDNPPM)
		{
			return false;
		}
		if (JLFPAAJCLDL != FAGMGGJEEDO.JLFPAAJCLDL)
		{
			return false;
		}
		if (IHIANBBDCIC != FAGMGGJEEDO.IHIANBBDCIC)
		{
			return false;
		}
		if (KMBNHIOOGNH != FAGMGGJEEDO.KMBNHIOOGNH)
		{
			return false;
		}
		if (GGIAJDILKNE != FAGMGGJEEDO.GGIAJDILKNE)
		{
			return false;
		}
		if (KIGFAAFCCOI != FAGMGGJEEDO.KIGFAAFCCOI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LNBPNCBKEPI);
	}

	[DebuggerNonUserCode]
	public LNBPNCBKEPI()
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
		if (ACHCCCDNPPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACHCCCDNPPM);
		}
		if (JLFPAAJCLDL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JLFPAAJCLDL);
		}
		if (IHIANBBDCIC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHIANBBDCIC);
		}
		if (KMBNHIOOGNH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMBNHIOOGNH);
		}
		if (GGIAJDILKNE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GGIAJDILKNE);
		}
		if (KIGFAAFCCOI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KIGFAAFCCOI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (ACHCCCDNPPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ACHCCCDNPPM);
		}
		if (JLFPAAJCLDL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JLFPAAJCLDL);
		}
		if (IHIANBBDCIC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IHIANBBDCIC);
		}
		if (KMBNHIOOGNH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KMBNHIOOGNH);
		}
		if (GGIAJDILKNE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GGIAJDILKNE);
		}
		if (KIGFAAFCCOI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KIGFAAFCCOI);
		}
	}
}
