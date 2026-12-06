using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FFFGOAJNOJM : FNJFJGIKAEC, IMessage<FFFGOAJNOJM>, IMessage, IEquatable<FFFGOAJNOJM>, IDeepCloneable<FFFGOAJNOJM>
{
	private static readonly MessageParser<FFFGOAJNOJM> MMNJJHHIGGP = new MessageParser<FFFGOAJNOJM>(() => new FFFGOAJNOJM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CGNNEPFCHOO = 2;

	private uint KCLFNBNBGPJ;

	public const int MMBEKDPOBDJ = 3;

	private uint DMNLGKCFFGL;

	public const int MCBBBLCHKNF = 4;

	private double KGFNBFFLFOK;

	public const int MLNMLOEPLKM = 5;

	private uint GPPIDOLGCEB;

	public const int LHPHAHNKLFL = 6;

	private uint GEOOMFEAKMK;

	public const int AFDLJKJACPF = 7;

	private uint ENKHHFMNEDH;

	public const int ELLFMJMJNNA = 8;

	private double PPGLGGNCDBB;

	public const int JPEPMGJPCLP = 9;

	private uint MMONDGHKGPI;

	public const int CEBJMFFOEFA = 10;

	private uint LCGKIFKFMDD;

	public const int ELEDOPCPCEI = 11;

	private string INLNADIAJNH = "";

	[DebuggerNonUserCode]
	public static MessageParser<FFFGOAJNOJM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMNgameDoodlejumpItemReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NKFCJKEFDIC
	{
		get
		{
			return KCLFNBNBGPJ;
		}
		set
		{
			KCLFNBNBGPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LDDHHGFEBBI
	{
		get
		{
			return DMNLGKCFFGL;
		}
		set
		{
			DMNLGKCFFGL = value;
		}
	}

	[DebuggerNonUserCode]
	public double KJPJCJOONGD
	{
		get
		{
			return KGFNBFFLFOK;
		}
		set
		{
			KGFNBFFLFOK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GBEAFFMHJHE
	{
		get
		{
			return GPPIDOLGCEB;
		}
		set
		{
			GPPIDOLGCEB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HKGDGJAFDBO
	{
		get
		{
			return GEOOMFEAKMK;
		}
		set
		{
			GEOOMFEAKMK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JECALPKCGAH
	{
		get
		{
			return ENKHHFMNEDH;
		}
		set
		{
			ENKHHFMNEDH = value;
		}
	}

	[DebuggerNonUserCode]
	public double IGDKHLDAJMJ
	{
		get
		{
			return PPGLGGNCDBB;
		}
		set
		{
			PPGLGGNCDBB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FALOGGGHMHL
	{
		get
		{
			return MMONDGHKGPI;
		}
		set
		{
			MMONDGHKGPI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint APBBNBFFCHF
	{
		get
		{
			return LCGKIFKFMDD;
		}
		set
		{
			LCGKIFKFMDD = value;
		}
	}

	[DebuggerNonUserCode]
	public string LIDBADMIFNA
	{
		get
		{
			return INLNADIAJNH;
		}
		set
		{
			INLNADIAJNH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint EMLDFNOFMEA => NKFCJKEFDIC;

	public uint GFJBMGCOCDC => LDDHHGFEBBI;

	public double HDPNGKNIIDA => KJPJCJOONGD;

	public uint KMFHKNCCJBG => GBEAFFMHJHE;

	public uint ELHBFECENEG => HKGDGJAFDBO;

	public uint OCHPJOOGPJG => JECALPKCGAH;

	public double HPDEPDKDGBC => IGDKHLDAJMJ;

	public uint CGAMGKIKNBH => FALOGGGHMHL;

	public uint PKCKGMOPIHM => APBBNBFFCHF;

	public string MKDPAOGBGHC => LIDBADMIFNA;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NKFCJKEFDIC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NKFCJKEFDIC);
		}
		if (LDDHHGFEBBI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LDDHHGFEBBI);
		}
		if (KJPJCJOONGD != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(33);
			PIDKCNDGKEF.WriteDouble(KJPJCJOONGD);
		}
		if (GBEAFFMHJHE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GBEAFFMHJHE);
		}
		if (HKGDGJAFDBO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HKGDGJAFDBO);
		}
		if (JECALPKCGAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JECALPKCGAH);
		}
		if (IGDKHLDAJMJ != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(65);
			PIDKCNDGKEF.WriteDouble(IGDKHLDAJMJ);
		}
		if (FALOGGGHMHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(FALOGGGHMHL);
		}
		if (APBBNBFFCHF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(APBBNBFFCHF);
		}
		if (LIDBADMIFNA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(LIDBADMIFNA);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FFFGOAJNOJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NKFCJKEFDIC != 0)
			{
				NKFCJKEFDIC = FAGMGGJEEDO.NKFCJKEFDIC;
			}
			if (FAGMGGJEEDO.LDDHHGFEBBI != 0)
			{
				LDDHHGFEBBI = FAGMGGJEEDO.LDDHHGFEBBI;
			}
			if (FAGMGGJEEDO.KJPJCJOONGD != 0.0)
			{
				KJPJCJOONGD = FAGMGGJEEDO.KJPJCJOONGD;
			}
			if (FAGMGGJEEDO.GBEAFFMHJHE != 0)
			{
				GBEAFFMHJHE = FAGMGGJEEDO.GBEAFFMHJHE;
			}
			if (FAGMGGJEEDO.HKGDGJAFDBO != 0)
			{
				HKGDGJAFDBO = FAGMGGJEEDO.HKGDGJAFDBO;
			}
			if (FAGMGGJEEDO.JECALPKCGAH != 0)
			{
				JECALPKCGAH = FAGMGGJEEDO.JECALPKCGAH;
			}
			if (FAGMGGJEEDO.IGDKHLDAJMJ != 0.0)
			{
				IGDKHLDAJMJ = FAGMGGJEEDO.IGDKHLDAJMJ;
			}
			if (FAGMGGJEEDO.FALOGGGHMHL != 0)
			{
				FALOGGGHMHL = FAGMGGJEEDO.FALOGGGHMHL;
			}
			if (FAGMGGJEEDO.APBBNBFFCHF != 0)
			{
				APBBNBFFCHF = FAGMGGJEEDO.APBBNBFFCHF;
			}
			if (FAGMGGJEEDO.LIDBADMIFNA.Length != 0)
			{
				LIDBADMIFNA = FAGMGGJEEDO.LIDBADMIFNA;
			}
		}
	}

	[DebuggerNonUserCode]
	public FFFGOAJNOJM()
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
		if (NKFCJKEFDIC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NKFCJKEFDIC);
		}
		if (LDDHHGFEBBI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDDHHGFEBBI);
		}
		if (KJPJCJOONGD != 0.0)
		{
			num += 9;
		}
		if (GBEAFFMHJHE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GBEAFFMHJHE);
		}
		if (HKGDGJAFDBO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HKGDGJAFDBO);
		}
		if (JECALPKCGAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JECALPKCGAH);
		}
		if (IGDKHLDAJMJ != 0.0)
		{
			num += 9;
		}
		if (FALOGGGHMHL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FALOGGGHMHL);
		}
		if (APBBNBFFCHF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(APBBNBFFCHF);
		}
		if (LIDBADMIFNA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LIDBADMIFNA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FFFGOAJNOJM);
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
	public FFFGOAJNOJM(FFFGOAJNOJM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KCLFNBNBGPJ = FAGMGGJEEDO.KCLFNBNBGPJ;
		DMNLGKCFFGL = FAGMGGJEEDO.DMNLGKCFFGL;
		KGFNBFFLFOK = FAGMGGJEEDO.KGFNBFFLFOK;
		GPPIDOLGCEB = FAGMGGJEEDO.GPPIDOLGCEB;
		GEOOMFEAKMK = FAGMGGJEEDO.GEOOMFEAKMK;
		ENKHHFMNEDH = FAGMGGJEEDO.ENKHHFMNEDH;
		PPGLGGNCDBB = FAGMGGJEEDO.PPGLGGNCDBB;
		MMONDGHKGPI = FAGMGGJEEDO.MMONDGHKGPI;
		LCGKIFKFMDD = FAGMGGJEEDO.LCGKIFKFMDD;
		INLNADIAJNH = FAGMGGJEEDO.INLNADIAJNH;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NKFCJKEFDIC != 0)
		{
			num ^= NKFCJKEFDIC.GetHashCode();
		}
		if (LDDHHGFEBBI != 0)
		{
			num ^= LDDHHGFEBBI.GetHashCode();
		}
		if (KJPJCJOONGD != 0.0)
		{
			num ^= KJPJCJOONGD.GetHashCode();
		}
		if (GBEAFFMHJHE != 0)
		{
			num ^= GBEAFFMHJHE.GetHashCode();
		}
		if (HKGDGJAFDBO != 0)
		{
			num ^= HKGDGJAFDBO.GetHashCode();
		}
		if (JECALPKCGAH != 0)
		{
			num ^= JECALPKCGAH.GetHashCode();
		}
		if (IGDKHLDAJMJ != 0.0)
		{
			num ^= IGDKHLDAJMJ.GetHashCode();
		}
		if (FALOGGGHMHL != 0)
		{
			num ^= FALOGGGHMHL.GetHashCode();
		}
		if (APBBNBFFCHF != 0)
		{
			num ^= APBBNBFFCHF.GetHashCode();
		}
		if (LIDBADMIFNA.Length != 0)
		{
			num ^= LIDBADMIFNA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FFFGOAJNOJM Clone()
	{
		return new FFFGOAJNOJM(this);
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
				NKFCJKEFDIC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LDDHHGFEBBI = NJLELAOLJLP.ReadUInt32();
				break;
			case 33u:
				KJPJCJOONGD = NJLELAOLJLP.ReadDouble();
				break;
			case 40u:
				GBEAFFMHJHE = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HKGDGJAFDBO = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JECALPKCGAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 65u:
				IGDKHLDAJMJ = NJLELAOLJLP.ReadDouble();
				break;
			case 72u:
				FALOGGGHMHL = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				APBBNBFFCHF = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				LIDBADMIFNA = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(FFFGOAJNOJM FAGMGGJEEDO)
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
		if (NKFCJKEFDIC != FAGMGGJEEDO.NKFCJKEFDIC)
		{
			return false;
		}
		if (LDDHHGFEBBI != FAGMGGJEEDO.LDDHHGFEBBI)
		{
			return false;
		}
		if (KJPJCJOONGD != FAGMGGJEEDO.KJPJCJOONGD)
		{
			return false;
		}
		if (GBEAFFMHJHE != FAGMGGJEEDO.GBEAFFMHJHE)
		{
			return false;
		}
		if (HKGDGJAFDBO != FAGMGGJEEDO.HKGDGJAFDBO)
		{
			return false;
		}
		if (JECALPKCGAH != FAGMGGJEEDO.JECALPKCGAH)
		{
			return false;
		}
		if (IGDKHLDAJMJ != FAGMGGJEEDO.IGDKHLDAJMJ)
		{
			return false;
		}
		if (FALOGGGHMHL != FAGMGGJEEDO.FALOGGGHMHL)
		{
			return false;
		}
		if (APBBNBFFCHF != FAGMGGJEEDO.APBBNBFFCHF)
		{
			return false;
		}
		if (LIDBADMIFNA != FAGMGGJEEDO.LIDBADMIFNA)
		{
			return false;
		}
		return true;
	}
}
