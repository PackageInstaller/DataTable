using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FLBDFPNCIFI : FNJFJGIKAEC, IMessage<FLBDFPNCIFI>, IMessage, IEquatable<FLBDFPNCIFI>, IDeepCloneable<FLBDFPNCIFI>
{
	private static readonly MessageParser<FLBDFPNCIFI> MMNJJHHIGGP = new MessageParser<FLBDFPNCIFI>(() => new FLBDFPNCIFI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KFFMBDJNKKP = 2;

	private uint EACCAJKCJAG;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int LKMFBFFEDAK = 4;

	private uint JIBLHLBHOCC;

	public const int KHJLDEGMBPK = 5;

	private uint NONADLJIBJH;

	public const int OGLAIJFCCMC = 6;

	private uint DKPKAHOMFFC;

	public const int LABAOGOIFGG = 7;

	private uint KJFHEAHKAEK;

	public const int GKGDNFDEENO = 8;

	private uint IAMGMGCNADN;

	public const int PFKCANIBGNM = 9;

	private uint FOFOMGHPCLP;

	public const int OBIJNEEFBCA = 10;

	private long JOOMKMPGJND;

	public const int NJDEIOOJMFH = 11;

	private string PNPIOCLPHAB = "";

	[DebuggerNonUserCode]
	public static MessageParser<FLBDFPNCIFI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEndgameMainReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IEHIOEDNFAH
	{
		get
		{
			return NONADLJIBJH;
		}
		set
		{
			NONADLJIBJH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BJJDGJBHGNC
	{
		get
		{
			return DKPKAHOMFFC;
		}
		set
		{
			DKPKAHOMFFC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PFDDFEOEFNE
	{
		get
		{
			return KJFHEAHKAEK;
		}
		set
		{
			KJFHEAHKAEK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OCEIGDEEDEI
	{
		get
		{
			return IAMGMGCNADN;
		}
		set
		{
			IAMGMGCNADN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OPDLOFANENP
	{
		get
		{
			return FOFOMGHPCLP;
		}
		set
		{
			FOFOMGHPCLP = value;
		}
	}

	[DebuggerNonUserCode]
	public long EAFGFACGJOP
	{
		get
		{
			return JOOMKMPGJND;
		}
		set
		{
			JOOMKMPGJND = value;
		}
	}

	[DebuggerNonUserCode]
	public string BHCLGMLKKGF
	{
		get
		{
			return PNPIOCLPHAB;
		}
		set
		{
			PNPIOCLPHAB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DJGPNFNMKKD => NEHAAJCANMG;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public uint JBCIIOFOBAC => BJJDGJBHGNC;

	public uint DCANLPFNPMH => PFDDFEOEFNE;

	public uint IJHFJNJANJL => OCEIGDEEDEI;

	public uint HMDIKCIHKDD => OPDLOFANENP;

	public long AONOBFFFPFK => EAFGFACGJOP;

	public string OFCGONAHHGK => BHCLGMLKKGF;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FLBDFPNCIFI);
	}

	[DebuggerNonUserCode]
	public FLBDFPNCIFI Clone()
	{
		return new FLBDFPNCIFI(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FLBDFPNCIFI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NEHAAJCANMG != 0)
			{
				NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
			{
				IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
			}
			if (FAGMGGJEEDO.BJJDGJBHGNC != 0)
			{
				BJJDGJBHGNC = FAGMGGJEEDO.BJJDGJBHGNC;
			}
			if (FAGMGGJEEDO.PFDDFEOEFNE != 0)
			{
				PFDDFEOEFNE = FAGMGGJEEDO.PFDDFEOEFNE;
			}
			if (FAGMGGJEEDO.OCEIGDEEDEI != 0)
			{
				OCEIGDEEDEI = FAGMGGJEEDO.OCEIGDEEDEI;
			}
			if (FAGMGGJEEDO.OPDLOFANENP != 0)
			{
				OPDLOFANENP = FAGMGGJEEDO.OPDLOFANENP;
			}
			if (FAGMGGJEEDO.EAFGFACGJOP != 0L)
			{
				EAFGFACGJOP = FAGMGGJEEDO.EAFGFACGJOP;
			}
			if (FAGMGGJEEDO.BHCLGMLKKGF.Length != 0)
			{
				BHCLGMLKKGF = FAGMGGJEEDO.BHCLGMLKKGF;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		if (BJJDGJBHGNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BJJDGJBHGNC);
		}
		if (PFDDFEOEFNE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(PFDDFEOEFNE);
		}
		if (OCEIGDEEDEI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(OCEIGDEEDEI);
		}
		if (OPDLOFANENP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(OPDLOFANENP);
		}
		if (EAFGFACGJOP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt64(EAFGFACGJOP);
		}
		if (BHCLGMLKKGF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(BHCLGMLKKGF);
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
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		if (BJJDGJBHGNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJJDGJBHGNC);
		}
		if (PFDDFEOEFNE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFDDFEOEFNE);
		}
		if (OCEIGDEEDEI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCEIGDEEDEI);
		}
		if (OPDLOFANENP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OPDLOFANENP);
		}
		if (EAFGFACGJOP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EAFGFACGJOP);
		}
		if (BHCLGMLKKGF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BHCLGMLKKGF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(FLBDFPNCIFI FAGMGGJEEDO)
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
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (BJJDGJBHGNC != FAGMGGJEEDO.BJJDGJBHGNC)
		{
			return false;
		}
		if (PFDDFEOEFNE != FAGMGGJEEDO.PFDDFEOEFNE)
		{
			return false;
		}
		if (OCEIGDEEDEI != FAGMGGJEEDO.OCEIGDEEDEI)
		{
			return false;
		}
		if (OPDLOFANENP != FAGMGGJEEDO.OPDLOFANENP)
		{
			return false;
		}
		if (EAFGFACGJOP != FAGMGGJEEDO.EAFGFACGJOP)
		{
			return false;
		}
		if (BHCLGMLKKGF != FAGMGGJEEDO.BHCLGMLKKGF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		if (BJJDGJBHGNC != 0)
		{
			num ^= BJJDGJBHGNC.GetHashCode();
		}
		if (PFDDFEOEFNE != 0)
		{
			num ^= PFDDFEOEFNE.GetHashCode();
		}
		if (OCEIGDEEDEI != 0)
		{
			num ^= OCEIGDEEDEI.GetHashCode();
		}
		if (OPDLOFANENP != 0)
		{
			num ^= OPDLOFANENP.GetHashCode();
		}
		if (EAFGFACGJOP != 0L)
		{
			num ^= EAFGFACGJOP.GetHashCode();
		}
		if (BHCLGMLKKGF.Length != 0)
		{
			num ^= BHCLGMLKKGF.GetHashCode();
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
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				BJJDGJBHGNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				PFDDFEOEFNE = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				OCEIGDEEDEI = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				OPDLOFANENP = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				EAFGFACGJOP = NJLELAOLJLP.ReadInt64();
				break;
			case 90u:
				BHCLGMLKKGF = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FLBDFPNCIFI()
	{
	}

	[DebuggerNonUserCode]
	public FLBDFPNCIFI(FLBDFPNCIFI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		DKPKAHOMFFC = FAGMGGJEEDO.DKPKAHOMFFC;
		KJFHEAHKAEK = FAGMGGJEEDO.KJFHEAHKAEK;
		IAMGMGCNADN = FAGMGGJEEDO.IAMGMGCNADN;
		FOFOMGHPCLP = FAGMGGJEEDO.FOFOMGHPCLP;
		JOOMKMPGJND = FAGMGGJEEDO.JOOMKMPGJND;
		PNPIOCLPHAB = FAGMGGJEEDO.PNPIOCLPHAB;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
