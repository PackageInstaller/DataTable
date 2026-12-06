using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BPFGBECGGLJ : FNJFJGIKAEC, IMessage<BPFGBECGGLJ>, IMessage, IEquatable<BPFGBECGGLJ>, IDeepCloneable<BPFGBECGGLJ>
{
	private static readonly MessageParser<BPFGBECGGLJ> MMNJJHHIGGP = new MessageParser<BPFGBECGGLJ>(() => new BPFGBECGGLJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MLAJHANDBLK = 2;

	private uint JKLDGCPGHFM;

	public const int HPFJDBMKMJL = 3;

	private int HAOLLHCHLLG;

	public const int IIKNOCLNNBH = 4;

	private uint MIGHKGJCMAH;

	public const int JCANNFKFONM = 5;

	private int DKJCPGBMHNK;

	public const int EEPEOFHIHHE = 6;

	private int JIIAIHKFNCJ;

	public const int PKIEEMPDOGI = 7;

	private int FJNPFHDGFII;

	[DebuggerNonUserCode]
	public static MessageParser<BPFGBECGGLJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AffixGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GIMBAAEHCFJ
	{
		get
		{
			return JKLDGCPGHFM;
		}
		set
		{
			JKLDGCPGHFM = value;
		}
	}

	[DebuggerNonUserCode]
	public int HDCHGNJBKCA
	{
		get
		{
			return HAOLLHCHLLG;
		}
		set
		{
			HAOLLHCHLLG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IGBOMAGPHLB
	{
		get
		{
			return MIGHKGJCMAH;
		}
		set
		{
			MIGHKGJCMAH = value;
		}
	}

	[DebuggerNonUserCode]
	public int BPLLJAMHEEA
	{
		get
		{
			return DKJCPGBMHNK;
		}
		set
		{
			DKJCPGBMHNK = value;
		}
	}

	[DebuggerNonUserCode]
	public int NIEIDIFFCBG
	{
		get
		{
			return JIIAIHKFNCJ;
		}
		set
		{
			JIIAIHKFNCJ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AONHIPAOFHO
	{
		get
		{
			return FJNPFHDGFII;
		}
		set
		{
			FJNPFHDGFII = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OGPHJIDHHNJ => GIMBAAEHCFJ;

	public int IBMBLHCKKJI => HDCHGNJBKCA;

	public uint KCODKHOMFAO => IGBOMAGPHLB;

	public int CJAGKLPLNID => BPLLJAMHEEA;

	public int EFELLPGBMMH => NIEIDIFFCBG;

	public int BBPJDGKFFKI => AONHIPAOFHO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GIMBAAEHCFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GIMBAAEHCFJ);
		}
		if (HDCHGNJBKCA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(HDCHGNJBKCA);
		}
		if (IGBOMAGPHLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IGBOMAGPHLB);
		}
		if (BPLLJAMHEEA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(BPLLJAMHEEA);
		}
		if (NIEIDIFFCBG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(NIEIDIFFCBG);
		}
		if (AONHIPAOFHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(AONHIPAOFHO);
		}
	}

	[DebuggerNonUserCode]
	public BPFGBECGGLJ()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(BPFGBECGGLJ FAGMGGJEEDO)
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
		if (GIMBAAEHCFJ != FAGMGGJEEDO.GIMBAAEHCFJ)
		{
			return false;
		}
		if (HDCHGNJBKCA != FAGMGGJEEDO.HDCHGNJBKCA)
		{
			return false;
		}
		if (IGBOMAGPHLB != FAGMGGJEEDO.IGBOMAGPHLB)
		{
			return false;
		}
		if (BPLLJAMHEEA != FAGMGGJEEDO.BPLLJAMHEEA)
		{
			return false;
		}
		if (NIEIDIFFCBG != FAGMGGJEEDO.NIEIDIFFCBG)
		{
			return false;
		}
		if (AONHIPAOFHO != FAGMGGJEEDO.AONHIPAOFHO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GIMBAAEHCFJ != 0)
		{
			num ^= GIMBAAEHCFJ.GetHashCode();
		}
		if (HDCHGNJBKCA != 0)
		{
			num ^= HDCHGNJBKCA.GetHashCode();
		}
		if (IGBOMAGPHLB != 0)
		{
			num ^= IGBOMAGPHLB.GetHashCode();
		}
		if (BPLLJAMHEEA != 0)
		{
			num ^= BPLLJAMHEEA.GetHashCode();
		}
		if (NIEIDIFFCBG != 0)
		{
			num ^= NIEIDIFFCBG.GetHashCode();
		}
		if (AONHIPAOFHO != 0)
		{
			num ^= AONHIPAOFHO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BPFGBECGGLJ Clone()
	{
		return new BPFGBECGGLJ(this);
	}

	[DebuggerNonUserCode]
	public BPFGBECGGLJ(BPFGBECGGLJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JKLDGCPGHFM = FAGMGGJEEDO.JKLDGCPGHFM;
		HAOLLHCHLLG = FAGMGGJEEDO.HAOLLHCHLLG;
		MIGHKGJCMAH = FAGMGGJEEDO.MIGHKGJCMAH;
		DKJCPGBMHNK = FAGMGGJEEDO.DKJCPGBMHNK;
		JIIAIHKFNCJ = FAGMGGJEEDO.JIIAIHKFNCJ;
		FJNPFHDGFII = FAGMGGJEEDO.FJNPFHDGFII;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BPFGBECGGLJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BPFGBECGGLJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GIMBAAEHCFJ != 0)
			{
				GIMBAAEHCFJ = FAGMGGJEEDO.GIMBAAEHCFJ;
			}
			if (FAGMGGJEEDO.HDCHGNJBKCA != 0)
			{
				HDCHGNJBKCA = FAGMGGJEEDO.HDCHGNJBKCA;
			}
			if (FAGMGGJEEDO.IGBOMAGPHLB != 0)
			{
				IGBOMAGPHLB = FAGMGGJEEDO.IGBOMAGPHLB;
			}
			if (FAGMGGJEEDO.BPLLJAMHEEA != 0)
			{
				BPLLJAMHEEA = FAGMGGJEEDO.BPLLJAMHEEA;
			}
			if (FAGMGGJEEDO.NIEIDIFFCBG != 0)
			{
				NIEIDIFFCBG = FAGMGGJEEDO.NIEIDIFFCBG;
			}
			if (FAGMGGJEEDO.AONHIPAOFHO != 0)
			{
				AONHIPAOFHO = FAGMGGJEEDO.AONHIPAOFHO;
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
				GIMBAAEHCFJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HDCHGNJBKCA = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				IGBOMAGPHLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BPLLJAMHEEA = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				NIEIDIFFCBG = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				AONHIPAOFHO = NJLELAOLJLP.ReadInt32();
				break;
			}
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
		if (GIMBAAEHCFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GIMBAAEHCFJ);
		}
		if (HDCHGNJBKCA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HDCHGNJBKCA);
		}
		if (IGBOMAGPHLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGBOMAGPHLB);
		}
		if (BPLLJAMHEEA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BPLLJAMHEEA);
		}
		if (NIEIDIFFCBG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NIEIDIFFCBG);
		}
		if (AONHIPAOFHO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AONHIPAOFHO);
		}
		return num;
	}
}
