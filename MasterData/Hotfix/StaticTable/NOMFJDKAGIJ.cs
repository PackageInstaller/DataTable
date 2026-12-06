using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NOMFJDKAGIJ : FNJFJGIKAEC, IMessage<NOMFJDKAGIJ>, IMessage, IEquatable<NOMFJDKAGIJ>, IDeepCloneable<NOMFJDKAGIJ>
{
	private static readonly MessageParser<NOMFJDKAGIJ> MMNJJHHIGGP = new MessageParser<NOMFJDKAGIJ>(() => new NOMFJDKAGIJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JENBOFJIONL = 2;

	private uint IKEBFHGMFPH;

	public const int CPOJDDHLENM = 3;

	private string AHFPFDBIOIG = "";

	public const int FCGAMPBBNOL = 4;

	private uint DLJDEEMDEBK;

	public const int EJGGIJOKLFG = 5;

	private uint BCAEHEEIPIO;

	public const int EGJJMCBMOHC = 6;

	private string MPPEPDDPBHA = "";

	public const int OHMBDNMNMBD = 7;

	private uint FEKEKIMEKPG;

	[DebuggerNonUserCode]
	public static MessageParser<NOMFJDKAGIJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleSummonCoverReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CGFGGEJIMMH
	{
		get
		{
			return IKEBFHGMFPH;
		}
		set
		{
			IKEBFHGMFPH = value;
		}
	}

	[DebuggerNonUserCode]
	public string MKOAPFHOOAG
	{
		get
		{
			return AHFPFDBIOIG;
		}
		set
		{
			AHFPFDBIOIG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint ECPHDCOPOIK
	{
		get
		{
			return DLJDEEMDEBK;
		}
		set
		{
			DLJDEEMDEBK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IMCAJMEIIMM
	{
		get
		{
			return BCAEHEEIPIO;
		}
		set
		{
			BCAEHEEIPIO = value;
		}
	}

	[DebuggerNonUserCode]
	public string GPCDPIAALKL
	{
		get
		{
			return MPPEPDDPBHA;
		}
		set
		{
			MPPEPDDPBHA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint PPDNHDBFLLD
	{
		get
		{
			return FEKEKIMEKPG;
		}
		set
		{
			FEKEKIMEKPG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FOFODAOCBDP => CGFGGEJIMMH;

	public string FAFGFMEBAIL => MKOAPFHOOAG;

	public uint BECODJKELBC => ECPHDCOPOIK;

	public uint GMPFJJINCHN => IMCAJMEIIMM;

	public string OBNDGAPCLAB => GPCDPIAALKL;

	public uint OFAAOMNNDFP => PPDNHDBFLLD;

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
		if (CGFGGEJIMMH != 0)
		{
			num ^= CGFGGEJIMMH.GetHashCode();
		}
		if (MKOAPFHOOAG.Length != 0)
		{
			num ^= MKOAPFHOOAG.GetHashCode();
		}
		if (ECPHDCOPOIK != 0)
		{
			num ^= ECPHDCOPOIK.GetHashCode();
		}
		if (IMCAJMEIIMM != 0)
		{
			num ^= IMCAJMEIIMM.GetHashCode();
		}
		if (GPCDPIAALKL.Length != 0)
		{
			num ^= GPCDPIAALKL.GetHashCode();
		}
		if (PPDNHDBFLLD != 0)
		{
			num ^= PPDNHDBFLLD.GetHashCode();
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
				CGFGGEJIMMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				MKOAPFHOOAG = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				ECPHDCOPOIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				IMCAJMEIIMM = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				GPCDPIAALKL = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				PPDNHDBFLLD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NOMFJDKAGIJ);
	}

	[DebuggerNonUserCode]
	public NOMFJDKAGIJ()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NOMFJDKAGIJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.CGFGGEJIMMH != 0)
			{
				CGFGGEJIMMH = FAGMGGJEEDO.CGFGGEJIMMH;
			}
			if (FAGMGGJEEDO.MKOAPFHOOAG.Length != 0)
			{
				MKOAPFHOOAG = FAGMGGJEEDO.MKOAPFHOOAG;
			}
			if (FAGMGGJEEDO.ECPHDCOPOIK != 0)
			{
				ECPHDCOPOIK = FAGMGGJEEDO.ECPHDCOPOIK;
			}
			if (FAGMGGJEEDO.IMCAJMEIIMM != 0)
			{
				IMCAJMEIIMM = FAGMGGJEEDO.IMCAJMEIIMM;
			}
			if (FAGMGGJEEDO.GPCDPIAALKL.Length != 0)
			{
				GPCDPIAALKL = FAGMGGJEEDO.GPCDPIAALKL;
			}
			if (FAGMGGJEEDO.PPDNHDBFLLD != 0)
			{
				PPDNHDBFLLD = FAGMGGJEEDO.PPDNHDBFLLD;
			}
		}
	}

	[DebuggerNonUserCode]
	public NOMFJDKAGIJ(NOMFJDKAGIJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IKEBFHGMFPH = FAGMGGJEEDO.IKEBFHGMFPH;
		AHFPFDBIOIG = FAGMGGJEEDO.AHFPFDBIOIG;
		DLJDEEMDEBK = FAGMGGJEEDO.DLJDEEMDEBK;
		BCAEHEEIPIO = FAGMGGJEEDO.BCAEHEEIPIO;
		MPPEPDDPBHA = FAGMGGJEEDO.MPPEPDDPBHA;
		FEKEKIMEKPG = FAGMGGJEEDO.FEKEKIMEKPG;
	}

	[DebuggerNonUserCode]
	public bool Equals(NOMFJDKAGIJ FAGMGGJEEDO)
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
		if (CGFGGEJIMMH != FAGMGGJEEDO.CGFGGEJIMMH)
		{
			return false;
		}
		if (MKOAPFHOOAG != FAGMGGJEEDO.MKOAPFHOOAG)
		{
			return false;
		}
		if (ECPHDCOPOIK != FAGMGGJEEDO.ECPHDCOPOIK)
		{
			return false;
		}
		if (IMCAJMEIIMM != FAGMGGJEEDO.IMCAJMEIIMM)
		{
			return false;
		}
		if (GPCDPIAALKL != FAGMGGJEEDO.GPCDPIAALKL)
		{
			return false;
		}
		if (PPDNHDBFLLD != FAGMGGJEEDO.PPDNHDBFLLD)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CGFGGEJIMMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CGFGGEJIMMH);
		}
		if (MKOAPFHOOAG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MKOAPFHOOAG);
		}
		if (ECPHDCOPOIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(ECPHDCOPOIK);
		}
		if (IMCAJMEIIMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IMCAJMEIIMM);
		}
		if (GPCDPIAALKL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(GPCDPIAALKL);
		}
		if (PPDNHDBFLLD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(PPDNHDBFLLD);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (CGFGGEJIMMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CGFGGEJIMMH);
		}
		if (MKOAPFHOOAG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MKOAPFHOOAG);
		}
		if (ECPHDCOPOIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ECPHDCOPOIK);
		}
		if (IMCAJMEIIMM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IMCAJMEIIMM);
		}
		if (GPCDPIAALKL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCDPIAALKL);
		}
		if (PPDNHDBFLLD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPDNHDBFLLD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NOMFJDKAGIJ Clone()
	{
		return new NOMFJDKAGIJ(this);
	}
}
