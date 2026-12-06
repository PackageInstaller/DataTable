using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FBHPLDDAAHO : FNJFJGIKAEC, IMessage<FBHPLDDAAHO>, IMessage, IEquatable<FBHPLDDAAHO>, IDeepCloneable<FBHPLDDAAHO>
{
	private static readonly MessageParser<FBHPLDDAAHO> MMNJJHHIGGP = new MessageParser<FBHPLDDAAHO>(() => new FBHPLDDAAHO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LGGHMEGCALN = 2;

	private uint MJLALMLBKDN;

	public const int DPFHIFBOMON = 3;

	private uint MPDGFGNCCCF;

	public const int KHJEMHJPNEA = 4;

	private uint LHGAEIEAAFD;

	public const int KKODDJDJMGO = 5;

	private string NMMHBKKIICF = "";

	public const int AHIIGKAKOEP = 6;

	private uint ICJFMKKBMCI;

	public const int AEAIPAMEKGL = 7;

	private uint OGMCDNOGFJK;

	public const int KCGNHHNOHCP = 8;

	private static readonly FieldCodec<uint> NAGCLHKOGCE = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> DBFPFCEBMKK = new RepeatedField<uint>();

	public const int KMLHAGOKOGJ = 9;

	private uint EOBMLODOBFJ;

	public const int NKKACELNBIK = 10;

	private uint AFHJDJPIIHK;

	public const int PPFFKHEMNHK = 11;

	private uint LLCBPIHHKBD;

	public const int OIGCBHDHFCM = 12;

	private double LHMNNCFBHLE;

	public const int BGKOLIOFAJK = 13;

	private double LFNJFGIMFHM;

	public const int JKLCCDDEJIK = 14;

	private uint CEEDHLMIGMM;

	public const int CGEOPCBPLME = 15;

	private uint HDLJCLHOAMF;

	public const int KLKONCLNFGA = 16;

	private uint OGHFKLKDMOM;

	[DebuggerNonUserCode]
	public static MessageParser<FBHPLDDAAHO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HideMapReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NDOJOCLFNJM
	{
		get
		{
			return MPDGFGNCCCF;
		}
		set
		{
			MPDGFGNCCCF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JHPBPHNNDNB
	{
		get
		{
			return LHGAEIEAAFD;
		}
		set
		{
			LHGAEIEAAFD = value;
		}
	}

	[DebuggerNonUserCode]
	public string CIMJNDGGMHA
	{
		get
		{
			return NMMHBKKIICF;
		}
		set
		{
			NMMHBKKIICF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint JFDCJHCLCCB
	{
		get
		{
			return ICJFMKKBMCI;
		}
		set
		{
			ICJFMKKBMCI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OPIENLGBLEN
	{
		get
		{
			return OGMCDNOGFJK;
		}
		set
		{
			OGMCDNOGFJK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> EECBBJOOFAC => DBFPFCEBMKK;

	[DebuggerNonUserCode]
	public uint MCPCBANBDOG
	{
		get
		{
			return EOBMLODOBFJ;
		}
		set
		{
			EOBMLODOBFJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FBNABGDDMKN
	{
		get
		{
			return AFHJDJPIIHK;
		}
		set
		{
			AFHJDJPIIHK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DBDIEAPNOIE
	{
		get
		{
			return LLCBPIHHKBD;
		}
		set
		{
			LLCBPIHHKBD = value;
		}
	}

	[DebuggerNonUserCode]
	public double DNFFCLJICPI
	{
		get
		{
			return LHMNNCFBHLE;
		}
		set
		{
			LHMNNCFBHLE = value;
		}
	}

	[DebuggerNonUserCode]
	public double MBBACMGANGM
	{
		get
		{
			return LFNJFGIMFHM;
		}
		set
		{
			LFNJFGIMFHM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MJLOJFKOEED
	{
		get
		{
			return CEEDHLMIGMM;
		}
		set
		{
			CEEDHLMIGMM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IPPJBPEBEMD
	{
		get
		{
			return HDLJCLHOAMF;
		}
		set
		{
			HDLJCLHOAMF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ONLIAFCEBGN
	{
		get
		{
			return OGHFKLKDMOM;
		}
		set
		{
			OGHFKLKDMOM = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DPDJMCJOHHP => OBABGIKACIM;

	public uint ALHBKKJKIEO => NDOJOCLFNJM;

	public uint NMBFAHLNFFF => JHPBPHNNDNB;

	public string PJEBOOMDMLN => CIMJNDGGMHA;

	public uint LKKDKMMMOKM => JFDCJHCLCCB;

	public uint PJMGIDJGFCL => OPIENLGBLEN;

	public RepeatedField<uint> KLBPMFNKIEI => EECBBJOOFAC;

	public uint MPFKIJFGFHJ => MCPCBANBDOG;

	public uint GOCOCICHBDO => FBNABGDDMKN;

	public uint MAHJLANKDOE => DBDIEAPNOIE;

	public double MAFPOFELALC => DNFFCLJICPI;

	public double LLKOLAIIBDB => MBBACMGANGM;

	public uint NKBLLIDEIHL => MJLOJFKOEED;

	public uint GMCHBPOPBLL => IPPJBPEBEMD;

	public uint CIDPHPNEPHN => ONLIAFCEBGN;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public FBHPLDDAAHO Clone()
	{
		return new FBHPLDDAAHO(this);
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
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NDOJOCLFNJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JHPBPHNNDNB = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				CIMJNDGGMHA = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				JFDCJHCLCCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				OPIENLGBLEN = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
			case 66u:
				DBFPFCEBMKK.AddEntriesFrom(NJLELAOLJLP, NAGCLHKOGCE);
				break;
			case 72u:
				MCPCBANBDOG = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				FBNABGDDMKN = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				DBDIEAPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 97u:
				DNFFCLJICPI = NJLELAOLJLP.ReadDouble();
				break;
			case 105u:
				MBBACMGANGM = NJLELAOLJLP.ReadDouble();
				break;
			case 112u:
				MJLOJFKOEED = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				IPPJBPEBEMD = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				ONLIAFCEBGN = NJLELAOLJLP.ReadUInt32();
				break;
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
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		if (NDOJOCLFNJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NDOJOCLFNJM);
		}
		if (JHPBPHNNDNB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JHPBPHNNDNB);
		}
		if (CIMJNDGGMHA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(CIMJNDGGMHA);
		}
		if (JFDCJHCLCCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JFDCJHCLCCB);
		}
		if (OPIENLGBLEN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OPIENLGBLEN);
		}
		DBFPFCEBMKK.WriteTo(PIDKCNDGKEF, NAGCLHKOGCE);
		if (MCPCBANBDOG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(MCPCBANBDOG);
		}
		if (FBNABGDDMKN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(FBNABGDDMKN);
		}
		if (DBDIEAPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(DBDIEAPNOIE);
		}
		if (DNFFCLJICPI != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(97);
			PIDKCNDGKEF.WriteDouble(DNFFCLJICPI);
		}
		if (MBBACMGANGM != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(105);
			PIDKCNDGKEF.WriteDouble(MBBACMGANGM);
		}
		if (MJLOJFKOEED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(MJLOJFKOEED);
		}
		if (IPPJBPEBEMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(IPPJBPEBEMD);
		}
		if (ONLIAFCEBGN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(ONLIAFCEBGN);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FBHPLDDAAHO);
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
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		if (NDOJOCLFNJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NDOJOCLFNJM);
		}
		if (JHPBPHNNDNB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JHPBPHNNDNB);
		}
		if (CIMJNDGGMHA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CIMJNDGGMHA);
		}
		if (JFDCJHCLCCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JFDCJHCLCCB);
		}
		if (OPIENLGBLEN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OPIENLGBLEN);
		}
		num += DBFPFCEBMKK.CalculateSize(NAGCLHKOGCE);
		if (MCPCBANBDOG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCPCBANBDOG);
		}
		if (FBNABGDDMKN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FBNABGDDMKN);
		}
		if (DBDIEAPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DBDIEAPNOIE);
		}
		if (DNFFCLJICPI != 0.0)
		{
			num += 9;
		}
		if (MBBACMGANGM != 0.0)
		{
			num += 9;
		}
		if (MJLOJFKOEED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJLOJFKOEED);
		}
		if (IPPJBPEBEMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IPPJBPEBEMD);
		}
		if (ONLIAFCEBGN != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(ONLIAFCEBGN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(FBHPLDDAAHO FAGMGGJEEDO)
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
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (NDOJOCLFNJM != FAGMGGJEEDO.NDOJOCLFNJM)
		{
			return false;
		}
		if (JHPBPHNNDNB != FAGMGGJEEDO.JHPBPHNNDNB)
		{
			return false;
		}
		if (CIMJNDGGMHA != FAGMGGJEEDO.CIMJNDGGMHA)
		{
			return false;
		}
		if (JFDCJHCLCCB != FAGMGGJEEDO.JFDCJHCLCCB)
		{
			return false;
		}
		if (OPIENLGBLEN != FAGMGGJEEDO.OPIENLGBLEN)
		{
			return false;
		}
		if (!DBFPFCEBMKK.Equals(FAGMGGJEEDO.DBFPFCEBMKK))
		{
			return false;
		}
		if (MCPCBANBDOG != FAGMGGJEEDO.MCPCBANBDOG)
		{
			return false;
		}
		if (FBNABGDDMKN != FAGMGGJEEDO.FBNABGDDMKN)
		{
			return false;
		}
		if (DBDIEAPNOIE != FAGMGGJEEDO.DBDIEAPNOIE)
		{
			return false;
		}
		if (DNFFCLJICPI != FAGMGGJEEDO.DNFFCLJICPI)
		{
			return false;
		}
		if (MBBACMGANGM != FAGMGGJEEDO.MBBACMGANGM)
		{
			return false;
		}
		if (MJLOJFKOEED != FAGMGGJEEDO.MJLOJFKOEED)
		{
			return false;
		}
		if (IPPJBPEBEMD != FAGMGGJEEDO.IPPJBPEBEMD)
		{
			return false;
		}
		if (ONLIAFCEBGN != FAGMGGJEEDO.ONLIAFCEBGN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public FBHPLDDAAHO()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		if (NDOJOCLFNJM != 0)
		{
			num ^= NDOJOCLFNJM.GetHashCode();
		}
		if (JHPBPHNNDNB != 0)
		{
			num ^= JHPBPHNNDNB.GetHashCode();
		}
		if (CIMJNDGGMHA.Length != 0)
		{
			num ^= CIMJNDGGMHA.GetHashCode();
		}
		if (JFDCJHCLCCB != 0)
		{
			num ^= JFDCJHCLCCB.GetHashCode();
		}
		if (OPIENLGBLEN != 0)
		{
			num ^= OPIENLGBLEN.GetHashCode();
		}
		num ^= DBFPFCEBMKK.GetHashCode();
		if (MCPCBANBDOG != 0)
		{
			num ^= MCPCBANBDOG.GetHashCode();
		}
		if (FBNABGDDMKN != 0)
		{
			num ^= FBNABGDDMKN.GetHashCode();
		}
		if (DBDIEAPNOIE != 0)
		{
			num ^= DBDIEAPNOIE.GetHashCode();
		}
		if (DNFFCLJICPI != 0.0)
		{
			num ^= DNFFCLJICPI.GetHashCode();
		}
		if (MBBACMGANGM != 0.0)
		{
			num ^= MBBACMGANGM.GetHashCode();
		}
		if (MJLOJFKOEED != 0)
		{
			num ^= MJLOJFKOEED.GetHashCode();
		}
		if (IPPJBPEBEMD != 0)
		{
			num ^= IPPJBPEBEMD.GetHashCode();
		}
		if (ONLIAFCEBGN != 0)
		{
			num ^= ONLIAFCEBGN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FBHPLDDAAHO(FBHPLDDAAHO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		MPDGFGNCCCF = FAGMGGJEEDO.MPDGFGNCCCF;
		LHGAEIEAAFD = FAGMGGJEEDO.LHGAEIEAAFD;
		NMMHBKKIICF = FAGMGGJEEDO.NMMHBKKIICF;
		ICJFMKKBMCI = FAGMGGJEEDO.ICJFMKKBMCI;
		OGMCDNOGFJK = FAGMGGJEEDO.OGMCDNOGFJK;
		DBFPFCEBMKK = FAGMGGJEEDO.DBFPFCEBMKK.Clone();
		EOBMLODOBFJ = FAGMGGJEEDO.EOBMLODOBFJ;
		AFHJDJPIIHK = FAGMGGJEEDO.AFHJDJPIIHK;
		LLCBPIHHKBD = FAGMGGJEEDO.LLCBPIHHKBD;
		LHMNNCFBHLE = FAGMGGJEEDO.LHMNNCFBHLE;
		LFNJFGIMFHM = FAGMGGJEEDO.LFNJFGIMFHM;
		CEEDHLMIGMM = FAGMGGJEEDO.CEEDHLMIGMM;
		HDLJCLHOAMF = FAGMGGJEEDO.HDLJCLHOAMF;
		OGHFKLKDMOM = FAGMGGJEEDO.OGHFKLKDMOM;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FBHPLDDAAHO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OBABGIKACIM != 0)
			{
				OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
			}
			if (FAGMGGJEEDO.NDOJOCLFNJM != 0)
			{
				NDOJOCLFNJM = FAGMGGJEEDO.NDOJOCLFNJM;
			}
			if (FAGMGGJEEDO.JHPBPHNNDNB != 0)
			{
				JHPBPHNNDNB = FAGMGGJEEDO.JHPBPHNNDNB;
			}
			if (FAGMGGJEEDO.CIMJNDGGMHA.Length != 0)
			{
				CIMJNDGGMHA = FAGMGGJEEDO.CIMJNDGGMHA;
			}
			if (FAGMGGJEEDO.JFDCJHCLCCB != 0)
			{
				JFDCJHCLCCB = FAGMGGJEEDO.JFDCJHCLCCB;
			}
			if (FAGMGGJEEDO.OPIENLGBLEN != 0)
			{
				OPIENLGBLEN = FAGMGGJEEDO.OPIENLGBLEN;
			}
			DBFPFCEBMKK.Add(FAGMGGJEEDO.DBFPFCEBMKK);
			if (FAGMGGJEEDO.MCPCBANBDOG != 0)
			{
				MCPCBANBDOG = FAGMGGJEEDO.MCPCBANBDOG;
			}
			if (FAGMGGJEEDO.FBNABGDDMKN != 0)
			{
				FBNABGDDMKN = FAGMGGJEEDO.FBNABGDDMKN;
			}
			if (FAGMGGJEEDO.DBDIEAPNOIE != 0)
			{
				DBDIEAPNOIE = FAGMGGJEEDO.DBDIEAPNOIE;
			}
			if (FAGMGGJEEDO.DNFFCLJICPI != 0.0)
			{
				DNFFCLJICPI = FAGMGGJEEDO.DNFFCLJICPI;
			}
			if (FAGMGGJEEDO.MBBACMGANGM != 0.0)
			{
				MBBACMGANGM = FAGMGGJEEDO.MBBACMGANGM;
			}
			if (FAGMGGJEEDO.MJLOJFKOEED != 0)
			{
				MJLOJFKOEED = FAGMGGJEEDO.MJLOJFKOEED;
			}
			if (FAGMGGJEEDO.IPPJBPEBEMD != 0)
			{
				IPPJBPEBEMD = FAGMGGJEEDO.IPPJBPEBEMD;
			}
			if (FAGMGGJEEDO.ONLIAFCEBGN != 0)
			{
				ONLIAFCEBGN = FAGMGGJEEDO.ONLIAFCEBGN;
			}
		}
	}
}
