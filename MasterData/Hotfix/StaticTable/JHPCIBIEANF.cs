using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JHPCIBIEANF : FNJFJGIKAEC, IMessage<JHPCIBIEANF>, IMessage, IEquatable<JHPCIBIEANF>, IDeepCloneable<JHPCIBIEANF>
{
	private static readonly MessageParser<JHPCIBIEANF> MMNJJHHIGGP = new MessageParser<JHPCIBIEANF>(() => new JHPCIBIEANF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int OMGIHBDPKLA = 3;

	private string HNJNDOOFJEO = "";

	public const int JEBJOKALAAE = 4;

	private double FJCILPPAGPA;

	public const int DDIMINDNFPI = 5;

	private JPKBLHJDOAI LABBOFIOHHL;

	public const int CGPNOFBMOCC = 6;

	private double MOKPCBHEEGL;

	public const int JOMGMPGPMOL = 7;

	private JPKBLHJDOAI GBMLADFOHHO;

	public const int EINPFKJGKOI = 8;

	private double IJJAKGJNMCP;

	public const int EJDNOADADLJ = 9;

	private JPKBLHJDOAI MKEBKIFGFHL;

	public const int GDKHBOOJABM = 10;

	private double AGOIOPCCHFG;

	public const int CDEACDJJEPM = 11;

	private double PHJPHPHGALE;

	public const int FCOBJJEEOOH = 12;

	private double FJHEGKILFJG;

	public const int PKNKOACKDCP = 13;

	private double JECFMEGHNKO;

	public const int LFHICLCHIBI = 14;

	private double ADADCJKINFI;

	public const int KEIKMOLJBIH = 15;

	private double DEKCGOBKGFH;

	public const int IGPNOJPDLKO = 16;

	private double OBNCCOOBHAI;

	public const int NDBIPDPPLHO = 17;

	private double HPHMCIAHFPK;

	public const int DFFMJBILMLD = 18;

	private double MMJELPDMNBH;

	public const int BFNNBCEAKKN = 19;

	private string MPPLNAMJNOG = "";

	public const int PIFKGDNJGAP = 20;

	private string DBNHFMNPIKC = "";

	[DebuggerNonUserCode]
	public static MessageParser<JHPCIBIEANF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MnShootPlayerReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public string PEJHJCMIFHL
	{
		get
		{
			return HNJNDOOFJEO;
		}
		set
		{
			HNJNDOOFJEO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public double LJIJACOOENG
	{
		get
		{
			return FJCILPPAGPA;
		}
		set
		{
			FJCILPPAGPA = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MKDONAPKNPG
	{
		get
		{
			return LABBOFIOHHL;
		}
		set
		{
			LABBOFIOHHL = value;
		}
	}

	[DebuggerNonUserCode]
	public double BJINKGJJLAK
	{
		get
		{
			return MOKPCBHEEGL;
		}
		set
		{
			MOKPCBHEEGL = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GNFKMFKDMGO
	{
		get
		{
			return GBMLADFOHHO;
		}
		set
		{
			GBMLADFOHHO = value;
		}
	}

	[DebuggerNonUserCode]
	public double DNNIHIDNPEO
	{
		get
		{
			return IJJAKGJNMCP;
		}
		set
		{
			IJJAKGJNMCP = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BHPOIKAKNJE
	{
		get
		{
			return MKEBKIFGFHL;
		}
		set
		{
			MKEBKIFGFHL = value;
		}
	}

	[DebuggerNonUserCode]
	public double FNLEFMLEHNK
	{
		get
		{
			return AGOIOPCCHFG;
		}
		set
		{
			AGOIOPCCHFG = value;
		}
	}

	[DebuggerNonUserCode]
	public double LIOHHNLEKFF
	{
		get
		{
			return PHJPHPHGALE;
		}
		set
		{
			PHJPHPHGALE = value;
		}
	}

	[DebuggerNonUserCode]
	public double KFKGHBIADPG
	{
		get
		{
			return FJHEGKILFJG;
		}
		set
		{
			FJHEGKILFJG = value;
		}
	}

	[DebuggerNonUserCode]
	public double FOMGNMNPEPI
	{
		get
		{
			return JECFMEGHNKO;
		}
		set
		{
			JECFMEGHNKO = value;
		}
	}

	[DebuggerNonUserCode]
	public double CMHKANENNEE
	{
		get
		{
			return ADADCJKINFI;
		}
		set
		{
			ADADCJKINFI = value;
		}
	}

	[DebuggerNonUserCode]
	public double IMHBNKDKDFL
	{
		get
		{
			return DEKCGOBKGFH;
		}
		set
		{
			DEKCGOBKGFH = value;
		}
	}

	[DebuggerNonUserCode]
	public double JGEOOKPEFDN
	{
		get
		{
			return OBNCCOOBHAI;
		}
		set
		{
			OBNCCOOBHAI = value;
		}
	}

	[DebuggerNonUserCode]
	public double IFFLEPHFNAM
	{
		get
		{
			return HPHMCIAHFPK;
		}
		set
		{
			HPHMCIAHFPK = value;
		}
	}

	[DebuggerNonUserCode]
	public double OFEDGGAGLHO
	{
		get
		{
			return MMJELPDMNBH;
		}
		set
		{
			MMJELPDMNBH = value;
		}
	}

	[DebuggerNonUserCode]
	public string GLPNEBOOPKP
	{
		get
		{
			return MPPLNAMJNOG;
		}
		set
		{
			MPPLNAMJNOG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NILFFKJENPI
	{
		get
		{
			return DBNHFMNPIKC;
		}
		set
		{
			DBNHFMNPIKC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string ENLMGGLOEFO => PEJHJCMIFHL;

	public double AMJJCFHKBCD => LJIJACOOENG;

	public JPKBLHJDOAI BADGKDLFLCD => MKDONAPKNPG;

	public double JBJBANDMKHA => BJINKGJJLAK;

	public JPKBLHJDOAI MDOMHAFLNBE => GNFKMFKDMGO;

	public double PLCAGKFIJNO => DNNIHIDNPEO;

	public JPKBLHJDOAI JPOAPHLPLOA => BHPOIKAKNJE;

	public double DFEOLOMNKLF => FNLEFMLEHNK;

	public double CAPPBKDANJN => LIOHHNLEKFF;

	public double EMAFJBAKCMD => KFKGHBIADPG;

	public double ADIGPBOOPGC => FOMGNMNPEPI;

	public double MNJFEGCIAFF => CMHKANENNEE;

	public double HIKEFEFCJAK => IMHBNKDKDFL;

	public double HBGKNBBBFOG => JGEOOKPEFDN;

	public double CHOANACKLCA => IFFLEPHFNAM;

	public double EDHKANKADJJ => OFEDGGAGLHO;

	public string BBMNEBPFMPL => GLPNEBOOPKP;

	public string GCNFOGIHEBE => NILFFKJENPI;

	[DebuggerNonUserCode]
	public JHPCIBIEANF()
	{
	}

	[DebuggerNonUserCode]
	public JHPCIBIEANF(JHPCIBIEANF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		HNJNDOOFJEO = FAGMGGJEEDO.HNJNDOOFJEO;
		FJCILPPAGPA = FAGMGGJEEDO.FJCILPPAGPA;
		MKDONAPKNPG = ((FAGMGGJEEDO.LABBOFIOHHL != null) ? FAGMGGJEEDO.MKDONAPKNPG.Clone() : null);
		MOKPCBHEEGL = FAGMGGJEEDO.MOKPCBHEEGL;
		GNFKMFKDMGO = ((FAGMGGJEEDO.GBMLADFOHHO != null) ? FAGMGGJEEDO.GNFKMFKDMGO.Clone() : null);
		IJJAKGJNMCP = FAGMGGJEEDO.IJJAKGJNMCP;
		BHPOIKAKNJE = ((FAGMGGJEEDO.MKEBKIFGFHL != null) ? FAGMGGJEEDO.BHPOIKAKNJE.Clone() : null);
		AGOIOPCCHFG = FAGMGGJEEDO.AGOIOPCCHFG;
		PHJPHPHGALE = FAGMGGJEEDO.PHJPHPHGALE;
		FJHEGKILFJG = FAGMGGJEEDO.FJHEGKILFJG;
		JECFMEGHNKO = FAGMGGJEEDO.JECFMEGHNKO;
		ADADCJKINFI = FAGMGGJEEDO.ADADCJKINFI;
		DEKCGOBKGFH = FAGMGGJEEDO.DEKCGOBKGFH;
		OBNCCOOBHAI = FAGMGGJEEDO.OBNCCOOBHAI;
		HPHMCIAHFPK = FAGMGGJEEDO.HPHMCIAHFPK;
		MMJELPDMNBH = FAGMGGJEEDO.MMJELPDMNBH;
		MPPLNAMJNOG = FAGMGGJEEDO.MPPLNAMJNOG;
		DBNHFMNPIKC = FAGMGGJEEDO.DBNHFMNPIKC;
	}

	[DebuggerNonUserCode]
	public bool Equals(JHPCIBIEANF FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (PEJHJCMIFHL != FAGMGGJEEDO.PEJHJCMIFHL)
		{
			return false;
		}
		if (LJIJACOOENG != FAGMGGJEEDO.LJIJACOOENG)
		{
			return false;
		}
		if (!object.Equals(MKDONAPKNPG, FAGMGGJEEDO.MKDONAPKNPG))
		{
			return false;
		}
		if (BJINKGJJLAK != FAGMGGJEEDO.BJINKGJJLAK)
		{
			return false;
		}
		if (!object.Equals(GNFKMFKDMGO, FAGMGGJEEDO.GNFKMFKDMGO))
		{
			return false;
		}
		if (DNNIHIDNPEO != FAGMGGJEEDO.DNNIHIDNPEO)
		{
			return false;
		}
		if (!object.Equals(BHPOIKAKNJE, FAGMGGJEEDO.BHPOIKAKNJE))
		{
			return false;
		}
		if (FNLEFMLEHNK != FAGMGGJEEDO.FNLEFMLEHNK)
		{
			return false;
		}
		if (LIOHHNLEKFF != FAGMGGJEEDO.LIOHHNLEKFF)
		{
			return false;
		}
		if (KFKGHBIADPG != FAGMGGJEEDO.KFKGHBIADPG)
		{
			return false;
		}
		if (FOMGNMNPEPI != FAGMGGJEEDO.FOMGNMNPEPI)
		{
			return false;
		}
		if (CMHKANENNEE != FAGMGGJEEDO.CMHKANENNEE)
		{
			return false;
		}
		if (IMHBNKDKDFL != FAGMGGJEEDO.IMHBNKDKDFL)
		{
			return false;
		}
		if (JGEOOKPEFDN != FAGMGGJEEDO.JGEOOKPEFDN)
		{
			return false;
		}
		if (IFFLEPHFNAM != FAGMGGJEEDO.IFFLEPHFNAM)
		{
			return false;
		}
		if (OFEDGGAGLHO != FAGMGGJEEDO.OFEDGGAGLHO)
		{
			return false;
		}
		if (GLPNEBOOPKP != FAGMGGJEEDO.GLPNEBOOPKP)
		{
			return false;
		}
		if (NILFFKJENPI != FAGMGGJEEDO.NILFFKJENPI)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JHPCIBIEANF);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PEJHJCMIFHL);
		}
		if (LJIJACOOENG != 0.0)
		{
			num += 9;
		}
		if (LABBOFIOHHL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MKDONAPKNPG);
		}
		if (BJINKGJJLAK != 0.0)
		{
			num += 9;
		}
		if (GBMLADFOHHO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GNFKMFKDMGO);
		}
		if (DNNIHIDNPEO != 0.0)
		{
			num += 9;
		}
		if (MKEBKIFGFHL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BHPOIKAKNJE);
		}
		if (FNLEFMLEHNK != 0.0)
		{
			num += 9;
		}
		if (LIOHHNLEKFF != 0.0)
		{
			num += 9;
		}
		if (KFKGHBIADPG != 0.0)
		{
			num += 9;
		}
		if (FOMGNMNPEPI != 0.0)
		{
			num += 9;
		}
		if (CMHKANENNEE != 0.0)
		{
			num += 9;
		}
		if (IMHBNKDKDFL != 0.0)
		{
			num += 9;
		}
		if (JGEOOKPEFDN != 0.0)
		{
			num += 10;
		}
		if (IFFLEPHFNAM != 0.0)
		{
			num += 10;
		}
		if (OFEDGGAGLHO != 0.0)
		{
			num += 10;
		}
		if (GLPNEBOOPKP.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(GLPNEBOOPKP);
		}
		if (NILFFKJENPI.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NILFFKJENPI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			num ^= PEJHJCMIFHL.GetHashCode();
		}
		if (LJIJACOOENG != 0.0)
		{
			num ^= LJIJACOOENG.GetHashCode();
		}
		if (LABBOFIOHHL != null)
		{
			num ^= MKDONAPKNPG.GetHashCode();
		}
		if (BJINKGJJLAK != 0.0)
		{
			num ^= BJINKGJJLAK.GetHashCode();
		}
		if (GBMLADFOHHO != null)
		{
			num ^= GNFKMFKDMGO.GetHashCode();
		}
		if (DNNIHIDNPEO != 0.0)
		{
			num ^= DNNIHIDNPEO.GetHashCode();
		}
		if (MKEBKIFGFHL != null)
		{
			num ^= BHPOIKAKNJE.GetHashCode();
		}
		if (FNLEFMLEHNK != 0.0)
		{
			num ^= FNLEFMLEHNK.GetHashCode();
		}
		if (LIOHHNLEKFF != 0.0)
		{
			num ^= LIOHHNLEKFF.GetHashCode();
		}
		if (KFKGHBIADPG != 0.0)
		{
			num ^= KFKGHBIADPG.GetHashCode();
		}
		if (FOMGNMNPEPI != 0.0)
		{
			num ^= FOMGNMNPEPI.GetHashCode();
		}
		if (CMHKANENNEE != 0.0)
		{
			num ^= CMHKANENNEE.GetHashCode();
		}
		if (IMHBNKDKDFL != 0.0)
		{
			num ^= IMHBNKDKDFL.GetHashCode();
		}
		if (JGEOOKPEFDN != 0.0)
		{
			num ^= JGEOOKPEFDN.GetHashCode();
		}
		if (IFFLEPHFNAM != 0.0)
		{
			num ^= IFFLEPHFNAM.GetHashCode();
		}
		if (OFEDGGAGLHO != 0.0)
		{
			num ^= OFEDGGAGLHO.GetHashCode();
		}
		if (GLPNEBOOPKP.Length != 0)
		{
			num ^= GLPNEBOOPKP.GetHashCode();
		}
		if (NILFFKJENPI.Length != 0)
		{
			num ^= NILFFKJENPI.GetHashCode();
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
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				PEJHJCMIFHL = NJLELAOLJLP.ReadString();
				break;
			case 33u:
				LJIJACOOENG = NJLELAOLJLP.ReadDouble();
				break;
			case 42u:
				if (LABBOFIOHHL == null)
				{
					LABBOFIOHHL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LABBOFIOHHL);
				break;
			case 49u:
				BJINKGJJLAK = NJLELAOLJLP.ReadDouble();
				break;
			case 58u:
				if (GBMLADFOHHO == null)
				{
					GBMLADFOHHO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GBMLADFOHHO);
				break;
			case 65u:
				DNNIHIDNPEO = NJLELAOLJLP.ReadDouble();
				break;
			case 74u:
				if (MKEBKIFGFHL == null)
				{
					MKEBKIFGFHL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MKEBKIFGFHL);
				break;
			case 81u:
				FNLEFMLEHNK = NJLELAOLJLP.ReadDouble();
				break;
			case 89u:
				LIOHHNLEKFF = NJLELAOLJLP.ReadDouble();
				break;
			case 97u:
				KFKGHBIADPG = NJLELAOLJLP.ReadDouble();
				break;
			case 105u:
				FOMGNMNPEPI = NJLELAOLJLP.ReadDouble();
				break;
			case 113u:
				CMHKANENNEE = NJLELAOLJLP.ReadDouble();
				break;
			case 121u:
				IMHBNKDKDFL = NJLELAOLJLP.ReadDouble();
				break;
			case 129u:
				JGEOOKPEFDN = NJLELAOLJLP.ReadDouble();
				break;
			case 137u:
				IFFLEPHFNAM = NJLELAOLJLP.ReadDouble();
				break;
			case 145u:
				OFEDGGAGLHO = NJLELAOLJLP.ReadDouble();
				break;
			case 154u:
				GLPNEBOOPKP = NJLELAOLJLP.ReadString();
				break;
			case 162u:
				NILFFKJENPI = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public JHPCIBIEANF Clone()
	{
		return new JHPCIBIEANF(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JHPCIBIEANF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.PEJHJCMIFHL.Length != 0)
		{
			PEJHJCMIFHL = FAGMGGJEEDO.PEJHJCMIFHL;
		}
		if (FAGMGGJEEDO.LJIJACOOENG != 0.0)
		{
			LJIJACOOENG = FAGMGGJEEDO.LJIJACOOENG;
		}
		if (FAGMGGJEEDO.LABBOFIOHHL != null)
		{
			if (LABBOFIOHHL == null)
			{
				LABBOFIOHHL = new JPKBLHJDOAI();
			}
			MKDONAPKNPG.MergeFrom(FAGMGGJEEDO.MKDONAPKNPG);
		}
		if (FAGMGGJEEDO.BJINKGJJLAK != 0.0)
		{
			BJINKGJJLAK = FAGMGGJEEDO.BJINKGJJLAK;
		}
		if (FAGMGGJEEDO.GBMLADFOHHO != null)
		{
			if (GBMLADFOHHO == null)
			{
				GBMLADFOHHO = new JPKBLHJDOAI();
			}
			GNFKMFKDMGO.MergeFrom(FAGMGGJEEDO.GNFKMFKDMGO);
		}
		if (FAGMGGJEEDO.DNNIHIDNPEO != 0.0)
		{
			DNNIHIDNPEO = FAGMGGJEEDO.DNNIHIDNPEO;
		}
		if (FAGMGGJEEDO.MKEBKIFGFHL != null)
		{
			if (MKEBKIFGFHL == null)
			{
				MKEBKIFGFHL = new JPKBLHJDOAI();
			}
			BHPOIKAKNJE.MergeFrom(FAGMGGJEEDO.BHPOIKAKNJE);
		}
		if (FAGMGGJEEDO.FNLEFMLEHNK != 0.0)
		{
			FNLEFMLEHNK = FAGMGGJEEDO.FNLEFMLEHNK;
		}
		if (FAGMGGJEEDO.LIOHHNLEKFF != 0.0)
		{
			LIOHHNLEKFF = FAGMGGJEEDO.LIOHHNLEKFF;
		}
		if (FAGMGGJEEDO.KFKGHBIADPG != 0.0)
		{
			KFKGHBIADPG = FAGMGGJEEDO.KFKGHBIADPG;
		}
		if (FAGMGGJEEDO.FOMGNMNPEPI != 0.0)
		{
			FOMGNMNPEPI = FAGMGGJEEDO.FOMGNMNPEPI;
		}
		if (FAGMGGJEEDO.CMHKANENNEE != 0.0)
		{
			CMHKANENNEE = FAGMGGJEEDO.CMHKANENNEE;
		}
		if (FAGMGGJEEDO.IMHBNKDKDFL != 0.0)
		{
			IMHBNKDKDFL = FAGMGGJEEDO.IMHBNKDKDFL;
		}
		if (FAGMGGJEEDO.JGEOOKPEFDN != 0.0)
		{
			JGEOOKPEFDN = FAGMGGJEEDO.JGEOOKPEFDN;
		}
		if (FAGMGGJEEDO.IFFLEPHFNAM != 0.0)
		{
			IFFLEPHFNAM = FAGMGGJEEDO.IFFLEPHFNAM;
		}
		if (FAGMGGJEEDO.OFEDGGAGLHO != 0.0)
		{
			OFEDGGAGLHO = FAGMGGJEEDO.OFEDGGAGLHO;
		}
		if (FAGMGGJEEDO.GLPNEBOOPKP.Length != 0)
		{
			GLPNEBOOPKP = FAGMGGJEEDO.GLPNEBOOPKP;
		}
		if (FAGMGGJEEDO.NILFFKJENPI.Length != 0)
		{
			NILFFKJENPI = FAGMGGJEEDO.NILFFKJENPI;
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
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(PEJHJCMIFHL);
		}
		if (LJIJACOOENG != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(33);
			PIDKCNDGKEF.WriteDouble(LJIJACOOENG);
		}
		if (LABBOFIOHHL != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(MKDONAPKNPG);
		}
		if (BJINKGJJLAK != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(49);
			PIDKCNDGKEF.WriteDouble(BJINKGJJLAK);
		}
		if (GBMLADFOHHO != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(GNFKMFKDMGO);
		}
		if (DNNIHIDNPEO != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(65);
			PIDKCNDGKEF.WriteDouble(DNNIHIDNPEO);
		}
		if (MKEBKIFGFHL != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(BHPOIKAKNJE);
		}
		if (FNLEFMLEHNK != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(81);
			PIDKCNDGKEF.WriteDouble(FNLEFMLEHNK);
		}
		if (LIOHHNLEKFF != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(89);
			PIDKCNDGKEF.WriteDouble(LIOHHNLEKFF);
		}
		if (KFKGHBIADPG != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(97);
			PIDKCNDGKEF.WriteDouble(KFKGHBIADPG);
		}
		if (FOMGNMNPEPI != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(105);
			PIDKCNDGKEF.WriteDouble(FOMGNMNPEPI);
		}
		if (CMHKANENNEE != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(113);
			PIDKCNDGKEF.WriteDouble(CMHKANENNEE);
		}
		if (IMHBNKDKDFL != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(121);
			PIDKCNDGKEF.WriteDouble(IMHBNKDKDFL);
		}
		if (JGEOOKPEFDN != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(129, 1);
			PIDKCNDGKEF.WriteDouble(JGEOOKPEFDN);
		}
		if (IFFLEPHFNAM != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(137, 1);
			PIDKCNDGKEF.WriteDouble(IFFLEPHFNAM);
		}
		if (OFEDGGAGLHO != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(145, 1);
			PIDKCNDGKEF.WriteDouble(OFEDGGAGLHO);
		}
		if (GLPNEBOOPKP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(154, 1);
			PIDKCNDGKEF.WriteString(GLPNEBOOPKP);
		}
		if (NILFFKJENPI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
			PIDKCNDGKEF.WriteString(NILFFKJENPI);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
