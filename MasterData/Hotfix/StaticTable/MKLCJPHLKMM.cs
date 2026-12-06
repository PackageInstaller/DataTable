using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MKLCJPHLKMM : FNJFJGIKAEC, IMessage<MKLCJPHLKMM>, IMessage, IEquatable<MKLCJPHLKMM>, IDeepCloneable<MKLCJPHLKMM>
{
	private static readonly MessageParser<MKLCJPHLKMM> MMNJJHHIGGP = new MessageParser<MKLCJPHLKMM>(() => new MKLCJPHLKMM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CDHAHFHMKMJ = 2;

	private string KAEDFKPDEKH = "";

	public const int KHEAOKKIAAN = 3;

	private uint DCOJMKMLGCG;

	public const int FHMKMAHJNAD = 4;

	private uint OPFHADBDEFI;

	public const int HJGKFKMHOJM = 5;

	private uint FCKKGKJAJJF;

	public const int LKECHKLPDGF = 6;

	private uint CCKFLCDNMMP;

	public const int FJIDDKIDLDA = 7;

	private uint IFCGKCDOGLE;

	public const int CBOPACDILLB = 8;

	private uint MOBIOBAKOMK;

	public const int CDGKNKEOMCL = 9;

	private uint OEFHACHMPGO;

	public const int INMHFKCOHEI = 10;

	private uint LPEPJMJMIKI;

	public const int HNFOGMPOMNF = 11;

	private int PCKMDGFELOI;

	public const int JPPAPPBCPLA = 12;

	private uint JAKHKLGCBAI;

	[DebuggerNonUserCode]
	public static MessageParser<MKLCJPHLKMM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzEffectReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string OJBADDCFKGM
	{
		get
		{
			return KAEDFKPDEKH;
		}
		set
		{
			KAEDFKPDEKH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint DMNCLOJLOCJ
	{
		get
		{
			return DCOJMKMLGCG;
		}
		set
		{
			DCOJMKMLGCG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LEMOJIJKDEC
	{
		get
		{
			return OPFHADBDEFI;
		}
		set
		{
			OPFHADBDEFI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FENMIMEEGEJ
	{
		get
		{
			return FCKKGKJAJJF;
		}
		set
		{
			FCKKGKJAJJF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DMOGIMOCMPF
	{
		get
		{
			return CCKFLCDNMMP;
		}
		set
		{
			CCKFLCDNMMP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BPELNDJEKII
	{
		get
		{
			return IFCGKCDOGLE;
		}
		set
		{
			IFCGKCDOGLE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BBIAGDNBLAC
	{
		get
		{
			return MOBIOBAKOMK;
		}
		set
		{
			MOBIOBAKOMK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BAGKFHBKMDF
	{
		get
		{
			return OEFHACHMPGO;
		}
		set
		{
			OEFHACHMPGO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OHKHNHBAOLC
	{
		get
		{
			return LPEPJMJMIKI;
		}
		set
		{
			LPEPJMJMIKI = value;
		}
	}

	[DebuggerNonUserCode]
	public int ACGEJHGAKEP
	{
		get
		{
			return PCKMDGFELOI;
		}
		set
		{
			PCKMDGFELOI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ELEMNBDBLCE
	{
		get
		{
			return JAKHKLGCBAI;
		}
		set
		{
			JAKHKLGCBAI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string OEHBJHOIKDN => OJBADDCFKGM;

	public uint NJACIAOIIGJ => DMNCLOJLOCJ;

	public uint MAJAGKEIOHN => LEMOJIJKDEC;

	public uint KANDHGPIFIJ => FENMIMEEGEJ;

	public uint HLJGDNKIOAH => DMOGIMOCMPF;

	public uint EKNONIGBGPK => BPELNDJEKII;

	public uint OOKBNCIFJOM => BBIAGDNBLAC;

	public uint JEFNBMHEFID => BAGKFHBKMDF;

	public uint OEJAKHMGNKM => OHKHNHBAOLC;

	public int MJMKHCINJNN => ACGEJHGAKEP;

	public uint JGCBPDAELGD => ELEMNBDBLCE;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OJBADDCFKGM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(OJBADDCFKGM);
		}
		if (DMNCLOJLOCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DMNCLOJLOCJ);
		}
		if (LEMOJIJKDEC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LEMOJIJKDEC);
		}
		if (FENMIMEEGEJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FENMIMEEGEJ);
		}
		if (DMOGIMOCMPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(DMOGIMOCMPF);
		}
		if (BPELNDJEKII != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(BPELNDJEKII);
		}
		if (BBIAGDNBLAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(BBIAGDNBLAC);
		}
		if (BAGKFHBKMDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(BAGKFHBKMDF);
		}
		if (OHKHNHBAOLC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(OHKHNHBAOLC);
		}
		if (ACGEJHGAKEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt32(ACGEJHGAKEP);
		}
		if (ELEMNBDBLCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(ELEMNBDBLCE);
		}
	}

	[DebuggerNonUserCode]
	public MKLCJPHLKMM(MKLCJPHLKMM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KAEDFKPDEKH = FAGMGGJEEDO.KAEDFKPDEKH;
		DCOJMKMLGCG = FAGMGGJEEDO.DCOJMKMLGCG;
		OPFHADBDEFI = FAGMGGJEEDO.OPFHADBDEFI;
		FCKKGKJAJJF = FAGMGGJEEDO.FCKKGKJAJJF;
		CCKFLCDNMMP = FAGMGGJEEDO.CCKFLCDNMMP;
		IFCGKCDOGLE = FAGMGGJEEDO.IFCGKCDOGLE;
		MOBIOBAKOMK = FAGMGGJEEDO.MOBIOBAKOMK;
		OEFHACHMPGO = FAGMGGJEEDO.OEFHACHMPGO;
		LPEPJMJMIKI = FAGMGGJEEDO.LPEPJMJMIKI;
		PCKMDGFELOI = FAGMGGJEEDO.PCKMDGFELOI;
		JAKHKLGCBAI = FAGMGGJEEDO.JAKHKLGCBAI;
	}

	[DebuggerNonUserCode]
	public MKLCJPHLKMM Clone()
	{
		return new MKLCJPHLKMM(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MKLCJPHLKMM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OJBADDCFKGM.Length != 0)
			{
				OJBADDCFKGM = FAGMGGJEEDO.OJBADDCFKGM;
			}
			if (FAGMGGJEEDO.DMNCLOJLOCJ != 0)
			{
				DMNCLOJLOCJ = FAGMGGJEEDO.DMNCLOJLOCJ;
			}
			if (FAGMGGJEEDO.LEMOJIJKDEC != 0)
			{
				LEMOJIJKDEC = FAGMGGJEEDO.LEMOJIJKDEC;
			}
			if (FAGMGGJEEDO.FENMIMEEGEJ != 0)
			{
				FENMIMEEGEJ = FAGMGGJEEDO.FENMIMEEGEJ;
			}
			if (FAGMGGJEEDO.DMOGIMOCMPF != 0)
			{
				DMOGIMOCMPF = FAGMGGJEEDO.DMOGIMOCMPF;
			}
			if (FAGMGGJEEDO.BPELNDJEKII != 0)
			{
				BPELNDJEKII = FAGMGGJEEDO.BPELNDJEKII;
			}
			if (FAGMGGJEEDO.BBIAGDNBLAC != 0)
			{
				BBIAGDNBLAC = FAGMGGJEEDO.BBIAGDNBLAC;
			}
			if (FAGMGGJEEDO.BAGKFHBKMDF != 0)
			{
				BAGKFHBKMDF = FAGMGGJEEDO.BAGKFHBKMDF;
			}
			if (FAGMGGJEEDO.OHKHNHBAOLC != 0)
			{
				OHKHNHBAOLC = FAGMGGJEEDO.OHKHNHBAOLC;
			}
			if (FAGMGGJEEDO.ACGEJHGAKEP != 0)
			{
				ACGEJHGAKEP = FAGMGGJEEDO.ACGEJHGAKEP;
			}
			if (FAGMGGJEEDO.ELEMNBDBLCE != 0)
			{
				ELEMNBDBLCE = FAGMGGJEEDO.ELEMNBDBLCE;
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
			case 18u:
				OJBADDCFKGM = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				DMNCLOJLOCJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LEMOJIJKDEC = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				FENMIMEEGEJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				DMOGIMOCMPF = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				BPELNDJEKII = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				BBIAGDNBLAC = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				BAGKFHBKMDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				OHKHNHBAOLC = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				ACGEJHGAKEP = NJLELAOLJLP.ReadInt32();
				break;
			case 96u:
				ELEMNBDBLCE = NJLELAOLJLP.ReadUInt32();
				break;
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
		if (OJBADDCFKGM.Length != 0)
		{
			num ^= OJBADDCFKGM.GetHashCode();
		}
		if (DMNCLOJLOCJ != 0)
		{
			num ^= DMNCLOJLOCJ.GetHashCode();
		}
		if (LEMOJIJKDEC != 0)
		{
			num ^= LEMOJIJKDEC.GetHashCode();
		}
		if (FENMIMEEGEJ != 0)
		{
			num ^= FENMIMEEGEJ.GetHashCode();
		}
		if (DMOGIMOCMPF != 0)
		{
			num ^= DMOGIMOCMPF.GetHashCode();
		}
		if (BPELNDJEKII != 0)
		{
			num ^= BPELNDJEKII.GetHashCode();
		}
		if (BBIAGDNBLAC != 0)
		{
			num ^= BBIAGDNBLAC.GetHashCode();
		}
		if (BAGKFHBKMDF != 0)
		{
			num ^= BAGKFHBKMDF.GetHashCode();
		}
		if (OHKHNHBAOLC != 0)
		{
			num ^= OHKHNHBAOLC.GetHashCode();
		}
		if (ACGEJHGAKEP != 0)
		{
			num ^= ACGEJHGAKEP.GetHashCode();
		}
		if (ELEMNBDBLCE != 0)
		{
			num ^= ELEMNBDBLCE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MKLCJPHLKMM);
	}

	[DebuggerNonUserCode]
	public MKLCJPHLKMM()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OJBADDCFKGM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OJBADDCFKGM);
		}
		if (DMNCLOJLOCJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMNCLOJLOCJ);
		}
		if (LEMOJIJKDEC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LEMOJIJKDEC);
		}
		if (FENMIMEEGEJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FENMIMEEGEJ);
		}
		if (DMOGIMOCMPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMOGIMOCMPF);
		}
		if (BPELNDJEKII != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BPELNDJEKII);
		}
		if (BBIAGDNBLAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BBIAGDNBLAC);
		}
		if (BAGKFHBKMDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAGKFHBKMDF);
		}
		if (OHKHNHBAOLC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OHKHNHBAOLC);
		}
		if (ACGEJHGAKEP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ACGEJHGAKEP);
		}
		if (ELEMNBDBLCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ELEMNBDBLCE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(MKLCJPHLKMM FAGMGGJEEDO)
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
		if (OJBADDCFKGM != FAGMGGJEEDO.OJBADDCFKGM)
		{
			return false;
		}
		if (DMNCLOJLOCJ != FAGMGGJEEDO.DMNCLOJLOCJ)
		{
			return false;
		}
		if (LEMOJIJKDEC != FAGMGGJEEDO.LEMOJIJKDEC)
		{
			return false;
		}
		if (FENMIMEEGEJ != FAGMGGJEEDO.FENMIMEEGEJ)
		{
			return false;
		}
		if (DMOGIMOCMPF != FAGMGGJEEDO.DMOGIMOCMPF)
		{
			return false;
		}
		if (BPELNDJEKII != FAGMGGJEEDO.BPELNDJEKII)
		{
			return false;
		}
		if (BBIAGDNBLAC != FAGMGGJEEDO.BBIAGDNBLAC)
		{
			return false;
		}
		if (BAGKFHBKMDF != FAGMGGJEEDO.BAGKFHBKMDF)
		{
			return false;
		}
		if (OHKHNHBAOLC != FAGMGGJEEDO.OHKHNHBAOLC)
		{
			return false;
		}
		if (ACGEJHGAKEP != FAGMGGJEEDO.ACGEJHGAKEP)
		{
			return false;
		}
		if (ELEMNBDBLCE != FAGMGGJEEDO.ELEMNBDBLCE)
		{
			return false;
		}
		return true;
	}
}
